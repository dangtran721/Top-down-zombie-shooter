# Project Status – INK PANIC! (Top-down Zombie Shooter)

Cập nhật: 2026-12-06 · Build: chưa có build; `main` sau commit tiếp quản 17 file sửa dở (2026-12-06) · Theo GDD v2.4 Draft (R2.09, R2.10, R3, R4, R5), TDD v2.0, `docs/UI-Contract.md` v0.4, `docs/UI-Design.md` v1.1, `docs/Art-Direction.md` v1.0

## 0. Tóm tắt
- **As-built (Implemented, đã commit):** game v1.x + stat/modifier (Batch 02) + vũ khí W01–W06, Main Weapon bắn lần lượt, knockback (Batch 03) + Tome, BuildState (Batch 04) + nền Powered theo vũ khí (Batch 06) + map, vật cản, flow field, quái xuyên vật cản (Batch 07a) + Boss Definition / Registry (Batch 08 nền) + Run Statistics, leaderboard Mock (Batch 09). Upgrade Pool, lên nhiều cấp (Batch 05), Star Power kích hoạt bằng sao (Batch 06) có code, Compile Passed, chưa Play Mode; phím thử F1–F6, F10 vẫn có (Editor / Development Build).
- **Designed, chưa Implemented:** Hybrid Spawning v3 (GDD `SPW-5..7`, R4, đã duyệt); Graphics Settings Quality và Hybrid Animation LOD (GDD D17, TDD 7-QUALITY, 6-ANIM-*, R5; thông số Provisional, chưa có số đo); UI / Art theo `docs/UI-Design.md`, `docs/Art-Direction.md`, `docs/Asset-Manifest.md`.
- **Kiểm chứng:** Batch 02–09 **Compile Passed** (mục 2a). **Smoke test tự động 53/53 PASS** (2026-12-07, mục 2b): logic Batch 05, 06, `CMB-2`, Hybrid Spawning bước 2–4, 6, Game Over, Retry chạy đúng trong Play Mode thật. Chưa kiểm bằng tay: hình ảnh, popup hiển thị, cảm giác điều khiển, dash, phím thử.
- **Test:** không có Test Framework (không asmdef); có smoke test batchmode `Assets/Editor/SmokeTest.cs` (TDD mục 10).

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
| Batch 03: Main Weapon đọc `WeaponRuntime` chung: sát thương, nhịp, số viên, tốc độ đạn, knockback (tỏa quạt đã thay bằng bắn lần lượt, dòng `WPN-9`) | Xong (code) | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 03: Boomerang (W01), Fireball (W02), Magic Aura (W03) với hình placeholder | Xong (code) | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 03: Lightning (W04), Orbiting Blade (W05, đã gỡ 2026-12-08, thay bằng Erasing Hand), Bomb (W06) theo R2.10, hình placeholder | Xong (code), Provisional P39–P41 | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 03: Main Weapon bắn lần lượt cùng hướng (`WPN-9`), thay tỏa quạt | Xong (code), Provisional P43 | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 03: Targeting Range riêng mỗi vũ khí (Boomerang 8, Fireball 10, Lightning 7 unit; B43) | Xong (data) | Compile Passed | 2026-12-04 |
| Batch 03: boss chịu knockback giảm theo kháng 0,7 (`CMB-3`, B42); boss đang dùng skill không bị đẩy (P42 Provisional) | Xong (code) | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 06 nền: modifier Powered riêng từng vũ khí, Pistol phóng to, vũ khí mới nhận giữa Powered được cường hóa (`STP-2`, `STP-4`, `STP-5`) | Xong (code); kích hoạt thật bằng sao có ở dòng Batch 06 | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 03: projectile với vật cản (`WPN-8`, P17 Provisional) | Xong (code, cùng Batch 07a): đạn Pistol, cây boss bị chặn, Fireball nổ khi chạm vật cản | Compile Passed; Play Mode Pending | 2026-12-05 |
| Batch 04: `TomeDefinition`, `TomeCatalog` (12 Tome, B34 Provisional), `TomeRuntime`, `BuildState` (1+3+3, không thay thế, `CreateSnapshot`), `PlayerBuild` | Xong (code) | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 04: reset build khi bắt đầu lượt | Xong nhờ `PlayerBuild` nằm trên Player (bị Destroy mỗi lượt) | Play Mode Pending (Retry) | 2026-12-04 |
| Batch 05: `UpgradePool`, `LevelUpController`, lên nhiều cấp (`LVL-1..6`), popup cũ hiện `UpgradeChoice` (placeholder), chống chọn hai lần, Pause / Game Over / Retry không xung đột; gỡ 4 nâng cấp cũ (B25, Full HP) | Xong (code). Tạm: cả 6 Sub Weapon trong pool, W05 / W06 vẫn cơ chế Orbiting Blade / Bomb (user duyệt, đổi ở batch Weapon) | Compile Passed (Unity 2026-12-06 01:56; trước đó `dotnet build` với DLL Unity: 0 lỗi); Play Mode Pending | 2026-12-06 |
| Batch 06: `StarPowerController` (đếm sao, cứ 20 sao kích hoạt 5 s, refresh không cộng dồn, gỡ đúng một lần), `StarSnapshot` cho HUD, `SwitchWeapon` chỉ bật Water Gun, bỏ đổi Rifle; F6 gọi cùng hàm kích hoạt | Xong (code). Object / class Rifle còn trong prefab và project, không dùng | Compile Passed (Unity 2026-12-06 02:12); Play Mode Pending | 2026-12-06 |
| Batch 07a: `MapRuntime`, `NavGrid` flow field, vật cản placeholder theo Map ID (B40), quái đi vòng vật cản, quái xuyên vật cản (từ wave 5, 10%; B41 thử), spawn kẹp trong map và ngoài vật cản (P07 (b)), đạn Pistol / cây boss bị chặn, Fireball nổ khi chạm vật cản, player Continuous collision | Xong (code), commit `383aeac`; layout là placeholder, chưa phải map thiết kế | Compile Passed (15:35, 2026-12-04); Play Mode Pending | 2026-12-05 |
| Batch 07b: Hybrid Spawning v3 (GDD `SPW-5..7`, TDD 6-SPAWN, 6-EMERGE, 6-BOSSGATE): Off-camera / River / Puddle, Emerging, Boss Gate | Bước 2–3 xong (code): giới hạn quái trước; Off-camera thử từng cạnh camera, phải nằm ngoài khung sau khi kẹp vào map, không được thì hoãn lượt; ô sông R1 (dải 2,5 unit), nguồn River 70% khi có ô sông hợp lệ trong camera (chưa có Puddle nên River nhận cả phần 35 + 35); lề vật cản placeholder = bề rộng sông. Bước 4 xong (code): quái từ sông trồi lên 0,5 s (đứng yên, nhận sát thương, chưa gây sát thương, vẫn bị knockback), hết lúc trồi nếu Hero trong tầm thì bị đánh một lần ngay; quái Off-camera không trồi; boss chờ hết Emerging mới dùng skill (boss chưa có Emerging tới bước 6). Chưa có hình ảnh trồi lên (chờ art). Bước 6 xong (code): boss vào hàng đợi đầu đợt boss, mỗi boss Warning 2 s (event `BossGateWarning`) → xuất hiện, Emerging 1 s → dùng skill; chọn cổng `BossGate` rảnh ngẫu nhiên, boss dư chờ cổng, đổi wave không mất boss; map hiện chưa có cổng nên boss dùng vị trí Off-camera. Còn: bước 5 (cần vũng trên map thử) | Bước 2–3: Compile Passed (Unity 2026-12-06 02:26); bước 4: Compile Passed (Unity 2026-12-06 02:35); bước 6: Compile Passed (Unity 2026-12-06 02:43); Play Mode Pending | 2026-12-06 |
| Batch 07c: map production (biên sông, Spawn Puddle, Boss Gate, vật cản thật trên Jungle, Desert), `MapDefinition` (Map ID, Boss Pool riêng) | Chưa làm: cần asset map (user / UI & Art Agent), P34 | — | — |
| Batch 08: `BossDefinition`, `BossCatalog` (boss hiện có = B01), `BossRegistry` (xuất hiện, HP, chết, báo hiệu skill, nhiều boss), chọn boss ngẫu nhiên trong pool, thưởng boss theo definition (100 EXP, 5 sao; B15 thử) | Xong (code); pool chung mọi map tới Batch 07 | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 08: Enemy Definition, boss / skill mới | Chưa làm (catalog chờ P29, P30). Boss Pool theo map đã làm (2026-12-08, dòng dưới). Quái xuyên vật cản đã có ở Batch 07a | — | — |
| Batch 09: `RunController` (thời gian sống theo scaled time, kill, cấp, wave, Final Build, `RunResult`), `PlayerProfile` (luật tên) | Xong (code) | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 09: `LeaderboardService` (tự gửi khi chết, Gửi lại cùng `run_id`, bỏ khi rời Game Over, tải top 10), Mock repository, Supabase repository, `docs/supabase/leaderboard.sql` | Xong (code); Supabase chưa chạy thử (chưa có project); hiện dùng Mock | Compile Passed; Play Mode Pending | 2026-12-04 |
| Batch 09: UI Game Over / màn Leaderboard dùng dữ liệu này | Chưa làm (UI Agent, theo UI-Contract mục 4–5) | — | — |
| Batch 10: tích hợp, đo WebGL | Build Release đầu tiên xong (2026-12-09, `Assets/Editor/WebGLBuild.cs`, build trên bản clone): ≈ 31 MB nén Brotli, đạt ngân sách ≤ 50 MB. Chưa đo FPS, frame time, RAM, thời gian tải: trình duyệt tích hợp không có WebGL; kịch bản 300 quái cần chế độ benchmark | Build Report; chi tiết `docs/performance/webgl-build.md` | 2026-12-09 |
| UI-05 Pause, UI-06 Settings đổi skin Scribble Splash bằng tool Editor `Assets/Editor/UiSkinBuilder.cs` (sprite `Assets/06Art/UI/Common/`, 9-slice; thêm nút Settings vào Pause, nối `Paused._settings`) | Xong (scene) | Batch mode chạy tool không lỗi; smoke test 57 / 57 PASS (gồm Pause → Settings → Back); **chưa xem bằng mắt** trong Editor / Play Mode | 2026-12-08 |
| UI-01 Main Menu đổi skin Scribble Splash bằng `UiSkinBuilder` (nền giấy, tranh rừng ở khung HeroStage, viền mực, logo, PLAY, SETTINGS, dòng phím; tắt Quit theo D15 và trang trí cũ; chưa có nút Leaderboard vì chưa có UIState) | Xong (scene) | Batch mode chạy tool không lỗi (compile OK); **chưa xem bằng mắt**, chưa chạy smoke test | 2026-12-08 |
| UI-03 HUD đổi skin phần đang có bằng `UiSkinBuilder`: thanh EXP, HP (nền `bar_empty`, fill Filled, khung `bar_frame`), số wave, ô đếm sao (`star_master`); ẩn minimap (UI-03 không phải minimap). Chưa có: hàng vũ khí / sticker, timer, tiến độ Star Power, dash, danh sách boss (cần binding mới) | Xong (scene) | Batch mode chạy tool không lỗi (compile OK); chưa xem bằng mắt, chưa chạy smoke test | 2026-12-08 |
| UI-04 Level Up đổi skin bằng `UiSkinBuilder`: dim, panel giấy, tiêu đề LEVEL UP!, 3 thẻ `card_upgrade` có băng dính, chữ màu mực; nội dung thẻ vẫn là text của `UpgradeOption`. Chưa có: dòng cấp, tag New / Upgrade, icon trên thẻ (cần binding) | Xong (scene) | Batch mode chạy tool không lỗi (compile OK); chưa xem bằng mắt, chưa chạy smoke test | 2026-12-08 |
| UI-07 Game Over đổi skin bằng `UiSkinBuilder`: khung mực `ink_edge`, panel giấy, tiêu đề TOO MUCH INK!, RETRY, SCORES (Coming soon), HOME; ô `WaveStat` gán vào `GameOver._waveText` nhưng để trống vì `_spawnerStats` (nằm trong map prefab) chưa gán được nên code thoát trước khi ghi. Chưa có: HeroStage, bảng chỉ số, hàng build, trạng thái gửi (cần binding) | Xong (scene) | Batch mode chạy tool không lỗi (compile OK); chưa xem bằng mắt, chưa chạy smoke test | 2026-12-09 |
| Đợt UI an toàn (2026-12-09): neo phần tử theo cột Anchor của layout (panel giữa thì nội dung neo C); tool `Assets/Editor/UiScreenshots.cs` chụp mọi màn ở 16:9, 16:10, 4:3, 21:9; import nốt sprite UI và icon W00–W06, T01–T12 vào `Assets/06Art/UI/`; atlas `UI_Common.spriteatlasv2`; material chữ tạm bỏ viền xanh, reset margin và text style cũ (tiêu đề Pause từng bị đẩy ra sau nút); Settings thêm Quality Coming soon; Map Selection skin tạm (nền, tiêu đề, dropdown, Start, Back). Hoãn skin `HpBar`, `MiniBossHPBar` vì session khác đang sửa hệ thanh máu quái | Xong (scene, asset) | Batch mode build không lỗi; ảnh chụp 7 màn × 4 tỉ lệ đã xem; smoke test 117 / 117 PASS. U11: user chốt CanvasScaler Expand, 7 canvas đã đổi, ảnh 21:9 không còn bị cắt | 2026-12-09 |
| Thanh máu quái / boss (prefab `HpBar`, `MiniBossHPBar`, C07 compact) đổi skin: nền `bar_empty`, fill đỏ `bar_fill_boss` (Filled, `HpBar` điều khiển như cũ), khung `bar_frame`; con cũ 100×100 co giãn lệch thành 650×100 scale 0.001 (cùng kích thước world). Sửa hover: nút cũ dùng Sprite Swap với sprite của pack cũ, nay Color Tint (chưa có art hover riêng, U08) | Xong (prefab, scene) | Tool batch không lỗi; smoke test 117 / 117 PASS (lần đầu 116 / 117: bài thời gian Emerging chập chờn, chạy lại đạt); chưa xem thanh máu bằng mắt | 2026-12-09 |
| Chỉnh tỉ lệ UI theo prototype v2 (2026-12-09): font Mali (3 TMP SDF Font Asset, `Assets/06Art/UI/Fonts/Mali/`, U03) cho mọi text do `UiSkinBuilder` dựng; viền `panel_paper`, `card_upgrade` vẽ ở 1/1,25 (1/1,6 làm mép rách phẳng), viền nút co theo chiều cao; panel Pause, Settings, Level Up nới rộng; nút Game Over nâng 40 px; slider cao 32, thumb 56. Sửa thanh máu quái trắng (thiếu `bar_fill_boss.png`) | Xong (scene, asset) | Batch build không lỗi; ảnh trước / sau 7 màn × 4 tỉ lệ đã xem (`~/Personal/INK-PANIC-Art/UI_Review/2026-12-09_polish/`); chưa chạy smoke test; glyph tiếng Việt, WebGL chưa kiểm | 2026-12-09 |
| Dọn UI an toàn (2026-12-09): dropdown Map Selection chỉ tô dòng hover / chọn, list vừa 3 map, ẩn scrollbar, Color Tint; Map Selection hết sprite 2D Gore UI; xóa material chữ tạm `UI_Ink_LiberationSans.mat`; Mali có đủ glyph tiếng Việt (3 font asset nạp sẵn glyph); prompt A13 mask chuyển màn (Asset-Manifest §4.1) | Xong (scene, asset) | Batch build không lỗi; smoke test 117 / 117 PASS; kiểm `HasCharacters` 178 / 178 ký tự; dropdown mở chưa xem bằng mắt (tool chụp không dựng được list mở) | 2026-12-09 |
| A13 và gỡ pack (2026-12-09): `water_wipe_mask` (hậu kỳ ảnh gen: gradient phụ ở vùng phẳng + equalize, 512²) và `page_turn_layers` vào `Assets/06Art/UI/Transition/`, mask import Single Channel không nén; xóa 5 object Main Menu cũ đã tắt và gỡ `Assets/2D Gore UI/` (user duyệt). `ink_spill_mask` chờ gen lại; chưa có code hiệu ứng chuyển màn | Xong (asset, scene) | Batch build không lỗi; không còn tham chiếu 2D Gore UI; smoke test 117 / 117 PASS; mask đo bằng script (4 nhóm 25 %); chưa đo bộ nhớ trong Unity | 2026-12-09 |
| HUD UI-03 bind dữ liệu (2026-12-09): `UIManager` bỏ tô HP đỏ → xanh, "WAVE n", Level, Timer; `StarText` thành panel C09 (thanh tiến độ "n / ngưỡng", thời gian Powered); script mới `HudBuildView` (4 ô vũ khí + 3 ô sticker từ `PlayerBuild`, icon theo Id, badge cấp, viền Powered) và `HudDashView` (vòng + bình nước theo hồi chiêu); object dựng bởi `UiSkinBuilder.BuildHud`. Chưa có BossList (U05 chưa chốt), crosshair mới, `bar_fill_star` | Xong (code, scene) | Compile OK; batch build không lỗi; smoke test 117 / 117 PASS (không lỗi log); ảnh HUD 4 tỉ lệ với dữ liệu mẫu (`~/Personal/INK-PANIC-Art/UI_Review/2026-12-09_hud/`); chưa xem HUD bằng mắt khi chơi thật | 2026-12-09 |
| Sửa thanh sao HUD (2026-12-09): đưa `bar_fill_star` (đã cắt nhưng sót khi import) vào thay `bar_fill_exp`; fill thụt 6 px (C07) để đầu bo không lòi khỏi khung; chữ "n / ngưỡng" thành con của fill. Sửa lỗi tool: chữ "POWERED" được nhân bản từ chữ sao nên mang theo `StarText` (mỗi lần chạy thêm một bản, khi chơi các bản sao cũng ghi đè chữ); nay bản sao chỉ giữ TMP và bản thừa bị xóa. Dò `_cut`: file chưa import còn lại đều chưa có màn dùng (A12 banner / starburst / stamp cho UI-10, A01 `paper_tile`) hoặc thuộc gameplay / VFX (ground tile, VFX vũ khí) | Xong (scene, asset) | Batch build 2 lần liên tiếp ổn định (1 `StarText`); smoke test 117 / 117 PASS; ảnh HUD chụp lại | 2026-12-09 |
| UI-02 Map Selection theo thiết kế (2026-12-09): `Start01` chọn map bằng 3 thẻ (thẻ khóa không bấm được, "COMING SOON"), ô tên điền sẵn `PlayerProfile.Name`, lưu và kiểm qua `TrySetName`, Start tắt khi map khóa hoặc tên sai; dropdown cũ tắt; 3 thumbnail A05 vào `Assets/06Art/UI/MapSelection/`; Book tạm `panel_paper` (chờ `book_open`); nội dung trên Book neo C | Xong (code, scene, asset) | Batch build không lỗi; smoke test 117 / 117 PASS (đi qua `StartClicked`); ảnh 4 tỉ lệ (`~/Personal/INK-PANIC-Art/UI_Review/2026-12-09_map/`); chưa thử bấm thẻ, gõ tên bằng tay khi chơi | 2026-12-09 |
| UI còn làm được không cần asset (2026-12-10): Level Up thẻ C04 (tag, icon, tên, cấp, stat, mô tả, PICK; dòng "LEVEL n → n+1"), Game Over đủ nội dung (4 dòng chỉ số từ `RunResult`, hạng, build cuối 7 ô, trạng thái gửi C12, nút gửi lại khi lỗi mạng), Settings ô giá trị %, crosshair A10 (~40 px). Icon theo Item ID gom vào `BuildIconCatalog` (asset `Assets/06Art/UI/Icons/BuildIconCatalog.asset`) cho Level Up và Game Over; HUD vẫn giữ bảng riêng. `CrossHairController` co giãn quanh scale của scene thay cho 0,8 / 1,2 tuyệt đối | Xong (code, scene) | Batch build 2 lần liên tiếp giống nhau; smoke test 117 / 117 PASS; ảnh 4 tỉ lệ với dữ liệu mẫu qua chính hàm view (`~/Personal/INK-PANIC-Art/UI_Review/2026-12-10_screens/`); chưa xem crosshair, chưa thử Level Up / Game Over / gửi lại bằng tay khi chơi | 2026-12-10 |
| Batch 11: Spine pilot (Hero + một Common Monster, lớp view animation, bake Sprite từ cùng rig; TDD 6-ANIM-BACKEND) | Chưa làm. Chặn: Spine license / version (Pending, user); asset pilot | — | — |
| Batch 12: Quality Low / High (GDD D17, TDD 7-QUALITY), culling, Hybrid Animation LOD (6-ANIM-LOD, 6-CULL); benchmark 5 chế độ × 6 mức | Designed, thông số Provisional (enter 100 / exit 80, R0 40% / R1 80%, 30 Hz, 15 FPS, budget 3 ms p95). Chưa làm, chưa có số đo. Phụ thuộc Batch 11, build WebGL, màn Settings (UI) | — | 2026-12-06 |
| `CMB-2` sát thương chạm theo tầm đánh (P08 đã chốt tạm): mỗi quái đánh một lần mỗi B09 (thử 1 s) khi player trong tầm B10, không cần chạm collider; áp cho cả boss | Xong (code) | Compile Passed (Unity 2026-12-06 02:16); Play Mode Pending | 2026-12-06 |
| Batch A (2026-12-08): Phasing là archetype riêng (GDD R7): chọn archetype trước, Phasing luôn dựng trên Normal, Heavy không bao giờ Phasing; boss prototype đổi ID `B01` → `BOSS_PROTO` (P55) | Xong (code) | Smoke test 57 / 57 PASS (mục 2b) | 2026-12-08 |
| W05 Erasing Hand (GDD R14, 2026-12-08): thay Orbiting Blade; mục tiêu ngẫu nhiên không trùng trong Targeting Range, tay bám mục tiêu, sát thương một lần sau Wind-up 0,2 s, không knockback; thuộc tính Damage / Attack Speed / Projectile Count / Targeting Range (stat mới `TargetRange`, Sticker Area áp vào); Powered +2 tay, ×1,5 Damage; prefab tĩnh `ErasingHand` qua `CombatPrefabLibrary` (builder `CombatPrefabBuilder`) | Xong (code, prefab đã dựng) | `dotnet build`: 0 lỗi; builder và smoke test E2: Passed (2026-12-08) | 2026-12-08 |
| Weapon Interaction WS01–WS07 (GDD R15, 2026-12-08): bảng Sticker × Weapon tường minh (`TOM-6`), alias W03 Tick Rate, W04 Chain Range / Chain Count, W05 Targeting Range; Powered W01–W04 thêm Damage +50% (thử, B39), W03 bỏ Tick Rate khỏi Powered; WS04, WS06, WS07 đã đúng trong code | Xong (code) | `dotnet build`: 0 lỗi; smoke test E3: Passed (2026-12-08) | 2026-12-08 |
| W06 Water Balloon (GDD R16, 2026-12-08): thay Bomb; ném vào cụm quái đông nhất trong tầm 5, nhiều bóng ưu tiên cụm riêng rồi ném trùng (WS08), điểm rơi cố định, bay vòng cung 0,8 s, nổ khi chạm đất (sát thương đồng đều, Radial Knockback); prefab tĩnh `WaterBalloon` (sprite Knob dựng sẵn của Unity, tô màu) qua `CombatPrefabLibrary`; hình nổ tạm `Placeholder.ShowExplosion` tới Batch B | Xong (code, prefab đã dựng) | `dotnet build`: 0 lỗi; smoke test E4: Passed (2026-12-08) | 2026-12-08 |
| Batch B (2026-12-08): bỏ hình tạo lúc chạy; đạn W01 / W02, vùng W03, tia W04, hình nổ, vật cản placeholder là prefab tĩnh trong `Assets/01Prefaps/Combat` qua `CombatPrefabLibrary` (builder `CombatPrefabBuilder`, sprite có sẵn); giữ collider, Rigidbody2D, pool, kích thước, màu | Xong (code, prefab đã dựng) | `dotnet build`: 0 lỗi; smoke test toàn bộ: Passed (2026-12-08); hình ảnh chưa kiểm bằng mắt | 2026-12-08 |
| Batch C (2026-12-08): nguồn sát thương theo vũ khí (`takeDamage(damage, source)`, `WeaponHit`, đạn Water Gun); event `k_EnemyDied` với `EnemyDeathInfo` (vị trí, ID vũ khí kết liễu, `MeltDown` / `EraseAway`, `IsBoss`); W02, W05 dùng Erase Away (R11); P60, P61 vẫn Pending | Xong (code) | `dotnet build`: 0 lỗi; smoke test E5: Passed (2026-12-08) | 2026-12-08 |
| Weapon Final Rules WR01–WR08 (GDD R17, 2026-12-08): W01 / W02 dồn mọi projectile vào địch gần nhất; Water Zone knockback có cooldown 0,5 s trên từng địch (thử, B57); WR01, WR02, WR05–WR08 đã đúng trong code, không sửa | Xong (code) | `dotnet build`: 0 lỗi; smoke test E6: Passed (2026-12-08) | 2026-12-08 |
| Boss Pool theo map (GDD `BOS-1`, `BOS-4`, 2026-12-08): `BossCatalog.GetPool(mapId)`; `EnemySpawner.PickBossPrefab(mapId)` chọn ngẫu nhiên trong pool (P51 giữ nguyên), boss chưa có prefab thì dùng boss prototype (P30 Provisional) | Xong (code) | `dotnet build`: 0 lỗi; smoke test F0: Passed (2026-12-08) | 2026-12-08 |
| Ma trận vật cản sửa (GDD R18, 2026-12-09): W01 dội ngược khi đập vật cản ở lượt đi, lượt về đập vật cản thì biến mất (P64 đóng); W04 không nhận mục tiêu sau tường dày quá 1 unit (thử, B58) | Xong (code) | `dotnet build`: 0 lỗi; smoke test E7: Passed (2026-12-09) | 2026-12-09 |
| `SPW-3`, `SPW-4` đợt boss: spawn đủ boss một lần đầu đợt, không hồi sinh, boss sống ở lại, hết đợt khôi phục giới hạn quái và nhịp spawn trước đợt | Xong (code). Hệ quả đọc theo câu chữ: bước tăng nhịp và tăng giới hạn quái trong wave boss bị bỏ khi khôi phục | Compile Passed; Play Mode Pending | 2026-12-04 |
| v1.x: di chuyển, HP; CMB đạn; ENM; SPW; LVL 4 nâng cấp cũ; ITM; FLW; Audio | Đã triển khai (as-built) | Play Mode Pending | — |
| UI đợt 1 (UI Agent): bỏ Quit, Settings từ Pause, Game Over hiện wave, khóa Dungeon, bộ đếm sao sang gameplay | Code xong, đã commit (`fdc603b` bộ đếm sao, commit flow UI kế tiếp); Gameplay tiếp quản 17 file (user giao 2026-12-06), đã review, không thấy lỗi logic. Scene chưa sửa: nút Quit còn trong Main Menu (không còn listener), dòng `_entries` state 6 (Back cũ) trỏ Main Menu, chưa có nút Settings của Pause và text wave của Game Over. `Start01`, `GameOver` tự tìm `SpawnMap`, `SpawnerStats` khi ô trống; nút Settings của Pause, text wave của Game Over chưa có trong scene | Compile Passed (DLL 15:35 ngày 2026-12-04 mới hơn mọi file của đợt này, sửa lần cuối 14:24); Play Mode Pending | 2026-12-04 |
| Branding INK PANIC! và UI Scribble Splash (R3): `docs/UI-Design.md` v1.1, `docs/Art-Direction.md` v1.0, `docs/Asset-Manifest.md` v1.0 | Designed (tài liệu). Chưa Implemented: chưa có asset, chưa dựng màn nào | Review tài liệu | 2026-12-04 |

