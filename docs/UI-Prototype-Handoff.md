# UI Prototype Handoff – INK PANIC!

Ngày: 2026-12-09 · Nguồn sự thật thiết kế: `docs/UI-Design.md` (layout, component), `docs/UI-Contract.md` (dữ liệu), `docs/Asset-Manifest.md` (asset). File này mô tả **hiện trạng đã dựng trong Unity** để một AI khác làm prototype / mockup, chỉnh lại rồi gửi về. Không phải tài liệu thiết kế thay UI-Design.

## 0. Ảnh hiện trạng (chụp thật từ Unity, 2026-12-09)
Thư mục `~/Personal/INK-PANIC-Art/UI_Review/2026-12-09_live/`, chụp bằng `Assets/Editor/UiScreenshots.cs` (batch mode, không lưu scene). Dữ liệu mẫu chỉ có lúc chụp: HUD HP 64/100, EXP 40 %, wave 3, 12 sao; Level Up 3 thẻ mẫu; Game Over "Wave 7"; Settings slider 80 / 60 / 70 %.
| File | Nội dung |
| --- | --- |
| `_A_screens_16x9.png` | 7 màn ở 1920 × 1080 |
| `_B_button_states_normal_hover_pressed.png` | Main Menu, Pause, Settings, Game Over: cột trái normal, giữa hover, phải pressed (mọi nút cùng trạng thái để so) |
| `_C_aspect_4x3.png`, `_D_aspect_21x9.png` | 7 màn ở 1600 × 1200 và 2560 × 1080 (Expand) |
| `_E_enemy_hp_bars_world.png` | Thanh máu quái (trên) và boss (dưới) ở 64 % |
| `screens/`, `states/`, `aspects/` | Từng ảnh riêng (`<Màn>_<kích thước>.png`, `<Màn>_hover.png`, `<Màn>_pressed.png`) |
| `screens/Start01_dropdown_open_runtime.webp` | Dropdown Map Selection đang mở, user chụp khi chạy (tool không dựng lại được danh sách mở trong Edit Mode) |
Ảnh **sau đợt chỉnh tỉ lệ và font** (so với prototype v2, 2026-12-09): `~/Personal/INK-PANIC-Art/UI_Review/2026-12-09_polish/`: `_A_before_after_16x9.png`, `_B_before_after_4x3.png`, `_C_before_after_21x9.png`, `_D_before_after_button_states.png` (trái trước, phải sau), `pairs/` từng cặp, `after/` ảnh mới (cùng cấu trúc `screens/`, `states/`, `aspects/`). Bảng mục 4 là số **sau** đợt này.
Tên màn trong file: `MainMenu` UI-01, `Start01` UI-02, `InGameHub` UI-03, `LevelPopUp` UI-04, `Paused` UI-05, `Settings` UI-06, `GameOver` UI-07.

## 1. Quy ước toạ độ (bắt buộc giữ khi làm prototype)
- Màn tham chiếu **1920 × 1080**. Rect ghi `x, y, w, h` tính từ **góc trên trái** màn tham chiếu (y đi xuống).
- **Anchor** (cột Anchor): TL, TC, TR, BL, BC, BR = neo vào góc / cạnh màn; C = neo giữa; S = kéo giãn toàn màn. Phần tử nằm trong panel giữa màn thì neo **C** cùng panel.
- Co giãn: Canvas Scaler *Scale With Screen Size* 1920 × 1080, chế độ **Expand** (U11, user chốt 2026-12-09): layout luôn nằm trong màn; màn rộng / cao hơn chỉ thêm khoảng trống mép.
- Không bake chữ vào ảnh (trừ logo). Chữ là text trong engine.
- Chức năng chưa mở: nút vẫn đúng vị trí, **disabled**, kèm tag **COMING SOON** (băng dính `card_tape` 240 × 72 nghiêng −6°, góc trên phải của nút, chữ 20 px) – `UI-Design` §2.3.

## 2. Style
| Token | Giá trị | Dùng |
| --- | --- | --- |
| Ink (chữ, outline) | `#302630` | Mọi chữ UI mới |
| Dim | `#302630` alpha 0,55 | Lớp tối dưới popup |
| Paper | `#FFF4DC` | Panel, thẻ |
| Water | `#70C8CA` | Nút primary |
| Star | `#F5D45C` | Sao, băng dính |
| Danger | `#E56D65` | Thanh máu quái / boss |

