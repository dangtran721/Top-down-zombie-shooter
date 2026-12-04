# TDD – Top-down Zombie Shooter

Viết theo: Base Technical Design – Unity v1.4 và Base Performance – Unity v1.1 (mốc tham chiếu, không phải khóa).
Đọc theo: `docs/GDD.md` v1.0. Luật gameplay nằm ở GDD; TDD chỉ trỏ ID.
Quyết định riêng đã chốt ở đây ưu tiên hơn base; mọi quy tắc không ghi ở đây là theo base mới nhất.
Số đo, kết quả test và build ghi ở `docs/Project Status.md`, không ghi ở đây.

Dự án brownfield: TDD v1.0 ghi lại kiến trúc as-built và các quyết định đã chốt ngày 2026-12-04. Chỗ as-built khác base được ghi ở Decision Log, không có nghĩa là phải sửa ngay.

## 1. Project Profile
| Mục | Giá trị | Ghi chú |
| --- | --- | --- |
| Tên dự án / thể loại | Top-down Zombie Shooter / top-down wave survival 2D | Dự án cá nhân |
| Unity version | 6000.3.30f1 | Đã nâng (commit 355aa3c); không nâng tiếp nếu không có lý do |
| Nền tảng | WebGL, phát hành trên itch.io | Chuột + bàn phím trên trình duyệt máy tính |
| Thiết bị thấp nhất hỗ trợ | Máy dev: laptop Lenovo 21US, Intel Core i5-13420H, 16 GB RAM, Intel UHD Graphics (iGPU), Linux; trình duyệt ghi tên khi đo lần đầu | Tạm dùng làm hạng Thấp; ngân sách Provisional |
| Target FPS | 60 (16,67 ms/frame) | |
| Số entity cùng lúc (tối đa) | 50–300 | Zombie + đạn + sao + FX. Trần zombie: GDD P05 |
| RAM tối đa | Theo ngân sách mục 7 | |
| Dung lượng build tối đa | Theo ngân sách mục 7 | |
| Thời gian loading tối đa | Theo ngân sách mục 7 | |
| Quy mô team | 1 người | Không asmdef, không DI |
| Quy mô content dự kiến | 2–3 map, 3 loại địch, 2 súng, 4 nâng cấp | Dưới ~50: SO + Inspector, không cần bảng tính |
| Online / offline | Online nhẹ: chỉ leaderboard (GDD `LDB`); gameplay chạy được khi mất mạng | |
| SDK bên thứ ba | Không dùng SDK; gọi Supabase REST bằng `UnityWebRequest` | Backend leaderboard |

