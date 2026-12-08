# UI Integration Contract – INK PANIC!

Phiên bản: v0.4.4 (2026-12-08) · Theo GDD v2.6 Draft, TDD v2.0 (+ R2.09, R2.10, R3–R7). v0.4 thêm cảnh báo Boss Gate (mục 3), Settings Quality (mục 8), hook Emerging (mục 7). v0.4.1: mục 2 lên cấp đã có code, `UpgradeChoice` thêm `HasAttribute`, `IsPercentValue`. v0.4.2: Star Power, tiến độ sao (`StarSnapshot`) đã có code. v0.4.3: `BossGateWarning` đã có code. v0.4.4: `k_EnemyDied` đã có code, payload `EnemyDeathInfo` mang vũ khí kết liễu và kiểu hiệu ứng chết (mục 7). Layout dùng dữ liệu này: `docs/UI-Design.md` mục 5.1.
Chủ tài liệu: Gameplay Agent. UI Agent đọc, góp ý vào mục "Câu hỏi mở" cuối file; không sửa phần API.

## Nguyên tắc
- Gameplay là nguồn sự thật của gameplay state. UI chỉ đọc dữ liệu, hiển thị và gửi hành động. UI không tự tính sát thương, nâng cấp, cấp, xếp hạng, Star Power, không giữ bản sao build.
- Thông báo thay đổi qua `EventBus` với key trong `EventKeys` (quy ước dự án). Payload là một struct snapshot đặt ở `data[0]`, không phải danh sách `object` rời.
- Ngoại lệ tạm: `EventKeys.cs` đang do UI Agent sửa dở nên Gameplay chưa thêm key mới. Dữ liệu build và stat hiện báo qua C# event (`PlayerBuild.Changed`, `PlayerStats.Changed`); sẽ thêm key `k_BuildChanged`, `k_PlayerStatsChanged` sau khi `EventKeys.cs` được commit. UI đăng ký trong `OnEnable`, hủy trong `OnDisable`, và lấy lại `PlayerBuild.Active` khi bắt đầu lượt (player mới mỗi lượt).
- Giá trị đổi mỗi frame (thời gian sống, hồi chiêu dash, thời gian Star Power còn lại) **không có event**: UI đọc property mỗi frame (hoặc ít hơn) từ nguồn ghi trong bảng.
- Mọi nguồn dữ liệu trong lượt bị reset khi bắt đầu lượt mới (`FLW-4`). UI nghe `k_RunStarted` để xóa hiển thị cũ.
- Trạng thái cột "Có chưa": **Có** = đã có trong code; **Kế hoạch (Batch n)** = tên và hình dạng đã chốt cho UI chuẩn bị, code chưa có. Đổi tên phải cập nhật file này trước.