- **Font:** chốt **Mali** (U03): Medium 500 nội dung, SemiBold 600 label / tên, Bold 700 tiêu đề / nút / số. Đã dùng trong Unity từ 2026-12-09 (`Assets/06Art/UI/Fonts/Mali/`, TMP SDF Dynamic); còn kiểm glyph tiếng Việt và WebGL.
- Cỡ chữ đang dùng: tiêu đề 64–72 Bold, nút = min(40, 42 % chiều cao nút) Bold, label slider 36 SemiBold, chữ thẻ 34 SemiBold, HUD 28–56 Bold, dòng phím 22 Medium, tag Coming soon 18 Bold.
- Viền art: `panel_paper` và `card_upgrade` vẽ ở 1/1,25 cỡ nguồn (mép rách còn ~56 px thay vì ~70 px; thử 1/1,6 thì dải mép bị kéo giãn, răng cưa phẳng nên bỏ); nét viền nút co theo chiều cao nút (nguồn 128 px) nên nút thấp không bị bóp viền.
- Nút: sprite 9-slice, trạng thái bằng **Color Tint** (normal trắng, hover kem nhạt, pressed xám kem, disabled 50 %). Chưa có art hover hay tween (U08).

### 2.1 Hiệu ứng và trạng thái đang có (xem ảnh `_B`, `_E`)
| Phần tử | Normal | Hover | Pressed | Disabled | Chuyển động |
| --- | --- | --- | --- | --- | --- |
| Nút (primary / secondary) | Sprite gốc, tint trắng `(1, 1, 1)` | Tint `(1, 0,96, 0,86)` (ấm hơn) | Tint `(0,86, 0,82, 0,74)` (tối hơn) | Alpha 0,5 | Không có (đổi màu tức thì, fade mặc định 0,1 s của Unity) |
| Nút Coming soon | – | – | – | Luôn disabled, alpha 0,5; tag băng dính vàng nghiêng −6° ở góc trên phải | Không |
| Slider | Track bút chì cao 32, fill đậm, thumb cục tẩy 56 rộng | Như normal | Như normal | – | Kéo thumb (Unity mặc định) |
| Thanh HP / EXP HUD | Nền kem + fill (Filled ngang, trái → phải) + khung | – | – | – | Fill đổi tức thì theo dữ liệu; HP bị code nhuộm đỏ → xanh |
| Thanh máu quái / boss | Nền kem + fill đỏ + khung, 0,65 × 0,1 unit; boss to gấp 2 (scale prefab) | – | – | – | Fill đổi tức thì |
| Popup (Pause, Settings, Level Up) | Hiện / ẩn tức thì, lớp dim `#302630` 55 % | – | – | – | Không có tween mở / đóng (U08) |
| Dropdown Map Selection | Khung `input_frame`, mũi tên mực | Unity mặc định | Unity mặc định | – | Danh sách bật / tắt tức thì |
Chưa có so với docs: tween nút (`UI-Design` §7 Motion, C01 hover / pressed), tween mở popup, stagger thẻ Level Up, vòng khoanh chọn, splash trên nút primary, hiệu ứng chuyển màn (A13), feedback UI-10.