## 2. Đã chốt
| Mã | Câu hỏi | Chốt | Kéo theo | Ngày |
| --- | --- | --- | --- | --- |
| 1.1-1 | Chế độ chơi | Chơi đơn + leaderboard online (GDD D10) | Lỗi mạng không chặn gameplay; chặn gian lận cơ bản phía server (GDD D14) | 2026-12-04 |
| 1.1-2 | Render pipeline | URP 2D (as-built) | | 2026-12-04 |
| 1.1-3 | Save | Local: PlayerPrefs `Master`, `Music`, `SFX`, `PlayerName` (WebGL lưu vào IndexedDB của trình duyệt). Kết quả lượt: bảng Supabase. Không lưu tiến trình (GDD D09) | Không cần save version local; schema bảng leaderboard đổi bằng migration SQL | 2026-12-04 |
| 1.1-4 | Nền tảng và FPS | WebGL 60 FPS (đổi từ PC Standalone cùng ngày) | Ngân sách 16,67 ms trên trình duyệt; single-thread; mạng chỉ HTTPS; xem mục 7 | 2026-12-04 |
| 1.1-5 | Số entity cùng lúc | 50–300 | Pooling cho zombie, đạn, sao, FX, audio (đã có); đánh giá Update và physics khi đo | 2026-12-04 |
| 1.1-6 | SDK | Không SDK; Supabase qua REST | Không thêm package; khóa anon public nằm trong build | 2026-12-04 |
| 1.1-7 | Content và ai chỉnh data | SO + Inspector, một người chỉnh | `WeaponStats`, `UpgradeStats`, `SpawnConfig`, `ProgressionConfig` | 2026-12-04 |
| 1.1-8 | Máy thấp nhất | Máy dev (mục 1) | Ngân sách Provisional | 2026-12-04 |
| Đề xuất | Undo, async, art/UI, ngôn ngữ, input, physics, asmdef, phiên song song, Performance Budget | Không undo; coroutine (as-built); asset + prefab; một ngôn ngữ, text cứng tiếng Anh; chuột + phím; Physics 2D trigger; không asmdef; phiên song song chung một folder nhưng chỉ một Editor; Budget theo cột khởi điểm, chỉnh cho PC | Xem Decision Log | 2026-12-04 |
| 2-SCENE | Scene | Một scene `Assets/Scenes/NewScene.unity`; map là prefab Instantiate / Destroy theo lượt (`SpawnMap`) | Player, `PlayerLevel` nằm trong map prefab | 2026-12-04 |
| 2-INPUT | Input | `activeInputHandler = Both`; code dùng Input Manager cũ (`Input.GetAxisRaw`, `GetKeyDown`) | Đổi sang Input System là việc riêng | 2026-12-04 |
| 3-EVENT | Giao tiếp | `EventBus` string-key, tên key gom ở `EventKeys` (hằng số) | Payload `object[]` | 2026-12-04 |
| 6-POOL | Pooling | Tự viết: `ObjectPooling` (theo prefab), `AudioPooling` (theo AudioSource) | Không dùng `UnityEngine.Pool` | 2026-12-04 |
| 7-UI | UI tech, tablet, style, orientation | uGUI + TextMeshPro, ngang, không hỗ trợ tablet | | 2026-12-04 |
| 7-UI | Mở menu có dừng gameplay; nút Back | Pause, popup lên cấp, Game Over dừng gameplay bằng `Time.timeScale = 0` (GDD `FLW-2`, `LVL-2`, `FLW-3`); không có nút Back hệ thống | | 2026-12-04 |
| 6-NET | Backend leaderboard | Supabase (Postgres + PostgREST), project free tier | Mục 5a | 2026-12-04 |
| 6-NET | Bảo mật | Build chỉ chứa URL project và khóa `anon`; không bao giờ chứa `service_role`. RLS: `anon` được `select` và gọi hàm gửi kết quả, không được `update`/`delete`. Ghi qua hàm Postgres (RPC) kiểm tra hợp lệ (GDD `LDB-7`) | User xóa dòng xấu bằng dashboard | 2026-12-04 |
| 6-NET | Lỗi mạng | Timeout mỗi request; lỗi trả về UI Game Over / Leaderboard, không thử lại tự động | GDD `LDB-6` | 2026-12-04 |
| 7-UI | Điều hướng UI | `UIStateMain`: enum `UIState`, mỗi state một GameObject, bật một tắt phần còn lại | | 2026-12-04 |

