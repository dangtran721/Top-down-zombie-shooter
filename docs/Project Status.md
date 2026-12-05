# Project Status – INK PANIC! (Top-down Zombie Shooter)

Cập nhật: 2026-12-04 · Build: chưa có build; `main` @ cc5e071 + thay đổi chưa commit · Theo GDD v2.3 Draft (R2.09, R2.10, R3), TDD v2.0, `docs/UI-Contract.md` v0.3.1, `docs/UI-Design.md` v1.1, `docs/Art-Direction.md` v1.0

## 0. Tóm tắt
- **As-built:** game v1.x + stat/modifier (Batch 02) + nền tảng vũ khí, Boomerang, Fireball, Magic Aura (Batch 03) + Tome, BuildState (Batch 04). Chưa có Upgrade Pool nên Sub Weapon và Tome chỉ nhận được bằng phím thử F1–F5 (Editor / Development Build).
- **Design target:** GDD v2.3 Draft (tên game INK PANIC!, R3). UI / Art theo `docs/UI-Design.md`, `docs/Art-Direction.md`, `docs/Asset-Manifest.md`: **Designed**, chưa Implemented, chưa Validated.
- **Kiểm chứng:** Batch 02–04 **Compile Passed** (xem mục 2a). **Play Mode Pending** cho mọi batch: scene chưa nối dây phần UI mới (NullReference ở màn chọn map) nên chưa vào được màn chơi.
- **Không có test tự động** (không asmdef, TDD Decision Log).

## 1. Trạng thái
Cột Trạng thái: Xong / Provisional (code theo hướng thử của một P) / Đang làm / Chưa làm / Chặn.