## 3. Asset đã có trong Unity
| Nhóm | Đường dẫn | 9-slice (L, B, R, T) |
| --- | --- | --- |
| Panel | `Assets/06Art/UI/Common/panel_paper.png` (1024²) | 160 mọi cạnh |
| Nút primary / secondary | `Common/button_primary.png`, `button_secondary.png` (512 × 128) | 48, 40, 48, 40 |
| Thẻ nâng cấp, băng dính | `Common/card_upgrade.png` (512 × 640), `card_tape.png` | 48 mọi cạnh; – |
| Thanh | `Common/bar_frame`, `bar_empty`, `bar_fill_hp`, `bar_fill_exp`, `bar_fill_boss` (512 × 64) | 28, 0, 28, 0 |
| Slider | `Common/slider_track`, `slider_fill` (512 × 32), `slider_thumb` (128²) | 12, 0, 12, 0; – |
| Chọn map | `Common/card_map.png` (1088 × 960), `lock_overlay`, `lock`, `selected_circle`, `input_frame` (512 × 96) | 48; –; –; –; 24, 20, 24, 20 |
| Slot / HUD | `Common/slot_weapon`, `slot_sticker`, `slot_empty`, `powered_outline`, `badge_level`, `radial_frame`, `radial_fill`, `jetpack_empty`, `jetpack_fill`, `star_master`, `wave_wax`, `crosshair` | – |
| Leaderboard | `Common/tab`, `tab_underline`, `row_bg`, `row_highlight`, `separator`, `rank_gold/silver/bronze`, `status_loading/success/error/rejected/empty`, `back`, `close`, `tooltip_paper`, `panel_shadow`, `check` | tab 48/40; row, separator L/R 24; tooltip 48; shadow 160 |
| Icon | `Assets/06Art/UI/Icons/Weapon/weapon_icon_W00..W06.png`, `Icons/Sticker/sticker_icon_T01..T12.png` (256²) | – |
| Toàn màn | `MainMenu/paper_bg` (1920 × 1080), `menu_jungle_stage` (1024²), `ink_border` (1920 × 1080), `logo_ink_panic` (1024 × 384); `GameOver/ink_edge` (1920 × 1080) | – |

Lưu ý sprite panel / thẻ có lề giấy xé trong suốt khoảng 4 %: chữ đặt sát mép rect trông như đè lên mép giấy (lý do một số tiêu đề bị dời xuống, mục 4).

Chưa có (chờ gen, prompt sẵn): `book_open` và 3 ảnh map (`docs/Map-Art-Spec/07`), Hero tĩnh (HeroStage, Game Over), mask chuyển cảnh (Module 09), font Mali.

## 4. Hiện trạng từng màn
Trạng thái: **Xong** = đúng UI-Design; **Tạm** = có trên màn nhưng khác thiết kế; **Chưa** = chưa dựng.

### UI-01 Main Menu – skin xong, thiếu Hero
| ID | Rect | Anchor | Asset / nội dung | Trạng thái | Lệch UI-Design và lý do |
| --- | --- | --- | --- | --- | --- |
| BG | 0,0,1920,1080 | S | `paper_bg` | Xong | – |
| JungleStage | 965,120,810,810 | TR | `menu_jungle_stage` | Tạm | Doc: HeroStage 920,120,900,810 gồm Hero + jetpack + quái + VFX nước. Ảnh rừng vuông nên đặt 810² giữa khung; Hero, quái chưa có art |
| InkBorder | 0,0,1920,1080 | S | `ink_border`, không chặn click | Xong | – |
| Logo | 96,100,780,260 | TL | `logo_ink_panic` (giữ tỉ lệ) | Xong | – |
| Play | 160,420,640,112 | TL | `button_primary`, "PLAY" | Xong | – |
| Scores | 160,560,640,96 | TL | `button_secondary`, "SCORES", disabled + COMING SOON | Tạm | Doc: nút Leaderboard hoạt động. Chưa có UIState Leaderboard (UI-08) nên theo luật Coming soon |
| Settings | 160,680,640,96 | TL | `button_secondary`, "SETTINGS" | Xong | – |
| Controls | 96,950,800,64 | BL | Text 22 px, 1 dòng: "WASD move · Mouse aim, hold left click to shoot · E dash · Esc pause" | Tạm | Doc ghi tiếng Việt; Mali đã đủ dấu, đổi khi chốt copy |
| Quit (cũ) | – | – | Đã tắt | – | GDD D15: web không có Quit |