### Cách thử Batch 03–04 khi vào được màn chơi
F1 / F2 / F3 nhận Boomerang / Fireball / Magic Aura; Shift + F1 / F2 / F3 nhận Lightning / Erasing Hand / Water Balloon (tối đa 3 Sub Weapon); F4 nâng một thuộc tính ngẫu nhiên của một vũ khí ngẫu nhiên (cả Main Weapon); F5 nhận hoặc nâng một Tome ngẫu nhiên; F6 bật Star Power 5 s (bấm lại khi đang Powered thì đặt lại thời gian). Leaderboard: F7 cho lần gửi / tải kế tiếp của Mock lỗi mạng, F8 Gửi lại, F9 tải top 10; trạng thái ghi ra Console.

Ca test `CMB-2`: đứng yên giữa đàn quái → mất máu đều theo nhịp (mỗi quái 1 lần/giây), không chỉ một lần lúc chạm; quái dừng sát player vẫn đánh dù collider không chồng; né ra rồi vào lại ngay không bị đánh thêm trước khi hết nhịp; dash qua quái không mất máu; Pause / popup lên cấp không mất máu; boss đứng sát cũng gây sát thương chạm; đạn vẫn bắn ra FX trúng quái.

Ca test Batch 06: nhặt đủ 20 sao → Star Power 5 s, Water Gun phóng to, vũ khí phụ cường hóa (Boomerang thêm 1, Aura vùng lớn hơn...), không còn đổi sang Rifle; nhặt thêm 20 sao khi đang Powered → thời gian về lại 5 s, sức mạnh không tăng thêm; hết giờ → mọi vũ khí về thường; nhận vũ khí mới lúc Powered → được cường hóa ngay, tắt cùng lúc; Pause / popup lên cấp → thời gian Star Power đứng yên; HUD sao vẫn đếm đúng; Retry → 0 sao, không Powered; F6 → giống nhặt đủ sao.

