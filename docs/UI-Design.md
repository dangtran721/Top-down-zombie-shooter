# UI Design – INK PANIC! (Scribble Splash UI)

Phiên bản: v1.1 (2026-12-04) · Theo GDD v2.3 Draft, TDD v2.0, `docs/UI-Contract.md` v0.3, `docs/Art-Direction.md` v1.0.
Nguồn: đặc tả "INK PANIC! — Scribble Splash UI v1.1" (user cung cấp 2026-12-04), gộp vào đây và đối chiếu với tài liệu hiện hành.
Chủ tài liệu: UI Agent. Trạng thái: **Designed** (direction đã chốt; layout là production baseline đề xuất, **chưa kiểm chứng trong Unity**). Chưa có màn nào dựng theo tài liệu này; hiện trạng code ghi ở `docs/Project Status.md`.

## 0. Phạm vi và nguồn sự thật
| Tài liệu | Sở hữu |
| --- | --- |
| `docs/GDD.md` | Luật gameplay, feature availability, navigation (`FLW`), mục "UI chức năng" |
| `docs/TDD.md` | uGUI + TMP, `UIStateMain`, lifecycle, performance |
| `docs/UI-Contract.md` | Field, event, action giữa Gameplay và UI |
| `docs/Art-Direction.md` | Branding, world, nhân vật, vũ khí, quái, VFX, chuẩn asset |
| `docs/Asset-Manifest.md` | Danh sách asset (ID, kích thước, đường dẫn, trạng thái Reuse/Modify/New/Obsolete); nguồn dùng chung cho Asset Production Agent và UI Assembly Agent |
| **Tài liệu này** | Layout, visual component, UI motion, quy ước dựng (rect, anchor, pivot, hierarchy) |
| `docs/Project Status.md` | Kết quả dựng, test, đo |

Quy tắc:
- Không tự thiết kế lại layout đã đặc tả. Thấy conflict, thiếu component hoặc lỗi responsive thì ghi vào mục 10 và báo trước khi đổi.
- UI không tự tính sát thương, nâng cấp, cấp, xếp hạng, Star Power; chỉ bind dữ liệu theo UI-Contract, không tạo API hay event mới.
- Không có minimap trong layout này (xem mục 10, U01), shop, Quit (D15), meta progression.
- Đổi tên hiển thị (INK PANIC!, Water Gun, Sticker...) không đổi Asset ID, Item ID (`main`, `W01`..`W06`, `T01`..`T12`), Map ID, class, namespace, save key, leaderboard namespace.

## 1. Branding
- Tên game: **INK PANIC!** (GDD R3). JUST SURVIVE! chỉ còn là tên lịch sử.
- Design system: Scribble Splash UI. World: Scribble Ink World. Hero: Water Kid.
- Tagline đề xuất: "Splash the Ink. Save the Drawing!" (không bắt buộc hiện trên màn).
- Logo A03 `logo_ink_panic`: đặc tả ở `docs/Art-Direction.md` mục 1. Hiển thị trong rect Logo của UI-01 (780×260), không méo.
- Chỗ hiện tên game: Main Menu (logo), tiêu đề trang WebGL, metadata itch.io (liệt kê ở `docs/Project Status.md` mục "Đổi tên hiển thị"). Không thêm màn chỉ để hiện branding.

## 2. Visual language
- Bốn lớp nghĩa:
  - **Sketchbook**: nền giấy, nét bút, chữ viết tay, sticker.
  - **Ink Chaos**: nguy hiểm, cảnh báo, quái, thua.
  - **Toy Box**: vũ khí, sticker nâng cấp, trang bị Hero.
  - **Water**: hành động tích cực, tương tác, sức mạnh.
- Nét đen chồng, lệch, nguệch ngoạc thật sự như trẻ con vẽ; tô sáp không kín, lem nhẹ, texture giấy. Không phải clean vector phủ noise; không glossy, 3D, khung fantasy, sci-fi.
- Text động rõ ràng, không nghiêng quá mức. Hitbox thẳng và ổn định, không theo hình nét vẽ.

### 2.1 Palette (baseline đề xuất, so với art reference trước khi khóa)
| Token | Hex | Dùng cho |
| --- | --- | --- |
| paper | #FFF4DC | Nền giấy |
| paper-light | #FFF9EB | Panel sáng, ô nhập |
| outline | #302630 | Nét viền |
| ink | #49334F | Mực, nguy hiểm, quái |
| water | #70C8CA | Nước, hành động tích cực |
| water-deep | #619FD3 | Nước đậm, trạng thái nhấn |
| star | #F5D45C | Sao, Star Power, chữ PANIC! |
| hp | #A8C75B | Thanh HP |
| danger | #E56D65 | Cảnh báo, HP thấp, lỗi |
| sticker | #C49BCF | Sticker (Tome) |
| muted | #625553 | Text phụ, disabled |