### UI-02 Map Selection – dựng theo thiết kế, Book tạm (2026-12-09; ảnh `~/Personal/INK-PANIC-Art/UI_Review/2026-12-09_map/`)
| ID | Rect | Anchor | Asset / nội dung | Trạng thái | Lệch UI-Design và lý do |
| --- | --- | --- | --- | --- | --- |
| BG | 0,0,1920,1080 | S | `paper_bg` | Xong | – |
| Book | 48,48,1824,984 | C | `panel_paper` (1/1,25) | Tạm | `book_open` chưa gen |
| Back | 80,80,180,72 | C | `button_secondary`, "BACK" | Xong | Doc TL → C cùng Book (4:3 tách khỏi Book) |
| Title | 480,80,960,88 | C | "CHOOSE A MAP" 64 px | Xong | Doc TC → C, như trên |
| NameLabel | 560,184,240,56 | C | "NAME" 36 px | Xong | Doc TC → C |
| NameInput | 800,176,560,72 | C | `input_frame`, Mali SemiBold 32, placeholder "Your name", tối đa 12 ký tự | Xong | Doc TC → C |
| NameError | 800,252,560,40 | C | lỗi từ `PlayerProfile.TrySetName`, màu danger 24 px | Xong | Doc TC → C |
| MapCard[i] | 120+568*i,320,544,480 | C | `card_map`; art `MapSelection/map_*` 24,24,496,310; khóa `lock_overlay` + `lock` 96²; tên 40 px 24,350,496,64; vòng `selected_circle` 80,291,385,182; status "COMING SOON" 24,420,496,40 | Xong | – |
| Start | 720,868,480,104 | C | `button_primary`; tắt khi map khóa hoặc tên sai | Xong | Doc BC → C |
| Dropdown cũ | – | – | đã tắt | – | Thay bằng thẻ map |

### UI-03 Gameplay HUD – gần đủ (2026-12-09; ảnh `~/Personal/INK-PANIC-Art/UI_Review/2026-12-09_hud/`)
| ID | Rect | Anchor | Asset / nội dung | Trạng thái | Lệch UI-Design và lý do |
| --- | --- | --- | --- | --- | --- |
| EXP | 48,24,1824,28 | TC | back `bar_empty` + fill `bar_fill_exp` (Filled ngang) + `bar_frame` | Xong | Chưa có text EXP |
| HP | 48,76,400,52 | TL | như EXP, fill `bar_fill_hp`; text "cur/max" 28 px giữa thanh | Xong | Bỏ tô màu đỏ → xanh trong `UIManager` (2026-12-09) |
| Level | 48,140,400,48 | TL | "LEVEL n" 32 px trái | Xong | `UIManager._levelText`, đọc `PlayerLevel.Level` khi EXP đổi |
| Wave | 760,76,400,64 | TC | "WAVE n" 48 px | Xong | – |
| Timer | 760,144,400,48 | TC | "mm:ss" 32 px SemiBold | Xong | `UIManager._timerText`, ghi lại mỗi giây |
| StarPower | 1496,76,376,144 | TR | icon `star_master` 96²; thanh 1604,92,252,48 + "n / ngưỡng" 28 px; "POWERED ns" 1604,156,252,48 chỉ hiện khi Powered | Tạm | Fill `bar_fill_star` thụt 6 px (C07), chữ là con của fill; chưa có nền thẻ như prototype |
| WeaponRow | 48,208,400,88 | TL | 4 slot 88² gap 16: khung `slot_weapon` / `slot_empty`, icon 10,10,68,68, badge cấp 62,64,30,28, viền `powered_outline` -12,-12,112,112 | Xong | `HudBuildView`; icon theo `Definition.Id` (Main "main" → W00) |
| StickerRow | 48,312,296,88 | TL | 3 slot, khung `slot_sticker`, icon T01–T12 | Xong | Như trên |
| BossList | 600,208,720,60 | TC | Thanh boss | Chưa | Cần binding; giới hạn số thanh U05 chưa chốt |
| Dash | 1696,792,176,200 | BR | `radial_frame` + `radial_fill` (Radial 360 từ đỉnh), `jetpack_empty` + `jetpack_fill` (đầy dần từ dưới) 32,32,112,112, nhãn "DASH  E" / "DASH" | Xong | `HudDashView` đọc hồi chiêu mỗi frame |
| Crosshair | theo chuột, 40² | world | `crosshair` (A10) trên `CursorManager` | Xong | Sprite trong thế giới game, không phải UI: scale 0,247 cho cao ~40 px khi nghỉ theo orthographic size 3,42 của camera scene; `CrossHairController` co giãn 0,8 / 1,2 lần quanh scale này. Camera đổi zoom thì cỡ đổi theo. Chưa xem bằng mắt khi chơi |
| Minimap | – | – | Đã tắt | – | U01: HUD không có minimap |
| EnemyHP (world) | 0,65 × 0,1 unit trên đầu quái | world | `bar_empty` + fill `bar_fill_boss` + `bar_frame` (prefab `HpBar`, `MiniBossHPBar`) | Xong | Ảnh `_E`. Bản commit `5887830` thiếu sprite fill (ô trắng), đã sửa 2026-12-09 (chưa commit) |

