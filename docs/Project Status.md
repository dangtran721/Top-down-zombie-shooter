# Project Status – JUST SURVIVE! (Top-down Zombie Shooter)

Cập nhật: 2026-12-04 · Build: chưa có build; `main` @ 635442b + thay đổi chưa commit · Theo GDD v2.0 Draft, TDD v2.0, `docs/UI-Contract.md` v0.1

## 0. Tóm tắt
- **As-built:** game v1.x chạy được trong code (Pistol/Rifle, 4 nâng cấp, 3 loại địch, wave, star power đổi Rifle, map không vật cản). Chưa test Play Mode sau các commit gần đây.
- **Design target:** GDD v2.0 Draft (Build 1+3+3, Sub Weapon, Tome, Upgrade Pool, Star Power cho mọi vũ khí, vật cản và flow field, Boss Pool, Run Statistics, leaderboard có Final Build).
- **Đang làm:** Batch 02 (stat và modifier) xong phần code, compile sạch; chờ test Play Mode. Batch 03 tiếp theo.
- **Không có test tự động** (không asmdef, TDD Decision Log). "Đã kiểm chứng" dưới đây chỉ là compile, trừ khi ghi khác.

## 1. Trạng thái
Cột Trạng thái: Xong / Provisional (code theo hướng thử của một P) / Đang làm / Chưa làm / Chặn (chờ P).

| Hệ thống / tính năng | Trạng thái | Kiểm chứng bằng | Ngày |
| --- | --- | --- | --- |
| Batch 01: audit, GDD v2.0 Draft, TDD v2.0, UI Contract v0.1 | Xong (tài liệu) | Review | 2026-12-04 |
| Batch 02: `StatType`, `StatModifiers`, `StatFormula`, `PlayerStats` | Xong (code), Provisional công thức (P22, P24, P25, P27) | Compile sạch (mục 2a) | 2026-12-04 |
| Batch 02: Movement Speed, Dash Cooldown đọc từ `PlayerStats`; HUD đọc `DashCooldownRemaining` | Xong (code) | Compile sạch; chưa Play Mode | 2026-12-04 |
| Batch 02: HP Regen (`PLY-5`), Max HP qua stat, EXP Modifier, Magnet Range qua stat | Xong (code); regen gốc = 0 nên chưa thấy trong game tới khi có Tome | Compile sạch; chưa Play Mode | 2026-12-04 |
| Batch 02: Damage / Attack Interval / Knockback cho vũ khí | Chưa làm (dời sang Batch 03 cùng `WeaponRuntime`) | — | — |
| Batch 03: Weapon foundation, Boomerang, Fireball, Magic Aura | Chưa làm | — | — |
| Batch 04: Tome × 12, `BuildState` | Chưa làm | — | — |
| Batch 05: Upgrade Pool, Level Up | Chưa làm; chạm file UI (`UI/LevelPopUp/*`) | — | — |
| Batch 06: Star Power cho mọi vũ khí | Chặn một phần: `SwitchWeapon.cs` đang được UI Agent sửa (chưa commit); P18 Provisional | — | — |
| Batch 07: Map, vật cản, flow field | Chưa làm; cần user thêm layer `Obstacle` và vật cản vào map prefab | — | — |
| Batch 08: Enemy / Boss foundation | Chưa làm | — | — |
| Batch 09: Run Statistics, leaderboard (Mock trước) | Chưa làm; Supabase chưa có project / khóa | — | — |
| Batch 10: tích hợp, đo WebGL | Chưa làm | — | — |
| v1.x: PLY di chuyển, dash, HP; WPN Pistol/Rifle; CMB; ENM; SPW; LVL 4 nâng cấp; ITM; FLW; Audio | Đã triển khai (as-built) | Chưa Play Mode | — |
| v1.x: bất tử khi dash (`PLY-2`) | Chặn (P01) | — | — |
| v1.x: sát thương chạm liên tục (`CMB-2`) | Chặn (P08) | — | — |
| v1.x: đợt boss `SPW-3`, `SPW-4` | Chặn (P09) | — | — |
| UI đợt 1 (UI Agent): bỏ Quit, Settings từ Pause, Game Over hiện wave, khóa Dungeon, bộ đếm sao sang gameplay | Đang làm (UI Agent, chưa commit; scene chưa nối dây) | Compile 10:26 (UI Agent) | 2026-12-04 |

## 2. Số đo so với ngân sách
Chưa có số đo. Ngân sách ở TDD mục 7 đều Provisional.

