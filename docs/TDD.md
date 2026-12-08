# TDD – INK PANIC! (Top-down Zombie Shooter)

Viết theo: Base Technical Design – Unity v1.5, Base Performance – Unity v1.1 và Base Animation Design v0.1 (Draft) (mốc tham chiếu, không phải khóa).
Đọc theo: `docs/GDD.md` **v2.4 Draft** (R4: Hybrid Spawning `SPW-5..7`; R5: Quality D17). Luật gameplay nằm ở GDD; TDD chỉ trỏ ID. Hợp đồng dữ liệu cho UI: `docs/UI-Contract.md`. Layout UI: `docs/UI-Design.md`; hình ảnh: `docs/Art-Direction.md`.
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
| SDK bên thứ ba | Không; Supabase REST qua `UnityWebRequest` | Spine runtime dự kiến (6-ANIM-BACKEND), license / version Pending |
| Animation | As-built: frame-by-frame `Animator`. Đích: Hero, Boss Spine; Common Monster Spine authoring, chạy Spine runtime hoặc baked Sprite | 6-ANIM-BACKEND, chưa pilot |
| Graphics Quality | Low / High, mặc định High | 7-QUALITY, GDD D17 |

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
| 5-UPGRADE | Lên cấp (as-built Batch 05) | `UpgradePool` (static, C# thuần) dựng tập thẻ từ `BuildState` theo GDD `LVL-5`: Sub Weapon chưa có (khi còn ô), mỗi cặp vũ khí đã có × thuộc tính trong `WeaponDefinition.Upgrades` (bỏ thuộc tính trùng), Tome chưa có (khi còn ô), Tome đã có; rút không lặp, mọi thẻ cùng trọng số (P28), thiếu thẻ thì trả ít hơn (P36). Thuộc tính lấy từ data từng vũ khí, pool không liệt kê riêng. `LevelUpController` gắn lúc chạy cạnh `PlayerLevel` (map prefab, reset mỗi lượt): hàng đợi số cấp; chỉ mở khi `UIState.InGameHub` (Pause / Settings giữ hàng đợi tới khi chơi lại), Game Over hoặc lượt đã kết thúc thì xóa hàng đợi; mở thì `timeScale = 0`, `UIState.LevelPopUp`; `Choose(i)` áp đúng một lần mỗi lượt hiện, bỏ qua click trong 0,4 s đầu (chống double click và click giữ chuột sang popup kế); còn cấp thì rút lại pool, hết thì `InGameHub`, `timeScale = 1`. Giá trị hiện → mới trên thẻ: vũ khí qua `WeaponRuntime.GetDisplayValue` / `PreviewDisplayValue` (stat nhịp hiện nhịp đánh, stat đếm hiện số nguyên; Main Weapon dùng giá trị gốc từ `WeaponStats` qua `SetBase`); Tome hiện tổng mức tăng của chính Tome | `PopUpManager`, `UpgradeStats`, `UpgradeOption.Picked`, listener `k_AddDmg` / `k_ReduceDashCoolDown` / `k_AddMaxHp` / `k_FullHp` / `k_Show` đã gỡ; script `PopUpManager`, `UpgradeStats` còn trong project vì scene và asset còn tham chiếu, không dùng nữa | 2026-12-06 (Batch 05, user duyệt brief) |
| 6-NAV | Điều hướng quái | Flow field dùng chung trên lưới 1 unit/ô của map (`NavGrid`, `MapRuntime`): BFS 8 hướng từ ô player, không cắt góc, tính lại mỗi 0,2 s hoặc khi player đổi ô. `FlowFieldSteering` (thêm lúc spawn) chạy ở `LateUpdate` sau `EnemyController`, giữ tốc độ và chỉ đổi hướng, nên không sửa `EnemyController`. Quái xuyên vật cản (`ObstaclePhasing`): `Physics2D.IgnoreCollision` với collider vật cản, đuổi thẳng. Vật cản: component `Obstacle` + collider thường (không dùng layer riêng để khỏi đổi cài đặt project). Map chưa có `Obstacle` thì `PlaceholderObstacleLayout` đặt vật cản theo seed của Map ID (cố định mỗi lượt), mật độ B40, chừa vùng xuất phát; ô không tới được bị lấp (GDD MAP-2) | Không pathfinding riêng mỗi quái; chi phí O(số ô) mỗi chu kỳ | 2026-12-04 (đề xuất v2.0) |
| 6-QUERY | Tìm mục tiêu, AoE | `EnemyRegistry` giữ danh sách quái đang active; tìm gần nhất bằng duyệt tuyến tính; AoE dùng `Physics2D.OverlapCircle` với mảng dựng sẵn | Đổi sang spatial hash khi số đo cần | 2026-12-04 (đề xuất v2.0) |
| 6-LDB | Chống gửi trùng | Mỗi lượt sinh `run_id` (GUID) phía client; cột `run_id` unique; Gửi lại dùng cùng `run_id`, server trả kết quả cũ nếu đã có | GDD `LDB-6` | 2026-12-04 (đề xuất v2.0) |
| 5-WEAPON | Vũ khí trong build | `PlayerBuild` (MonoBehaviour thêm lúc chạy trên Player, như `PlayerStats`) giữ `BuildState`; mỗi Sub Weapon là một GameObject con tạo lúc nhận. Definition của vũ khí và Tome tạm dựng trong code (`WeaponCatalog`, `TomeCatalog`, số Provisional B33–B37) tới khi có asset; projectile và hình ảnh: mọi hình chiến đấu (tay W05, bóng W06, đạn W01 / W02, vùng W03, tia W04, hình nổ) và vật cản placeholder của `MapRuntime` là prefab tĩnh trong `Assets/01Prefaps/Combat`, tham chiếu qua `CombatPrefabLibrary` (Batch B, 2026-12-08); builder Editor `CombatPrefabBuilder` dựng chúng từ sprite có sẵn (kenney, sprite dựng sẵn của Unity `UI/Skin/Knob.psd`, `UI/Skin/Background.psd`), không tạo art lúc chạy; thiếu prefab thì báo lỗi một lần và bỏ qua đòn, không fallback; pool qua `ObjectPooling` | Player bị Destroy mỗi lượt nên build reset theo `FLW-4` không cần code reset riêng | 2026-12-04 (đề xuất v2.1) |
| 5-TICK | Nhịp đánh ngắn hơn một frame | Mỗi vũ khí dùng `AttackTimer`: cộng dồn thời gian, mỗi frame đánh `floor(t / nhịp)` lần, giữ phần dư sang frame sau, tối đa `k_MaxAttacksPerFrame` (8) lần/frame. Không có mục tiêu thì timer dừng ở mức đủ một lượt, không tích lượt (GDD `WPN-6`) | Tổng số lượt đánh theo thời gian đúng công thức `STAT-1` khi nhịp ≥ 1/(8 × FPS) (≈ 2 ms ở 60 FPS); dưới mức đó tốc đánh thực bị giới hạn kỹ thuật 8 × FPS và phần dư bị bỏ, ghi ở rủi ro mục 8. Không phải luật gameplay | 2026-12-04 (đề xuất v2.1) |
| 5-POWER | Star Power theo từng vũ khí | `WeaponDefinition.PoweredModifiers` (cấu hình riêng mỗi vũ khí) + `PoweredVisualScale`; `WeaponRuntime.SetPowered(bool)` chỉ bật/tắt cờ, modifier Powered tính khi đọc stat (nhân sau cùng theo `STAT-1`), nên refresh không cộng dồn và gỡ đúng một lần. `PlayerBuild.SetPowered` áp cho mọi vũ khí; vũ khí nhận giữa lúc Powered được bật ngay (GDD `STP-5`). Projectile/bom/tay Erasing Hand/chuỗi giữ giá trị lúc tạo; Aura đọc stat mỗi frame (GDD WS06). Hướng Powered mỗi vũ khí theo GDD `STP-4` (WS05): Damage + một thuộc tính; hệ số là B39 | Người kích hoạt là `StarPowerController` (Batch 06, có code): gắn lúc chạy trên Player cạnh `PlayerBuild`, đếm sao (`k_StarCollected`), cứ đủ B29 sao thì `Activate()`; đang Powered thì chỉ đặt lại thời gian (B07, scaled time, dừng khi Pause / popup); hết giờ gỡ cường hóa; phát `k_StarPowerStarted` / `k_StarPowerRefreshed` / `k_StarPowerEnded` và `k_StarCountUpdate` (`StarSnapshot`). Phím thử F6 gọi cùng `Activate()` | 2026-12-04 (đề xuất v2.2) |
| 5-BURST | Main Weapon bắn lần lượt | Mỗi lượt tấn công chụp hướng ngắm, sát thương, tốc độ, knockback lúc bắt đầu; viên đầu bắn ngay, các viên sau cách nhau Shot Interval thực = `min(B47, Attack Interval / số viên)` nên lượt luôn xong trước lượt kế. Lượt mới bắt đầu khi lượt cũ còn viên (chỉ khi nhịp ngắn hơn frame) thì bắn nốt viên cũ ngay. Không hàng đợi, không bỏ viên, không trần số viên (GDD `WPN-9`, P43 Provisional) | Số viên rất lớn ở nhịp ngắn: nhiều đạn trong một frame (rủi ro mục 8) | 2026-12-04 (đề xuất v2.2) |
| 6-REPO | Lớp leaderboard | Interface `ILeaderboardRepository`; `SupabaseLeaderboardRepository` và `MockLeaderboardRepository` (dùng khi chưa có cấu hình hoặc để test flow) | | 2026-12-04 (đề xuất v2.0) |
| 6-SPAWN | Hybrid Spawning (GDD `SPW-5`) | Partial Refactor theo thứ tự Reuse → Modify/Extend → Replace: giữ wave, timer, nhịp spawn, giới hạn quái, pool, điều hướng. Mỗi lượt spawn: (1) kiểm tra giới hạn quái trước, đầy thì thoát, không chọn vị trí, không chọn loại; (2) dựng ứng viên vào list dựng sẵn: River = ô sông trong khung camera, không chặn, có khoảng cách flow field, ≤ khoảng cách tối đa; Puddle = `SpawnPuddle` trong khung camera nới lề, không chặn, tới được, trong khoảng tối thiểu – tối đa (B49); (3) chọn nguồn theo B48; (4) Off-camera: `GetSpawnPos` → `ToValidSpawn` → kiểm tra lại ngoài khung camera và không chặn, thử cạnh khác tối đa 4 lần (Provisional), hết thì hoãn lượt (không tăng `EnemyCount`). **Ink River (R1):** dải ô B53 giữa giới hạn kẹp Hero (`PlayerController._offScreenDistance`) và mép nền, nằm trong `NavGrid`; `MapRuntime` tính một lần lúc `Setup` từ cùng giá trị (truyền qua `MapRuntime.Create`); flow field đã phủ nên không cần code "bò"; lề của `PlaceholderObstacleLayout` = bề rộng sông. Spawn chỉ đọc hình học camera, `NavGrid`, vị trí Hero, danh sách vũng / cổng; không đọc renderer, LOD, culling | `SpawnConfig` thêm tỉ lệ nguồn, khoảng cách, số lần thử, thời lượng Emerging / Warning; `ToValidSpawn` trả được "không hợp lệ"; không thêm `SpawnDirector`, interface nguồn spawn, state machine boss, `MapDefinition` riêng; không mở rộng `NavGrid` | 2026-12-05 (R4, user duyệt Hybrid Spawning v3) |
| 6-EMERGE | Emerging (GDD `SPW-6`) | As-built (07b bước 4): `EnemyController.BeginEmerging(seconds)` đặt mốc kết thúc theo `Time.time` (scaled); `IsEmerging` đọc mốc đó. `EnemySpawner` gọi ở **mọi** lần spawn, trước `SetActive(true)`: River / Puddle dùng `SpawnConfig.EmergingSeconds` (B51), Off-camera và boss (tới bước 6) dùng 0, nên không cần xóa ở `OnEnable` (lớp con như `ZombieBoss` có `OnEnable` riêng sẽ che `OnEnable` của lớp cha). Đang trồi: `ChasingPlayer` đặt vận tốc 0; không dùng `MovementLocked` (knockback dùng cờ này, vẫn đẩy được, hết đẩy thì đứng yên tiếp); `TryContactDamage` bỏ qua; nhận đạn giữ nguyên. Hết lúc trồi: frame đầu tiên kiểm tra tầm đánh như mọi frame (`CMB-2`), Hero đang trong tầm thì bị đánh một lần ngay. `ZombieBoss.RandomSkills` chờ hết `IsEmerging` rồi mới vào vòng chọn skill | Animation `spawn` chỉ phát kèm, không quyết định thời lượng; chưa có hook `k_EnemyEmerging` (UI-Contract mục 7, Kế hoạch) | 2026-12-05 (R4); as-built 2026-12-06 |
| 6-BOSSGATE | Boss Gate (GDD `SPW-7`) | As-built (07b bước 6): `StartBossWave` đưa `MaxMiniBoss` boss vào hàng đợi (`_queuedBosses`) và cộng `MiniBossCount` ngay (đếm, lịch không đổi). Hàng đợi chạy theo nhịp spawn (`EnemySpawn` → `TryStartQueuedBosses`), không phụ thuộc `_isBossWave`: `EndBossWave` không hủy; `EventResetMap` dừng coroutine, xóa hàng đợi. Chọn chỗ: cổng `BossGate` hợp lệ đang rảnh, ngẫu nhiên, không xét khoảng cách; cổng bận từ lúc Warning tới hết Emerging (`_gateFreeTimes`); không còn cổng rảnh thì boss dư chờ lượt sau; map không có cổng thì lấy vị trí Off-camera (cùng hàm của quái thường), vẫn chạy Warning → Emerging; không có vị trí thì chờ lượt sau. Mỗi boss một coroutine: chọn boss trong pool (`EnemySpawner.PickBossPrefab`) → `BossRegistry.NotifyGateWarning(BossGateWarningInfo)` → chờ B52 Warning → `MiniBossSpawner(prefab, vị trí, player, B52 Emerging)` (`BossSpawned` phát lúc này, API cũ không đổi) → Emerging theo 6-EMERGE → skill. Run kết thúc giữa Warning (player bị hủy) thì không spawn. Cổng hợp lệ (ô tự do, flow field tới được) kiểm tra một lần ở `MapRuntime.Setup`; cổng hỏng log warning | VFX / UI cảnh báo không quyết định thời điểm; không có VFX thì luồng vẫn đúng giờ | 2026-12-05 (R4; chọn cổng Provisional P46); as-built 2026-12-06 |
| 7-QUALITY | Quality Low / High (GDD D17) | Mặc định High; lưu PlayerPrefs (key đề xuất `GraphicsQuality`). Không tự đổi theo FPS. Chỉ đổi ở Settings mở từ Main Menu hoặc Pause; đổi khi đang Pause thì chuẩn bị xong backend của mọi Common Monster đang active trước khi cho Resume, gameplay vẫn dừng trong lúc đó. **Low:** baked Sprite cho toàn bộ Common Monster, không chạy LOD evaluation. **High:** Full Spine khi visible Common Monster dưới ngưỡng, Hybrid LOD khi đạt ngưỡng (6-ANIM-LOD). Hero, Boss luôn Spine ở cả hai mức. Culling áp cả hai mức (6-CULL) | UI cần trạng thái "đang chuẩn bị" (UI-Contract mục 6) | 2026-12-05 (R5) |
| 6-ANIM-BACKEND | Animation backend | Hero, Boss: Spine runtime. Common Monster: authoring bằng Spine; hai backend từ cùng rig: Spine runtime và baked Sprite. Gameplay không gọi thẳng API Spine hay `Animator`; chỉ báo trạng thái qua một lớp view (đề xuất theo `docs/Spine-Standard.md` mục 5, tên chốt ở Design Brief Batch 11). Đổi backend (LOD, Quality) đồng bộ state và thời gian animation, không phát lại gameplay event; animation event không mang logic gameplay. View reset ở `OnEnable` khi lấy từ pool. **Pending:** Spine license và version (tương thích Unity 6000.3, WebGL) phải giải quyết trước pilot; pilot Hero + một Common Monster trước khi sản xuất hàng loạt | Thay `_anim.SetBool(...)` trực tiếp trong `PlayerController`, `EnemyController`, `GunShake`, `LittleStar` bằng lời gọi lớp view khi làm pilot | 2026-12-05 (R5) |
| 6-ANIM-LOD | Hybrid Animation LOD (chỉ High) | **Provisional, chưa có số đo:** bật Hybrid khi visible Common Monster ≥ 100, tắt khi ≤ 80. Region theo Orthographic Size của camera: R0 = 40%, R1 = 80%; hysteresis region ±10%. LOD0 cập nhật Spine mỗi frame; LOD1 pose 30 Hz; LOD2 baked Sprite 15 FPS (ánh xạ region → LOD chốt ở Design Brief Batch 12). Đánh giá LOD mỗi 0,2 s; tối đa 10 transition / frame. Camera padding 10% mỗi phía để prewarm, không tính vào visible count | Chỉnh ngưỡng theo benchmark (mục 7) | 2026-12-05 (R5; thông số Provisional) |
| 6-CULL | Culling và độc lập gameplay | Culling áp cả Low và High: chỉ dừng cập nhật / render animation của đối tượng ngoài khung camera (kèm padding). LOD, culling, backend không tắt `EnemyController`, `ZombieBoss`, `Rigidbody2D`, `FlowFieldSteering`, collider, sát thương, skill boss; boss ở cổng xa vẫn tự đi tới Hero. Warning, Emerging chạy theo `Time.time`, animation `spawn` hay VFX bị hạ cấp hoặc cull không làm lệch thời điểm Active | Không despawn, teleport, recycle quái ngoài camera (GDD `SPW-5`) | 2026-12-05 (R4, R5) |

## 3. Hệ thống
Cột "v2.0": Giữ / Mở rộng / Refactor / Thay / Mới.

| Hệ thống | v2.0 | Trách nhiệm | Sở hữu dữ liệu | Phụ thuộc | GDD |
| --- | --- | --- | --- | --- | --- |
| `EventBus`, `EventKeys` | Giữ | Pub/sub | Bảng handler | — | — |
| `ObjectPooling`, `AudioPooling` | Giữ | Pool | — | — | — |
| `SpawnMap` | Mở rộng | Instantiate map; đọc `MapDefinition` trên prefab (Map ID, điểm xuất phát, Boss Pool) | Map hiện tại | `MapDefinition` | `MAP-1`, `FLW-1` |
| `MapDefinition` (dự kiến, trên map prefab) | Mới | Map ID khi có asset; hiện Map ID lấy theo thứ tự map (`RunController`). Boss Pool theo map nằm trong `BossCatalog.GetPool(mapId)` (2026-12-08), không chờ `MapDefinition`. Spawn Puddle, Boss Gate không khai báo ở đây (6-SPAWN) | Định nghĩa map | — | `MAP` |
| `MapRuntime`, `NavGrid`, `PlaceholderObstacleLayout`, `FlowFieldSteering`, `ObstaclePhasing`, `Obstacle` (mới, có code) | Mới | Biên map, vật cản, flow field, spawn hợp lệ (`TryGetValidSpawn` báo được không hợp lệ), quái xuyên vật cản. Có code (07b bước 3): ô sông R1 tính lúc `Setup` từ `riverWidth` truyền qua `Create`, `TryGetRiverSpawn` (ô sông trong camera, tự do, tới được, ≤ khoảng cách tối đa; chọn kiểu reservoir, không cấp phát), lề placeholder = bề rộng sông. Có code (bước 6): danh sách `BossGates` hợp lệ. Dự kiến: `SpawnPuddle` | Lưới của lượt | `PlayerController` tạo `MapRuntime` ở `Start` trên gốc map | `MAP`, `NAV`, `SPW-5` |
| `BossGate` (có code); `SpawnPuddle` (dự kiến) | Mới | Component marker rỗng đặt tay trên map prefab, giống `Obstacle` | — | — | `SPW-5`, `SPW-7` |
| `PlayerStats` (mới) | Mới | Stat player trong lượt: giá trị gốc (lấy từ prefab) + modifier; HP Regen | `StatModifiers` của player | `StatFormula` | `PLY-5`, `PLY-6`, `TOM` |
| `PlayerController` | Mở rộng | Di chuyển, dash theo stat; va chạm vật cản bằng Rigidbody2D | Trạng thái dash | `PlayerStats` | `PLY-1`, `NAV-1` |
| `PlayerDamageReceiver` | Mở rộng | HP, chết, hồi máu, regen | HP hiện tại | `PlayerStats` | `PLY-3..5` |
| `GunBase` → `Pistol`, `Rifle` | Refactor | Hai dạng của Main Weapon; sát thương, nhịp, số viên từ stat vũ khí đã tính | — (đọc `WeaponRuntime` của Main Weapon) | `BuildState` | `WPN-1..5` |
| `SwitchWeapon` | Thu gọn (Batch 06) | Chỉ bật object Water Gun lúc bắt đầu; không còn đếm sao, không đổi sang Rifle (object Rifle còn trong prefab, luôn tắt) | — | — | `WPN-2` |
| `StarPowerController` (có code) | Mới | Đếm sao, kích hoạt, thời gian, refresh, trạng thái Powered (5-POWER) | Sao, thời gian còn | `ProgressionConfig`, `PlayerBuild` | `STP`, `ITM-3` |
| `WeaponDefinition` (SO, mới) | Mới | ID, tên, loại (Main/Sub), stat gốc, thuộc tính nâng cấp hợp lệ + mức tăng (B33), tương tác vật cản, prefab hành vi | — | — | `WPN-6..8` |
| `WeaponRuntime` (mới) | Mới | Cấp, số lần tăng mỗi thuộc tính, stat đã tính (gồm Tome, Star Power) | Cấp vũ khí | `WeaponDefinition`, `PlayerStats` | `WPN-7`, `TOM-3` |
| `SubWeaponBehaviour` → `Boomerang`, `Fireball`, `MagicAura`, ... (mới) | Mới | Tự đánh theo nhịp; chờ khi không có mục tiêu | — | `EnemyRegistry`, `ObjectPooling` | `WPN-6`, W01–W06 |
| `TomeDefinition` (SO, mới) | Mới | ID, tên, `StatType`, kiểu cộng (thẳng / %), mức mỗi cấp (B34) | — | — | `TOM` |
| `BuildState` (mới) | Mới | Ô build, nhận / nâng, snapshot Final Build | Build của lượt | Definitions | `BLD`, `RUN-3` |
| `UpgradePool` (có code) | Mới | Sinh thẻ theo `LVL-5`, lọc ô đầy, không trùng (5-UPGRADE) | — | `BuildState`, `WeaponCatalog`, `TomeCatalog` | `LVL-4`, `LVL-5` |
| `LevelUpController` (có code) | Mới | Dừng game, hàng đợi lên cấp, áp lựa chọn, chống chọn hai lần; phím thử F10 cộng 500 EXP (Editor, Development Build) | Thẻ đang hiện, số cấp chờ | `UpgradePool`, `PlayerBuild`, `UIStateMain`, `RunController` | `LVL-2`, `LVL-6` |
| `PlayerLevel` | Mở rộng | EXP × EXP Modifier, lên nhiều cấp | Cấp, EXP | `PlayerStats`, `LevelUpController` | `LVL-1` |
| `LevelPopUp`, `UpgradeOption` (có code); `PopUpManager`, `UpgradeStats` (không dùng) | Thay | `LevelPopUp` nghe `k_LevelUpShown`, hiện tối đa 3 nút chữ từ `UpgradeChoice`, ẩn nút thừa, gửi `Choose(i)`; placeholder tới khi có UI Design | — | `LevelUpController` | `LVL-2` |
| `DamageReceiverControl` → Common / Boss / Player | Mở rộng | Nhận sát thương, knockback, chết một lần; báo kill | HP | `EnemyRegistry`, `RunStats` | `CMB` |
| `EnemyController` → `Zombie`, `ZombieHard`, `ZombieBoss` | Refactor | Di chuyển (hướng do `FlowFieldSteering` đè ở `LateUpdate`, 6-NAV), knockback, sát thương chạm, Emerging (6-EMERGE) | — | `NavGrid` | `ENM`, `NAV-2`, `SPW-6` |
| `EnemyRegistry` (mới) | Mới | Danh sách quái active; tìm gần nhất | — | — | `WPN-6` |
| `NavGrid` (flow field, có code) | Mới | Lưới, BFS từ player, hướng mỗi ô | Lưới hướng | `MapRuntime` | `NAV-2`, `NAV-3` |
| `BossDefinition` (SO, mới), `BossController` | Mới / Refactor `ZombieBoss` | Stat, skill set, chọn skill, cooldown, telegraph, event spawn / chết; Warning / Emerging tại Boss Gate (6-BOSSGATE) | HP boss | `BossDefinition` | `BOS`, `SPW-7` |
| `SpawnerControl`, `SpawnerModifier`, `SpawnerStats`, ... | Mở rộng | Wave baseline; spawn hợp lệ (ngoài vật cản); boss từ Boss Pool. Có code (07b bước 2–3): giới hạn quái trước, chọn nguồn theo trọng số, Off-camera thử từng cạnh camera (cạnh lệch 0,5 unit ngoài khung) rồi hoãn lượt; River. Có code (bước 6): hàng đợi boss theo cổng, Warning → Emerging, fallback Off-camera (6-BOSSGATE). Dự kiến: Puddle (bước 5) | Wave, giới hạn, hàng đợi boss | `MapRuntime`, `SpawnConfig` | `SPW` |
| `ZombieDrop`, `LittleStar`, `Heal`, `Magnet`, `Collector` | Mở rộng | Rơi, hút (tầm theo stat Magnet), nhặt | — | `PlayerStats`, `StarPowerController` | `ITM` |
| `RunController` (mới) | Mới | Vòng đời lượt: tạo `BuildState`, `RunStats`; reset theo `FLW-4`; chụp `RunResult` khi chết | Lượt hiện tại | Mọi hệ thống lượt | `FLW-3`, `FLW-4` |
| `RunStats` (mới) | Mới | Thời gian sống (chỉ khi gameplay chạy), kill, cấp | Thống kê lượt | — | `RUN` |
| `LeaderboardService` + `ILeaderboardRepository` (mới) | Mới | Gửi, Gửi lại (cùng `run_id`), tải top 10, trạng thái | Trạng thái gửi | `UnityWebRequest` | `LDB` |
| `UIStateMain`, menu, `UIManager` | Giữ (UI Agent sở hữu) | Flow UI, HUD | State UI | Contract | `FLW`, UI chức năng |
| `AudioManager`, `MusicManager`, `FXManager` | Giữ | Âm thanh, FX | — | — | — |
| Quality (dự kiến, Batch 12) | Mới | Giữ, lưu, áp Quality; chuẩn bị backend trước khi Resume (7-QUALITY) | Quality hiện tại | PlayerPrefs, `UIStateMain` | D17 |
| Lớp view animation (dự kiến, Batch 11) | Mới | Trung gian gameplay → animation; bản Spine runtime, bản baked Sprite; as-built `Animator` tới khi pilot (6-ANIM-BACKEND) | Trạng thái animation | — | — |
| Animation LOD, culling (dự kiến, Batch 12) | Mới | Đếm visible Common Monster, region, transition có budget; culling (6-ANIM-LOD, 6-CULL) | Mức LOD mỗi quái | Lớp view, camera | — |

## 4. Game flow và vòng đời
- Một scene. Singleton dịch vụ (`EventBus`, `ObjectPooling`, `AudioPooling`, `AudioManager`, `UIStateMain`) sống suốt game (`DefaultExecutionOrder` -10000 → -990).
- Bắt đầu lượt (Start, Retry): `SpawnMap` Instantiate map → `k_ResetMap` → `RunController` tạo `BuildState` mới (Main Weapon cấp 1), `RunStats` mới, `run_id` mới; `PlayerStats` xóa modifier; `StarPowerController` về 0; `MapRuntime` dựng `NavGrid` (Batch 07b: thêm ô sông, kiểm tra vũng và cổng).
- Đổi Quality (7-QUALITY): ở Main Menu áp ngay; ở Pause → Settings thì chuẩn bị backend, `Time.timeScale` vẫn 0, xong mới cho Resume.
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
| `MapDefinition` (component trên map prefab); `SpawnPuddle`, `BossGate` (marker, dự kiến) | `MapRuntime` (ô sông, cổng / vũng hợp lệ) | — |
| `BossDefinition` | `BossController` | — |
| `SpawnConfig`, `ProgressionConfig`: asset trong `Assets/Resources/Config/` (tạo bằng `ConfigAssetBuilder`, không ghi đè số đã chỉnh), nạp qua `Default` khi Inspector không gán (2026-12-09) | `SpawnerStats`, `PlayerLevel`, `StarPowerController` | — |
| Prefab player (stat gốc B01–B05), quái, đạn | `PlayerStats` lấy stat gốc từ prefab | — |
| — | `RunStats`, `RunResult` | Supabase `scores` (mục 5a) |
| — | — | PlayerPrefs `Master`, `Music`, `SFX`, `PlayerName`; dự kiến `GraphicsQuality` (7-QUALITY) |

`StatType` (số được lưu trong asset, không đánh số lại): Damage, AttackSpeed, ProjectileCount, Knockback, Area, ProjectileSpeed, MaxHp, HpRegen, MoveSpeed, DashCooldown, MagnetRange, ExpGain, TravelDistance, TickRate, Duration.

Nơi đặt tham số Balancing (cập nhật khi code chuyển):

| B | Nơi đặt hiện tại |
| --- | --- |
| B01–B04 | `PlayerController`: `_playerSpeed`, `_dashBoost`, `_dashTime`, `_dashCoolDown` (map prefab); `PlayerStats` đọc làm giá trị gốc |
| B05 | `PlayerDamageReceiver._maxHp` (map prefab) |
| B06, B08 | `WeaponStats` (`Pistol.asset`, `Rifle.asset`); `BulletBase._lifeTime` |
| B07, B29 | `ProgressionConfig` (`StarPowerSeconds` 5 s, `StarsPerPower` 20) |
| B09 | `EnemyController._contactDamageInterval` (mặc định 1 s, giá trị thử; prefab chưa ghi đè) |
| B10 | `EnemyController._enemyAtkRange` (prefab, lưu bình phương khoảng cách: 0,5 ≈ 0,71 unit) |
| B11–B14 | Như v1.0 (prefab quái, `ZombieBoss`) |
| B15 | `BossDefinition` (`BossCatalog`): EXP, số sao của boss. Boss prototype có ID `BOSS_PROTO` (`BossCatalog.k_PrototypeBossId`, GDD P55). `ProgressionConfig.ExpPerMiniBossKill` không còn dùng |
| B23, B24, B26, B27 | `ProgressionConfig` |
| B16–B22 | `SpawnConfig` |
| B25 | Bỏ; code nâng cấp cũ đã gỡ ở Batch 05 |
| B28 | Collider `Magnet` (prefab) nhân hệ số Magnet Range; tốc độ hút `3f` trong `LittleStar` |
| B32 | `PlayerStats._baseHpRegen` (mặc định 0) |
| B33, B35–B38, B43 | `WeaponDefinition` (chưa có asset) |
| B54 | `WeaponCatalog` W05: Damage 25, nhịp 2 s, `WithTargetRange(4)`, `WithImpactDelay(0.2)` (Wind-up), số tay 1; Powered +2 tay, Damage +50% (`PoweredModifiers`), gôm to × 1,5 (`PoweredVisualScale`) — giá trị thử |
| B55 | `WeaponCatalog` W06: Damage 30, nhịp 3 s, Area 1,5, `WithTargetRange(5)`, Projectile Speed gốc 1 (bay 0,8 s, hằng `k_BaseFlightSeconds`), 1 bóng, Knockback 3 (lực chưa chốt); Powered Damage +50%, Area +50%, bóng to × 1,5 — giá trị thử |
| B34 | `TomeDefinition` (chưa có asset) |
| B39 | `WeaponDefinition.PoweredModifiers`, `PoweredVisualScale` (trong `WeaponCatalog`) |
| B40 | `PlaceholderObstacleLayout` (Jungle 12%, Desert 7%, Dungeon 25%) tới khi map prefab có vật cản thật |
| B41 | `SpawnerControl` (`k_PhasingStartWave`, `k_PhasingChance`): chọn archetype trước; từ wave 5, 10% lượt spawn là Phasing, luôn dùng prefab Normal (index 0); phần còn lại Normal / Heavy theo B17 (thử) |
| B42 | `KnockbackReceiver` (boss 0,7) |
| B48–B52 | `SpawnConfig` (Batch 07b bước 2–3, có code): `OffCameraWeight` / `RiverWeight` / `PuddleWeight` 30 / 35 / 35; `MaxSpawnDistance` 9 unit; `OffCameraAttempts` 4 (tham số kỹ thuật, không phải B); `EmergingSeconds` 0,5 s (B51, bước 4). Tốc độ bò = tốc độ quái (không có tham số riêng). `BossWarningSeconds` 2 s, `BossEmergingSeconds` 1 s (B52, bước 6). Dự kiến: lề camera 2 và khoảng tối thiểu 3 cho Puddle (bước 5) |
| B53 | `PlayerController._offScreenDistance` (map prefab, 2,5 unit), truyền vào `MapRuntime` |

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
- Stat cuối: `(gốc + tổng Flat) × (1 + tổng %)`. Modifier của vũ khí = nâng cấp riêng của vũ khí + Sticker của player cho stat tương thích. Tương thích theo bảng GDD `TOM-6`, khai báo tường minh ở `WeaponDefinition.WithStickers`; stat mang tên khác đi qua `StatAlias` (`WithStickerAliases`: W03 AttackSpeed → TickRate, W04 Area → ChainRange và ProjectileCount → ChainCount, W05 Area → TargetRange). `WeaponDefinition.TryGetStickerSource` trả về đúng một nguồn cho mỗi stat của vũ khí; Sticker đã đi qua alias thì không áp thêm lên stat cùng tên, nên không cộng hai lần. Star Power nhân sau cùng (hệ số B39, P18 còn Pending; hiện 1).
- Nhịp tấn công: `nhịp gốc / (1 + tổng % Attack Speed)`. Nhịp ngắn hơn một frame: 5-TICK.
- Dash Cooldown: `gốc / (1 + tổng %)`, tính từ lúc dash kết thúc, không sàn, không âm.
- Max HP tăng: `hp += maxMới − maxCũ`, kẹp ở `maxMới` (GDD `PLY-7`). Max HP giảm (chưa có nguồn): chỉ kẹp.
- Knockback (GDD `CMB-3`, chốt tạm R2.10): `lực = gốc × (1 + tổng %) × (1 − kháng)`. Quái thường: khóa di chuyển, vận tốc 4 unit/s × lực trong 0,15 s. Boss: kháng mặc định 0,7 (B42), cộng độ dời vào vị trí, không đụng `MovementLocked`; boss đang dùng skill không bị đẩy (P42 Provisional).
- Projectile Count (GDD `TOM-7`): `số = gốc + nâng cấp + Sticker + Flat Powered`, đều số nguyên (`WeaponRuntime.GetCount`, sàn số nguyên ở `StatFormula.ProjectileCount`); không có trần. Main Weapon bắn lần lượt cùng hướng (5-BURST). Splash Boomerang, Eraser: mọi viên của lượt bay cùng lúc về một địch gần nhất (`EnemyRegistry.FindNearest`, GDD R17); hàm lấy N địch gần nhất đã gỡ. Erasing Hand: số tay; Water Balloon: số bóng mỗi lượt.
- Water Zone knockback (GDD R17): mỗi nhịp sát thương gọi `WeaponHit.DealArea` với lực 0 và lấy danh sách địch trúng, rồi đẩy địch nào đã hết cooldown (`WeaponDefinition.KnockbackCooldown`, thử 0,5 s, B57); mốc cooldown giữ trong `Dictionary` theo địch ở `MagicAuraWeapon` (scaled time), không theo Attack Speed.
- Targeting (GDD `WPN-6`, R17): `EnemyRegistry` chỉ xét khoảng cách, không đọc camera hay LOD; vật cản và Ink River theo ma trận `WPN-8` (đã đúng trong code: chỉ đạn Water Gun và cục tẩy W02 va `Obstacle`; sông không có collider chặn đạn).
- Lightning: số lần truyền = Chain Count; mục tiêu đầu là địch gần player nhất trong Targeting Range, mục tiêu kế là địch chưa trúng gần địch vừa trúng nhất trong Chain Range, hết thì dừng (GDD R17). Địch chỉ hợp lệ khi đoạn thẳng tới nó nằm trong vật cản không quá `WeaponDefinition.MaxWallThickness` (thử 1 unit, B58; GDD R18): `ObstacleSight.ThicknessBetween` cộng chiều dài trong từng collider `Obstacle` bằng hai `Physics2D.Linecast` (xuôi, ngược) với buffer dựng sẵn; ứng viên thử theo thứ tự gần trước nên thường chỉ một hai lần đo.
- Splash Boomerang (GDD R18): lượt đi chạm trigger `Obstacle` thì chuyển sang lượt về ngay; lượt về chạm `Obstacle` thì tắt (trả về pool). Các khối tường chạm trong cùng bước vật lý với lần dội (`Time.fixedTime`) được coi là cùng một bức tường, không làm boomerang tắt ngay lúc dội.
- Erasing Hand (GDD R14): Targeting Range = stat `TargetRange` (gốc từ `WeaponDefinition.TargetRange`), Sticker T05 Area cộng vào nó qua alias Area → TargetRange; số tay = `min(Projectile Count, số địch trong tầm)`, chọn ngẫu nhiên không trùng; sát thương một lần sau `ImpactDelay`, knockback 0.
- Water Balloon (GDD R16): Explosion Radius = Area; Targeting Range lấy từ `WeaponDefinition.TargetRange`, không qua Area; thời gian bay = 0,8 s / `Get(ProjectileSpeed)` (gốc 1). Chọn điểm rơi trong `WaterBalloonWeapon`, không thêm hệ thống clustering: `EnemyRegistry.CollectInRange(Hero, Targeting Range + Radius)`, mỗi quái trong Targeting Range là ứng viên, đếm quái trong Radius quanh nó; bóng sau bỏ ứng viên cách điểm đã chọn < 2 × Radius; không còn ứng viên thì ném trùng cụm đông nhất (WS08). Bóng (`WaterBalloon`) giữ Damage, Radius, Knockback, thời gian bay lúc ném; chạm đất gọi `WeaponHit.DealArea`. `FuseDuration`, `ExplosionCount` còn trong `StatType` (giá trị lưu số, không đánh số lại) nhưng không vũ khí nào dùng.
- Chi phí chọn điểm rơi: O(m × n) mỗi bóng, m = quái trong Targeting Range, n = quái trong Targeting Range + Radius, mỗi Attack Interval (3 s gốc) một lần. Ước tính: 300 quái phân bố đều trên map, vòng 6,5 unit chứa vài chục quái → vài nghìn phép so khoảng cách mỗi lượt; trường hợp xấu cả 300 quái dồn trong tầm: 90.000 phép so × số bóng mỗi lượt, cỡ dưới 1 ms trên máy dev (ước tính, chưa đo). Khi số đo vượt ngân sách: giới hạn số ứng viên hoặc dùng spatial hash của 6-QUERY, báo user trước.
- HP Regen (`PLY-5`): mỗi frame `hp = min(hp + regen × dt, max)`; thông báo HUD tối đa 10 lần/giây.
- EXP (`LVL-1`, `LVL-6`): `exp += gain × ExpGain`; lặp `while (exp >= maxExp) { exp -= maxExp; maxExp *= hệ số; cấp chờ++ }`.
- Sát thương chạm (`CMB-2`, có code từ 2026-12-06): mỗi quái kiểm tra trong `Update` (sau di chuyển); khoảng cách tâm quái – tâm player trong tầm đánh B10 (cùng vùng quái dừng; field lưu bình phương nên so `sqrMagnitude` với field, tương đương khoảng cách thật ≈ 0,71 unit) và đã hết hồi nhịp riêng của quái thì gây sát thương ngẫu nhiên trong khoảng B11, đặt hồi nhịp B09. Đòn đầu khi vào tầm đánh đánh ngay nếu hết hồi; ra rồi vào lại tầm trong lúc còn hồi thì phải chờ. Theo `Time.time` (scaled), dừng khi Pause / popup. Trigger collider không còn gây sát thương. Bất tử khi dash vẫn chặn ở `PlayerDamageReceiver`. Sát thương đạn, HP sau sát thương, nhịp spawn: như v1.0.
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
| Dung lượng build | ≤ ~50 MB nén | Provisional; lần 1 ≈ 31 MB (đạt, `docs/performance/webgl-build.md`) | Build Report |
| Gửi kết quả / tải top 10 | ≤ 2 s p95 | Provisional | Network tab |
| Animation Common Monster (gồm LOD evaluation, transition) | ≤ 3 ms p95 | Provisional | High, 300 Common Monster, build WebGL Release |

Benchmark animation (Batch 12, kết quả ghi ở `docs/performance/animation-lod.md`, tạo khi có số đo đầu tiên): 5 chế độ Sprite Only, Full Spine, Culling, Reduced Update, Hybrid × 6 mức 25 / 50 / 100 / 150 / 200 / 300 Common Monster. Ngưỡng ở 6-ANIM-LOD chỉnh theo kết quả này.

## 8. Rủi ro kỹ thuật
| Rủi ro | Ảnh hưởng | Cách kiểm chứng sớm / đề xuất |
| --- | --- | --- |
| Tăng trưởng không giới hạn (`BLD-4`): Projectile Count, Attack Speed lớn | Số projectile và lần đánh mỗi giây tăng không trần → vượt 300 entity, frame time | Đo ở cấp cao; nếu vượt, đề xuất user (không tự thêm trần): gộp projectile, giới hạn kỹ thuật số projectile active rồi tăng sát thương bù |
| Movement Speed, Projectile Speed lớn | Xuyên vật cản / xuyên địch giữa hai bước physics | Rigidbody2D player và projectile dùng Continuous collision; projectile nhanh dùng raycast theo bước |
| Dash Cooldown tiệm cận 0 (GDD P25, user chấp nhận tạm) | Bất tử gần liên tục ở cấp T10 cao | Theo dõi khi playtest |
| Projectile Count và Attack Speed cao (Main Weapon, Boomerang, Fireball, Water Balloon) | Số projectile active tăng theo tích hai stat; mỗi viên một Rigidbody2D trigger | Đo ở cấp cao; báo user trước khi gộp hay giới hạn |
| Tay Erasing Hand, bóng nước, đạn là object gốc trong pool (không làm con Player) | Rò object khi hết lượt | Tay tự tắt khi mục tiêu tắt hoặc chết (quái bị tắt khi reset map); kiểm tra `_owner == null` (projectile, bóng nước); test Retry |
| Quái chết rồi được lấy lại từ pool trong lúc tay Erasing Hand còn Wind-up (0,2 s) | Tay gây sát thương lên quái mới | Hiếm (cùng object phải chết và được spawn lại trong 0,2 s); chấp nhận, theo dõi khi playtest |
| Nhịp đánh ngắn hơn 1/(8 × FPS) | Tốc đánh thực bị giới hạn kỹ thuật (5-TICK) | Log cảnh báo một lần khi chạm giới hạn; báo user nếu playtest chạm tới |
| Flow field trên map lớn | Tính lại tốn CPU | Lưới thô (0,5–1 unit/ô), tính lại theo chu kỳ; đo marker |
| Knockback đẩy quái vào vật cản / ra khỏi lưới | Quái kẹt | Knockback qua Rigidbody2D (physics chặn vật cản); hết knockback quay lại đọc flow field |
| `EnemyRegistry` duyệt tuyến tính | O(N) mỗi lần tìm | N ≤ 300, vài lần/giây: chấp nhận; đo trước khi đổi |
| `PlayerLevel` singleton trong map prefab; Retry tạo map mới cùng frame với `Destroy` map cũ | Trước 2026-12-07: `PlayerLevel` mới tự hủy, lượt sau Retry không lên cấp được | Đã sửa: bản mới nhất thắng, bản cũ tự xóa tham chiếu ở `OnDestroy`; smoke test kiểm Retry |
| (Đã sửa 2026-12-09) `EnemyHpBar` Notify tới mọi thanh máu mỗi phát trúng | O(N) × số phát | `EnemyHPBarSpawner` gắn thanh vào `DamageReceiverControl.BindHpBar` lúc spawn; trúng đòn gọi thẳng `HpBar.EnemyHpBar`, không Notify. `HpBar` vẫn đăng ký `k_EnemyHpBar` nhưng không ai gửi (file UI, để UI Agent gỡ) |
| (Đã sửa 2026-12-09) `AudioManager.GetSound` tạo coroutine mỗi phát | GC Alloc trên hot path | Danh sách nguồn đang phát, `Update` trả về pool khi xong; nhạc nền: hết bài thì rút bài kế trong cùng nhóm (`LoopMusic` cũ không phát) |
| Payload EventBus `object[]` | Cấp phát mỗi Notify có tham số | Không Notify mỗi frame; UI đọc property |
| Đăng ký event của object trong map prefab | Rò rỉ / gọi trùng sau Retry | Mọi `Sub` trong map có `Unsub` đối xứng; test Retry 5 lần |
| Zombie không có trần (P05) | Vượt Profile | Đếm entity wave muộn |
| WebGL single-thread, GC chậm | Gai frame | Build WebGL sớm |
| `Esc` trên trình duyệt (P15), audio cần tương tác đầu | Không tạm dừng / không nhạc | Thử trên itch.io |
| Khóa anon public, RLS sai | Sửa / xóa bảng | Thử `PATCH`/`DELETE` bằng anon |
| Supabase free tier tạm dừng | Lỗi tải | UI báo lỗi (`LDB-6`) |
| Hai agent cùng sửa file | Ghi đè | Phân quyền file mục 9 |
| Spawn trong tầm camera (River, Puddle; `SPW-5`, `SPW-6`) | Quái xuất hiện sát player, chết không tránh được | Emerging không gây sát thương (B51); Puddle có khoảng tối thiểu (B49); River không có khoảng an toàn: theo dõi khi playtest sát biên |
| Ink River là dải ô trong `NavGrid` (R1) | Quái kẹt ở mép sông; vật cản chặn sông | Flow field phủ ô sông; lề placeholder = bề rộng sông; map thiết kế tay không đặt vật cản trong sông. Hình sông là lớp hiển thị riêng, không quyết định va chạm |
| Hàng đợi boss khi ít cổng (P46) | `MaxMiniBoss` nhân đôi mỗi đợt (1, 2, 4, 8...), boss dư chờ lâu, wave muộn tồn đọng | Theo dõi độ dài hàng đợi khi playtest wave 30+; báo user nếu cần đổi B21 |
| Spine license / version (6-ANIM-BACKEND) | Không dùng được runtime trong build phát hành; không tương thích Unity 6000.3 hay WebGL | Giải quyết trước pilot; pilot WebGL Hero + 1 Common Monster |
| Đổi backend animation (LOD, Quality) | Giật pose, phát lại event, gai frame khi nhiều quái đổi cùng lúc | Đồng bộ state và thời gian; tối đa 10 transition / frame; hysteresis; animation event không mang logic |
| Chuẩn bị backend khi Resume sau đổi Quality | Chờ lâu hoặc gai frame lúc Resume | Đo thời gian chuẩn bị ở 300 quái; UI hiện trạng thái đang chuẩn bị |
| UI tween khi `Time.timeScale = 0` (UI-Design mục 7) | Modal đứng hình | Tween UI dùng unscaled time; chưa có thư viện tween (UI-Design U08) |
| Spine cho Hero, Boss, Common Monster (6-ANIM-BACKEND) | Thêm runtime, kích thước build WebGL, batching | Pilot WebGL trước khi sản xuất hàng loạt; benchmark mục 7 |

## 9. Phân quyền file giữa các agent
| Vùng | Chủ | Ghi chú |
| --- | --- | --- |
| `Assets/00Script/UI/**`, `UIStateMain`, scene `NewScene.unity` (phần Canvas), asset UI/Art, font | UI Agent | Gameplay Agent không sửa; cần hook thì ghi vào `docs/UI-Contract.md` |
| 17 file từng do UI Agent sửa dở: `SwitchWeapon.cs`, `StarText.cs`, `MusicManager.cs`, `SpawnMap.cs`, `EnemyController.cs`, `LittleStar.cs`, `SpawnerStats.cs`, `ProgressionConfig.cs`, `EventKeys.cs`, `CrossHairController.cs`, `UIManager.cs`, `UIStateMain.cs`, `MainMenu.cs`, `Start01.cs`, `Paused.cs`, `Settings01.cs`, `GameOver.cs` | Gameplay Agent (user giao 2026-12-06: các file này là logic) | Gameplay tiếp quản và commit phần sửa dở. Phần còn lại của `UI/**` (view, prefab UI) giữ như dòng trên. Session UI (ChatGPT) chỉ làm thiết kế |
| `Assets/00Script/Stats/**`, `Build/**`, `Weapon/Sub/**`, `Navigation/**`, `Run/**`, `Leaderboard/**`, `Boss/**` (mới); lớp view animation, LOD, Quality (dự kiến, Batch 11–12) | Gameplay Agent | Màn Settings hiển thị Quality là của UI Agent theo contract |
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
| 05 | `UpgradePool`, `LevelUpController`, popup placeholder (code xong 2026-12-06) | 04; user cho phép sửa `UI/LevelPopUp/*` | Nhiều cấp một lần; không thẻ trùng |
| 06 | `StarPowerController` thay `SwitchWeapon` (bỏ Rifle, R2.10); nền Powered theo vũ khí đã có (code xong 2026-12-06) | 03 | Refresh khi Powered |
| 07a | `MapRuntime`, `NavGrid` flow field, vật cản (component `Obstacle`, không layer riêng), placeholder layout, quái xuyên vật cản, spawn kẹp trong map (đã commit `383aeac`) | 02 | Không kẹt trên map thử; marker flow field |
| 07b | Hybrid Spawning theo v3: (2) giới hạn quái trước, Off-camera kiểm tra lại, thử lại, hoãn lượt; (3) ô sông R1, nguồn River, lề placeholder (2 và 3 code xong 2026-12-06); (4) code xong 2026-12-06; (6) code xong 2026-12-06; (4) Emerging quái thường + boss; (5) `SpawnPuddle`, nguồn Puddle trên map thử; (6) `BossGate`, hàng đợi, Warning, event. Mỗi bước một commit | 07a; bước 4 và 6 sửa `EnemyController` (đã thuộc Gameplay); bước 5 cần vũng trên map thử | (2) đứng góc map: không quái nào hiện trong camera, số quái đúng giới hạn; (3) quái hiện trong sông, tự lên bờ, bắn chết được trong sông; (4) quái đứng yên 0,5 s, không gây sát thương, chạm lúc hết thì bị đánh một lần, knockback vẫn đẩy; (5) tỉ lệ nguồn xấp xỉ 30/35/35; (6) wave 10, 20: Warning 2 s → Emerging 1 s → Active, boss dư chờ cổng, đổi wave giữa Warning không mất boss, Retry giữa Warning không lỗi, map không có cổng chạy fallback |
| 07c | Map production: biên sông, Spawn Puddle, Boss Gate trên Jungle, Desert (Art / Map) | Asset | Lặp ca 07b trên hai map; Profiler không GC mỗi lượt spawn |
| 08 | `BossDefinition`, `BossRegistry` (đã commit `04ad756`); Boss Pool theo map (code xong 2026-12-08); skill set mới | 07a; catalog chờ P30 | Đợt boss wave 10 |
| 09 | `RunController`, `RunStats`, `RunResult`, `LeaderboardService`, Supabase / Mock repo | 04 | Mock: gửi, lỗi, Gửi lại không trùng, Rejected |
| 10 | Tích hợp UI, smoke test, Retry, đo WebGL | Tất cả | Mục 7 |
| 11 | Spine pilot: Hero + một Common Monster, lớp view animation, bake Sprite từ cùng rig | Spine license / version; asset pilot (UI & Art) | Chạy trên WebGL; gameplay không đổi khi đổi backend |
| 12 | Quality Low / High, culling, Hybrid LOD; benchmark 5 chế độ × 6 mức (mục 7) | 11; build WebGL; màn Settings (UI) | Animation ≤ 3 ms p95 ở 300 quái, High (Provisional); Warning / Emerging đúng giờ ở mọi chế độ |

Không có EditMode / PlayMode test của Test Framework: project không có asmdef nên test không tham chiếu được `Assembly-CSharp` (Decision Log). Logic thuần (`StatFormula`, `UpgradePool`, `BuildState`) viết tách khỏi MonoBehaviour để thêm test khi có asmdef.

Smoke test tự động (có từ 2026-12-07): `Assets/Editor/SmokeTest.cs`, chạy khi Editor đã đóng: `Unity -batchmode -projectPath <project> -executeMethod SmokeTest.Run -logFile <log> [-smokeTestResult <file>]`. Mở `NewScene`, vào Play Mode, chơi một lượt Jungle bằng lời gọi code (không giả lập phím): bắt đầu lượt, hàng đợi lên cấp, Pause / Settings, Star Power, sát thương chạm, nguồn spawn và Emerging, Boss Gate, chết và Retry; ghi PASS / FAIL từng bước, thoát mã 0 khi đạt hết. Chỉ kiểm logic, không kiểm hình ảnh hay cảm giác điều khiển. Chạy lại sau mỗi batch đụng tới các luồng này.

## 11. Decision Log
| Ngày | Quyết định | Khác base ở đâu (ID) | Lý do | Xem lại khi |
| --- | --- | --- | --- | --- |
| 2026-12-04 | Giữ `EventBus` string-key, gom tên key vào `EventKeys` | `ARCH-COMMS` | Code as-built dựa vào nó | Khi profiler chỉ ra cấp phát `object[]` |
| 2026-12-04 | Pooling tự viết | `PERF-POOLING` | As-built, đủ dùng | Khi duyệt list tuyến tính tốn ở pool lớn |
| 2026-12-04 | Một scene, map là prefab Instantiate / Destroy | `ARCH-BOOTSTRAP` | Game nhỏ | Khi Instantiate vượt ngân sách "Bắt đầu lượt" |
| 2026-12-04 | Không asmdef, không DI, singleton cho dịch vụ | `ARCH-RULES` | Team 1 người | Khi cần EditMode test cho `StatFormula`, `UpgradePool` (v2.0 làm việc này đáng giá hơn) |
| 2026-12-04 | Input Manager cũ | `ARCH-INPUT` | As-built | Khi cần rebind |
| 2026-12-04 | Tuning trong `SpawnConfig`, `ProgressionConfig`, có `Default` | `ARCH-DATA` | Chỉnh không sửa code | Khi gán asset thật |
| 2026-12-09 | `SpawnConfig`, `ProgressionConfig` là asset trong `Resources/Config`, `Default` nạp asset này (ngoại lệ `PERF-NO-RESOURCES` thứ hai, cùng lý do `CombatPrefabLibrary`) thay vì gán vào scene / 4 map prefab | `ARCH-DATA`, `PERF-NO-RESOURCES` | `LeaderboardRules` cũng đọc `SpawnConfig.Default`: một nguồn số cho mọi nơi đọc; không sửa scene đang có thay đổi của session UI; 2 asset nhỏ nạp một lần | Khi chuyển sang Addressables hoặc cần config riêng theo map |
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
| 2026-12-04 | Bỏ Pistol → Rifle (GDD R2.10): Main Weapon luôn là Pistol, Powered chỉ phóng to và cường hóa qua `PoweredModifiers` | — | User đổi luật; giữ một `WeaponRuntime` | Batch 06 đã ngừng dùng Rifle; class `Rifle`, `Rifle.asset` và object Rifle trong 4 map prefab còn lại, user xóa trong Inspector rồi mới xóa code |
| 2026-12-04 | Cường hóa Star Power là cờ trên `WeaponRuntime`, modifier tính lúc đọc | `ARCH-DATA` | Áp / gỡ đúng một lần, refresh không cộng dồn, không tạo runtime mới | Khi Powered cần trạng thái phức tạp hơn modifier |
| 2026-12-04 | (Đã thay 2026-12-08: W05 Orbiting Blade bị gỡ, thay bằng Erasing Hand) Lưỡi Orbiting Blade có Rigidbody2D kinematic riêng | — | — | — |
| 2026-12-04 | Đổi tên game JUST SURVIVE! → INK PANIC! (GDD R3) chỉ ở tên hiển thị và tài liệu; không đổi repo, productName, class, namespace, Map ID, Item ID, save key (`PlayerName`), leaderboard namespace (`map_id`) | — | Đổi định danh cần migration (PlayerPrefs, bảng Supabase); tên hiển thị không cần | Khi publish trên itch.io (đổi productName, tiêu đề trang cần user duyệt) |
| 2026-12-04 | Tên hiển thị vũ khí, Sticker lấy từ `DisplayName` trong catalog; ID giữ nguyên | `ARCH-DATA` | Một chỗ đổi chuỗi, không đụng logic | Khi có localization |
| 2026-12-04 | (Đã thay 2026-12-05) Ink River, Spawn Puddle khai báo trên map prefab (`MapDefinition`) | `ARCH-DATA` | — | Thay bằng các dòng R4 bên dưới |
| 2026-12-05 | Hybrid Spawning theo Partial Refactor (6-SPAWN): giữ wave, nhịp, giới hạn, pool, điều hướng; không thêm `SpawnDirector`, interface nguồn, state machine boss | `ARCH-RULES` | Code spawn hiện có đạt phần lớn yêu cầu; chỉ thiếu nguồn và Emerging (user duyệt v3) | Khi có loại nguồn spawn thứ tư |
| 2026-12-05 | Ink River R1 là dải ô trong `NavGrid`, tính từ giới hạn kẹp Hero | — | Flow field có sẵn đưa quái lên bờ; một nguồn cho bề rộng sông | Khi map thiết kế tay cần sông không theo biên chữ nhật |
| 2026-12-05 | Spawn Puddle, Boss Gate là component marker đặt tay, không có `MapDefinition` riêng | `ARCH-DATA` | Giống `Obstacle`, người làm map đặt trực tiếp | Khi cần dữ liệu riêng cho từng vũng / cổng |
| 2026-12-05 | Emerging dùng mốc `Time.time` riêng, không dùng `MovementLocked` | `ARCH-STATE` | Knockback đã dùng `MovementLocked`; tách để hai cơ chế không ghi đè nhau; độc lập animation | Khi thêm trạng thái khóa di chuyển thứ ba |
| 2026-12-05 | Hàng đợi boss theo cổng ở `SpawnerControl`, không phụ thuộc đợt boss | — | Không mất boss khi đổi wave (GDD `SPW-3`) | Khi P46 chốt khác Provisional |
| 2026-12-05 | Spawn, Emerging, combat độc lập animation backend, LOD, culling | `ARCH-COMMS` | LOD không được làm đổi gameplay; quái ngoài camera vẫn phải tới được Hero | — |
| 2026-12-05 | Common Monster authoring bằng Spine, chạy Spine runtime hoặc baked Sprite từ cùng rig; Hero, Boss luôn Spine | `PERF-*`, `ANIM-LOD` (Base Animation Draft) | Một nguồn asset, hai mức chi phí cho 300 quái trên WebGL | Sau benchmark Batch 12 |
| 2026-12-05 | Quality Low / High do người chơi chọn, không tự đổi theo FPS | — | Hành vi dễ đoán; tránh đổi backend giữa trận | Khi benchmark cho thấy máy thấp không chơi được ở mặc định |
| 2026-12-06 | Upgrade Pool đọc thuộc tính từ `WeaponDefinition.Upgrades`, không phụ thuộc cách chiến đấu của từng vũ khí; cả 6 Sub Weapon vào pool, W06 tạm chạy cơ chế cũ (Bomb); W05 đã thay bằng Erasing Hand (2026-12-08) | `ARCH-DATA` | User duyệt Batch 05: pool tách khỏi implementation chiến đấu; W05 / W06 đổi theo GDD v2.5 ở batch Weapon riêng | Khi chốt P47, P48 |
| 2026-12-08 | Hình placeholder tạo lúc chạy (`Placeholder`: `Sprite.Create`, `new Texture2D` cho Sub Weapon, vụ nổ, tia sét, vật cản của `MapRuntime`) là nợ, không còn là quyết định chấp nhận (dòng 2026-12-04 về Build) | `ARCH-UI` 7.2 (C-004) | Base v1.5: game không tạo art lúc chạy, kể cả fallback khi thiếu asset; giữ code cũ tới khi có asset để gameplay vẫn chạy | Chạm vũ khí hoặc map nào thì chuyển phần đó sang prefab + sprite tĩnh trước |
| 2026-12-06 | Chống chọn hai lần đặt ở `LevelUpController` (áp một lần mỗi lượt hiện, khóa click 0,4 s sau khi hiện), không ở view | `ARCH-UI` | UI chỉ hiển thị và gửi lựa chọn; mọi view sau này được bảo vệ như nhau | Khi popup mới có animation dài hơn 0,4 s |
| 2026-12-06 | Thẻ Tome hiện tổng mức tăng của chính Tome (ví dụ +10% → +20%), không hiện stat cuối | — | Tome áp lên nhiều vũ khí hoặc lên player; một con số chung dễ đọc, không cần biết vũ khí nào tương thích | Khi UI Design cần hiện stat cuối |
| 2026-12-06 | Sát thương chạm theo hồi nhịp riêng của từng quái, kiểm tra khoảng cách trong `Update`, không dùng `OnTriggerStay2D` | `PERF-HOTPATH` | Đúng P08 (a): không cần chồng collider; một phép so bình phương khoảng cách mỗi quái mỗi frame, không cấp phát; vào ra tầm liên tục không được đánh thêm | Khi số đo 300 quái cho thấy cần gom kiểm tra |
| 2026-12-07 | Smoke test là script Editor chạy batchmode, điều khiển game bằng lời gọi code, không dùng Test Framework | `ARCH-TEST` | Không có asmdef nên Test Framework không tham chiếu được code game; script Editor nằm trong `Assembly-CSharp-Editor` nên gọi được | Khi thêm asmdef: chuyển các bước sang PlayMode test |
| 2026-12-07 | `LevelUpController` mở popup ở `LateUpdate` khi quay lại `InGameHub`, không mở ngay trong callback đổi state | `ARCH-UI` | Nơi gọi đổi state (Resume) đặt `timeScale = 1` ngay sau khi đổi, sẽ ghi đè `timeScale = 0` của popup | Khi gom việc đặt `timeScale` về một chỗ |
| 2026-12-08 | Prefab chiến đấu tĩnh tham chiếu qua một asset `CombatPrefabLibrary` trong `Resources`, nạp một lần, có cache; prefab và thư viện do tool Editor `CombatPrefabBuilder` dựng từ sprite có sẵn | `PERF-NO-RESOURCES` (ngoại lệ: một asset nhỏ, prototype), `ARCH-ASSET-LIFECYCLE` | Vũ khí phụ được tạo lúc chạy trên Player nên không có ô Inspector để kéo prefab; luật mới cấm dựng art lúc chạy | Khi có asset `WeaponDefinition` thật mang tham chiếu prefab |
| 2026-12-08 | W05 Targeting Range là stat nâng được (`StatType.TargetRange`), Sticker Area áp vào nó qua ánh xạ trong definition, không thêm Tome mới | `ARCH-DATA` | GDD R14: T05 tăng Targeting Range của W05; các vũ khí khác vẫn đọc `TargetRange` cố định | Khi vũ khí khác cần tầm nâng được |
| 2026-12-08 | W06 chọn cụm quái ngay trong `WaterBalloonWeapon` bằng `EnemyRegistry.CollectInRange`, không thêm clustering framework | `PERF-HOTPATH`, 6-QUERY | Chạy một lần mỗi Attack Interval; O(m × n) đủ rẻ ở 300 quái (ước tính) | Khi số đo ở mật độ cao vượt ngân sách |
| 2026-12-08 | Batch B: trả nợ hình tạo lúc chạy (dòng 2026-12-08 ở trên): `Placeholder` chỉ còn phát hình nổ / tia từ prefab; projectile, vùng, vật cản lấy prefab từ `CombatPrefabLibrary`. Sprite placeholder dùng sprite dựng sẵn của Unity, nằm ở object con được scale về đúng 1 unit (sprite dựng sẵn không phải Full Rect nên không dùng chế độ Sliced), nên scale của root vẫn là kích thước thế giới như trước | `ARCH-UI` 7.2 (C-004), `ARCH-DATA` | Giữ nguyên collider, Rigidbody2D, pool, kích thước và màu (màu lấy từ `WeaponCatalog` lúc build); không cần art mới | Khi có art thật: thay sprite trong builder hoặc sửa prefab |
| 2026-12-08 | Batch C: nguồn sát thương là `WeaponDefinition` truyền qua `takeDamage(damage, source)` (tham số mặc định null, nơi gọi cũ không đổi); `DamageReceiverControl` nhớ nguồn của đòn làm HP về 0 và gửi `k_EnemyDied` (`EnemyDeathInfo`) trong `OnDeath`; kiểu hiệu ứng chết là field `DeathStyle` của vũ khí (W02, W05 = Erase Away theo R11) | `ARCH-COMMS`, `ARCH-DATA` | Dùng `EventBus` và đường gây sát thương sẵn có, không thêm framework; một Notify mỗi lần chết (không mỗi frame) nên cấp phát `object[]` chấp nhận được; `k_EnemyHit` chưa thêm vì chưa có người nghe và chưa đo GC (UI-Contract mục 7). Đòn được xử lý trước được tính là hành vi hiện tại, luật chờ GDD P60 | Khi P60 chốt luật chọn vũ khí kết liễu, hoặc khi có listener cần `k_EnemyHit` |
| 2026-12-08 | Weapon Final Rules (GDD R17): W01 / W02 dồn vào một địch gần nhất, gỡ `EnemyRegistry.FindNearest(count)`; cooldown knockback Water Zone trên từng địch nằm trong `MagicAuraWeapon`, `WeaponHit.DealArea` thêm overload trả danh sách địch trúng | `ARCH-DATA`, `PERF-HOTPATH` | Không thêm hệ thống mới; cooldown là data trên `WeaponDefinition`; overload dùng lại buffer sẵn có | Khi vũ khí khác cũng cần cooldown theo địch |
| 2026-12-08 | Boss Pool theo map: bảng Map ID → 3 Boss ID trong `BossCatalog` (GDD `BOS-4`); `EnemySpawner.PickBossPrefab(mapId)` chọn ngẫu nhiên một ID trong pool rồi tìm prefab có `BossDefinition` cùng ID; boss catalog chưa có prefab thì boss prototype đứng thay (GDD P30 Provisional) | `ARCH-DATA` | Danh sách boss mỗi map đã Confirmed (R7) nhưng chưa có boss catalog nào chơi được; không chờ `MapDefinition` (Batch 07c); khi thêm prefab boss mới chỉ cần gán vào `_miniBossPrefaps` | Khi map có asset `MapDefinition` hoặc P51 đổi cách chọn |
| 2026-12-09 | W04 chặn tầm nhìn bằng độ dày vật cản trên đoạn thẳng (`ObstacleSight`), không dùng layer riêng | `PERF-HOTPATH`, `ARCH-*` | Vật cản nhận diện bằng component `Obstacle` (không layer); Linecast không cấp phát, chỉ chạy khi W04 đánh; gỡ `EnemyRegistry.FindNearest(exclude)` không còn dùng | Khi số đo cho thấy Linecast tốn ở mật độ quái cao (buffer 64 hit) |