### UI-04 Level Up – xong (2026-12-10; ảnh `~/Personal/INK-PANIC-Art/UI_Review/2026-12-10_screens/`)
| ID | Rect | Anchor | Asset / nội dung | Trạng thái | Lệch UI-Design và lý do |
| --- | --- | --- | --- | --- | --- |
| Dim | 0,0,1920,1080 | S | màu Dim | Xong | – |
| Panel | 72,56,1776,968 | C | `panel_paper` | Xong | Nới từ 120,100,1680,880: mép rách của sprite ăn ~45–70 px, thẻ và tiêu đề sát mép |
| Title | 480,150,960,88 | C | "LEVEL UP!" 72 px | Tạm | Doc 480,132 TC: dời 18 px để khỏi đè mép giấy; neo C để không tách panel ở 4:3 |
| Level | 720,224,480,48 | C | "LEVEL n → n+1" 36 px SemiBold | Xong | Doc TC → C cùng panel. `LevelPopUp`: cấp của popup = `PlayerLevel.Level` − `RemainingAfterCurrent` (nhiều cấp chờ thì PlayerLevel đã ở cấp cuối) |
| Card[i] | 192+520*i,300,496,580 | C | `card_upgrade` + `card_tape`; C04: tag 24 px (NEW WEAPON / NEW STICKER / UPGRADE), icon 200² theo `BuildIconCatalog`, tên 36, "Lv. a → b" 30, stat 52 ("cũ → mới", Sticker mới "+8%", vũ khí mới "NEW!"), description 28 tự co tới 18 (tên thuộc tính hoặc mô tả vũ khí mới), PICK trên `button_primary` | Xong | Cả thẻ là nút; PICK chỉ là nhãn. Chưa có tween hiện lần lượt, vòng khoanh khi chọn |

### UI-05 Pause – xong
| ID | Rect | Anchor | Asset / nội dung | Trạng thái |
| --- | --- | --- | --- | --- |
| Dim | 0,0,1920,1080 | S | màu Dim | Xong |
| Panel | 560,176,800,664 | C | `panel_paper` (nới từ 600,220,720,640 vì mép rách) | Xong |
| Title | 680,270,560,80 | C | "PAUSED" 64 px | Xong |
| Resume | 720,390,480,96 | C | `button_primary` | Xong |
| Settings | 720,510,480,96 | C | `button_secondary` (mới thêm) | Xong |
| MainMenu | 720,630,480,96 | C | `button_secondary` | Xong |

### UI-06 Settings – xong, có thêm Quality
| ID | Rect | Anchor | Asset / nội dung | Trạng thái | Lệch UI-Design và lý do |
| --- | --- | --- | --- | --- | --- |
| Panel | 440,96,1040,888 | C | `panel_paper` | Xong | Nới (bản đầu 480,150,960,780) vì mép rách |
| Title | 600,180,720,80 | C | "SETTINGS" | Xong | – |
| SliderRow[i] | 600,290+125*i,720,104 | C | label 0,0,480,40 (36 px); value 560,0,160,40 "n%" 32 px phải (`Settings01`); track 0,52,720,32; thumb 56 rộng; Master, Music, SFX | Xong | Track 32 / thumb 56 thay 24 / 48 của C11 (giữ từ bản trước) |
| Quality | 720,680,480,80 | C | disabled + COMING SOON | Xong | GDD D17, code Batch 12 |
| Back | 720,800,480,80 | C | `button_secondary` | Xong | – |