Ca test Batch 05: giết quái tới khi lên cấp → hiện tối đa 3 thẻ, game dừng, `Esc` không tác dụng; đủ 3 Sub Weapon thì không còn thẻ nhận vũ khí mới, đủ 3 Tome thì không còn thẻ nhận Tome mới; không có hai thẻ trùng vật phẩm và thuộc tính; không còn thẻ Full HP; F10 (cộng 500 EXP) → popup liên tiếp, thẻ rút lại sau mỗi lần chọn; double click chỉ áp một lựa chọn; giá trị hiện → mới khớp stat sau khi chọn; F10 lúc Pause → popup mở khi Resume; chết lúc đang có cấp chờ → Game Over, Retry không còn popup; Retry hàng đợi rỗng, `timeScale` = 1.

Ca test Batch 07b bước 2–3: đứng giữa map → quái chỉ xuất hiện ngoài camera; đứng sát biên → khoảng 70% quái hiện ra trong dải sông thấy được, tự bò lên bờ và đuổi, không kẹt; bắn chết được quái trong sông; Hero không vào được sông, kể cả dash; không quái Off-camera nào xuất hiện trong camera; đầy giới hạn quái thì không spawn thêm, số quái không vượt giới hạn; vật cản placeholder không nằm trong sông; layout vẫn giống nhau mỗi lần Retry. Bước 4: quái từ sông đứng yên khoảng 0,5 s rồi mới bò lên; trong lúc đó bắn được, đứng đè lên không mất máu; hết 0,5 s mà đang đứng đè thì mất máu một lần ngay; bắn có knockback thì quái vẫn bị đẩy rồi đứng yên tiếp; quái ngoài camera đi ngay; Pause lúc quái đang trồi thì thời gian trồi cũng dừng; boss vẫn dùng skill như cũ. Bước 6: wave 10 → khoảng 2 s sau mới thấy boss (Warning, chưa có hình cảnh báo; Console ghi `[SpawnerControl] Boss ... warning at ...` trong Editor / Development Build), boss xuất hiện ngoài camera, đứng yên 1 s, bắn được, chưa gây sát thương, rồi mới đuổi và dùng skill; wave 20 → 2 boss; boss chưa chết khi sang wave 11 vẫn còn; Retry giữa lúc Warning không lỗi, không có boss sót sang lượt mới; Pause trong Warning thì thời gian Warning dừng. Khi map có Boss Gate: boss ra ở cổng, 2 boss 1 cổng thì boss thứ hai chờ khoảng 3 s. Các bước sau: theo TDD mục 10 (dòng 07b).