## 1. HUD trong lượt
| Dữ liệu | Nguồn (state owner) | Cấu trúc | Event | Có chưa |
| --- | --- | --- | --- | --- |
| HP hiện tại / tối đa | `PlayerDamageReceiver` | `k_HpUpdate`: `data[0]` float hiện tại, `data[1]` float tối đa (giữ dạng cũ để không phá HUD) | Khi đổi; HP Regen gửi tối đa 10 lần/s | Có |
| EXP, EXP cần, cấp player | `PlayerLevel` | Hiện gọi thẳng `UIManager.ExpUpdate(cur, max)`; sẽ thành `k_ExpUpdate` với `ExpSnapshot { float Current; float Required; int Level; }` | Khi đổi | Một phần (Batch 05 đổi sang event) |
| Wave | `SpawnerStats.CurrentWave` | Hiện gọi thẳng `UIManager.WaveUpdate(int)`; sẽ thành `k_WaveChanged` `int` | Khi đổi | Một phần |
| Thời gian sống, kill | `RunController.Instance.SurvivalSeconds` (float, s), `Kills` | Đọc property | Không | Có |
| Hồi chiêu dash | `PlayerController.DashCooldownRemaining`, `DashCooldownDuration` (s), `IsDashing`. Đang dash: Remaining = Duration (hồi chiêu chưa bắt đầu, GDD `PLY-1`) | Đọc property | Không | Có |
| Stat player (hiển thị chi tiết) | `PlayerStats.Active.Get(StatType)` | float | C# `PlayerStats.Changed` (tạm, thay cho `k_PlayerStatsChanged`) | Có |
| Main Weapon, cấp | `PlayerBuild.Active.Build.MainWeapon` (`WeaponRuntime`: `Definition.Id`, `Definition.DisplayName`, `Level`, `IsPowered`) | Đọc thẳng `WeaponRuntime` (bỏ `WeaponSlotView`). Luôn là Water Gun (tên trong code: Pistol); không còn dạng Rifle (GDD R2.10) | C# `PlayerBuild.Changed` (tạm, thay cho `k_BuildChanged`) | Có |
| 3 ô Sub Weapon | `Build.SubWeapons` (`IReadOnlyList<WeaponRuntime>`, 0–3 phần tử theo thứ tự nhận; ô trống = không có phần tử; số ô `BuildState.k_SubWeaponSlots`) | `WeaponRuntime` | C# `PlayerBuild.Changed` | Có |
| 3 ô Tome | `Build.Tomes` (`IReadOnlyList<TomeRuntime>`: `Definition.Id`, `DisplayName`, `Stat`, `Level`) | `TomeRuntime` | C# `PlayerBuild.Changed` | Có |
| Tiến độ sao | `StarPowerController.Active` | `k_StarCountUpdate`: `data[0]` = `StarSnapshot { int Collected; int Threshold; int Progress; }` (Collected: tổng sao của lượt; Progress: số sao tới lần kích hoạt kế, đã tính sẵn) | Khi nhặt / reset / bắt đầu lượt | Có (Batch 06) |
| Star Power: trạng thái | `PlayerBuild.Active.IsPowered`; từng vũ khí `WeaponRuntime.IsPowered` | Đọc property; C# `PlayerBuild.Changed` khi bật / tắt; hoặc `StarPowerController.Active.IsPowered` | Bật / tắt | Có |
| Star Power: thời gian còn, sự kiện | `StarPowerController.Active.RemainingSeconds`, `DurationSeconds` (giây gameplay, dừng khi Pause / popup); `k_StarPowerStarted`, `k_StarPowerEnded`, `k_StarPowerRefreshed` (không payload) | Đọc property | Bắt đầu / kết thúc / refresh | Có (Batch 06) |
| Boss | Xem mục 3 | | | |

## 2. Lên cấp
| Mục | Nội dung |
| --- | --- |
| State owner | `LevelUpController.Instance` (Có, Batch 05); đọc lại được `IsShowing`, `Choices`, `RemainingAfterCurrent` khi view bật sau lúc thẻ đã hiện |
| Mở | `k_LevelUpShown`: `data[0]` = `UpgradeChoice[]` (1–3 phần tử, P36), `data[1]` = int số cấp còn chờ sau lần này (GDD `LVL-6`: popup liên tiếp, thẻ rút lại sau mỗi lựa chọn). Gameplay đã đặt `Time.timeScale = 0` và chuyển `UIState.LevelPopUp` |
| Hành động UI | `LevelUpController.Instance.Choose(int index)`. Gameplay tự chống chọn hai lần: chỉ lần gọi đầu được áp, click trong 0,4 s đầu sau khi hiện bị bỏ qua; UI không cần khóa riêng |
| Đóng | Còn cấp chờ: `k_LevelUpShown` phát lại ngay với thẻ mới, không có `k_LevelUpClosed` ở giữa. Hết hàng đợi: `k_LevelUpClosed` (không payload), gameplay chạy lại |
| Lỗi | `Choose` với index sai hoặc gọi hai lần: bỏ qua, log warning |
| Không có thẻ | Pool rỗng thì không hiện popup, gameplay chạy tiếp (GDD P36) |
| Pause, Game Over | Popup chỉ mở khi đang chơi (`InGameHub`); lên cấp lúc Pause thì mở khi chơi lại; Game Over xóa hàng đợi. `Esc` không có tác dụng trong popup |
| Reset | Bắt đầu lượt mới (Retry, map khác) xóa hàng đợi |