### 2.2 Typography
| Vai trò | Cỡ (px ở 1920×1080) |
| --- | --- |
| Display (tiêu đề lớn) | 64–112 |
| Heading | 48–64 |
| Button | 32–40 |
| Body | 26–32 |
| HUD | 24–32 |
| Caption | 22–24 |

- **Font chốt (U03, user 2026-12-08): Mali** (Google Fonts, giấy phép SIL OFL), dùng thống nhất cho mọi text UI và gameplay:
  - Medium 500: mô tả, tooltip, nội dung thường, ô nhập.
  - SemiBold 600: label, tên Weapon / Sticker, tên người chơi.
  - Bold 700: tiêu đề, nút, HP, Level, Damage và chỉ số nổi bật.
  - Phải đủ tiếng Việt, chữ hoa / thường, chữ số, ký hiệu gameplay. Logo vẫn là sprite; layout và ngôn ngữ UI giữ nguyên.
  - Ba TMP SDF Font Asset (500, 600, 700) ở `Assets/06Art/UI/Fonts/Mali/`: SDFAA, sampling 90, padding 9, atlas 1024² Dynamic (glyph nạp khi vẽ). Đã gắn cho mọi text do `UiSkinBuilder` dựng (2026-12-09). Đủ 178 chữ cái tiếng Việt ở cả ba độ đậm (kiểm `HasCharacters`, 2026-12-09), không cần fallback cho tiếng Việt. Còn kiểm độ đọc và WebGL (**Pending Validation**).
- Font TMP **phải** có glyph chữ có dấu (tiếng Việt, Latin mở rộng) vì tên người chơi cho phép chữ có dấu (GDD `LDB-8`), dù UI không localization.
- Không bake text vào ảnh, trừ logo.

### 2.3 Chức năng chưa mở (user chốt 2026-12-08)
Nút hoặc mục của chức năng chưa có (chưa có màn, UIState hay dữ liệu) vẫn hiện đúng vị trí layout, ở trạng thái disabled, kèm tag **COMING SOON** (băng dính `card_tape` + text, không bake chữ). Không gắn click handler, không để nút chết trông như bấm được. Hiện áp cho nút Scores ở Main Menu (Leaderboard chưa có UIState); áp tiếp cho Scores ở Game Over và các chức năng chưa mở khác. Map Dungeon khóa theo GDD vẫn dùng trạng thái khóa của thẻ map (C05).

## 3. Coordinate contract (UI Assembly)
- Reference 1920×1080, landscape 16:9. Mọi rect là **x, y, w, h**, origin **top-left**, đơn vị reference pixel (không phải world unit). Rect là layout bounds, không tính phần VFX tràn ra.
- Parent mặc định là ScreenRoot. Rect con cũng ghi tọa độ tuyệt đối để dễ kiểm tra.
- Safe margin 48. Spacing 8 / 16 / 24 / 32 / 48. Hit area tối thiểu 64×64, không phụ thuộc alpha.
- Background và overlay stretch toàn viewport.
- CanvasScaler: Scale With Screen Size, reference 1920×1080, match 0.5 là candidate. Dùng safe frame giữ tỉ lệ 16:9 nằm trọn trong viewport cho layout; background fill phần dư; không crop text. HUD neo theo mép safe frame; modal ở giữa. Kiểm tra 16:9, 16:10, 4:3, ultrawide. Không ép camera gameplay theo UI frame.
- Đổi rect sang RectTransform:
  - Anchor top-left trong parent: pivot (0, 1), `anchoredPosition = (x - parentX, -(y - parentY))`, `sizeDelta = (w, h)`.
  - Anchor right / bottom / center: tính offset tương ứng từ rect reference; không dùng tọa độ tuyệt đối như screen pixel lúc chạy.
- LayoutGroup dùng cho hàng / cột lặp lại. Không vừa để LayoutGroup điều khiển rect con vừa tween layout: tween phần visual con.
- Z-order (thấp → cao): world < world HP / telegraph < HUD < feedback banner < modal dim < modal panel < tooltip < transition. Cursor UI trên cùng khi phù hợp; crosshair gameplay chỉ khi đang chơi.
- Image trang trí `raycastTarget = false`; overlay chặn input theo contract; không tạo Canvas riêng cho từng widget (TDD, `PERF-UI-CANVAS`).

