# TDD – INK PANIC! (Top-down Zombie Shooter)

Viết theo: Base Technical Design – Unity v1.4 và Base Performance – Unity v1.1 (mốc tham chiếu, không phải khóa).
Đọc theo: `docs/GDD.md` **v2.3 Draft** (R3: đổi tên INK PANIC!, Ink River, `SPW-5`). Luật gameplay nằm ở GDD; TDD chỉ trỏ ID. Hợp đồng dữ liệu cho UI: `docs/UI-Contract.md`. Layout UI: `docs/UI-Design.md`; hình ảnh: `docs/Art-Direction.md`.
Quyết định riêng đã chốt ở đây ưu tiên hơn base; mọi quy tắc không ghi ở đây là theo base mới nhất.
Số đo, kết quả test và build ghi ở `docs/Project Status.md`, không ghi ở đây.

Dự án brownfield. TDD v1.0 ghi kiến trúc as-built; v2.0 thêm kiến trúc đích cho GDD v2.0 và cách đi từ as-built tới đó. Nguyên tắc: tái dùng kiến trúc hiện có (EventBus, pool, một scene, map prefab, `UIStateMain`), không viết lại toàn bộ. Công thức stat đã chốt tạm ở GDD `STAT-1` (R2.09) và các công thức còn Pending (P26, P27) đều nằm ở một chỗ trong code (`StatFormula`), đổi được sau playtest.

## 1. Project Profile
| Mục | Giá trị | Ghi chú |
| --- | --- | --- |
| Tên dự án / thể loại | INK PANIC! (tên cũ JUST SURVIVE!; repo, productName, namespace, ID không đổi) / Hybrid survivor-like top-down 2D | Dự án cá nhân |
| Unity version | 6000.3.30f1 | Không nâng tiếp nếu không có lý do |
| Nền tảng | WebGL, itch.io | Chuột + bàn phím trên trình duyệt máy tính |
| Thiết bị thấp nhất hỗ trợ | Máy dev: Lenovo 21US, i5-13420H, 16 GB RAM, Intel UHD (iGPU), Linux | Ngân sách Provisional |
| Target FPS | 60 (16,67 ms/frame) | |
| Số entity cùng lúc (tối đa) | 50–300 quái + projectile + item + FX | Trần quái: GDD P05. Projectile tăng không giới hạn: rủi ro mục 8 |
| Quy mô team | 1 người + agent song song (gameplay, UI/Art) | Không asmdef, không DI |
| Quy mô content dự kiến | 3 map, 3–4 loại quái, 1–2 boss, Main Weapon + 6 Sub Weapon, 12 Tome | Dưới ~50 mỗi loại: SO + Inspector |
| Online / offline | Online nhẹ: chỉ leaderboard; gameplay chạy khi mất mạng | GDD `LDB-6` |
| SDK bên thứ ba | Không; Supabase REST qua `UnityWebRequest` | |

## 2. Đã chốt
Cột "Ngày" có "(đề xuất v2.0)": quyết định kỹ thuật agent chọn khi viết v2.0, chờ user duyệt; đổi được mà không đụng GDD.