| Hệ thống / tính năng | Trạng thái | Kiểm chứng bằng | Ngày |
| --- | --- | --- | --- |
| Batch 01: audit, GDD, TDD, UI Contract | Xong (tài liệu); cập nhật GDD v2.1, UI Contract v0.2 theo R2.09 | Review | 2026-12-04 |
| Batch 02: `StatType`, `StatModifiers`, `StatFormula` theo `STAT-1` (chốt tạm R2.09) | Xong (code) | Compile sạch (bản đầu, 11:52); sửa theo R2.09: Compile Passed (13:11); Play Mode Pending | 2026-12-04 |
| Batch 02: dash cần input hướng, hồi chiêu bắt đầu sau khi dash kết thúc (`PLY-1`), bất tử khi dash (`PLY-2`) | Xong (code) | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 02: Max HP tăng thì HP cộng phần chênh lệch (`PLY-7`), HP Regen, EXP Modifier, Magnet Range | Xong (code) | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 02: chết một lần (bỏ qua sát thương khi HP đã 0) | Xong (code) | Compile Passed | 2026-12-04 |
| Batch 03: `WeaponDefinition`, `WeaponRuntime`, `WeaponCatalog` (số Provisional B33, B35–B37), `AttackTimer` (TDD 5-TICK), `EnemyRegistry`, `WeaponHit`, `KnockbackReceiver` | Xong (code), Provisional P16, P23, P26, P27, P37 | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 03: Main Weapon (Pistol/Rifle) đọc `WeaponRuntime` chung: sát thương, nhịp, số viên tỏa quạt, tốc độ đạn, knockback | Xong (code) | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 03: Boomerang (W01), Fireball (W02), Magic Aura (W03) với hình placeholder | Xong (code) | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 03: Lightning (W04), Orbiting Blade (W05), Bomb (W06) theo R2.10, hình placeholder | Xong (code), Provisional P39–P41 | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 03: Main Weapon bắn lần lượt cùng hướng (`WPN-9`), thay tỏa quạt | Xong (code), Provisional P43 | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 03: Targeting Range riêng mỗi vũ khí (Boomerang 8, Fireball 10, Lightning 7 unit; B43) | Xong (data) | Compile Passed | 2026-12-04 |
| Batch 03: boss chịu knockback giảm theo kháng 0,7 (`CMB-3`, B42); boss đang dùng skill không bị đẩy (P42 Provisional) | Xong (code) | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 06 nền: modifier Powered riêng từng vũ khí, Pistol phóng to, vũ khí mới nhận giữa Powered được cường hóa (`STP-2`, `STP-4`, `STP-5`) | Xong (code); kích hoạt thật chưa có, thử bằng F6 | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 03: projectile với vật cản (`WPN-8`) | Chưa làm (chưa có vật cản, Batch 07); cờ `BlockedByObstacles` đã có trong definition | — | — |
| Batch 04: `TomeDefinition`, `TomeCatalog` (12 Tome, B34 Provisional), `TomeRuntime`, `BuildState` (1+3+3, không thay thế, `CreateSnapshot`), `PlayerBuild` | Xong (code) | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 04: reset build khi bắt đầu lượt | Xong nhờ `PlayerBuild` nằm trên Player (bị Destroy mỗi lượt) | Play Mode Pending (Retry) | 2026-12-04 |
| Batch 05: Upgrade Pool, Level Up nhiều cấp (`LVL-6`) | Chưa làm; chạm file UI (`UI/LevelPopUp/*`) | — | — |
| Batch 06: `StarPowerController` (đếm sao, kích hoạt, refresh) thay `SwitchWeapon`, bỏ đổi Rifle | Chặn: `SwitchWeapon.cs` đang được UI Agent sửa (chưa commit). Hiện game vẫn đổi sang Rifle khi đủ 20 sao (code cũ) | — | — |
| Batch 07: `MapRuntime`, `NavGrid` flow field, vật cản placeholder theo Map ID (B40), quái đi vòng vật cản, quái xuyên vật cản (từ wave 5, 10%; B41 thử), spawn kẹp trong map và ngoài vật cản (P07 (b)), đạn Pistol / cây boss bị chặn, Fireball nổ khi chạm vật cản, player Continuous collision | Xong (code); layout là placeholder, chưa phải map thiết kế | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 07: `MapDefinition` trên map prefab (Map ID, Boss Pool riêng, vật cản thật) | Chưa làm: cần asset map (user / UI & Art Agent) | — | — |
| Batch 08: `BossDefinition`, `BossCatalog` (boss hiện có = B01), `BossRegistry` (xuất hiện, HP, chết, báo hiệu skill, nhiều boss), chọn boss ngẫu nhiên trong pool, thưởng boss theo definition (100 EXP, 5 sao; B15 thử) | Xong (code); pool chung mọi map tới Batch 07 | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 08: Enemy Definition, quái xuyên vật cản, boss/skill mới | Chưa làm (quái xuyên vật cản cần vật cản, Batch 07; catalog chờ P29, P30) | — | — |
| Batch 09: `RunController` (thời gian sống theo scaled time, kill, cấp, wave, Final Build, `RunResult`), `PlayerProfile` (luật tên) | Xong (code) | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 09: `LeaderboardService` (tự gửi khi chết, Gửi lại cùng `run_id`, bỏ khi rời Game Over, tải top 10), Mock repository, Supabase repository, `docs/supabase/leaderboard.sql` | Xong (code); Supabase chưa chạy thử (chưa có project); hiện dùng Mock | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 09: UI Game Over / màn Leaderboard dùng dữ liệu này | Chưa làm (UI Agent, theo UI-Contract mục 4–5) | — | — |
| Batch 10: tích hợp, đo WebGL | Chưa làm | — | — |
| `CMB-2` sát thương chạm theo tầm đánh (P08 đã chốt tạm) | Chặn: `EnemyController.cs` đang được UI Agent sửa (chưa commit) | — | — |
| `SPW-3`, `SPW-4` đợt boss: spawn đủ boss một lần đầu đợt, không hồi sinh, boss sống ở lại, hết đợt khôi phục giới hạn quái và nhịp spawn trước đợt | Xong (code). Hệ quả đọc theo câu chữ: bước tăng nhịp và tăng giới hạn quái trong wave boss bị bỏ khi khôi phục | Compile Passed; Play Mode Pending | 2026-12-04 |
| v1.x: di chuyển, HP; CMB đạn; ENM; SPW; LVL 4 nâng cấp cũ; ITM; FLW; Audio | Đã triển khai (as-built) | Play Mode Pending | — |
| UI đợt 1 (UI Agent): bỏ Quit, Settings từ Pause, Game Over hiện wave, khóa Dungeon, bộ đếm sao sang gameplay | Đang làm (UI Agent, chưa commit). `Start01`, `GameOver` tự tìm `SpawnMap`, `SpawnerStats` khi ô trống; nút Settings của Pause, text wave của Game Over chưa có trong scene | Compile 10:26 (UI Agent); bản tự tìm tham chiếu: Compile Pending | 2026-12-04 |
| Branding INK PANIC! và UI Scribble Splash (R3): `docs/UI-Design.md` v1.1, `docs/Art-Direction.md` v1.0, `docs/Asset-Manifest.md` v1.0 | Designed (tài liệu). Chưa Implemented: chưa có asset, chưa dựng màn nào | Review tài liệu | 2026-12-04 |