### 3.1 Hierarchy đề xuất
```
Canvas/ScreenRoot/{Menu, MapSelect, HUD, GameOver, Leaderboard}
Canvas/ModalRoot/{LevelUp, Pause, Settings, BuildDetail}
Canvas/FeedbackRoot
Canvas/TransitionRoot
```
Giữ `UIStateMain` và scene hiện có. Tên hierarchy là baseline, không bắt buộc rename code. HUD đổi mỗi frame (timer, dash) nên tách sub-canvas động theo `PERF-UI-CANVAS` (quyết khi dựng, ghi TDD).

### 3.2 Ánh xạ màn ↔ `UIState` hiện có
| Màn | `UIState` | Ghi chú |
| --- | --- | --- |
| UI-01 Main Menu | `MainMenu` (0) | Skin mới (2026-12-08); Scores = Coming soon tới khi có UI-08 |
| UI-02 Map Selection | `Start01` (1) | Skin tạm (2026-12-09): nền giấy, tiêu đề, dropdown, Start, Back; chờ `book_open`, thẻ map, ô tên |
| UI-03 HUD | `InGameHub` (3) | HUD hiện theo `UIManager._hudStates`; skin mới cho EXP, HP, wave, sao (2026-12-08) |
| UI-04 Level Up | `LevelPopUp` (8) | Skin mới (2026-12-08) |
| UI-05 Pause | `Paused` (2) | Skin mới (2026-12-08) |
| UI-06 Settings | `Settings` (4) | Back = `UIStateMain.Back()` (D16); skin mới, Quality = Coming soon |
| UI-07 Game Over | `GameOver` (7) | Skin mới (2026-12-09); Scores = Coming soon |
| UI-08 Leaderboard | chưa có | Cần thêm state; số 5, 6 đang bỏ trống |
| UI-09 Build Detail | chưa có | Modal trên Leaderboard; Back một cấp cần stack hoặc state riêng (mục 10, U07) |

## 4. Screen layout
Mỗi dòng: ID | rect x,y,w,h | anchor | asset / nội dung. TL / TR / TC / BL / BR / BC / C = top-left / top-right / top-center / bottom-left / bottom-right / bottom-center / center; S = stretch. Rect là vị trí chính xác ở reference; không tự bố trí lại nếu không có lý do responsive.

### UI-01 Main Menu
Full-screen "tranh đang sống". Navigation bên trái, Hero bên phải, không có combat thật. Play → Map Selection; Leaderboard (nhãn đề xuất "Scores") → Leaderboard; Settings → Settings. Không Quit (D15). Hero idle / aim / shoot / jetpack loop là Spine candidate; nước và mực là sprite particle.

| ID | Rect x,y,w,h | Anchor | Asset / content |
|---|---|---|---|
| BG | 0,0,1920,1080 | S | A01 paper + A02 jungle illustration |
| Logo | 96,100,780,260 | TL | A03 logo INK PANIC! |
| Play | 160,420,640,112 | TL | C01 primary |
| Leaderboard | 160,560,640,96 | TL | C02 secondary |
| Settings | 160,680,640,96 | TL | C02 |
| Controls | 96,950,800,64 | BL | TMP: WASD di chuyển / chuột ngắm, giữ trái bắn / E dash / Esc pause (GDD mục 0) |
| HeroStage | 920,120,900,810 | TR | A14 Hero + jetpack + quái + water VFX |

### UI-02 Map Selection
Quyển vở mở; chọn card bằng vòng khoanh bút. Tên điền sẵn tên gần nhất (D12), kiểm tra theo `LDB-8` qua `PlayerProfile.TrySetName`. Start tắt nếu tên sai hoặc map khóa (D05). Back về Main Menu. Availability theo GDD `MAP` (Jungle, Desert mở; Dungeon khóa "Coming soon"), nên hiện đủ 3 card.

| ID | Rect x,y,w,h | Anchor | Asset / content |
|---|---|---|---|
| Book | 48,48,1824,984 | C | A04 book panel |
| Back | 80,80,180,72 | TL | C02 |
| Title | 480,80,960,88 | TC | TMP |
| NameLabel | 560,184,240,56 | TC | TMP |
| NameInput | 800,176,560,72 | TC | C08 input |
| NameError | 800,252,560,40 | TC | TMP (lỗi từ `TrySetName`) |
| MapCard[i] | 120+568*i,320,544,480 (i=0..2) | C | C05 + A05 map art (thể hiện Forest Islands / Scattered Ruins: `docs/Map-Layout-Spec/10`) |
| Start | 720,868,480,104 | BC | C01 |