`UpgradeChoice` (readonly struct, Có):

| Field | Kiểu | Ghi chú |
| --- | --- | --- |
| `ItemId` | string | `main`, `W01`..`W06`, `T01`..`T12` |
| `ItemName` | string | `DisplayName` trong catalog, theo GDD R3 / R6: Water Gun, Splash Boomerang, Eraser, Water Zone, Splash Chain, Erasing Hand, Water Balloon; Tome hiện là "<thuộc tính> Sticker" (ví dụ Damage Sticker) tới khi chốt tên riêng từng Sticker (GDD `TOM-5`). W06 mang tên mới nhưng cơ chế vẫn cũ tới batch Weapon (W05 đã đúng cơ chế R14). `Attribute` có thêm `TargetRange` (Targeting Range của W05) |
| `Category` | enum `UpgradeCategory` | `NewWeapon`, `WeaponUpgrade`, `NewTome`, `TomeUpgrade` |
| `CurrentLevel` | int | 0 nếu chưa có |
| `NextLevel` | int | `CurrentLevel + 1` |
| `HasAttribute` | bool | `false` với thẻ nhận vũ khí mới (không có thuộc tính) |
| `Attribute` | `StatType` | Thuộc tính tăng (Weapon: rút sẵn khi tạo thẻ; Tome: stat của Tome) |
| `CurrentValue` | float | Giá trị đã tính trước khi chọn. Vũ khí: stat cuối (stat nhịp là nhịp đánh, giây; stat đếm là số nguyên). Tome: tổng mức tăng của chính Tome |
| `NewValue` | float | Như trên, sau khi chọn |
| `IsPercentValue` | bool | Giá trị là phần trăm dạng 0.1 = 10% (Tome %) |
| `Description` | string | |
| `IsNew` | bool | `Category` là New |

## 3. Boss
| Dữ liệu | Nguồn | Event | Có chưa |
| --- | --- | --- | --- |
| Boss xuất hiện | `BossRegistry` (static) | C# `BossRegistry.BossSpawned(BossSnapshot)` (tạm, thay `k_BossSpawned`): `BossSnapshot { int InstanceId; string Id; string Name; float Hp; float MaxHp; }`; danh sách đang sống `BossRegistry.Active` | Có |
| HP boss | `BossRegistry` | C# `BossHpChanged(BossSnapshot)` | Có |
| Boss chết | `BossRegistry` | C# `BossDied(int InstanceId)`. Hết lượt (Retry, Main Menu) boss bị tắt mà không có `BossDied`: UI xóa danh sách khi `RunController.RunStarted` / `RunDiscarded` | Có |
| Báo hiệu skill | `BossRegistry` | C# `SkillTelegraphed(BossTelegraph)`: `BossTelegraph { int InstanceId; string SkillId; float Seconds; Vector2 Position; Vector2 Direction; }`; `SkillId` là `throw_tree` hoặc `dash` (`BossCatalog`) | Có |
| Nhiều boss | UI giữ danh sách theo `InstanceId` | | |
| Cảnh báo cổng (Warning, GDD `SPW-7`) | `BossRegistry` | C# `BossRegistry.BossGateWarning(BossGateWarningInfo)`: `BossGateWarningInfo { string BossId; Vector2 Position; float Seconds; }` (struct field công khai như `BossTelegraph`). Phát khi bắt đầu Warning; chưa có object boss nên chưa có `InstanceId`. Hết Warning thì boss bắt đầu Emerging và `BossSpawned` phát như cũ. Map chưa có Boss Gate thì `Position` là vị trí Off-camera | Có (Batch 07b) |

Từ Batch 07b (có code), `BossSpawned` phát lúc boss bắt đầu Emerging tại cổng (đứng yên, nhận sát thương, chưa gây sát thương), không phải lúc Active. Gameplay chỉ phát event; VFX / UI cảnh báo không quyết định thời điểm, không có VFX thì luồng vẫn đúng giờ.