### Cách thử Batch 03–04 khi vào được màn chơi
F1 / F2 / F3 nhận Boomerang / Fireball / Magic Aura; Shift + F1 / F2 / F3 nhận Lightning / Orbiting Blade / Bomb (tối đa 3 Sub Weapon); F4 nâng một thuộc tính ngẫu nhiên của một vũ khí ngẫu nhiên (cả Main Weapon); F5 nhận hoặc nâng một Tome ngẫu nhiên; F6 bật Star Power 5 s (bấm lại khi đang Powered thì đặt lại thời gian). Leaderboard: F7 cho lần gửi / tải kế tiếp của Mock lỗi mạng, F8 Gửi lại, F9 tải top 10; trạng thái ghi ra Console.

Ca test Batch 07: quái đi vòng vật cản, không kẹt lâu; quái mờ (xuyên vật cản) đi thẳng qua; không spawn trong vật cản; dash không xuyên vật cản; đạn dừng ở vật cản, Fireball nổ; sao vẫn bị hút xuyên vật cản; layout giống nhau mỗi lần Retry; đo marker flow field.

Ca test R2.10 khi vào được màn chơi: Lightning không đánh trùng trong một chuỗi; Orbiting Blade không trúng mỗi frame; bom không đi theo player; Main Weapon bắn đúng số viên lần lượt; boss bị đẩy ít hơn; vũ khí chỉ nhắm trong tầm; F6 nhiều lần không cộng dồn cường hóa; nhận vũ khí giữa lúc Powered được cường hóa ngay; Pistol về kích thước thường; Retry xóa vũ khí, lưỡi, bom; đo khi Projectile Count và Attack Speed cao. Console ghi kết quả. Chỉ có trong Editor và Development Build.

## 2. Số đo so với ngân sách
Chưa có số đo. Ngân sách ở TDD mục 7 đều Provisional.

| Ngày | Metric | Ngân sách (TDD) | Đo được | Máy · build · điều kiện | Đạt? |
| --- | --- | --- | --- | --- | --- |
| — | — | — | — | — | — |

### 2a. Kiểm tra compile
| Ngày | Phạm vi | Kết quả |
| --- | --- | --- |
| 2026-12-04 11:52 | Batch 02 + thay đổi chưa commit của UI Agent, Editor 6000.3.30f1 (Ctrl+R) | Sạch: `Assembly-CSharp.dll` mới (11:52:48), `Editor.log` không có `error CS` |
| 2026-12-04 13:07 | Sửa Batch 02 theo R2.09 + Batch 03 + Batch 04 | Lỗi: `enum Type` có sẵn (`UpgradeStats.cs`) che `System.Type` trong `PlayerBuild.cs`; đã sửa |
| 2026-12-04 13:11 | Như trên sau khi sửa | Compile Passed: `Assembly-CSharp.dll` mới (13:11:02), không có `error CS` / `warning CS` mới trong `Assets/00Script` |
| 2026-12-04 13:29 | R2.10: bắn lần lượt, W04–W06, modifier Powered, kháng knockback | Compile Passed: `Assembly-CSharp.dll` mới (13:29:15), không có `error CS` / `warning CS` |
| 2026-12-04 13:57 | Đợt boss, Batch 09 (Run Statistics, leaderboard) | Compile Passed: `Assembly-CSharp.dll` mới (13:57:00), không có `error CS` / `warning CS` |
| 2026-12-04 14:06 | Batch 08 nền tảng boss | Compile Passed: `Assembly-CSharp.dll` mới (14:06:17), không có `error CS` / `warning CS` |
| 2026-12-04 15:35 | Batch 07 điều hướng, vật cản | Compile Passed: `Assembly-CSharp.dll` (15:35:01) mới hơn mọi file nguồn, có các class mới; `Editor.log` không có `error CS` / `warning CS` trong `Assets/00Script` |

## 3. Lỗi và chênh lệch còn mở
Code khác luật GDD v2.1 (implementation gap):