## 3. Hệ thống
| Hệ thống | Trách nhiệm | Sở hữu dữ liệu | Phụ thuộc | Pattern | GDD |
| --- | --- | --- | --- | --- | --- |
| `PlayerController` | Di chuyển, dash, kẹp trong biên map | Tốc độ, trạng thái dash, hồi chiêu dash | EventBus (`ReduceDashCoolDown`) | MonoBehaviour Update | `PLY` |
| `PlayerDamageReceiver` | HP player, chết, hồi máu, nâng HP | HP hiện tại / tối đa | EventBus, `PlayerLevel.Config` | Kế thừa `DamageReceiverControl` | `PLY-3`, `PLY-4` |
| `GunBase` → `Pistol`, `Rifle` | Ngắm, bắn, nhịp bắn, cộng damage | Damage hiện tại của súng | `WeaponStats`, `ObjectPooling`, `AudioManager`, `FXManager` | Template method | `WPN` |
| `SwitchWeapon` | Đổi Pistol / Rifle theo star power | Súng hiện tại | EventBus (`POWERbyStarcount`) | Coroutine hẹn giờ | `WPN-1..3` |
| `BulletDamageSender`, `BulletBase` | Đạn bay, trúng, phe | Sát thương, tốc độ, phe của viên | `DamageReceiverControl` | Pooled, trigger 2D | `CMB-1` |
| `DamageReceiverControl` → Common / Boss | HP địch, chết, thưởng | HP địch | `ZombieDrop`, `PlayerLevel`, EventBus | Template method | `CMB`, `ENM` |
| `EnemyController` → `Zombie`, `ZombieHard`, `ZombieBoss` | Đuổi player, sát thương chạm, kỹ năng boss | Tốc độ, sát thương, cờ kỹ năng | `PlayerPos` gán khi spawn | Update + coroutine | `ENM`, `CMB-2` |
| `SpawnerControl`, `SpawnerModifier`, `SpawnerStats`, `EnemySpawner`, `GetSpawnPos`, `EnemySpawnRate` | Wave, nhịp spawn, giới hạn, đợt boss | Wave, SpawnTime, MaxEnemy, đếm quái | `SpawnConfig`, `ObjectPooling`, EventBus | Coroutine loop | `SPW` |
| `PlayerLevel` | EXP, lên cấp | Cấp, EXP | `ProgressionConfig`, `UIManager`, `UIStateMain` | Singleton (trong map prefab, xem rủi ro) | `LVL-1` |
| `PopUpManager`, `LevelPopUp`, `UpgradeOption` | Rút 3 nâng cấp, áp nâng cấp | Danh sách `UpgradeStats` | EventBus | Singleton + bind | `LVL-2`, `LVL-3` |
| `ZombieDrop`, `LittleStar`, `Heal`, `Magnet`, `Collector`, `StarText` | Rơi item, hút, nhặt, đếm sao | Bộ đếm sao (ở `StarText`) | `ObjectPooling`, EventBus | Interface `ICollect` | `ITM` |
| `UIStateMain`, `MainMenu`, `Start01`, `Paused`, `GameOver`, `Settings01`, `UIManager` | Flow UI, HUD | State UI | EventBus, `SpawnMap` | State enum + dictionary | `FLW`, UI chức năng |
| `LeaderboardClient` (mới) | Gửi kết quả, tải top 10 theo map qua REST | Không giữ data lâu; trả kết quả cho UI | `UnityWebRequest`, cấu hình URL + khóa anon (SO) | Async + callback/`Awaitable` | `LDB` |
| `RunResult` (mới) | Đếm thời gian sống, gom kết quả lượt khi chết | Tên, map, wave, thời gian | `SpawnerStats`, EventBus `GameOver` | Plain C# / MonoBehaviour nhỏ | `LDB-1`, `LDB-2` |
| `AudioManager`, `MusicManager`, `AudioPooling`, `SoundLibrary`, `MusicLibrary` | SFX, nhạc menu / map, mixer | Clip theo GroupID | `AudioMixer`, EventBus | Singleton | — |
| `FXManager`, `FXLibrary` | Hiệu ứng (muzzle, máu) | Bảng FX theo ID | `ObjectPooling` | Singleton | — |
| `EventBus`, `EventKeys` | Pub/sub toàn cục | Bảng handler theo key | — | Singleton | — |

## 4. Game flow
- Một scene. Singleton dịch vụ (`EventBus`, `ObjectPooling`, `AudioPooling`, `AudioManager`, `UIStateMain`) sống suốt game, thứ tự khởi tạo bằng `DefaultExecutionOrder` (-10000 → -990).
- `UIStateMain` điều hướng UI; `SpawnMap` điều hướng map: `Start01` / `GameOver.Retry` gửi `SpawnMaps(index)` → Instantiate map prefab → `ResetMap` → `MapMusic`.
- Kết thúc lượt (Retry, về menu): `Destroy(TempMap)` → `EnemySelfDeactive` (tắt địch đang pool) → `ResetMap` (reset `SpawnerStats`, sao, EXP, xóa item).
- Dừng gameplay bằng `Time.timeScale = 0`; mọi hẹn giờ gameplay dùng thời gian scaled nên cùng dừng.

## 5. Data model
| Definition (SO / prefab) | Runtime | Save |
| --- | --- | --- |
| `WeaponStats` (`Pistol.asset`, `Rifle.asset`) | `GunBase.Damage` | — |
| `UpgradeStats` (tên hiển thị, loại) | — | — |
| `SpawnConfig` (chưa gán asset, đang dùng `SpawnConfig.Default`) | `SpawnerStats` | — |
| `ProgressionConfig` (chưa gán asset, đang dùng `ProgressionConfig.Default`) | `PlayerLevel` | — |
| Prefab player trong map, prefab địch, prefab đạn | Field trên MonoBehaviour | — |
| — | — | PlayerPrefs `Master`, `Music`, `SFX` (float 0–1) |