| Mã | Câu hỏi | Chốt | Kéo theo | Ngày |
| --- | --- | --- | --- | --- |
| 1.1-1 | Chế độ chơi | Chơi đơn + leaderboard online (GDD D10) | Lỗi mạng không chặn gameplay | 2026-12-04 |
| 1.1-2 | Render pipeline | URP 2D | | 2026-12-04 |
| 1.1-3 | Save | PlayerPrefs `Master`, `Music`, `SFX`, `PlayerName`. Kết quả lượt: Supabase. Không lưu tiến trình (GDD D09) | | 2026-12-04 |
| 1.1-4 | Nền tảng và FPS | WebGL 60 FPS | Single-thread; mạng chỉ HTTPS | 2026-12-04 |
| 1.1-5 | Số entity cùng lúc | 50–300 | Pooling cho quái, projectile, item, FX, audio | 2026-12-04 |
| 1.1-6 | SDK | Không SDK; Supabase qua REST | Khóa anon public trong build | 2026-12-04 |
| 1.1-7 | Content và ai chỉnh data | SO + Inspector | `WeaponDefinition`, `TomeDefinition`, `BossDefinition`, `SpawnConfig`, `ProgressionConfig`. Definition vũ khí, Tome tạm dựng trong code (`WeaponCatalog`, `TomeCatalog`) tới khi có asset | 2026-12-04 |
| 2-SCENE | Scene | Một scene `NewScene.unity`; map là prefab Instantiate / Destroy (`SpawnMap`) | Player nằm trong map prefab | 2026-12-04 |
| 2-INPUT | Input | Input Manager cũ, `activeInputHandler = Both` | | 2026-12-04 |
| 3-EVENT | Giao tiếp | `EventBus` string-key, key ở `EventKeys`. Bổ sung v2.0: dữ liệu đổi mỗi frame (thời gian sống, hồi chiêu dash, thời gian Star Power) UI **đọc** qua property, không Notify mỗi frame | Xem `docs/UI-Contract.md` | 2026-12-04 (bổ sung: đề xuất v2.0) |
| 6-POOL | Pooling | `ObjectPooling`, `AudioPooling` tự viết | Projectile Sub Weapon cũng qua `ObjectPooling` | 2026-12-04 |
| 6-NET | Backend, bảo mật, lỗi mạng | Supabase; build chỉ có URL + khóa `anon`; RLS chặn update/delete; ghi qua RPC kiểm tra; timeout, không tự thử lại | Mục 5a | 2026-12-04 |
| 7-UI | UI tech, điều hướng, dừng gameplay | uGUI + TMP; `UIStateMain`; dừng bằng `Time.timeScale = 0` | Mọi timer gameplay dùng scaled time | 2026-12-04 |
| 5-STAT | Stat và modifier | Stat là enum `StatType`; modifier cộng thẳng + phần trăm giữ trong `StatModifiers` (mảng theo enum, không cấp phát khi đọc); công thức gom ở `StatFormula` (static, không có asset cấu hình: hằng số của công thức đều đã chốt tạm ở GDD `STAT-1`) | Đổi công thức chỉ sửa một chỗ | 2026-12-04 (đề xuất v2.0) |
| 5-BUILD | Chủ sở hữu build | `BuildState` (C# thuần) giữ Main Weapon, 3 Sub Weapon, 3 Tome và cấp; do `RunController` tạo mỗi lượt. Weapon MonoBehaviour chỉ đọc stat đã tính | UI đọc `BuildState`, không giữ bản sao | 2026-12-04 (đề xuất v2.0) |
| 5-UPGRADE | Lên cấp | `UpgradePool` (C# thuần) sinh `UpgradeChoice` (dữ liệu đầy đủ cho thẻ); `LevelUpController` dừng game, hàng đợi nhiều cấp, rút lại pool sau mỗi lựa chọn (GDD `LVL-6`), áp lựa chọn | `PopUpManager`, `UpgradeStats`, `UpgradeOption.Picked` bị thay; UI chỉ hiển thị | 2026-12-04 (đề xuất v2.0) |
| 6-NAV | Điều hướng quái | Flow field dùng chung trên lưới 1 unit/ô của map (`NavGrid`, `MapRuntime`): BFS 8 hướng từ ô player, không cắt góc, tính lại mỗi 0,2 s hoặc khi player đổi ô. `FlowFieldSteering` (thêm lúc spawn) chạy ở `LateUpdate` sau `EnemyController`, giữ tốc độ và chỉ đổi hướng, nên không sửa `EnemyController`. Quái xuyên vật cản (`ObstaclePhasing`): `Physics2D.IgnoreCollision` với collider vật cản, đuổi thẳng. Vật cản: component `Obstacle` + collider thường (không dùng layer riêng để khỏi đổi cài đặt project). Map chưa có `Obstacle` thì `PlaceholderObstacleLayout` đặt vật cản theo seed của Map ID (cố định mỗi lượt), mật độ B40, chừa vùng xuất phát; ô không tới được bị lấp (GDD MAP-2) | Không pathfinding riêng mỗi quái; chi phí O(số ô) mỗi chu kỳ | 2026-12-04 (đề xuất v2.0) |
| 6-QUERY | Tìm mục tiêu, AoE | `EnemyRegistry` giữ danh sách quái đang active; tìm gần nhất bằng duyệt tuyến tính; AoE dùng `Physics2D.OverlapCircle` với mảng dựng sẵn | Đổi sang spatial hash khi số đo cần | 2026-12-04 (đề xuất v2.0) |
| 6-LDB | Chống gửi trùng | Mỗi lượt sinh `run_id` (GUID) phía client; cột `run_id` unique; Gửi lại dùng cùng `run_id`, server trả kết quả cũ nếu đã có | GDD `LDB-6` | 2026-12-04 (đề xuất v2.0) |
| 5-WEAPON | Vũ khí trong build | `PlayerBuild` (MonoBehaviour thêm lúc chạy trên Player, như `PlayerStats`) giữ `BuildState`; mỗi Sub Weapon là một GameObject con tạo lúc nhận. Definition của vũ khí và Tome tạm dựng trong code (`WeaponCatalog`, `TomeCatalog`, số Provisional B33–B37) tới khi có asset; projectile và hình ảnh là placeholder dựng lúc chạy, pool qua `ObjectPooling` | Player bị Destroy mỗi lượt nên build reset theo `FLW-4` không cần code reset riêng | 2026-12-04 (đề xuất v2.1) |
| 5-TICK | Nhịp đánh ngắn hơn một frame | Mỗi vũ khí dùng `AttackTimer`: cộng dồn thời gian, mỗi frame đánh `floor(t / nhịp)` lần, giữ phần dư sang frame sau, tối đa `k_MaxAttacksPerFrame` (8) lần/frame. Không có mục tiêu thì timer dừng ở mức đủ một lượt, không tích lượt (GDD `WPN-6`) | Tổng số lượt đánh theo thời gian đúng công thức `STAT-1` khi nhịp ≥ 1/(8 × FPS) (≈ 2 ms ở 60 FPS); dưới mức đó tốc đánh thực bị giới hạn kỹ thuật 8 × FPS và phần dư bị bỏ, ghi ở rủi ro mục 8. Không phải luật gameplay | 2026-12-04 (đề xuất v2.1) |
| 5-POWER | Star Power theo từng vũ khí | `WeaponDefinition.PoweredModifiers` (cấu hình riêng mỗi vũ khí) + `PoweredVisualScale`; `WeaponRuntime.SetPowered(bool)` chỉ bật/tắt cờ, modifier Powered tính khi đọc stat (nhân sau cùng theo `STAT-1`), nên refresh không cộng dồn và gỡ đúng một lần. `PlayerBuild.SetPowered` áp cho mọi vũ khí; vũ khí nhận giữa lúc Powered được bật ngay (GDD `STP-5`). Projectile/bom giữ giá trị lúc tạo; Aura, Orbiting Blade đọc stat mỗi frame (P38 Provisional) | Người kích hoạt là `StarPowerController` (Batch 06, chờ `SwitchWeapon.cs` được commit); tạm thời phím thử F6 | 2026-12-04 (đề xuất v2.2) |
| 5-BURST | Main Weapon bắn lần lượt | Mỗi lượt tấn công chụp hướng ngắm, sát thương, tốc độ, knockback lúc bắt đầu; viên đầu bắn ngay, các viên sau cách nhau Shot Interval thực = `min(B47, Attack Interval / số viên)` nên lượt luôn xong trước lượt kế. Lượt mới bắt đầu khi lượt cũ còn viên (chỉ khi nhịp ngắn hơn frame) thì bắn nốt viên cũ ngay. Không hàng đợi, không bỏ viên, không trần số viên (GDD `WPN-9`, P43 Provisional) | Số viên rất lớn ở nhịp ngắn: nhiều đạn trong một frame (rủi ro mục 8) | 2026-12-04 (đề xuất v2.2) |
| 6-REPO | Lớp leaderboard | Interface `ILeaderboardRepository`; `SupabaseLeaderboardRepository` và `MockLeaderboardRepository` (dùng khi chưa có cấu hình hoặc để test flow) | | 2026-12-04 (đề xuất v2.0) |

## 3. Hệ thống
Cột "v2.0": Giữ / Mở rộng / Refactor / Thay / Mới.

| Hệ thống | v2.0 | Trách nhiệm | Sở hữu dữ liệu | Phụ thuộc | GDD |
| --- | --- | --- | --- | --- | --- |
| `EventBus`, `EventKeys` | Giữ | Pub/sub | Bảng handler | — | — |
| `ObjectPooling`, `AudioPooling` | Giữ | Pool | — | — | — |
| `SpawnMap` | Mở rộng | Instantiate map; đọc `MapDefinition` trên prefab (Map ID, điểm xuất phát, Boss Pool) | Map hiện tại | `MapDefinition` | `MAP-1`, `FLW-1` |
| `MapDefinition` (dự kiến, trên map prefab) | Mới | Map ID, Boss Pool theo map khi có asset; hiện Map ID lấy theo thứ tự map, Boss Pool chung. Thêm (R3, đề xuất): danh sách điểm Spawn Puddle và đường Ink River (biên) do map prefab khai báo | Định nghĩa map | — | `MAP`, `SPW-5` |
| `MapRuntime`, `NavGrid`, `PlaceholderObstacleLayout`, `FlowFieldSteering`, `ObstaclePhasing`, `Obstacle` (mới, có code) | Mới | Biên map, vật cản, flow field, spawn hợp lệ, quái xuyên vật cản | Lưới của lượt | `PlayerController` tạo `MapRuntime` ở `Start` trên gốc map | `MAP`, `NAV` |
| `PlayerStats` (mới) | Mới | Stat player trong lượt: giá trị gốc (lấy từ prefab) + modifier; HP Regen | `StatModifiers` của player | `StatFormula` | `PLY-5`, `PLY-6`, `TOM` |
| `PlayerController` | Mở rộng | Di chuyển, dash theo stat; va chạm vật cản bằng Rigidbody2D | Trạng thái dash | `PlayerStats` | `PLY-1`, `NAV-1` |
| `PlayerDamageReceiver` | Mở rộng | HP, chết, hồi máu, regen | HP hiện tại | `PlayerStats` | `PLY-3..5` |
| `GunBase` → `Pistol`, `Rifle` | Refactor | Hai dạng của Main Weapon; sát thương, nhịp, số viên từ stat vũ khí đã tính | — (đọc `WeaponRuntime` của Main Weapon) | `BuildState` | `WPN-1..5` |
| `SwitchWeapon` | Thay (dần) | Đổi dạng Pistol/Rifle theo `StarPowerController` | Dạng hiện tại | `StarPowerController` | `WPN-2` |
| `StarPowerController` (mới) | Mới | Đếm sao, kích hoạt, thời gian, refresh, trạng thái Powered | Sao, thời gian còn | `ProgressionConfig` | `STP` |
| `WeaponDefinition` (SO, mới) | Mới | ID, tên, loại (Main/Sub), stat gốc, thuộc tính nâng cấp hợp lệ + mức tăng (B33), tương tác vật cản, prefab hành vi | — | — | `WPN-6..8` |
| `WeaponRuntime` (mới) | Mới | Cấp, số lần tăng mỗi thuộc tính, stat đã tính (gồm Tome, Star Power) | Cấp vũ khí | `WeaponDefinition`, `PlayerStats` | `WPN-7`, `TOM-3` |
| `SubWeaponBehaviour` → `Boomerang`, `Fireball`, `MagicAura`, ... (mới) | Mới | Tự đánh theo nhịp; chờ khi không có mục tiêu | — | `EnemyRegistry`, `ObjectPooling` | `WPN-6`, W01–W06 |
| `TomeDefinition` (SO, mới) | Mới | ID, tên, `StatType`, kiểu cộng (thẳng / %), mức mỗi cấp (B34) | — | — | `TOM` |
| `BuildState` (mới) | Mới | Ô build, nhận / nâng, snapshot Final Build | Build của lượt | Definitions | `BLD`, `RUN-3` |
| `UpgradePool` (mới) | Mới | Sinh thẻ theo `LVL-5`, lọc ô đầy, không trùng | — | `BuildState` | `LVL-4`, `LVL-5` |
| `LevelUpController` (mới) | Mới | Dừng game, hàng đợi lên cấp, áp lựa chọn | Thẻ đang hiện | `UpgradePool`, `UIStateMain` | `LVL-2` |
| `PlayerLevel` | Mở rộng | EXP × EXP Modifier, lên nhiều cấp | Cấp, EXP | `PlayerStats`, `LevelUpController` | `LVL-1` |
| `PopUpManager`, `LevelPopUp`, `UpgradeOption`, `UpgradeStats` | Thay | Thành view hiển thị `UpgradeChoice` (việc của UI Agent theo contract) | — | `LevelUpController` | `LVL-2` |
| `DamageReceiverControl` → Common / Boss / Player | Mở rộng | Nhận sát thương, knockback, chết một lần; báo kill | HP | `EnemyRegistry`, `RunStats` | `CMB` |
| `EnemyController` → `Zombie`, `ZombieHard`, `ZombieBoss` | Refactor | Di chuyển qua `IEnemyMovement` (flow field / thẳng), knockback, sát thương chạm | — | `FlowField` | `ENM`, `NAV-2` |
| `EnemyRegistry` (mới) | Mới | Danh sách quái active; tìm gần nhất | — | — | `WPN-6` |
| `FlowField` (mới) | Mới | Lưới, BFS từ player, hướng mỗi ô | Lưới hướng | `MapDefinition` | `NAV-2`, `NAV-3` |
| `BossDefinition` (SO, mới), `BossController` | Mới / Refactor `ZombieBoss` | Stat, skill set, chọn skill, cooldown, telegraph, event spawn / chết | HP boss | `BossDefinition` | `BOS` |
| `SpawnerControl`, `SpawnerModifier`, `SpawnerStats`, ... | Mở rộng | Wave baseline; spawn hợp lệ (ngoài vật cản); boss từ Boss Pool; chọn nguồn spawn Ink River / Spawn Puddle (`SPW-5`, P45) thay cho `GetSpawnPos` theo mép camera | Wave, giới hạn | `MapDefinition`, `SpawnConfig` | `SPW` |
| `ZombieDrop`, `LittleStar`, `Heal`, `Magnet`, `Collector` | Mở rộng | Rơi, hút (tầm theo stat Magnet), nhặt | — | `PlayerStats`, `StarPowerController` | `ITM` |
| `RunController` (mới) | Mới | Vòng đời lượt: tạo `BuildState`, `RunStats`; reset theo `FLW-4`; chụp `RunResult` khi chết | Lượt hiện tại | Mọi hệ thống lượt | `FLW-3`, `FLW-4` |
| `RunStats` (mới) | Mới | Thời gian sống (chỉ khi gameplay chạy), kill, cấp | Thống kê lượt | — | `RUN` |
| `LeaderboardService` + `ILeaderboardRepository` (mới) | Mới | Gửi, Gửi lại (cùng `run_id`), tải top 10, trạng thái | Trạng thái gửi | `UnityWebRequest` | `LDB` |
| `UIStateMain`, menu, `UIManager` | Giữ (UI Agent sở hữu) | Flow UI, HUD | State UI | Contract | `FLW`, UI chức năng |
| `AudioManager`, `MusicManager`, `FXManager` | Giữ | Âm thanh, FX | — | — | — |

## 4. Game flow và vòng đời
- Một scene. Singleton dịch vụ (`EventBus`, `ObjectPooling`, `AudioPooling`, `AudioManager`, `UIStateMain`) sống suốt game (`DefaultExecutionOrder` -10000 → -990).
- Bắt đầu lượt (Start, Retry): `SpawnMap` Instantiate map → `k_ResetMap` → `RunController` tạo `BuildState` mới (Main Weapon cấp 1), `RunStats` mới, `run_id` mới; `PlayerStats` xóa modifier; `StarPowerController` về 0; `FlowField` dựng lưới từ `MapDefinition`.
- Trong lượt: `RunStats` cộng `Time.deltaTime` (scaled) mỗi frame khi `Time.timeScale > 0` và lượt chưa kết thúc (`RUN-2`).
- Lên cấp: `PlayerLevel` → `LevelUpController.Enqueue(n)` → `Time.timeScale = 0` → `UpgradePool.Roll(3)` → UI hiện thẻ → `Choose(i)` → `BuildState.Apply` → còn cấp trong hàng đợi thì rút tiếp, hết thì chạy lại.
- Chết: `k_GameOver` → `RunController` dừng `RunStats`, chụp `RunResult` (bất biến) → UI Game Over → `LeaderboardService.Submit(result)`.
- Kết thúc lượt (Retry, Main Menu): `Destroy(TempMap)` → tắt quái, projectile, item đang pool → bỏ `RunResult` chưa gửi.
- Thứ tự reset quan trọng: mọi subscriber trong map prefab hủy đăng ký ở `OnDisable`/`OnDestroy` (map bị Destroy mỗi lượt); singleton ngoài map không giữ tham chiếu tới object trong map qua lượt.

## 5. Data model
| Definition (SO / prefab) | Runtime | Save |
| --- | --- | --- |
| `WeaponDefinition` (Main, W01–W06) | `WeaponRuntime` trong `BuildState` | — |
| `TomeDefinition` (T01–T12) | `TomeRuntime` (ID, cấp) trong `BuildState` | — |
| `MapDefinition` (component trên map prefab) | — | — |
| `BossDefinition` | `BossController` | — |
| `SpawnConfig`, `ProgressionConfig` (chưa gán asset, chạy `Default`) | `SpawnerStats`, `PlayerLevel`, `StarPowerController` | — |
| Prefab player (stat gốc B01–B05), quái, đạn | `PlayerStats` lấy stat gốc từ prefab | — |
| — | `RunStats`, `RunResult` | Supabase `scores` (mục 5a) |
| — | — | PlayerPrefs `Master`, `Music`, `SFX`, `PlayerName` |

`StatType` (số được lưu trong asset, không đánh số lại): Damage, AttackSpeed, ProjectileCount, Knockback, Area, ProjectileSpeed, MaxHp, HpRegen, MoveSpeed, DashCooldown, MagnetRange, ExpGain, TravelDistance, TickRate, Duration.

Nơi đặt tham số Balancing (cập nhật khi code chuyển):

| B | Nơi đặt hiện tại |
| --- | --- |
| B01–B04 | `PlayerController`: `_playerSpeed`, `_dashBoost`, `_dashTime`, `_dashCoolDown` (map prefab); `PlayerStats` đọc làm giá trị gốc |
| B05 | `PlayerDamageReceiver._maxHp` (map prefab) |
| B06, B08 | `WeaponStats` (`Pistol.asset`, `Rifle.asset`); `BulletBase._lifeTime` |
| B07, B29 | `ProgressionConfig` (`StarsPerPower`; thời gian Star Power viết cứng `5f` trong `SwitchWeapon` tới khi `StarPowerController` có) |
| B09–B14 | Như v1.0 (prefab quái, `ZombieBoss`) |
| B15 | `BossDefinition` (`BossCatalog`): EXP, số sao của boss. `ProgressionConfig.ExpPerMiniBossKill` không còn dùng |
| B23, B24, B26, B27 | `ProgressionConfig` |
| B16–B22 | `SpawnConfig` |
| B25 | Bỏ; giá trị cũ còn viết cứng trong `UpgradeOption.Picked` tới khi `UpgradePool` thay |
| B28 | Collider `Magnet` (prefab) nhân hệ số Magnet Range; tốc độ hút `3f` trong `LittleStar` |
| B32 | `PlayerStats._baseHpRegen` (mặc định 0) |
| B33, B35–B38, B43 | `WeaponDefinition` (chưa có asset) |
| B34 | `TomeDefinition` (chưa có asset) |
| B39 | `WeaponDefinition.PoweredModifiers`, `PoweredVisualScale` (trong `WeaponCatalog`) |
| B40 | `PlaceholderObstacleLayout` (Jungle 12%, Desert 7%, Dungeon 25%) tới khi map prefab có vật cản thật |
| B41 | `SpawnerControl`: từ wave 5, 10% lượt spawn quái thường thành quái xuyên vật cản (thử) |
| B42 | `KnockbackReceiver` (boss 0,7) |

## 5a. Leaderboard (Supabase)
Bảng `scores` (chưa tạo; GDD P12–P14 đã chốt ở v2.0):

| Cột | Kiểu | Ghi chú |
| --- | --- | --- |
| `id` | `bigint` identity | Khóa chính |
| `run_id` | `uuid` unique | Chống trùng khi Gửi lại (`LDB-6`) |
| `player_name` | `text` | 1–12 ký tự sau trim (`LDB-8`); kiểm tra bằng `char_length` |
| `map_id` | `text` | `jungle`, `desert`, `dungeon` (từ `MapDefinition`) |
| `wave` | `int` | ≥ 1 |
| `survival_seconds` | `real` | ≥ 0 |
| `kills` | `int` | ≥ 0 |
| `player_level` | `int` | ≥ 1 |
| `final_build` | `jsonb` | `{ "main": {"id","level"}, "subs": [...], "tomes": [...] }`; kích thước giới hạn |
| `game_version` | `text` | `Application.version` |
| `client_hash` | `text` | md5 IP người gửi, chỉ để giới hạn tần suất; anon không đọc được |
| `created_at` | `timestamptz` default `now()` | Phân định khi bằng nhau (`LDB-4`) |

- Đọc top 10: `GET /rest/v1/scores?select=player_name,wave,survival_seconds,kills,player_level,final_build,created_at&map_id=eq.<map>&order=wave.desc,survival_seconds.desc,created_at.asc&limit=10`.
- Ghi: `POST /rest/v1/rpc/submit_score` với toàn bộ `RunResult`; hàm kiểm tra tên, map, `wave <= floor(survival_seconds / wave_duration) + 1 + dung sai`, tần suất (B31), kích thước `final_build`; `insert ... on conflict (run_id) do nothing`; trả `{status: "accepted" | "duplicate" | "rejected", reason, rank}`. Hạng = số dòng xếp trên + 1 cùng map.
- Ánh xạ trạng thái client: HTTP lỗi / timeout → `NetworkError` (cho Gửi lại); `rejected` → `Rejected` (không Gửi lại); `accepted` / `duplicate` → `Submitted` kèm hạng.
- Index `(map_id, wave desc, survival_seconds desc, created_at asc)`.
- SQL đầy đủ (bảng, RLS, quyền cột, `submit_score`): `docs/supabase/leaderboard.sql` (chưa chạy trên project thật).
- Client: `LeaderboardService` dùng `SupabaseLeaderboardRepository` khi có asset `Resources/LeaderboardConfig` đủ URL + khóa anon, nếu không thì `MockLeaderboardRepository` (cùng luật kiểm tra qua `LeaderboardRules`).
- Mốc lượt: bắt đầu khi `k_SpawnMaps` (Start, Retry); kết thúc khi `k_GameOver`; bỏ khi `k_DestroyTempMap` (Pause → Main Menu) hoặc `k_ResetMap` lúc không chơi (rời Game Over). Không dùng `k_ResetMap` làm mốc bắt đầu vì Game Over → Main Menu cũng gửi nó. `RunController` tự tạo bằng `RuntimeInitializeOnLoadMethod`, không sửa scene.

## 6. Công thức
Mọi công thức dưới đây nằm ở `StatFormula`. Đã chốt tạm (GDD `STAT-1`, R2.09) trừ khi ghi Provisional.
- Stat cuối: `(gốc + tổng Flat) × (1 + tổng %)`. Modifier của vũ khí = nâng cấp riêng của vũ khí + Tome của player cho stat tương thích (P23 Provisional: vũ khí tương thích stat khi có stat gốc hoặc thuộc tính nâng cấp đó). Star Power nhân sau cùng (hệ số B39, P18 còn Pending; hiện 1).
- Nhịp tấn công: `nhịp gốc / (1 + tổng % Attack Speed)`. Nhịp ngắn hơn một frame: 5-TICK.
- Dash Cooldown: `gốc / (1 + tổng %)`, tính từ lúc dash kết thúc, không sàn, không âm.
- Max HP tăng: `hp += maxMới − maxCũ`, kẹp ở `maxMới` (GDD `PLY-7`). Max HP giảm (chưa có nguồn): chỉ kẹp.
- Knockback (GDD `CMB-3`, chốt tạm R2.10): `lực = gốc × (1 + tổng %) × (1 − kháng)`. Quái thường: khóa di chuyển, vận tốc 4 unit/s × lực trong 0,15 s. Boss: kháng mặc định 0,7 (B42), cộng độ dời vào vị trí, không đụng `MovementLocked`; boss đang dùng skill không bị đẩy (P42 Provisional).
- Projectile Count: `số = gốc + tổng Flat (+ Flat Powered)` (số nguyên). Main Weapon bắn lần lượt cùng hướng (5-BURST). Orbiting Blade: số lưỡi; Bomb: số bom mỗi lượt.
- Lightning: số lần truyền = Chain Count; mục tiêu đầu trong Targeting Range, mục tiêu kế trong Chain Range quanh địch vừa trúng, không trùng trong chuỗi.
- Orbiting Blade: Hit Cooldown theo từng địch = nhịp gốc / (1 + % Attack Speed); bán kính quỹ đạo = Area.
- Bomb: bán kính nổ = Area; nổ sau Fuse Duration; còn lượt nổ thì nổ lại sau 0,25 s.
- HP Regen (`PLY-5`): mỗi frame `hp = min(hp + regen × dt, max)`; thông báo HUD tối đa 10 lần/giây.
- EXP (`LVL-1`, `LVL-6`): `exp += gain × ExpGain`; lặp `while (exp >= maxExp) { exp -= maxExp; maxExp *= hệ số; cấp chờ++ }`.
- Sát thương chạm (`CMB-2`): trong tầm đánh B10 (so khoảng cách thật, không bình phương), mỗi nhịp B09. Sát thương đạn, HP sau sát thương, nhịp spawn: như v1.0.
- Chết một lần: `DamageReceiverControl` bỏ qua sát thương khi HP đã về 0, nên nhiều đòn cùng frame không thưởng hai lần.
- Thời gian sống: cộng `Time.deltaTime` (scaled) khi lượt chạy (`RUN-2`, đã chốt).

## 7. Performance Budget
Không đổi so với v1.0; tất cả Provisional tới khi có số đo. Thêm điều kiện đo cho v2.0: build đủ 3 Sub Weapon và 3 Tome cấp cao, đang Powered, 300 quái trên Jungle.

| Metric | Ngân sách | Trạng thái | Điều kiện đo |
| --- | --- | --- | --- |
| Target FPS | 60 (16,67 ms) | Provisional | Build WebGL Release, trình duyệt trên máy dev |
| Frame time p95 khi chơi | ≤ 16,67 ms | Provisional | Điều kiện v2.0 ở trên, sau 5 phút |
| CPU main thread | ≤ ~11 ms | Provisional | Profiler |
| GPU frame time | ≤ ~11,5 ms | Provisional | `FrameTimingManager` |
| Gai frame khi chơi | Không frame nào > 33 ms | Provisional | Ngoài lúc chuyển map và lên cấp |
| GC Alloc khi chơi | 0 B/frame trên hot path do code dự án kiểm soát | Provisional | Profiler, đang bắn và vũ khí phụ hoạt động |
| Flow field | ≤ 1 ms mỗi lần tính lại | Provisional | Profiler marker, map lớn nhất |
| Tìm mục tiêu + AoE | ≤ 0,5 ms/frame tổng | Provisional | 300 quái, 3 Sub Weapon |
| RAM đỉnh (WASM heap + JS) | ≤ ~400 MB | Provisional | Memory Profiler |
| Tải trang → Main Menu | ≤ 10 s | Provisional | Cache trống |
| Bắt đầu lượt / Retry | ≤ 1 s | Provisional | Gồm dựng lưới điều hướng |
| Batches | ≤ ~100 | Provisional | Frame Debugger |
| Dung lượng build | ≤ ~50 MB nén | Provisional | Build Report |
| Gửi kết quả / tải top 10 | ≤ 2 s p95 | Provisional | Network tab |

## 8. Rủi ro kỹ thuật
| Rủi ro | Ảnh hưởng | Cách kiểm chứng sớm / đề xuất |
| --- | --- | --- |
| Tăng trưởng không giới hạn (`BLD-4`): Projectile Count, Attack Speed lớn | Số projectile và lần đánh mỗi giây tăng không trần → vượt 300 entity, frame time | Đo ở cấp cao; nếu vượt, đề xuất user (không tự thêm trần): gộp projectile, giới hạn kỹ thuật số projectile active rồi tăng sát thương bù |
| Movement Speed, Projectile Speed lớn | Xuyên vật cản / xuyên địch giữa hai bước physics | Rigidbody2D player và projectile dùng Continuous collision; projectile nhanh dùng raycast theo bước |
| Dash Cooldown tiệm cận 0 (GDD P25, user chấp nhận tạm) | Bất tử gần liên tục ở cấp T10 cao | Theo dõi khi playtest |
| Projectile Count và Attack Speed cao (Main Weapon, Boomerang, Fireball, Bomb) | Số projectile active tăng theo tích hai stat; mỗi viên một Rigidbody2D trigger | Đo ở cấp cao; báo user trước khi gộp hay giới hạn |
| Lưỡi Orbiting Blade, bom, đạn là object gốc (không làm con Player) | Rò object khi hết lượt | Kiểm tra `_owner == null` (projectile, bom) và hủy lưỡi khi vũ khí bị hủy; test Retry |
| Nhịp đánh ngắn hơn 1/(8 × FPS) | Tốc đánh thực bị giới hạn kỹ thuật (5-TICK) | Log cảnh báo một lần khi chạm giới hạn; báo user nếu playtest chạm tới |
| Flow field trên map lớn | Tính lại tốn CPU | Lưới thô (0,5–1 unit/ô), tính lại theo chu kỳ; đo marker |
| Knockback đẩy quái vào vật cản / ra khỏi lưới | Quái kẹt | Knockback qua Rigidbody2D (physics chặn vật cản); hết knockback quay lại đọc flow field |
| `EnemyRegistry` duyệt tuyến tính | O(N) mỗi lần tìm | N ≤ 300, vài lần/giây: chấp nhận; đo trước khi đổi |
| `PlayerLevel` singleton trong map prefab; Retry dựa vào Destroy trễ | Mất EXP / tham chiếu chết | Play Mode Retry nhiều lần |
| `EnemyHpBar` Notify tới mọi thanh máu mỗi phát trúng | O(N) × số phát (nhiều hơn với Sub Weapon) | Đổi sang gọi thẳng thanh máu của quái đó (việc UI Agent) |
| `AudioManager.GetSound` tạo coroutine mỗi phát | GC Alloc trên hot path, tăng theo vũ khí phụ | Profiler |
| Payload EventBus `object[]` | Cấp phát mỗi Notify có tham số | Không Notify mỗi frame; UI đọc property |
| Đăng ký event của object trong map prefab | Rò rỉ / gọi trùng sau Retry | Mọi `Sub` trong map có `Unsub` đối xứng; test Retry 5 lần |
| Zombie không có trần (P05) | Vượt Profile | Đếm entity wave muộn |
| WebGL single-thread, GC chậm | Gai frame | Build WebGL sớm |
| `Esc` trên trình duyệt (P15), audio cần tương tác đầu | Không tạm dừng / không nhạc | Thử trên itch.io |
| Khóa anon public, RLS sai | Sửa / xóa bảng | Thử `PATCH`/`DELETE` bằng anon |
| Supabase free tier tạm dừng | Lỗi tải | UI báo lỗi (`LDB-6`) |
| Hai agent cùng sửa file | Ghi đè | Phân quyền file mục 9 |
| Spawn Puddle trong tầm camera (`SPW-5`, P45) | Quái xuất hiện sát player, chết không tránh được | Khoảng trồi lên không gây / nhận sát thương (Provisional P45); không chọn vũng trong bán kính an toàn quanh player (B mới, đề xuất); test trên map thử |
| Ink River là biên map | Player hoặc quái kẹt ở mép sông; flow field coi sông là ô không đi được | Collider biên giữ như `MapRuntime` hiện có; hình sông là lớp hiển thị riêng, không quyết định va chạm |
| UI tween khi `Time.timeScale = 0` (UI-Design mục 7) | Modal đứng hình | Tween UI dùng unscaled time; chưa có thư viện tween (UI-Design U08) |
| Spine cho Hero (Art-Direction mục 7) | Thêm runtime, kích thước build WebGL, batching | Theo cổng ở `docs/Spine-Standard.md`; pilot WebGL trước khi cài |

## 9. Phân quyền file giữa các agent
| Vùng | Chủ | Ghi chú |
| --- | --- | --- |
| `Assets/00Script/UI/**`, `UIStateMain`, scene `NewScene.unity` (phần Canvas), asset UI/Art, font | UI Agent | Gameplay Agent không sửa; cần hook thì ghi vào `docs/UI-Contract.md` |
| `SwitchWeapon.cs`, `StarText.cs`, `MusicManager.cs`, `SpawnMap.cs`, `EnemyController.cs`, `LittleStar.cs`, `SpawnerStats.cs`, `ProgressionConfig.cs`, `EventKeys.cs`, `CrossHairController.cs` | UI Agent đang sửa dở (chưa commit lúc viết) | Gameplay Agent chỉ sửa sau khi các thay đổi này được commit |
| `Assets/00Script/Stats/**`, `Build/**`, `Weapon/Sub/**`, `Navigation/**`, `Run/**`, `Leaderboard/**`, `Boss/**` (mới) | Gameplay Agent | |
| `PlayerController`, `DamageSystem/**`, `Weapon/GunBase`, `Player/PlayerLevel`, `Core/Spawner*` | Gameplay Agent | |
| Prefab, scene, `.asset` | User (Inspector) | Agent liệt kê việc cần làm, không sửa YAML tay |
| `docs/GDD.md`, `docs/TDD.md`, `docs/Project Status.md`, `docs/UI-Contract.md` | Gameplay Agent (UI Agent ghi phần UI) | Mỗi bên chỉ sửa mục của mình |

## 10. Kế hoạch triển khai và kiểm chứng
| Batch | Nội dung | Phụ thuộc | Kiểm chứng |
| --- | --- | --- | --- |
| 01 | Audit, GDD v2.0, TDD v2.0, Project Status, UI Contract | — | Review tài liệu |
| 02 | `StatType`, `StatModifiers`, `StatFormula(Config)`, `PlayerStats`, HP Regen, nối speed / dash cooldown | 01 | Compile; Play Mode: hành vi như cũ khi không có modifier |
| 03 | `WeaponDefinition`, `WeaponRuntime`, Main Weapon đọc stat, `EnemyRegistry`, Boomerang, Fireball, Magic Aura, knockback | 02 | Play Mode từng vũ khí; Profiler GC |
| 04 | `TomeDefinition` × 12, `BuildState`, reset lượt | 02, 03 | Play Mode: nhận đủ 3 + 3, Retry reset |
| 05 | `UpgradePool`, `LevelUpController`, popup placeholder | 04; UI Agent commit phần LevelPopUp | Nhiều cấp một lần; không thẻ trùng |
| 06 | `StarPowerController`, Rifle, buff Sub Weapon | 03; UI Agent commit `SwitchWeapon` | Refresh khi Powered |
| 07 | `MapDefinition`, layer `Obstacle`, `FlowField`, quái xuyên vật cản, spawn hợp lệ; nguồn spawn Ink River / Spawn Puddle (`SPW-5`, chờ P45 và map prefab có vũng) | 02 | Không kẹt trên map thử; marker flow field; quái chỉ sinh ở nguồn hợp lệ |
| 08 | `BossDefinition`, skill set, Boss Pool, telegraph event | 07 | Đợt boss wave 10 |
| 09 | `RunController`, `RunStats`, `RunResult`, `LeaderboardService`, Supabase / Mock repo | 04 | Mock: gửi, lỗi, Gửi lại không trùng, Rejected |
| 10 | Tích hợp UI, smoke test, Retry, đo WebGL | Tất cả | Mục 7 |

Không có test tự động: project không có asmdef nên EditMode test không tham chiếu được `Assembly-CSharp` (Decision Log). Logic thuần (`StatFormula`, `UpgradePool`, `BuildState`) viết tách khỏi MonoBehaviour để thêm test khi có asmdef.

## 11. Decision Log
| Ngày | Quyết định | Khác base ở đâu (ID) | Lý do | Xem lại khi |
| --- | --- | --- | --- | --- |
| 2026-12-04 | Giữ `EventBus` string-key, gom tên key vào `EventKeys` | `ARCH-COMMS` | Code as-built dựa vào nó | Khi profiler chỉ ra cấp phát `object[]` |
| 2026-12-04 | Pooling tự viết | `PERF-POOLING` | As-built, đủ dùng | Khi duyệt list tuyến tính tốn ở pool lớn |
| 2026-12-04 | Một scene, map là prefab Instantiate / Destroy | `ARCH-BOOTSTRAP` | Game nhỏ | Khi Instantiate vượt ngân sách "Bắt đầu lượt" |
| 2026-12-04 | Không asmdef, không DI, singleton cho dịch vụ | `ARCH-RULES` | Team 1 người | Khi cần EditMode test cho `StatFormula`, `UpgradePool` (v2.0 làm việc này đáng giá hơn) |
| 2026-12-04 | Input Manager cũ | `ARCH-INPUT` | As-built | Khi cần rebind |
| 2026-12-04 | Tuning trong `SpawnConfig`, `ProgressionConfig`, có `Default` | `ARCH-DATA` | Chỉnh không sửa code | Khi gán asset thật |
| 2026-12-04 | Leaderboard Supabase REST | `ARCH-START-QUESTIONS` | Bảng chung, mỗi lượt một dòng, xếp hai tiêu chí | Khi cần tài khoản |
| 2026-12-04 | WebGL | Profile | itch.io | Khi số đo không đạt |
| 2026-12-04 | Dừng gameplay bằng `Time.timeScale = 0` | 7-UI | Đơn giản | Khi UI animation phải chạy lúc dừng |
| 2026-12-04 | Mở rộng kiến trúc hiện có cho v2.0 thay vì viết lại | `ARCH-RULES` | Code nhỏ (~3k dòng), các hệ thống giữ được (pool, EventBus, spawner, UI state); thay riêng phần nâng cấp 4 loại vì không mở rộng được | Khi số hệ thống mới làm EventBus khó theo dõi |
| 2026-12-04 | Stat bằng enum + mảng modifier, công thức một chỗ | `ARCH-DATA` | Công thức P22–P27 chưa chốt; đọc stat không cấp phát | Khi cần modifier có điều kiện / thời hạn riêng |
| 2026-12-04 | `PlayerStats` thêm lúc chạy (`AddComponent`) nếu prefab chưa có | `ARCH-DATA` | Không sửa 4 map prefab bằng tay; stat gốc vẫn đọc từ field prefab cũ | Khi user thêm component vào prefab |
| 2026-12-04 | Flow field dùng chung cho điều hướng | `ARCH-*` (không có pathfinding trong base) | 300 quái, một đích (player): một BFS mỗi chu kỳ rẻ hơn A* mỗi quái; NavMesh 2D cần package ngoài | Khi có quái cần đích khác player |
| 2026-12-04 | Chống gửi trùng bằng `run_id` do client sinh | 6-NET | Gửi lại an toàn, không cần tài khoản | Khi cần chống gian lận mạnh hơn |
| 2026-12-04 | Build, Sub Weapon và Tome dựng lúc chạy trên Player (`PlayerBuild`, `WeaponCatalog`, `TomeCatalog` trong code), hình ảnh placeholder | `ARCH-DATA` (tuning trong asset) | Chưa có asset art và chưa được sửa prefab; gameplay phải chạy độc lập với UI/Art | Khi tạo asset `WeaponDefinition`/`TomeDefinition` và prefab projectile thật |
| 2026-12-04 | Nhịp đánh dưới một frame: cộng dồn, tối đa 8 lượt/frame | `PERF-HOTPATH` | Giữ đúng tốc đánh theo công thức trong mọi trường hợp chơi được, chặn vòng lặp vô hạn khi tốc đánh tăng không giới hạn | Khi playtest chạm giới hạn |
| 2026-12-04 | Knockback dùng `EnemyController.MovementLocked` + vận tốc Rigidbody2D, component thêm lúc chạy | `ARCH-COMMS` | Không sửa `EnemyController` (UI Agent đang sửa dở) | Khi Batch 07 đổi di chuyển quái sang flow field |
| 2026-12-04 | Bỏ Pistol → Rifle (GDD R2.10): Main Weapon luôn là Pistol, Powered chỉ phóng to và cường hóa qua `PoweredModifiers` | — | User đổi luật; giữ một `WeaponRuntime` | Code và asset Rifle còn vì `SwitchWeapon.cs` (UI Agent) đang dùng; gỡ ở Batch 06 |
| 2026-12-04 | Cường hóa Star Power là cờ trên `WeaponRuntime`, modifier tính lúc đọc | `ARCH-DATA` | Áp / gỡ đúng một lần, refresh không cộng dồn, không tạo runtime mới | Khi Powered cần trạng thái phức tạp hơn modifier |
| 2026-12-04 | Lưỡi Orbiting Blade có Rigidbody2D kinematic riêng, là object gốc | — | Collider con không gộp vào Rigidbody2D của Player | Khi có prefab lưỡi thật |
| 2026-12-04 | Đổi tên game JUST SURVIVE! → INK PANIC! (GDD R3) chỉ ở tên hiển thị và tài liệu; không đổi repo, productName, class, namespace, Map ID, Item ID, save key (`PlayerName`), leaderboard namespace (`map_id`) | — | Đổi định danh cần migration (PlayerPrefs, bảng Supabase); tên hiển thị không cần | Khi publish trên itch.io (đổi productName, tiêu đề trang cần user duyệt) |
| 2026-12-04 | Tên hiển thị vũ khí, Sticker lấy từ `DisplayName` trong catalog; ID giữ nguyên | `ARCH-DATA` | Một chỗ đổi chuỗi, không đụng logic | Khi có localization |
| 2026-12-04 | Ink River, Spawn Puddle khai báo trên map prefab (`MapDefinition`), spawner đọc danh sách nguồn; hình mực tách khỏi collider | `ARCH-DATA` | Map thiết kế sẵn (`MAP-1`); giữ `MapRuntime` biên hiện có | Khi P45 chốt khác Provisional |