### UI-07 Game Over – xong trừ HeroStage (2026-12-10; ảnh `~/Personal/INK-PANIC-Art/UI_Review/2026-12-10_screens/`)
| ID | Rect | Anchor | Asset / nội dung | Trạng thái | Lệch UI-Design và lý do |
| --- | --- | --- | --- | --- | --- |
| InkFrame | 0,0,1920,1080 | S | `ink_edge`, chặn click | Xong | – |
| Panel | 96,64,1728,952 | C | `panel_paper` | Xong | – |
| Title | 400,136,1120,96 | C | "TOO MUCH INK!" | Tạm | Doc 400,96 TC: dời 40 px khỏi mép giấy, neo C cùng panel |
| HeroStage | 144,224,640,480 | C | – | Chưa | Chờ Hero lúc thua |
| Stats | 840,224+70*i,880,70 | C | "WAVE n" 56 px; "TIME mm:ss", "KILLS n", "LEVEL n" 40 px SemiBold; canh trái | Xong | `GameOver` đọc `RunResult` (`RunEnded`, `LastResult`); bỏ `_spawnerStats` |
| Rank | 840,520,880,64 | C | "RANK #n" 40 px, trống khi chưa có hạng | Xong | `SubmitStatus.Rank` |
| BuildLabel | 840,600,880,40 | C | "FINAL BUILD" 30 px | Xong | – |
| BuildRow | 840+104*i (+16 từ ô 5),656,88,88 | C | 4 ô vũ khí + 3 ô Sticker như C06 HUD, icon theo `BuildIconCatalog`, badge cấp | Xong | Ô trống `slot_empty` |
| SubmitStatus | 840,764,560,72 | C | C12: icon `status_*` 48² + chữ 28 px (Sending score... / Score submitted / Could not send the score / Score not accepted); ẩn khi Idle | Xong | `LeaderboardService.SubmitStatusChanged` |
| Resubmit | 1424,764,296,72 | C | `button_secondary` "SEND AGAIN", chỉ hiện khi `NetworkError` | Xong | Gọi `RetrySubmit()` |
| Retry | 240,840,448,96 | C | `button_primary` | Tạm | Doc BC → neo C cùng panel; nâng 40 px khỏi mép rách đáy |
| Scores | 736,840,448,96 | C | disabled + COMING SOON (băng dính ở góc dưới) | Tạm | Chưa có UI-08. Băng dính đặt góc dưới vì ở góc trên nó đè dòng SubmitStatus |
| Home | 1232,840,448,96 | C | `button_secondary` (nút Main Menu cũ) | Tạm | Doc BC → C |

### UI-08 Leaderboard, UI-09 Build Detail, UI-10 Feedback – Chưa
Theo UI-Design §4 nguyên văn. UI-08, UI-09 cần UIState mới (U07); UI-10 cần banner (có asset), mask chuyển cảnh (chưa có) và hook "Kế hoạch".

## 5. Lệch chung so với docs và lý do
| Lệch | Lý do |
| --- | --- |
| Nội dung trong panel giữa màn neo C thay vì TC / BC | Neo mép làm chữ, nút tách khỏi panel ở 4:3 và 21:9 |
| Vài tiêu đề dời 18–24 px xuống; panel Pause, Settings, Level Up to hơn doc; nút Game Over cao hơn 40 px | Sprite giấy có mép xé ~70 px nguồn (prototype vẽ khung viền 4 px nên cùng rect trông thoáng hơn) |
| Text tiếng Anh | Giữ copy hiện tại; Mali đủ dấu nên có thể đổi sang tiếng Việt khi chốt copy |
| Hover chỉ đổi màu | Chưa có art hover và thư viện tween (U08) |
| Object UI cũ chỉ tắt, không xóa | Giữ an toàn; gỡ pack cũ khi hết tham chiếu (Asset-Manifest §3) |

## 6. Việc cho AI làm prototype
1. Dựng mockup tĩnh từng màn ở 1920 × 1080 bằng asset mục 3 (có thể kiểm thêm 4:3 và 21:9 theo luật Expand). Ưu tiên các ô **Chưa** và **Tạm**: UI-02 thẻ map + ô tên, HUD hàng slot / timer / Star Power / Dash / BossList, thẻ Level Up theo C04, Game Over đủ thông tin, UI-08, UI-09.
2. Giữ quy ước mục 1, palette mục 2, luật Coming soon; không bake chữ; không thêm chức năng ngoài GDD.
3. **Gửi lại** theo đúng mẫu bảng ở mục 4 cho mỗi màn: ID, rect `x,y,w,h` (1920 × 1080, góc trên trái), anchor, asset / nội dung, trạng thái; kèm danh sách chỗ đổi so với file này và lý do; asset mới cần gen (tên file, kích thước, 9-slice). Ảnh mockup đính kèm nếu có.