Nơi đặt tham số Balancing của GDD. Chuyển số viết cứng vào data là việc của session refactor (`ARCH-DATA`); bảng này cập nhật theo.

| B | Nơi đặt hiện tại |
| --- | --- |
| B01–B04 | `PlayerController`: `_playerSpeed`, `_dashBoost`, `_dashTime`, `_dashCoolDown` (map prefab) |
| B05 | `PlayerDamageReceiver._maxHp` (map prefab) |
| B06 | `WeaponStats.bulletSpeed`; `BulletBase._lifeTime` (prefab đạn) |
| B07 | Viết cứng `5f` trong `SwitchWeapon.SwitchingEnd` |
| B08 | `WeaponStats.dmg`, `atkSpeed` |
| B09 | Chưa có (`CMB-2` chưa triển khai) |
| B10 | `EnemyController._enemyAtkRange` (so với `sqrMagnitude`, nên là bình phương khoảng cách) |
| B11 | Prefab địch: `_maxHp`, `_enemySpeed`, `_minDmg`, `_maxDmg` |
| B12 | Viết cứng `4f` trong `ZombieBoss.RandomSkills` |
| B13 | `ZombieBoss`: `_throwTrees`, `_shootDamage`, `_bulletSpeed`, `_standTimes`; khoảng giữa hai cây viết cứng `0.5f` |
| B14 | `ZombieBoss`: `_dashSpeed`, `_dashDuration`, `_dashCoolDown` |
| B15 | `ProgressionConfig.ExpPerMiniBossKill`; boss dùng chung `ZombieDrop` với zombie |
| B16–B22 | `SpawnConfig`; giá trị đầu `SpawnerStats.SpawnTime`, `MaxEnemy`, `MaxMiniBoss` |
| B23, B24 | `ProgressionConfig.ExpPerEnemyKill`, `MaxExpMultiplier`; EXP cấp 2 viết cứng trong `PlayerLevel._playerMaxExp` |
| B25 | Viết cứng trong `UpgradeOption.Picked`; sàn dash viết cứng `1.5f` trong `PlayerController.ReduceDashCoolDown` |
| B26, B27 | `ProgressionConfig.HealDropThreshold`, `HealPickUpAmount` |
| B28 | Bán kính collider `Magnet` (prefab player); tốc độ hút viết cứng `3f` trong `LittleStar.Attractive` |
| B29 | Viết cứng `20` trong `StarText.EventTextUpdate` |

## 5a. Leaderboard (Supabase)
Bảng `scores` (đề xuất, chờ chốt P12–P14 của GDD trước khi tạo):

| Cột | Kiểu | Ghi chú |
| --- | --- | --- |
| `id` | `bigint` identity | Khóa chính |
| `player_name` | `text` | Kiểm tra độ dài, ký tự theo P12 / B30 |
| `map_id` | `text` | ID ổn định của map (`jungle`, `desert`), không dùng index dropdown |
| `wave` | `int` | ≥ 1 |
| `survival_seconds` | `real` | ≥ 0 |
| `created_at` | `timestamptz` default `now()` | Phân định khi bằng nhau (P14) |
| `game_version` | `text` | Lọc khi đổi cân bằng |

- Đọc: `GET /rest/v1/scores?map_id=eq.<map>&order=wave.desc,survival_seconds.desc,created_at.asc&limit=10`.
- Ghi: `POST /rest/v1/rpc/submit_score`; hàm kiểm tra `wave <= floor(survival_seconds / wave_duration) + 1 + dung sai (B31)`, tên, map, và giới hạn tần suất theo IP (B31), rồi `insert`.
- Index `(map_id, wave desc, survival_seconds desc)`.
- Map ID là chuỗi cố định gắn với map prefab, không dựa vào thứ tự dropdown (`ARCH-ID`).