Ca test Batch 07a: quái đi vòng vật cản, không kẹt lâu; quái mờ (xuyên vật cản) đi thẳng qua; không spawn trong vật cản; dash không xuyên vật cản; đạn dừng ở vật cản, Fireball nổ; sao vẫn bị hút xuyên vật cản; layout giống nhau mỗi lần Retry; đo marker flow field.

Ca test R2.10 khi vào được màn chơi: Lightning không đánh trùng trong một chuỗi; bom không đi theo player; Main Weapon bắn đúng số viên lần lượt; boss bị đẩy ít hơn; vũ khí chỉ nhắm trong tầm; F6 nhiều lần không cộng dồn cường hóa; nhận vũ khí giữa lúc Powered được cường hóa ngay; Pistol về kích thước thường; Retry xóa vũ khí, lưỡi, bom; đo khi Projectile Count và Attack Speed cao. Console ghi kết quả. Chỉ có trong Editor và Development Build.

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
| 2026-12-04 15:35 | Batch 07a điều hướng, vật cản (commit `383aeac` ngày 2026-12-05) | Compile Passed: `Assembly-CSharp.dll` (15:35:01) mới hơn mọi file nguồn, có các class mới; `Editor.log` không có `error CS` / `warning CS` trong `Assets/00Script` |
| 2026-12-06 | 17 file sửa dở (UI đợt 1, bộ đếm sao) khi Gameplay tiếp quản | Đã gồm trong lần compile 15:35 ngày 2026-12-04: mọi file sửa lần cuối 14:24, DLL mới hơn, không có `error CS`. Không compile lại vì code không đổi |
| 2026-12-06 01:56 | Batch 05 Upgrade Pool, `LevelUpController`, popup, gỡ nâng cấp cũ | Compile Passed: `Assembly-CSharp.dll` mới (01:56:58) hơn mọi file nguồn, có `UpgradePool`, `LevelUpController`; `Editor.log` không có `error CS` / `warning CS` trong `Assets/00Script`. Trước đó `dotnet build` trên csproj tạm với DLL Unity: 0 lỗi |
| 2026-12-06 02:12 | Batch 06 StarPowerController | Compile Passed: `Assembly-CSharp.dll` mới (02:12:20) hơn mọi file nguồn, có `StarPowerController`, `StarSnapshot`; `Editor.log` không có `error CS` / `warning CS` trong `Assets/00Script`. Trước đó `dotnet build`: 0 lỗi (CS0649 ở struct `SwitchWeapon.WeaponSwitching` chỉ có trong dotnet, có từ trước) |
| 2026-12-06 02:16 | `CMB-2` sát thương chạm | Compile Passed: `Assembly-CSharp.dll` mới (02:16:57) hơn `EnemyController.cs` (02:15:33), có `TryContactDamage`; `Editor.log` không có `error CS` / `warning CS` trong `Assets/00Script`. Trước đó `dotnet build`: 0 lỗi |
| 2026-12-06 02:26 | Batch 07b bước 2–3 Hybrid Spawning | Compile Passed: `Assembly-CSharp.dll` mới (02:26:44) hơn mọi file nguồn (mới nhất 02:20), có `TryGetRiverSpawn`, `TryGetOffCameraSpawn`; `Editor.log` không có `error CS` / `warning CS` trong `Assets/00Script`. Trước đó `dotnet build`: 0 lỗi |
| 2026-12-06 02:35 | Batch 07b bước 4 Emerging | Compile Passed: `Assembly-CSharp.dll` mới (02:35:21) hơn mọi file nguồn (mới nhất 02:31), có `BeginEmerging`, `EmergingSeconds`; `Editor.log` không có `error CS` / `warning CS` trong `Assets/00Script`. Trước đó `dotnet build`: 0 lỗi |
| 2026-12-06 02:43 | Batch 07b bước 6 Boss Gate | Compile Passed: `Assembly-CSharp.dll` mới (02:43:38) hơn mọi file nguồn (mới nhất 02:42), có `BossGateWarning`, `TryReserveBossPosition`, `PickBossPrefab`; `Editor.log` không có `error CS` / `warning CS` trong `Assets/00Script`. Trước đó `dotnet build`: 0 lỗi |