## 7. Lỗi đang thấy trên ảnh (chưa sửa)
| Màn | Lỗi | Nguyên nhân | Cần |
| --- | --- | --- | --- |
| UI-02 | (Đã sửa 2026-12-09) Danh sách dropdown nền vàng mọi dòng, thanh cuộn đen, hover đổi sang sprite 2D Gore UI | Nền dòng hiện sẵn; scrollbar dùng sprite pack cũ; Sprite Swap cũ | Nền dòng chỉ hiện khi hover / chọn, list cao vừa 3 dòng (64 px), scrollbar ẩn, Color Tint |
| UI-03 | (Đã sửa 2026-12-09) Thanh HP nhuộm đỏ → xanh; wave thiếu chữ "WAVE" | `UIManager` | Bỏ tô màu, format "WAVE {0}" |
| UI-07 | Ô wave trống khi chơi | `_spawnerStats` không gán được | Sửa code UI |
| Mọi màn | (Đã sửa 2026-12-09) Font tạm, chữ sát mép giấy | LiberationSans; mép rách của panel | Mali + nới panel (ảnh `2026-12-09_polish`) |
| UI-06 | Track slider vẫn mảnh dù rect cao 32 | Art `slider_track` chỉ là nét bút ~18 px | Gen lại nếu muốn giống prototype (mục 8) |

## 8. Prompt gen tùy chọn: khung gọn như prototype v2 bản C
Chỉ cần nếu muốn bỏ mép giấy rách để giống bản C Textured (viền mực mảnh, góc bo lệch nhẹ, bóng đổ phẳng). Giữ giấy rách thì không cần gen. Mỗi prompt một asset, theo mẫu `docs/Asset-Manifest.md` §4; đích `Assets/06Art/UI/Common/` (đổi tên file cũ hoặc thêm hậu tố `_clean` rồi đổi tham chiếu trong tool).

**A04 `panel_paper_clean`** (1024 × 1024, 9-slice 96 mọi cạnh)
```
Create A04 panel_paper_clean, isolated UI panel, 1024x1024, transparent background.
Hand-drawn cream notebook paper card (#FFF6E2) with faint pale blue ruled lines and soft paper grain,
one continuous wobbly dark plum ink outline (#49334F) about 10 px thick, slightly uneven rounded corners
(radius 28-40 px, each corner a little different), flat offset shadow 14 px down-right in #49334F at 20% opacity.
Straight edges, no torn or curled paper, no tape, no doodles inside; the inner 832x832 area must be plain paper
so it can stretch. Outline and shadow stay within 64 px of the image edge.
No text/numbers, no glossy/3D, no extra objects. Output one asset.
```
**A06 `button_primary_clean` / `button_secondary_clean`** (512 × 128, 9-slice L/R 48, T/B 40)
```
Create A06 button_primary_clean, isolated rounded-rectangle button, 512x128, transparent background.
Flat water-blue fill (#70C8CA) with light wax crayon texture, one wobbly dark plum ink outline (#49334F) 8 px thick,
corner radius ~24 px slightly asymmetric, solid hard shadow 7 px straight down in #49334F (no blur).
Inner area plain so it can stretch horizontally. No text, no icons, no highlight gloss. Output one asset.
```
Bản secondary: giống hệt, fill kem `#FFF4DC`.

**A06 `card_upgrade_clean`** (512 × 640, 9-slice 48 mọi cạnh): như `panel_paper_clean`, fill `#FFF9E9`, viền 8 px, bóng 8 px, không dòng kẻ.

**A09 `slider_track_clean`** (512 × 48, 9-slice L/R 24): thanh bo tròn cao 32 px, fill nâu giấy `#D4B995`, viền mực 6 px `#49334F`.