| Vấn đề | Mức | ID liên quan | Trạng thái |
| --- | --- | --- | --- |
| Chưa có Upgrade Pool: Sub Weapon và Tome chỉ nhận qua phím thử; popup vẫn là 4 nâng cấp cũ gồm Full HP | Cao | `LVL-4`, `LVL-5`, `LVL-6` | Mở, Batch 05 |
| Đủ 20 sao vẫn đổi sang Rifle (code cũ trong `SwitchWeapon`), trái `WPN-2` mới | Cao | `WPN-2`, `STP-2` | Chặn bởi file UI Agent chưa commit; Batch 06 |
| Star Power chỉ đổi Rifle, không cường hóa Sub Weapon; kích hoạt chồng thì coroutine cũ đổi về Pistol sớm | Trung bình | `STP-2..4`, `WPN-3` | Mở, Batch 06 |
| Vật cản là placeholder dựng theo seed, chưa có layout thiết kế; Boss Pool chung mọi map | Trung bình | `MAP-1`, `BOS-1`, P34 | Chờ asset map |
| Boss không có Definition / Pool theo map / telegraph event | Trung bình | `BOS` | Mở, Batch 08 |
| Có Run Statistics và leaderboard (Mock) nhưng UI chưa hiển thị; chưa có ô nhập tên | Cao | `RUN`, `LDB`, `FLW-1` | Mở, UI Agent |
| Lên nhiều cấp một lần chỉ lên 1 cấp | Trung bình | `LVL-6` | Mở, Batch 05 |
| Zombie chỉ gây sát thương một lần mỗi lần chạm collider | Cao | `CMB-2` | Chặn bởi file UI Agent chưa commit |
| Scene chưa nối dây cho thay đổi UI (Start01, Paused, GameOver thiếu tham chiếu → NullReference, không vào được game) | Cao | UI Agent | Đã sửa code (tự tìm, bỏ qua ô trống); chưa compile, chưa Play Mode |
| Quái spawn theo mép camera (`GetSpawnPos`, P07 (b)); chưa có Ink River, Spawn Puddle | Trung bình | `SPW-5`, `MAP-1`, P45 | Mở, Batch 07 (cần map prefab có vũng mực) |
| Tên hiển thị trong `WeaponCatalog`, `TomeCatalog` còn tên cũ (Pistol, Boomerang, Fireball...); hình vẫn là zombie, súng, máu (`FX Blood`) | Thấp | GDD R3, Art-Direction | Mở; đổi chuỗi khi làm UI mới, đổi hình theo `docs/Asset-Manifest.md` |
| UI hiện tại dùng Pixel UI pack 3, 2D Gore UI, font LiberationSans: khác `docs/UI-Design.md` | Trung bình | UI-Design | Mở, chờ pilot style |

Known issues kỹ thuật (chi tiết TDD mục 8):

| Vấn đề | Mức | Trạng thái |
| --- | --- | --- |
| `PlayerLevel` singleton trong map prefab, Retry dựa vào Destroy trễ | Trung bình | Mở |
| `EnemyHpBar` Notify tới mọi thanh máu mỗi phát trúng | Trung bình | Mở, chưa đo |
| `AudioManager.GetSound` tạo coroutine mỗi phát bắn | Trung bình | Mở, chưa đo |
| `AudioManager.LoopMusic` không phát bài kế | Thấp | Mở |
| Chưa có trần quái (P05); tăng trưởng không giới hạn (`BLD-4`) chưa đo | Trung bình | Mở |
| `SpawnConfig`, `ProgressionConfig` chưa gán asset | Thấp | Mở |
| `PlayerStats`, `PlayerBuild`, `KnockbackReceiver` được `AddComponent` lúc chạy (prefab chưa có); muốn chỉnh B32 trong Inspector thì user thêm `PlayerStats` vào Player trong 4 map prefab | Thấp | Mở |
| Vũ khí phụ gọi FX `Blood` mỗi lần trúng (Aura trúng nhiều địch mỗi nhịp) | Thấp | Mở, chưa đo |
| Nhịp đánh dưới 1/(8 × FPS) bị giới hạn kỹ thuật (TDD 5-TICK) | Thấp | Ghi nhận; log cảnh báo khi chạm |
| Rủi ro bất tử gần liên tục khi Dash Tome cấp cao (P25, user chấp nhận tạm) | Thấp | Theo dõi khi playtest |

## 4. Bàn giao và việc tiếp theo
Không còn Pending chặn phần lõi. Chặn vì file: `EnemyController.cs` (CMB-2), `SwitchWeapon.cs` (Batch 06), `UI/LevelPopUp/*` và `EventKeys.cs` (Batch 05) do UI Agent đang sửa dở.