### 2b. Smoke test tự động
Cách chạy và phạm vi: TDD mục 10. Chỉ kiểm logic; hình ảnh và thao tác tay vẫn cần Play Mode bằng tay.

| Ngày | Phạm vi | Kết quả |
| --- | --- | --- |
| 2026-12-07 | Lượt 1 sau khi sửa runner: bắt đầu lượt, lên cấp (nhiều cấp, click sớm, double click, ô đầy), Pause / Settings, Star Power, `CMB-2`, spawn (sông, Off-camera, Emerging, giới hạn quái), Boss Gate, chết, Retry | 51 / 53. FAIL: (1) Resume sau khi lên cấp lúc Pause thì `timeScale` = 1 dưới popup; (2) sau Retry `PlayerLevel` mới tự hủy, không có `LevelUpController` |
| 2026-12-07 | Sau khi sửa (1) `LevelUpController` mở popup ở `LateUpdate`, (2) `PlayerLevel` bản mới nhất thắng | 52 / 53; FAIL do chính bài test (quái giữ sát Hero bị vũ khí giết trước khi đủ nhịp) |
| 2026-12-07 | Sau khi giữ HP quái trong bước `CMB-2` | **53 / 53 PASS**, 37 s, không có error / exception |
| 2026-12-08 | Batch A: thêm bước Phasing (ép 150 lượt spawn ở wave ≥ 5) và ID boss prototype | **57 / 57 PASS**, 37 s; Phasing 12 / 150, không Heavy nào Phasing; boss ID `BOSS_PROTO`; không có error / exception |
| 2026-12-08 | Lần chạy cuối sau W05, WS01–WS07, W06, Batch B: builder `CombatPrefabBuilder` dựng 8 prefab và `CombatPrefabLibrary`, rồi smoke test thêm nhóm E2 (W05), E3 (bảng Sticker, alias, Powered), E4 (W06) | **92 / 92 PASS**, 46 s; không có error / exception. Chưa kiểm hình ảnh prefab bằng mắt (cần Play Mode bằng tay) |
| 2026-12-08 | Batch C: thêm nhóm E5 (event chết, vũ khí kết liễu, hai đòn cùng frame) | **97 / 97 PASS**, 41 s; không có error / exception |
| 2026-12-08 | Weapon Final Rules: thêm nhóm E6 (W01 / W02 dồn vào địch gần nhất, cooldown knockback W03, Projectile Count cộng số nguyên). Sửa test bị nhiễu: Sub Weapon của Hero (chọn ngẫu nhiên lúc lên cấp) tắt trong các nhóm test vũ khí; W05 / W06 / E6 lọc theo owner riêng; quái test sát thương chạm miễn knockback | **103 / 103 PASS** hai lần liên tiếp (49 s, 46 s); không có error / exception. Hai lần chạy sau đó Unity thoát ngay sau bước license, không vào được test |
| 2026-12-08 | Boss Pool: thêm nhóm F0 (pool từng map, map lạ, boss chưa có prefab dùng prototype) | **109 / 109 PASS**, 47 s; không có error / exception |
| 2026-12-09 | Ma trận vật cản R18: thêm nhóm E7 (W01 dội ngược, đo độ dày tường, W04 bỏ mục tiêu sau tường dày) | **112 / 112 PASS**, 48 s; không có error / exception |
| 2026-12-09 | P64: W01 lượt về đập tường thì biến mất; thêm bước kiểm tra trong E7 | **113 / 113 PASS**, 51 s; không có error / exception |
| 2026-12-09 | Dọn kỹ thuật: thêm nhóm F1 (config nạp từ asset `Resources/Config`, trúng đòn cập nhật đúng thanh máu của quái, âm thanh one-shot không dùng coroutine và trả về pool) | **117 / 117 PASS**, 52 s; không có error / exception |