| Ngày | Metric | Ngân sách (TDD) | Đo được | Máy · build · điều kiện | Đạt? |
| --- | --- | --- | --- | --- | --- |
| — | — | — | — | — | — |

### 2a. Kiểm tra compile
| Ngày | Phạm vi | Kết quả |
| --- | --- | --- |
| 2026-12-04 11:52 | Batch 02 + thay đổi chưa commit của UI Agent, Editor 6000.3.30f1 (Ctrl+R) | Sạch: `Assembly-CSharp.dll` mới (11:52:48), `Editor.log` không có `error CS` |

## 3. Lỗi và chênh lệch còn mở
Code khác luật GDD v2.0 (implementation gap):

| Vấn đề | Mức | ID liên quan | Trạng thái |
| --- | --- | --- | --- |
| Chưa có Sub Weapon, Tome, Build, Upgrade Pool; còn 4 nâng cấp cũ gồm Full HP | Cao | `BLD`, `WPN-6..8`, `TOM`, `LVL-4`, `LVL-5` | Mở, Batch 03–05 |
| Star Power chỉ đổi Rifle, không cường hóa Sub Weapon; kích hoạt chồng thì coroutine cũ đổi về Pistol sớm | Trung bình | `STP-2..4`, `WPN-3` | Mở, Batch 06 |
| Map không có vật cản, quái đuổi thẳng, không có quái xuyên vật cản | Cao | `NAV`, `ENM-5` | Mở, Batch 07 |
| Boss không có Definition / Pool theo map / telegraph event | Trung bình | `BOS` | Mở, Batch 08 |
| Không có Run Statistics, thời gian sống, kill, Final Build, leaderboard | Cao | `RUN`, `LDB` | Mở, Batch 09 |
| Lên nhiều cấp một lần chỉ lên 1 cấp | Trung bình | P04 | Mở |
| Zombie chỉ gây sát thương một lần mỗi lần chạm | Cao | `CMB-2`, P08 | Chặn |
| Boss hồi sinh trong đợt; MaxEnemy chia đôi vĩnh viễn; số boss nhân đôi mỗi đợt | Cao | `SPW-3`, `SPW-4`, P09 | Chặn |
| Dash không bất tử | Trung bình | `PLY-2`, P01 | Chặn |
| Boss cho EXP và vật phẩm như zombie thường | Thấp | `ENM-4`, B15 | Mở |
| Scene chưa nối dây cho thay đổi UI (Start01, Paused, GameOver thiếu tham chiếu → NullReference, không vào được game) | Cao | UI Agent | Mở (UI Agent / user) |

Known issues kỹ thuật (chi tiết TDD mục 8):

| Vấn đề | Mức | Trạng thái |
| --- | --- | --- |
| `PlayerLevel` singleton trong map prefab, Retry dựa vào Destroy trễ | Trung bình | Mở |
| `EnemyHpBar` Notify tới mọi thanh máu mỗi phát trúng | Trung bình | Mở, chưa đo |
| `AudioManager.GetSound` tạo coroutine mỗi phát bắn | Trung bình | Mở, chưa đo |
| `AudioManager.LoopMusic` không phát bài kế | Thấp | Mở |
| Chưa có trần quái (P05); tăng trưởng không giới hạn (`BLD-4`) chưa đo | Trung bình | Mở |
| `SpawnConfig`, `ProgressionConfig` chưa gán asset | Thấp | Mở |
| `PlayerStats` được `AddComponent` lúc chạy (prefab chưa có); muốn chỉnh B32 trong Inspector thì user thêm component vào Player trong 4 map prefab | Thấp | Mở |

## 4. Bàn giao và việc tiếp theo
Pending đang chặn (cần user): P01 (dash đứng yên), P08 (định nghĩa chạm), P09 (boss qua nhiều wave). Pending có Provisional, không chặn: P04, P16–P37 (xem GDD).

- [ ] User test Play Mode Batch 02: chạy, dash, nhận nâng cấp Dash cooldown và Max HP, nhặt sao (nam châm), Retry; hành vi phải như trước.
- [ ] UI Agent commit thay đổi đang dở (để Gameplay sửa `SwitchWeapon`, `EventKeys`, `EnemyController`, `SpawnMap`).
- [ ] Batch 03: `WeaponDefinition`, `WeaponRuntime`, `EnemyRegistry`, Boomerang, Fireball, Magic Aura, knockback.
- [ ] Batch 04–09 theo TDD mục 10.
- [ ] Tạo project Supabase (user), đưa URL + khóa anon; tới lúc đó dùng Mock repository.
- [ ] Build WebGL đầu tiên và đo theo TDD mục 7.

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