- [ ] UI Agent nối dây scene để vào được màn chơi, rồi commit thay đổi đang dở.
- [ ] Play Mode: dash đứng yên không kích hoạt; hồi chiêu tính sau dash; không mất máu khi dash; F1–F5 nhận vũ khí, Tome; Retry xóa build.
- [ ] Batch 05: Upgrade Pool, Level Up nhiều cấp.
- [ ] `CMB-2`, `SPW-3`/`SPW-4` theo R2.09.
- [ ] Batch 06–09 theo TDD mục 10.
- [ ] Tạo project Supabase (user), đưa URL + khóa anon; tới lúc đó dùng Mock repository.
- [ ] Build WebGL đầu tiên và đo theo TDD mục 7.
- [ ] Pilot style INK PANIC! (`docs/UI-Design.md` mục 9): nút C01, thẻ C04, icon W00, logo A03, Hero A14 (pilot Spine theo `docs/Spine-Standard.md`) → user duyệt → sinh asset theo batch.
- [ ] Chốt UI Pending U01–U11 (`docs/UI-Design.md` mục 10) và GDD P45.

### Đổi tên hiển thị khi publish (chưa làm, cần user duyệt)
Đã đổi trong tài liệu. Chưa đổi (định danh hoặc nơi publish):
- `ProjectSettings/ProjectSettings.asset` `productName: Top Down Shooting Project` (tiêu đề tab WebGL, tên build).
- `README.md`: tiêu đề "Top Down Zombie Shooter" và mô tả gameplay cũ (zombie, 50 sao, đổi súng).
- Trang itch.io: tên, mô tả, ảnh bìa, tag.
- Repository slug (đề xuất `ink-panic`), `companyName`, bundle identifier: không đổi nếu chưa có migration review.
- Không đổi: save key PlayerPrefs (`PlayerName`, âm lượng), `map_id` và bảng Supabase, class, namespace.

## Phụ lục: giá trị thử đang dùng (ảnh chụp 2026-12-04)
Nguồn chính thức là data (TDD mục 5); bảng này chỉ để đọc nhanh.

| B | Giá trị |
| --- | --- |
| B01–B04 | Tốc độ 4; dash +7 trong 0,15 s; hồi 3 s |
| B05 | HP 100 |
| B06 | Đạn 20 unit/s, sống 2 s |
| B07 | Star Power 5 s |
| B08 | Pistol 50 dmg, 0,4 s/phát; Rifle 50 dmg, 0,2 s/phát |
| B10 | `_enemyAtkRange` 0,5 (bình phương, ≈ 0,71 unit) |
| B11 | Zombie 100 HP, 3 unit/s, 10–15; zombie khó 150 HP, 2 unit/s, 18–25; boss 500 HP, 2 unit/s, 20–25 |
| B12–B14 | 4 s; 3 cây cách 0,5 s, 20 dmg, 5 unit/s, báo hiệu 1,5 s; lao 10 unit/s trong 0,25 s, hồi 2 s |
| B15 | 10 EXP, 1 sao, 0,9% hồi máu (như zombie) |
| B16–B22 | Wave 10 s; 80/20; spawn 2 s −0,2/wave, sàn 0,1 s; 20 con +5 sau 5 s; boss mỗi 10 wave, 1 boss ×2 mỗi đợt; MaxEnemy ÷ 2, SpawnTime 2 s |
| B23, B24 | 10 EXP mỗi zombie; cấp 2 cần 100, ×1,2 |
| B25 (cũ) | Damage +1; dash cooldown −5% tới sàn 1,5 s; Max HP +10% |
| B26–B28 | 0,9%; hồi 50 HP; nam châm bán kính 3, hút 3 unit/s |
| B29 | 20 sao |
| B32 | HP Regen 0 HP/s |
| B33 | Mỗi lần nâng: Damage +10 (Aura +3), Attack Speed / Tick Rate / Projectile Speed / Area / Travel Distance +10%, Projectile Count +1, Knockback +1 (Aura +0,5) |
| B34 | Tome % +10%/cấp; Projectile +1/cấp; Regen +10 HP/s/cấp |
| B35 | Boomerang 30 dmg, 1,5 s, 1 cái, 8 unit/s, knockback 2, quãng 5 unit |
| B36 | Fireball 40 dmg, 2 s, 1 quả, 7 unit/s, knockback 3, bán kính nổ 1,5 |
| B37 | Aura 10 dmg mỗi 0,5 s, bán kính 2, knockback 0,5 |
| B43 | Tầm tìm mục tiêu 9 unit |
| Knockback (P26) | Lực 1 = 4 unit/s trong 0,15 s; boss không bị đẩy |