## 3. Lỗi và chênh lệch còn mở
Code khác luật GDD v2.4 (implementation gap):

| Vấn đề | Mức | ID liên quan | Trạng thái |
| --- | --- | --- | --- |
| Upgrade Pool đã có code (Batch 05) nhưng chưa Play Mode; popup là chữ trên nút cũ, chưa theo UI Design | Trung bình | `LVL-2..6` | Chờ Play Mode; popup mới chờ UI Design |
| W05 Erasing Hand: hình bàn tay là placeholder (`icon_crossLarge` của kenney), chưa có art. Erase Away / Melt Down: gameplay đã báo qua `k_EnemyDied` (Batch C) nhưng chưa có VFX nào nghe event này | Thấp | W05, R11 | Art và VFX theo Asset-Manifest, Combat-VFX-Spec (session Art) |
| Star Power đúng `STP-1..5` ở code (Batch 06) nhưng chưa Play Mode; HUD chưa hiện thời gian còn lại, chưa có hiệu ứng Powered ngoài phóng to Water Gun | Trung bình | `STP`, UI chức năng | Chờ Play Mode; HUD và hiệu ứng chờ UI Design |
| Vật cản là placeholder dựng theo seed, chưa có layout thiết kế | Trung bình | `MAP-1`, `BOS-1`, P34 | Chờ asset map |
| Boss có Definition, `BossRegistry`, event telegraph, Boss Pool theo map (B01–B03 Jungle, B04–B06 Desert, B07–B09 Dungeon) nhưng chưa boss catalog nào có prefab, nên mọi map vẫn ra boss prototype | Trung bình | `BOS-1`, `BOS-4`, P30 | Mở, chờ P30 (skill boss) |
| Có Run Statistics và leaderboard (Mock) nhưng UI chưa hiển thị; chưa có ô nhập tên | Cao | `RUN`, `LDB`, `FLW-1` | Mở, UI Agent |
| Scene chưa nối dây cho thay đổi UI (Start01, Paused, GameOver thiếu tham chiếu → NullReference, không vào được game) | Cao | Gameplay | Đã sửa code (tự tìm, bỏ qua ô trống); Compile Passed; chưa Play Mode |
| Chưa có Spawn Puddle; map chưa đặt Boss Gate nên boss dùng vị trí Off-camera (đã có Warning, Emerging); chưa có VFX / UI cảnh báo cổng và hình trồi lên | Trung bình | `SPW-5`, `SPW-7`, `MAP-1` | Mở, Batch 07b bước 5, 07c (đặt cổng, vũng); VFX / UI chờ art |
| Settings chưa có Quality; animation là `Animator` frame-by-frame, gameplay gọi thẳng `_anim.SetBool` | Thấp | D17, TDD 6-ANIM-BACKEND | Mở, Batch 11–12 |
| Hình vẫn là zombie, súng, máu (`FX Blood`); tên hiển thị vũ khí, Sticker đã đổi theo R3 / R6 (2026-12-06), tên riêng từng Sticker chưa chốt (`TOM-5`) | Thấp | GDD R3, R6, Art-Direction | Mở; đổi hình theo `docs/Asset-Manifest.md` |
| UI hiện tại dùng Pixel UI pack 3, 2D Gore UI, font LiberationSans: khác `docs/UI-Design.md` | Trung bình | UI-Design | Đang thay: Pause, Settings, Main Menu, HUD (phần có sẵn), Level Up đã đổi skin (2026-12-08); còn Game Over, Map Selection, thanh máu quái, pickup. Font chốt Mali (U03 Confirmed), TMP Font Asset và tích hợp: Pending Validation. 2D Gore UI đã gỡ (2026-12-09); Pixel UI pack 3 còn ở LittleStar, BossZombie (gỡ khi hết tham chiếu) |

