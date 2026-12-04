-- Leaderboard JUST SURVIVE! (TDD mục 5a). Chạy một lần trong Supabase SQL Editor.
-- Chưa chạy thử trên project thật. Giá trị trong submit_score là giá trị thử (GDD B31).

create table if not exists public.scores (
    id bigint generated always as identity primary key,
    run_id uuid not null unique,
    player_name text not null,
    map_id text not null,
    wave int not null check (wave >= 1),
    survival_seconds real not null check (survival_seconds >= 0),
    kills int not null check (kills >= 0),
    player_level int not null check (player_level >= 1),
    final_build jsonb not null default '{}'::jsonb,
    game_version text not null,
    -- md5 của IP người gửi, chỉ để giới hạn tần suất; không lưu IP gốc
    client_hash text,
    created_at timestamptz not null default now()
);

create index if not exists scores_rank_idx
    on public.scores (map_id, wave desc, survival_seconds desc, created_at asc);

-- anon chỉ được đọc; ghi qua hàm submit_score (security definer), không update / delete
alter table public.scores enable row level security;
drop policy if exists scores_read on public.scores;
create policy scores_read on public.scores for select to anon using (true);
-- Không cho anon đọc client_hash
revoke select on public.scores from anon;
grant select (id, player_name, map_id, wave, survival_seconds, kills, player_level, final_build, game_version, created_at)
    on public.scores to anon;

create or replace function public.submit_score(
    p_run_id uuid,
    p_player_name text,
    p_map_id text,
    p_wave int,
    p_survival_seconds real,
    p_kills int,
    p_player_level int,
    p_final_build jsonb,
    p_game_version text
) returns jsonb
language plpgsql
security definer
set search_path = public
as $$
declare
    -- Giá trị thử: độ dài wave 10 s, dung sai 1 wave, tối đa 6 lần gửi mỗi phút mỗi máy
    wave_duration constant real := 10;
    wave_tolerance constant int := 1;
    max_per_minute constant int := 6;
    client text := md5(split_part(coalesce(
        current_setting('request.headers', true)::json ->> 'x-forwarded-for', ''), ',', 1));
    trimmed text := btrim(p_player_name);
    existing public.scores;
    inserted public.scores;
    player_rank int;
begin
    select * into existing from public.scores where run_id = p_run_id;
    if found then
        select count(*) + 1 into player_rank from public.scores s
        where s.map_id = existing.map_id
          and (s.wave > existing.wave
               or (s.wave = existing.wave and s.survival_seconds > existing.survival_seconds)
               or (s.wave = existing.wave and s.survival_seconds = existing.survival_seconds
                   and s.created_at < existing.created_at));
        return jsonb_build_object('status', 'duplicate', 'rank', player_rank);
    end if;

    -- Tên 1–12 ký tự sau trim, chữ cái (kể cả có dấu), chữ số, khoảng trắng (GDD LDB-8, P44)
    if char_length(trimmed) < 1 or char_length(trimmed) > 12 or trimmed !~ '^[[:alnum:] ]+$' then
        return jsonb_build_object('status', 'rejected', 'reason', 'Invalid name');
    end if;
    if p_map_id not in ('jungle', 'desert', 'dungeon') then
        return jsonb_build_object('status', 'rejected', 'reason', 'Unknown map');
    end if;
    if p_wave > floor(p_survival_seconds / wave_duration) + 1 + wave_tolerance then
        return jsonb_build_object('status', 'rejected', 'reason', 'Wave too high for survival time');
    end if;
    if pg_column_size(p_final_build) > 4096 then
        return jsonb_build_object('status', 'rejected', 'reason', 'Build too large');
    end if;
    -- Chặn gửi dồn dập theo máy (B31)
    if (select count(*) from public.scores
        where client_hash = client and created_at > now() - interval '1 minute') >= max_per_minute then
        return jsonb_build_object('status', 'rejected', 'reason', 'Too many submissions');
    end if;

    insert into public.scores (run_id, player_name, map_id, wave, survival_seconds, kills, player_level,
                               final_build, game_version, client_hash)
    values (p_run_id, trimmed, p_map_id, p_wave, p_survival_seconds, p_kills, p_player_level,
            p_final_build, p_game_version, client)
    returning * into inserted;

    select count(*) + 1 into player_rank from public.scores s
    where s.map_id = inserted.map_id
      and (s.wave > inserted.wave
           or (s.wave = inserted.wave and s.survival_seconds > inserted.survival_seconds)
           or (s.wave = inserted.wave and s.survival_seconds = inserted.survival_seconds
               and s.created_at < inserted.created_at));
    return jsonb_build_object('status', 'accepted', 'rank', player_rank);
end;
$$;

revoke all on function public.submit_score from public;
grant execute on function public.submit_score to anon;