### UI-03 Gameplay HUD
Không có panel lớn dưới màn; sông mực có thể xuất hiện ở mọi mép camera nên HUD không che mép bằng panel đặc. Không phải minimap. HP, EXP, wave, timer, build, dash, sao lấy từ contract; không tự tính. Boss bar lặp theo boss đang sống, không bỏ boss khi có nhiều boss (mục 10, U05).

| ID | Rect x,y,w,h | Anchor | Asset / content |
|---|---|---|---|
| EXP | 48,24,1824,28 | TC | C07 fill + TMP |
| HP | 48,76,400,52 | TL | C07 |
| Level | 48,140,400,48 | TL | TMP |
| WeaponRow | 48,208,400,88 | TL | 4 C06 slot (Main + 3 Sub), 88×88, gap 16 |
| StickerRow | 48,312,296,88 | TL | 3 C06 slot (Sticker = Tome), 88×88, gap 16 |
| Wave | 760,76,400,64 | TC | TMP |
| Timer | 760,144,400,48 | TC | TMP |
| BossList | 600,208,720,60 (dòng đầu) | TC | C07 tên boss + HP; xếp chồng gap 8 |
| StarPower | 1496,76,376,144 | TR | C09 tiến độ sao + thời gian Powered |
| Dash | 1696,792,176,200 | BR | C10 jetpack radial + nhãn phím |
| Crosshair | theo con trỏ, 40×40 | pointer | A10 crosshair |
| EnemyHP | world, chiếu trên đầu địch | world | C07 compact; theo GDD |

### UI-04 Level Up
Modal; gameplay dừng theo `LVL-2`, `FLW`. 3 thẻ (1–3 theo P36), chọn đúng một. Thẻ gồm category / dấu New, icon, tên, cấp hiện tại → cấp mới, thuộc tính cũ → mới, mô tả. Không tự tính giá trị. Hiện lần lượt (stagger), vòng khoanh khi chọn, icon bay vào HUD (tùy chọn); không bắt gameplay chờ animation. Khóa nút ~0,4 s sau khi hiện (UI-Contract mục 2). Nhiều cấp chờ: popup kế hiện ngay (`LVL-6`).

| ID | Rect x,y,w,h | Anchor | Asset / content |
|---|---|---|---|
| Dim | 0,0,1920,1080 | S | A04 dim |
| Panel | 72,56,1776,968 | C | C03 paper (nới từ 120,100,1680,880 để thẻ và tiêu đề không sát mép rách, 2026-12-09) |
| Title | 480,150,960,88 | C | TMP (dời 18 px khỏi mép giấy của sprite panel; neo C cùng panel) |
| Level | 720,224,480,48 | TC | TMP |
| Card[i] | 192+520*i,300,496,580 (i=0..2) | C | C04 upgrade card |

### UI-05 Pause
Modal dạng giấy nhớ. Resume, Settings, Main Menu (bỏ lượt, không gửi điểm, `RUN-4`). `Esc` theo `FLW-2`; không thêm hộp xác nhận khi chưa duyệt.

| ID | Rect x,y,w,h | Anchor | Asset / content |
|---|---|---|---|
| Dim | 0,0,1920,1080 | S | A04 dim |
| Panel | 560,176,800,664 | C | C03 (nới từ 600,220,720,640, 2026-12-09) |
| Title | 680,270,560,80 | C | TMP |
| Resume | 720,390,480,96 | C | C01 |
| Settings | 720,510,480,96 | C | C02 |
| MainMenu | 720,630,480,96 | C | C02 |

### UI-06 Settings
Back về màn đã mở Settings; mở từ Pause thì gameplay vẫn dừng (D16). Master, Music, SFX; Quality (GDD D17) hiện ở trạng thái Coming soon (§2.3) tới khi code Batch 12 có, không thêm cài đặt khác.

| ID | Rect x,y,w,h | Anchor | Asset / content |
|---|---|---|---|
| Panel | 440,96,1040,888 | C | C03 (nới từ 480,150,960,780, 2026-12-09) |
| Title | 600,180,720,80 | C | TMP |
| SliderRow[i] | 600,290+125*i,720,104 (i=0..2) | C | C11 slider (track cao 32, thumb 56) |
| Quality | 720,680,480,80 | C | C02 disabled + tag COMING SOON (§2.3) |
| Back | 720,800,480,80 | C | C02 |