Known issues kỹ thuật (chi tiết TDD mục 8):

| Vấn đề | Mức | Trạng thái |
| --- | --- | --- |
| `PlayerLevel` singleton trong map prefab, Retry dựa vào Destroy trễ | Trung bình | Đã sửa 2026-12-07 (bản mới nhất thắng); smoke test PASS |
| `EnemyHpBar` Notify tới mọi thanh máu mỗi phát trúng | Trung bình | Đã sửa 2026-12-09: gọi thẳng thanh của quái đó |
| `AudioManager.GetSound` tạo coroutine mỗi phát bắn | Trung bình | Đã sửa 2026-12-09: không còn coroutine |
| `AudioManager.LoopMusic` không phát bài kế | Thấp | Đã sửa 2026-12-09: hết bài thì phát bài kế cùng nhóm |
| Chưa có trần quái (P05); tăng trưởng không giới hạn (`BLD-4`) chưa đo | Trung bình | Mở |
| `SpawnConfig`, `ProgressionConfig` chưa gán asset | Thấp | Đã sửa 2026-12-09: asset trong `Resources/Config`, chỉnh trong Inspector |
| `PlayerStats`, `PlayerBuild`, `KnockbackReceiver` được `AddComponent` lúc chạy (prefab chưa có); muốn chỉnh B32 trong Inspector thì user thêm `PlayerStats` vào Player trong 4 map prefab | Thấp | Mở |
| Vũ khí phụ gọi FX `Blood` mỗi lần trúng (Aura trúng nhiều địch mỗi nhịp) | Thấp | Mở; giữ nguyên (giới hạn hiệu ứng là quyết định Game Feel `09`), đo trong bản WebGL |
| Nhịp đánh dưới 1/(8 × FPS) bị giới hạn kỹ thuật (TDD 5-TICK) | Thấp | Ghi nhận; log cảnh báo khi chạm |
| Rủi ro bất tử gần liên tục khi Dash Tome cấp cao (P25, user chấp nhận tạm) | Thấp | Theo dõi khi playtest |
| Hình Sub Weapon, vụ nổ, tia sét, vật cản tạo lúc chạy trong `Placeholder` (`Sprite.Create`, `new Texture2D`): nợ theo luật art C-004 (TDD Decision Log 2026-12-08) | Trung bình | Đã sửa (Batch B, 2026-12-08): prefab tĩnh qua `CombatPrefabLibrary`, đã dựng, smoke test Passed; còn kiểm hình bằng mắt. Asset Module 10 đã cắt ở `~/Personal/INK-PANIC-Art/_cut/`, chưa import |

## 4. Bàn giao và việc tiếp theo
Không còn Pending thiết kế chặn phần lõi (P46 Provisional không chặn code). Ownership đã giải quyết (2026-12-06): user giao 17 file sửa dở cho Gameplay vì là logic; đã review, Compile Passed, đã commit. `CMB-2`, Batch 06, Batch 07b bước 4 và 6 không còn bị chặn. Blocker còn lại: Play Mode cần user chạy Unity; scene cần user sửa trong Inspector (xóa nút Quit ở Main Menu; xóa dòng `_entries` state 6 của `UIStateMain`; thêm nút Settings cho Pause và text wave cho Game Over nếu muốn dùng ngay, code đã bỏ qua khi ô trống).