## 6. Công thức
- Sát thương đạn player = `WeaponStats.dmg` + tổng nâng cấp Damage (cộng thẳng, GDD `LVL-3`). Không có giáp, chí mạng hay giảm sát thương.
- Sát thương chạm mỗi lần = ngẫu nhiên đều trong `[_minDmg, _maxDmg)` của loại địch.
- HP sau sát thương: `clamp(HP - dmg, 0, MaxHp)`; HP = 0 thì `OnDeath`.
- EXP: `exp += gain`; `exp >= maxExp` thì `exp -= maxExp`, `maxExp *= MaxExpMultiplier` (một cấp mỗi lần nhận, GDD P04).
- Nhịp spawn sau mỗi wave: `t -= decrease`; nếu `t <= threshold` thì `t -= extra`; `t = max(t, minSpawnTime)`.
- Hồi chiêu dash khi chọn nâng cấp: nếu `cd > 1.5` thì `cd -= cd * 0.05` (kiểm tra trước khi trừ, nên có thể xuống dưới 1,5 một chút).
- Thời gian sống: cộng `Time.deltaTime` (scaled) khi lượt đang chạy, nên không tính lúc dừng; chờ chốt GDD P14.
- Max HP khi chọn nâng cấp: `max += max * 0.1`; HP hiện tại giữ nguyên (GDD P02).

## 7. Performance Budget
Máy hạng Thấp: máy dev (mục 1), build WebGL chạy trên trình duyệt (ghi tên và phiên bản khi đo). Lấy cột khởi điểm của `PERF-BUDGET`, chỉnh cho WebGL. Tất cả Provisional cho tới khi user chốt và có số đo.

| Metric | Ngân sách | Trạng thái | Điều kiện đo |
| --- | --- | --- | --- |
| Target FPS | 60 (16,67 ms) | Provisional | Build WebGL Release, trình duyệt trên máy dev, tab ở foreground |
| Frame time p95 khi chơi | ≤ 16,67 ms | Provisional | Wave nặng nhất đạt được (đợt boss sau wave 20 hoặc khi chạm trần zombie), sau 5 phút chơi |
| CPU main thread | ≤ ~11 ms (~65% frame) | Provisional | Profiler, cùng điều kiện |
| GPU frame time | ≤ ~11,5 ms (~70% frame) | Provisional | `FrameTimingManager` |
| Gai frame khi chơi | Không frame nào > 33 ms | Provisional | Ngoài lúc chuyển map |
| GC Alloc khi chơi | 0 B/frame trên hot path do code dự án kiểm soát | Provisional | Profiler (GC Alloc), đang bắn liên tục |
| RAM đỉnh (WASM heap + JS) | ≤ ~400 MB | Provisional | Memory Profiler, sau khi chơi cả hai map |
| Texture memory | ≤ ~150 MB | Provisional | Một map |
| Tải trang → Main Menu | ≤ 10 s | Provisional | Cache trống, mạng gia đình |
| Bắt đầu lượt / Retry | ≤ 1 s | Provisional | Log thời gian Instantiate map |
| Batches | ≤ ~100 | Provisional | Frame Debugger, wave nặng nhất |
| Dung lượng build | ≤ ~50 MB nén (Brotli/Gzip) | Provisional | Build Report; kiểm tra giới hạn upload hiện tại của itch.io |
| Gửi kết quả / tải top 10 | ≤ 2 s p95 | Provisional | Network tab của trình duyệt |
| Số entity đỉnh | Trong khoảng Profile (≤ 300) | Provisional | Đếm object active trong pool |