Thanh máu world-space: từ 2026-12-09 gameplay gọi thẳng `HpBar.EnemyHpBar(hp, max)` của thanh gắn với quái lúc spawn, không gửi `k_EnemyHpBar` nữa. `HpBar` vẫn đăng ký key này; UI Agent có thể gỡ phần đăng ký.

## 4. Game Over / Run Summary
| Mục | Nội dung |
| --- | --- |
| State owner | `RunController.Instance` (Có) |
| Event | C# `RunController.RunEnded(RunResult)` (tạm, thay `k_RunEnded`); `RunStarted`, `RunDiscarded`; `LastResult` đọc lại được tới khi rời Game Over |
| `RunResult` | `string RunId; string PlayerName; string MapId; int Wave; float SurvivalSeconds; int Kills; int PlayerLevel; FinalBuild Build; string GameVersion;` |
| `FinalBuild` | `BuildEntry Main; BuildEntry[] Subs; BuildEntry[] Tomes;` với `BuildEntry { string Id; int Level; }`. Có: `BuildState.CreateSnapshot()` |
| Hành động UI | Retry / Main Menu vẫn qua code UI hiện có (`GameOver.cs`); `RunController` tự nhận biết qua `k_SpawnMaps`, `k_ResetMap`. Hàm `Retry()`, `ExitToMenu()` chưa có |
| Reset | Retry / Main Menu bỏ kết quả chưa gửi (`LDB-6`) |

Hiện tại: Game Over do `k_GameOver` (không payload) kích hoạt; giữ tới Batch 09.

## 5. Leaderboard
| Mục | Nội dung |
| --- | --- |
| State owner | `LeaderboardService.Instance` (Có; dùng Mock khi chưa có cấu hình Supabase, xem `IsUsingMock`) |
| Gửi | Tự động khi lượt kết thúc. UI đọc `Status` và nghe C# `SubmitStatusChanged(SubmitStatus)` (tạm, thay `k_SubmitStatusChanged`): `SubmitStatus { SubmitState State; int Rank; string Message; }` |
| `SubmitState` | `Idle`, `Submitting`, `Submitted`, `NetworkError`, `Rejected` |
| Gửi lại | `LeaderboardService.Instance.RetrySubmit()`; chỉ hợp lệ khi `NetworkError`; dùng cùng `RunId` nên không tạo dòng trùng |
| Tải bảng | `LeaderboardService.Instance.LoadTop(string mapId)`; UI nghe C# `LeaderboardLoaded` (tạm, thay `k_LeaderboardLoaded`): `LeaderboardPage { string MapId; LoadState State; LeaderboardRow[] Rows; string Message; }` |
| `LoadState` | `Loading`, `Loaded`, `Empty`, `NetworkError` |
| `LeaderboardRow` | `int Rank; string PlayerName; int Wave; float SurvivalSeconds; int Kills; int PlayerLevel; FinalBuild Build; string CreatedAtIso;` |
| Hạng lượt vừa rồi | `SubmitStatus.Rank` (0 = chưa có) |
| Lỗi | Mất mạng, timeout, server lỗi → `NetworkError`; server từ chối → `Rejected` (không Gửi lại) |
| Reset | Bắt đầu lượt mới đưa trạng thái gửi về `Idle` |

## 6. Chọn map và tên
| Dữ liệu | Nguồn | Hành động UI | Có chưa |
| --- | --- | --- | --- |
| Danh sách map (ID, tên, khóa, ảnh xem trước) | `SpawnMap` + `MapDefinition` (Batch 07); hiện có `SpawnMap.IsMapReady(int)` | `k_SpawnMaps` với index (hiện có); sẽ đổi sang Map ID | Một phần |
| Tên người chơi | `PlayerProfile.Name` (PlayerPrefs `PlayerName`, mặc định `Player`) | `PlayerProfile.TrySetName(string, out string error)`: trim, 1–12 ký tự, chữ cái / chữ số / khoảng trắng giữa (`LDB-8`, P44) | Có |