Thứ tự (đã thống nhất 2026-12-06):
- [x] Đồng bộ GDD v2.4, TDD, UI-Contract v0.4, Project Status theo Hybrid Spawning v3 và quyết định Graphics / LOD (commit `8348663`).
- [x] GDD v2.5: catalog vũ khí, Tome (commit `0d59dc3`); TDD, UI-Contract, tài liệu Art chưa đồng bộ.
- [x] Ownership 17 file: Gameplay tiếp quản, review, Compile Passed (2026-12-06).
- [x] Commit 17 file (2026-12-06).
- [ ] User sửa scene (mục trên).
- [ ] Play Mode smoke test Batch 02–09: dash đứng yên không kích hoạt; hồi chiêu tính sau dash; không mất máu khi dash; F1–F6 nhận vũ khí, Tome, Powered; ca test 07a, R2.10; Retry xóa build.
- [x] Batch 05 code, Compile Passed (2026-12-06); [ ] Play Mode Batch 05 (ca test ở mục 1).
- [ ] User xóa component `PopUpManager` và các asset `UpgradeStats` khỏi scene (không còn dùng), sau đó xóa hai script.
- [x] Đổi tên hiển thị trong `WeaponCatalog`, `TomeCatalog` theo GDD R3 / R6; Tome hiện là "<thuộc tính> Sticker" (2026-12-06).
- [x] Batch 07b bước 2–3 code, Compile Passed (2026-12-06); [ ] Play Mode (ca test ở mục 1).
- [x] Batch 06 code, Compile Passed (2026-12-06); [ ] Play Mode Batch 06 (ca test ở mục 1).
- [ ] User xóa object Rifle khỏi 4 map prefab, sau đó xóa `Rifle.cs`, `Rifle.asset`.
- [x] `CMB-2` code, Compile Passed (2026-12-06); [ ] Play Mode (ca test ở mục 1).
- [x] Batch 07b bước 4 Emerging code, Compile Passed (2026-12-06); [ ] Play Mode (ca test ở mục 1).
- [x] Batch 07b bước 6 Boss Gate code, Compile Passed (2026-12-06); [ ] Play Mode (ca test ở mục 1).
- [ ] Batch 07b bước 5 khi có vũng trên map thử; 07c đặt Boss Gate, vũng, biên sông trên Jungle, Desert.
- [ ] Playtest, cân bằng (P33, P05, P25, B48–B53).
- [ ] Spine license / version (user) → Batch 11 pilot Hero + một Common Monster.
- [ ] Build WebGL đầu tiên, đo theo TDD mục 7; benchmark animation → Batch 12 (Quality, Hybrid LOD).
- [ ] Batch 07c map production (Art / Map); tạo project Supabase (user), tới lúc đó dùng Mock repository.
- [ ] Pilot style INK PANIC! (`docs/UI-Design.md` mục 9): nút C01, thẻ C04, icon W00, logo A03, Hero A14 → user duyệt → sinh asset theo batch.
- [ ] Chốt UI Pending U01–U11 (`docs/UI-Design.md` mục 10) và GDD P46.

Handoff cho UI & Art (tài liệu của họ, Gameplay không sửa): bake Sprite Common Monster từ cùng rig Spine; VFX cảnh báo Boss Gate và VFX trồi lên; sông phủ dải 2,5 unit trong mép nền; G02 Spawn Puddle; Death Puddle chỉ là VFX; nút Quality và trạng thái đang chuẩn bị (UI-Contract mục 8). `docs/Spine-Standard.md` (Draft, chưa commit): phần B đã gộp vào TDD 6-ANIM-BACKEND; phần A là ứng viên cho Base Animation, chờ user duyệt; file giữ nguyên.

### Đổi tên hiển thị khi publish (chưa làm, cần user duyệt)
Đã đổi trong tài liệu. Chưa đổi (định danh hoặc nơi publish):
- `ProjectSettings/ProjectSettings.asset` `productName: Top Down Shooting Project` (tiêu đề tab WebGL, tên build).
- `README.md`: tiêu đề "Top Down Zombie Shooter" và mô tả gameplay cũ (zombie, 50 sao, đổi súng).
- Trang itch.io: tên, mô tả, ảnh bìa, tag.
- Repository slug (đề xuất `ink-panic`), `companyName`, bundle identifier: không đổi nếu chưa có migration review.
- Không đổi: save key PlayerPrefs (`PlayerName`, âm lượng), `map_id` và bảng Supabase, class, namespace.

## Phụ lục: giá trị thử đang dùng (ảnh chụp 2026-12-06)
Nguồn chính thức là data (TDD mục 5); bảng này chỉ để đọc nhanh.

| B | Giá trị |
| --- | --- |
| B01–B04 | Tốc độ 4; dash +7 trong 0,15 s; hồi 3 s |
| B05 | HP 100 |
| B06 | Đạn 20 unit/s, sống 2 s |
| B07 | Star Power 5 s |
| B08 | Pistol 50 dmg, 0,4 s/phát; Rifle 50 dmg, 0,2 s/phát |
| B09 | Sát thương chạm mỗi 1 s mỗi quái (thử) |
| B10 | `_enemyAtkRange` 0,5 (bình phương, ≈ 0,71 unit) |
| B11 | Zombie 100 HP, 3 unit/s, 10–15; zombie khó 150 HP, 2 unit/s, 18–25; boss 500 HP, 2 unit/s, 20–25 |
| B12–B14 | 4 s; 3 cây cách 0,5 s, 20 dmg, 5 unit/s, báo hiệu 1,5 s; lao 10 unit/s trong 0,25 s, hồi 2 s |
| B15 | 100 EXP, 5 sao (`BossCatalog`) |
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
| B40 | Placeholder: Jungle 12%, Desert 7%, Dungeon 25% |
| B41 | Từ wave 5, 10% lượt spawn là Phasing (dựng trên Normal); phần còn lại Normal / Heavy 80 / 20 |
| B42 | Boss kháng knockback 0,7 |
| B43 | Boomerang 8, Fireball 10, Lightning 7 unit |
| B48–B53 | Có trong code: tỉ lệ 30 / 35 / 35, khoảng cách tối đa 9 unit, bò bằng tốc độ quái, sông 2,5 unit (`_offScreenDistance`). Emerging quái thường 0,5 s; boss Warning 2 s, Emerging 1 s. Chưa có: lề camera 2 / khoảng tối thiểu 3 cho Puddle |
| Knockback (P26) | Lực 1 = 4 unit/s trong 0,15 s; boss chịu `× (1 − 0,7)`, đang dùng skill thì không bị đẩy (P42) |