## 8. Rủi ro kỹ thuật
| Rủi ro | Ảnh hưởng | Cách kiểm chứng sớm |
| --- | --- | --- |
| `PlayerLevel` là singleton nằm trong map prefab; Retry tạo bản mới tự `Destroy`, chỉ chạy được nhờ Destroy trễ cuối frame của bản cũ | Thứ tự Destroy đổi là mất EXP hoặc tham chiếu chết | Play Mode: Retry nhiều lần, kiểm tra `PlayerLevel.Instance` và thanh EXP |
| Event `EnemyHpBar` gửi tới mọi thanh máu mỗi lần trúng đạn, mỗi thanh tự so target | O(N) mỗi phát trúng, N tới hàng trăm | Profiler ở wave đông; đổi sang gọi thẳng thanh máu của địch đó |
| `AudioManager.GetSound` tạo coroutine + `WaitUntil` mỗi phát bắn | GC Alloc và coroutine trên hot path (Rifle 5 phát/s) | Profiler GC Alloc khi giữ chuột |
| `AudioManager.LoopMusic` không phát bài kế tiếp | Hết bài là im lặng | Chơi quá độ dài một bài nhạc |
| Payload EventBus là `object[]` | Cấp phát mỗi `Notify` có tham số; sai kiểu chỉ lộ lúc chạy | Profiler GC Alloc |
| `EnemyController._enemyAtkRange` so với `sqrMagnitude` | Khoảng dừng thật là căn bậc hai của giá trị nhập; liên quan GDD P08 | Đọc lại khi chốt P08 |
| Zombie không có trần số lượng (GDD P05) | Vượt Profile 300 entity ở wave muộn | Chơi tới wave 30+, đếm entity |
| WebGL single-thread, GC chậm hơn Standalone | Gai frame khi wave đông; GC Alloc trên hot path (audio, EventBus) nặng hơn | Build WebGL sớm, đo wave 20+ |
| `Esc` bị trình duyệt dùng (thoát fullscreen, nhả con trỏ) | Không tạm dừng được (GDD P15) | Thử trên itch.io ở fullscreen |
| Audio WebGL chỉ phát sau tương tác đầu tiên của người chơi | Nhạc menu không phát lúc tải trang | Mở build WebGL, nghe nhạc menu |
| Khóa anon public, RLS sai | Người ngoài sửa / xóa bảng | Thử `PATCH`/`DELETE` bằng khóa anon, phải bị từ chối |
| Supabase free tier tạm dừng project khi không dùng một thời gian | Leaderboard lỗi tải | Kiểm tra chính sách hiện tại của Supabase; UI báo lỗi tải (GDD `LDB-6`) |
| Physics 2D trigger cho mọi đạn, zombie, sao | Chi phí physics tăng theo entity | Profiler Physics2D ở wave đông |

## 9. Decision Log
| Ngày | Quyết định | Khác base ở đâu (ID) | Lý do | Xem lại khi |
| --- | --- | --- | --- | --- |
| 2026-12-04 | Giữ `EventBus` string-key, gom tên key vào `EventKeys` thay vì event channel có kiểu | `ARCH-COMMS`: base ưu tiên gọi trực tiếp hoặc event có kiểu | Code as-built đã dựa vào nó; gom hằng số chặn lỗi gõ sai key với chi phí thấp | Khi thêm hệ thống mới hoặc profiler chỉ ra cấp phát `object[]` |
| 2026-12-04 | Pooling tự viết thay vì `UnityEngine.Pool` | `PERF-POOLING` | As-built, đủ dùng; đã bỏ cấp phát List mỗi lần Get | Khi đo thấy duyệt list tuyến tính tốn ở pool lớn |
| 2026-12-04 | Một scene, map là prefab Instantiate / Destroy | `ARCH-BOOTSTRAP` | Game nhỏ, chuyển map nhanh; không cần scene loading async | Khi map lớn làm Instantiate vượt ngân sách "Bắt đầu lượt" |
| 2026-12-04 | Không asmdef, không DI, singleton cho dịch vụ | `ARCH-RULES` (asmdef từ ngày đầu), `ARCH-BOOTSTRAP` | Team 1 người, ~75 script | Khi compile chậm hoặc thêm test EditMode |
| 2026-12-04 | Input Manager cũ, `activeInputHandler = Both` | `ARCH-INPUT` | As-built; chỉ chuột + phím trên máy tính (WebGL) | Khi cần rebind phím hoặc gamepad |
| 2026-12-04 | Số tuning chuyển dần vào `SpawnConfig`, `ProgressionConfig`; khi chưa gán asset thì dùng `Default` bằng số cũ | `ARCH-DATA` | Chỉnh cân bằng không cần sửa code; không đổi hành vi (commit 7b31c06) | Khi gán asset thật trong scene và map prefab |
| 2026-12-04 | Leaderboard trên Supabase qua REST, không dùng SDK | `ARCH-START-QUESTIONS` câu 1 (mặc định offline), câu 6 | User muốn bảng chung cho người chơi itch.io; mỗi lượt một dòng và xếp hai tiêu chí, UGS / PlayFab chỉ giữ một dòng mỗi người | Khi cần tài khoản hoặc chống gian lận mạnh hơn |
| 2026-12-04 | Đổi nền tảng PC Standalone → WebGL | Profile, `PERF-BUDGET` | Phát hành trên itch.io để chơi ngay trên trình duyệt | Khi số đo WebGL không đạt ngân sách |
| 2026-12-04 | Dừng gameplay bằng `Time.timeScale = 0` | 7-UI | Đơn giản, mọi hẹn giờ gameplay dùng scaled time | Khi có UI animation phải chạy lúc dừng |