## 7. Presentation hook (game feel, không bắt buộc)
Event không đổi gameplay; UI/FX gắn hiệu ứng tùy ý. Kế hoạch, trừ dòng ghi "Có".
- Nguồn sát thương: mọi đòn của Hero mang `WeaponDefinition` của vũ khí gây ra (`WeaponHit.Deal` / `DealArea`, đạn Water Gun qua `BulletDamageSender.SetSource`). ID vũ khí dùng chung với `ItemId` (mục 2): `main`, `W01`..`W06`.
- `k_EnemyHit`: `HitInfo { Vector2 Position; float Damage; bool IsKnockback; string SourceId; }` (Kế hoạch; thêm `SourceId` cho thống nhất với `k_EnemyDied`)
- `k_EnemyDied` (**Có**, 2026-12-08): `data[0]` là `EnemyDeathInfo { Vector2 Position; string SourceId; EnemyDeathStyle Style; bool IsBoss; }`. Gửi một lần sau khi gameplay xác nhận chết, trước khi quái bị tắt. `SourceId` là ID vũ khí kết liễu, rỗng khi không phải vũ khí. `Style`: `MeltDown` (mặc định) hoặc `EraseAway` (kết liễu bởi W02 Eraser, W05 Erasing Hand; GDD R11). Nhiều đòn cùng frame: đòn được xử lý trước được tính, các đòn sau bỏ qua; đây là hành vi hiện tại, chưa phải luật (GDD P60). Boss có dùng chung hiệu ứng không: GDD P61, listener tự quyết theo `IsBoss`
- `k_PlayerDashed`, `k_PlayerDamaged`
- `k_WeaponFired`: `string WeaponId`
- `k_RunStarted`, `k_WaveChanged`
- `k_EnemyEmerging`: `EmergingInfo { Vector2 Position; float Seconds; bool IsBoss; }` (Batch 07b) để phát animation `spawn` / VFX trồi lên. Animation chỉ phát kèm, không quyết định thời lượng Emerging (TDD 6-EMERGE)

Các event bắn nhiều lần mỗi giây (`k_EnemyHit`) chỉ thêm khi có người nghe và đã đo GC (TDD mục 8).

## 8. Settings: Quality
Tên dưới đây là đề xuất cho UI chuẩn bị; code chưa có (Kế hoạch, Batch 12). Luật: GDD D17; kỹ thuật: TDD 7-QUALITY.

| Mục | Nội dung |
| --- | --- |
| State owner | Quality service của Gameplay (dự kiến) |
| Đọc | `Current`: enum `GraphicsQuality { Low, High }`, mặc định `High`, lưu trên máy; `IsPreparing`: bool, đang chuẩn bị hình ảnh theo Quality mới |
| Event | C# `QualityChanged(GraphicsQuality)`, `PreparingChanged(bool)` |
| Hành động UI | `SetQuality(GraphicsQuality)`; chỉ hợp lệ khi Settings mở từ Main Menu hoặc Pause, gọi ở chỗ khác thì bỏ qua và log warning |
| Resume | Khi `IsPreparing` = true, UI khóa Resume (và `Esc` ở Pause) tới khi `PreparingChanged(false)`; gameplay vẫn dừng |
| Không có | Game không tự đổi Quality theo FPS; không có lựa chọn "Auto" |

## Câu hỏi mở cho UI Agent
- Quái và boss đang Emerging (nhận sát thương, chưa gây sát thương) có hiện thanh máu và có cần dấu hiệu riêng trên thanh máu boss không?
- Cảnh báo cổng (`BossGateWarning`) hiện ở world-space tại cổng, banner HUD, hay cả hai? Cổng ngoài camera cần mũi tên chỉ hướng không?
- Trạng thái `IsPreparing` của Quality hiện thế nào (spinner trên nút Resume, nhãn)? Thời gian chuẩn bị chưa đo (TDD mục 8).
- UI cần HUD hiện khi Pause / popup lên cấp không? (ảnh hưởng `_hudStates`, phía UI).
- UI có muốn `k_HpUpdate` đổi sang struct `HpSnapshot` không? Hiện giữ dạng hai float để không phá code UI đang sửa.