### UI-07 Game Over (Run Summary)
Mực tràn → Hero sặc mực, ngồi bệt, chóng mặt, jetpack rỉ nước. Gameplay kết thúc, chụp kết quả và gửi ngay theo `FLW-3`; animation không quyết định gì. Tiêu đề "TOO MUCH INK!" là copy baseline. Hiện hạng nếu có; trạng thái gửi: đang gửi / đã gửi / lỗi + Gửi lại / Rejected (Rejected không có Gửi lại, `LDB-7`). Retry: cùng map, cùng tên. Scores: giữ kết quả khi quay lại. Home: bỏ kết quả chưa gửi (`LDB-6`).

| ID | Rect x,y,w,h | Anchor | Asset / content |
|---|---|---|---|
| InkFrame | 0,0,1920,1080 | S | A12 ink overlay |
| Panel | 96,64,1728,952 | C | C03 |
| Title | 400,136,1120,96 | C | TMP (dời 40 px khỏi mép giấy của sprite panel; neo C cùng panel) |
| HeroStage | 144,224,640,480 | C | A14 Hero defeat |
| Stats | 840,224,880,280 | C | 4 dòng Wave / Time / Kills / Level, cao 70 |
| Rank | 840,520,880,64 | C | TMP, tùy có |
| BuildLabel | 840,600,880,40 | C | TMP |
| BuildRow | 840,656,880,88 | C | 7 C06 slot rộng 88, gap 16; thêm 16 giữa hai nhóm |
| SubmitStatus | 840,764,560,72 | C | C12 status |
| Resubmit | 1424,764,296,72 | C | C02, chỉ khi `NetworkError` |
| Retry | 240,840,448,96 | C | C01 (neo C cùng panel; nâng 40 px khỏi mép rách đáy, 2026-12-09) |
| Scores | 736,840,448,96 | C | C02 Coming soon (neo C cùng panel) |
| Home | 1232,840,448,96 | C | C02 (neo C cùng panel) |

### UI-08 Leaderboard
Top 10 theo map: hạng, tên, wave, thời gian, build. Không tự sắp xếp hay xếp hạng; dữ liệu từ contract. Hạng của lượt vừa rồi nếu có. Loading / Empty / NetworkError + Retry thay phần thân bảng. Back về màn đã mở (bảng `FLW`).

| ID | Rect x,y,w,h | Anchor | Asset / content |
|---|---|---|---|
| Panel | 96,48,1728,984 | C | C03 |
| Back | 128,80,192,72 | TL | C02 |
| Title | 480,80,960,80 | TC | TMP |
| Tabs | 384,184,1152,72 | TC | 3 C13 tab rộng 368, gap 24 |
| Header | 176,280,1568,56 | C | C14 |
| Row[i] | 176,344+56*i,1568,52 (i=0..9) | C | C14 row |
| RecentRank | 176,928,1568,56 | BC | TMP |
| BodyState | 176,344,1568,556 | C | C12 + Retry ở giữa |

### UI-09 Build Detail
Popup snapshot Final Build của dòng được chọn (`LeaderboardRow.Build`), không dùng build đang chơi. Close về Leaderboard, giữ tab và vị trí cuộn. Không thêm stat cuối ngoài contract.

| ID | Rect x,y,w,h | Anchor | Asset / content |
|---|---|---|---|
| Dim | 0,0,1920,1080 | S | A04 dim |
| Panel | 360,180,1200,720 | C | C03 |
| Title | 440,224,960,80 | C | TMP |
| Close | 1440,208,72,72 | TR | C15 |
| RunInfo | 440,320,1040,88 | C | TMP tên / wave / thời gian |
| WeaponLabel | 440,440,1040,48 | C | TMP |
| WeaponRow | 440,504,1040,112 | C | 4 C06 112×112, gap 24 |
| StickerLabel | 440,640,1040,48 | C | TMP |
| StickerRow | 440,704,1040,112 | C | 3 C06 112×112, gap 24 |

### UI-10 Feedback và overlay
Không chặn input, không che telegraph của boss. Hiệu ứng nhặt sao, hồi máu và phụ thuộc với C07, C09: `docs/Pickup-Art-Spec/05`. Cảm giác Level Up, Star Power, screen feedback (ink edge khi trúng đòn): `docs/Game-Feel-Spec/07`, `08`. Gồm: báo boss xuất hiện / chết, wave, sao, dash sẵn sàng, HP thấp, nhận sát thương, hồi máu, nâng cấp, tooltip. Chỉ dùng event có trong contract (mục 7 "Presentation hook" đang là Kế hoạch); không thêm mechanic.

| ID | Rect x,y,w,h | Anchor | Asset / content |
|---|---|---|---|
| Banner | 560,340,800,112 | TC | A12 banner mực / nước |
| EdgeDamage | 0,0,1920,1080 | S | A12 viền mực |
| Tooltip | cạnh slot được hover, tối đa 480×320 | clamp | C16 |
| Transition | 0,0,1920,1080 | S | A13 wipe / spill / lật trang |

## 5. Component
Rect con là local, origin top-left của component. Scale theo bounds của component; text giữ cỡ tối thiểu và xuống dòng. Không stretch icon.

| ID | Component | Local layout / layers | States / method |
|---|---|---|---|
| C01 | Primary button | Nền giấy / nước stretch, outline, text giữa padding 24, splash overlay | normal / hover / pressed / disabled; sprite + tween |
| C02 | Secondary button | Nền giấy, outline, text giữa padding 24 | như C01 |
| C03 | Panel | Giấy 9-slice nếu nét không méo; bóng là lớp riêng | open / close tween |
| C04 | Upgrade card 496×580 | tag 24,20,448,44; icon 148,80,200,200; name 24,292,448,48; level 24,344,448,40; stat 24,392,448,64; description 24,460,448,48; pick 24,516,448,48 | new / upgrade / hover / selected / disabled; sprite + tween |
| C05 | Map card 544×480 | art 24,24,496,310; name 24,350,496,64; status 24,420,496,40; lớp khóa phủ art; vòng khoanh tên | available / locked / selected / hover |
| C06 | Build slot 88×88 | khung full; icon 10,10,68,68; badge cấp góc dưới phải 30×28; ô trống có silhouette; viền Powered là lớp riêng | empty / occupied / acquired / upgraded / powered / hover; sprite + tween; bản 112 scale theo tỉ lệ |
| C07 | Bar | khung full, fill inset 6, cắt fill theo giá trị chuẩn hóa, text giữa | empty / full / low / active; sprite + fill |
| C08 | Input | khung, TMP input padding 16, caret, viền lỗi | normal / focus / invalid |
| C09 | Star panel 376×144 | star icon 0,8,96,96; progress bar 108,16,252,48; số sao ở giữa thanh; active timer 108,80,252,48 | accumulating / active / refreshed / ended; fill + tween |
| C10 | Dash 176×200 | radial ring 0,0,176,176; icon hai bình 32,32,112,112; label 0,176,176,24 | ready / cooldown; radial + fill nước có mask; không có nhiên liệu |
| C11 | Slider row 720×104 | label 0,0,480,40; value 560,0,160,40; track 0,52,720,24; thumb 48×48 | normal / drag / focus; sprite + tween |
| C12 | Status | icon 48×48 bên trái, text phần còn lại; nút Retry riêng | loading / success / error / rejected / empty |
| C13 | Tab | nhãn giấy ở giữa, gạch chân nguệch ngoạc khi chọn | selected / normal / disabled |
| C14 | Leaderboard row 1568×52 | rank x0 w120; name x144 w600; wave x768 w200; time x992 w240; build x1256 w312; text canh giữa theo chiều dọc | normal / recent / hover; top 3 có huy chương |
| C15 | Close | icon X nguệch ngoạc ở giữa | hover / press |
| C16 | Tooltip | panel giấy, padding 24, TMP xuống dòng | show / hide; clamp trong safe frame |

### 5.1 Bind dữ liệu (theo UI-Contract v0.3)
| Component | Dữ liệu | Nguồn trong contract | Trạng thái nguồn |
| --- | --- | --- | --- |
| HUD HP | HP hiện tại / tối đa | `k_HpUpdate` | Có |
| HUD EXP, Level | EXP, EXP cần, cấp | `UIManager.ExpUpdate` → `k_ExpUpdate` `ExpSnapshot` | Một phần (Batch 05) |
| HUD Wave | wave | `UIManager.WaveUpdate` → `k_WaveChanged` | Một phần |
| HUD Timer | thời gian sống | `RunController.Instance.SurvivalSeconds` (đọc property) | Có |
| HUD Dash (C10) | hồi chiêu | `PlayerController.DashCooldownRemaining`, `DashCooldownDuration`, `IsDashing` | Có |
| HUD WeaponRow, StickerRow (C06) | Main, Sub, Tome, cấp, Powered | `PlayerBuild.Active.Build`, `PlayerBuild.Changed` | Có |
| HUD StarPower (C09) | sao, ngưỡng, thời gian còn | `k_StarCountUpdate` → `StarSnapshot`; `StarPowerController.RemainingSeconds` | Có (bind 2026-12-09, `StarText`) |
| HUD BossList | boss đang sống, HP | `BossRegistry.Active`, `BossSpawned`, `BossHpChanged`, `BossDied` | Có |
| Level Up (C04) | 3 thẻ | `k_LevelUpShown` `UpgradeChoice[]`; `LevelUpController.Instance.Choose` | Kế hoạch (Batch 05) |
| Game Over | wave, time, kill, level, build | `RunController.RunEnded(RunResult)`, `LastResult` | Có |
| Game Over SubmitStatus, Rank | trạng thái gửi, hạng | `LeaderboardService.SubmitStatusChanged`, `RetrySubmit()` | Có |
| Leaderboard | top 10 theo map | `LeaderboardService.LoadTop(mapId)`, `LeaderboardLoaded` | Có |
| Map Selection | map, khóa, ảnh | `SpawnMap.IsMapReady(int)` → `MapDefinition` | Một phần (Batch 07) |
| Map Selection tên | tên | `PlayerProfile.Name`, `TrySetName` | Có |
| Icon, tên hiển thị | theo Item ID | `Definition.Id` → Asset A15 / A16; `DisplayName` | Có (tên trong code chưa đổi, mục 10, U09) |

## 6. Asset
Danh sách đầy đủ (kích thước nguồn, đường dẫn, trạng thái, prompt) ở `docs/Asset-Manifest.md`. Tóm tắt ID dùng trong layout:

| ID | Nội dung |
| --- | --- |
| A01 | Giấy (tile, nền) |
| A02 | Tranh Jungle cho Main Menu, viền mực |
| A03 | Logo `logo_ink_panic` |
| A04 | Panel giấy, vở mở, dim, giấy tooltip |
| A05 | Ảnh xem trước 3 map |
| A06 | Nút, thẻ nâng cấp, thẻ map, tab, vòng khoanh, khóa |
| A07 | Slot vũ khí, slot sticker, slot trống, badge cấp, viền Powered |
| A08 | Khung và fill thanh, radial, jetpack, icon sao |
| A09 | Ô nhập, slider |
| A10 | Crosshair, back, close, huy chương, nền dòng, vạch ngăn |
| A11 | Icon trạng thái |
| A12 | Splash nước, splash mực, starburst, viền mực, banner, stamp |
| A13 | Mask water wipe, ink spill, lớp lật trang |
| A14 | Hero modular theo `docs/Hero-Art-Spec/` (Character Lock: reference Chibi Worker) |
| A15 | Icon vũ khí W00..W06 |
| A16 | Icon sticker T01..T12 |

## 7. Motion
| Motion | Thời lượng baseline | Cách làm |
| --- | --- | --- |
| Hover / press | 100 / 80 ms | Nghiêng, squash phần visual con |
| Modal mở / đóng | 220 / 160 ms | Scale / fade |
| Thẻ hiện ra | 200 ms, stagger 50 ms | Tween |
| Chọn / phản hồi slot | 250 ms | Vòng khoanh / stamp / pop; icon bay tùy chọn |
| Dash sẵn sàng | 250 ms | Bình nước nhún |
| Lật trang | 300 ms | Tween nhiều lớp |
| Water wipe | 320 ms | Mask / shader |
| Ink spill | 350 ms | Mask / sprite |
| Hero thua | 0,6–1,2 s | Skeletal candidate; loop chóng mặt |

- Thời lượng là baseline hình ảnh. Modal chạy khi `Time.timeScale = 0` nên tween UI dùng **unscaled time** (TDD 7-UI); không timer gameplay nào lấy từ animation.
- Bị ngắt hoặc mở lại: reset trạng thái hình ảnh, hủy tween, trả input; không thực hiện hành động hai lần.
- UI component thường không dùng Spine. Hero dùng Spine chỉ khi pilot đạt (`docs/Art-Direction.md` mục 7, `docs/Spine-Standard.md`).
- Reduced motion: ý tưởng thiết kế, không phải yêu cầu Settings mới.

## 8. Tích hợp và nghiệm thu
- Dùng uGUI / TMP / `UIStateMain` theo TDD. Bind theo contract; không lặp công thức hay xếp hạng. Timer đọc property, không broadcast mỗi frame.
- Spine `SkeletonGraphic` chỉ là candidate: cần qua license, version, mask, sorting, alpha, batching, pause và pilot WebGL.
- Pool / cull theo Base Animation và Base Performance.
- Nghiệm thu:
  - Mọi màn khớp rect ở 1920×1080; không cắt, không chồng ở 16:9, 16:10, 4:3, ultrawide.
  - Tên dài (12 ký tự, có dấu), cấp và giá trị stat lớn, nhiều boss bar, slot trống, map khóa, tên sai.
  - Loading / Empty / NetworkError / Rejected, Gửi lại, Back về màn gốc, khóa input khi Pause và Level Up.
  - Không đổi gameplay; crosshair khôi phục đúng; animation UI bị ngắt an toàn.
  - Kiểm style asset ở kích thước thật; profile bản build đích theo ngân sách TDD.
- Không ghi "đã kiểm chứng" trước khi test; kết quả ghi ở `docs/Project Status.md`.

## 9. Quy trình agent và pilot
1. Đọc tài liệu hiện hành → báo conflict (mục 10).
2. Cập nhật `docs/Asset-Manifest.md` (đường dẫn, trạng thái).
3. **Pilot style** (một lô nhỏ): C01 button, C04 card, A15 W00 icon, A03 logo, A14 Hero (pilot Spine theo `docs/Spine-Standard.md`) → user duyệt.
4. Sinh asset còn lại theo từng batch đã duyệt.
5. Dựng layout theo rect / anchor (UI Assembly Agent).
6. Bind contract.
7. Kiểm chứng và ghi Project Status.

Asset Production Agent đọc: Asset ID, đặc tả hình ảnh, kích thước, layer, state, pivot, cách animate (`docs/Asset-Manifest.md` + `docs/Art-Direction.md`). Không bake text động; không sinh cả màn hình thay cho asset rời.
UI Assembly Agent đọc: Screen ID, Component ID, Asset ID, Rect, Anchor, Pivot, Hierarchy (tài liệu này) + UI-Contract. Không đổi gameplay hay công thức.

## 10. Conflict và Pending phía UI
Mức: Cao chặn dựng màn; Trung bình cần chốt trước khi dựng màn đó; Thấp không chặn.

| ID | Mức | Vấn đề | Đề xuất (chưa duyệt) | Chặn |
| --- | --- | --- | --- | --- |
| U01 | Trung bình | (Đã xử lý 2026-12-08) Minimap UI đã tắt ở HUD mới; F04 giữ là Future | – | – |
| U02 | Thấp | EXP đặt y = 24, nằm trong safe margin 48 | Giữ (thanh mỏng, mép trên); hoặc dời xuống 48 và đẩy HUD trái xuống 24 | UI-03 |
| U03 | Trung bình | (Confirmed 2026-12-08) Font Mali 500 / 600 / 700 (§2.2) | Đã tạo 3 TMP Font Asset và gắn cho các màn đã dựng; đủ glyph tiếng Việt (2026-12-09); độ đọc, WebGL: Pending Validation | Mọi màn |
| U04 | Trung bình | Palette chưa so với art reference (pack v1.0 dùng ink #302c28, paper #f5edd9...) | So trong pilot rồi khóa | Mọi màn |
| U05 | Trung bình | Nhiều boss: BossList xếp chồng không có giới hạn; GDD không giới hạn số boss sống cùng lúc | Tối đa 3 thanh + "+N" | UI-03 |
| U06 | Thấp | Nhãn "Scores" (đặc tả) vs "Leaderboard" (GDD) | Dùng "Scores" trên nút, tên màn "Leaderboard" | UI-01, UI-07 |
| U07 | Trung bình | `UIStateMain.Back()` chỉ nhớ một cấp; Leaderboard mở từ Game Over rồi Build Detail rồi Back cần hai cấp | Build Detail là modal con của Leaderboard, không phải state | UI-08, UI-09 |
| U08 | Trung bình | Dự án chưa có thư viện tween; tween phải chạy unscaled | Tween nhỏ tự viết hoặc DOTween (cần user duyệt package) | Motion |
| U09 | Thấp | `DisplayName` trong `WeaponCatalog`, `TomeCatalog` còn tên cũ (Pistol, Fireball...) | Đổi chuỗi hiển thị trong code ở batch UI sau (Gameplay Agent sở hữu file) | Thẻ, slot, tooltip |
| U10 | Trung bình | (Đã xử lý 2026-12-09) Border 9-slice đã ghi ở `docs/Asset-Manifest.md` §5 và trong `UiSkinBuilder` | – | – |
| U11 | Thấp | (Confirmed 2026-12-09) CanvasScaler mọi canvas UI: Scale With Screen Size 1920×1080, **Expand** (layout luôn nằm trong màn, màn rộng / cao chỉ thêm khoảng trống); phần tử neo theo cột Anchor. Kiểm bằng `UiScreenshots` ở 16:9, 16:10, 4:3, 21:9 | Safe area thiết bị riêng: xét khi có nền tảng cần | – |
