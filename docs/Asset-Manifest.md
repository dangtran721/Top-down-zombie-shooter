# Asset Manifest – INK PANIC!

Phiên bản: v1.0 (2026-12-04) · Theo `docs/UI-Design.md` v1.1, `docs/Art-Direction.md` v1.0.
Nguồn dùng chung cho Asset Production Agent (sinh asset) và UI Assembly Agent (dựng màn). Asset ID cố định; đổi tên file không đổi ID.

## 0. Quy ước
- Kích thước dưới đây là **kích thước PNG nguồn**, không phải rect hiển thị. RGBA trong suốt, trừ nền.
- Xuất từng asset riêng; không dùng contact sheet làm asset runtime. Giữ silhouette và palette nhất quán giữa các batch.
- Giữ bản master gốc; trim viền trong suốt nhất quán; ghi pivot và border 9-slice vào bảng sau khi xem asset thật.
- Pivot: icon UI ở giữa; nhân vật và object world theo `docs/Art-Direction.md`.
- Không bake text động, số, bóng (nếu bóng animate riêng), hay object không liên quan.
- Dùng ảnh scribble đã có làm reference hình, không chỉ mô tả bằng chữ.
- Không sinh file rig bằng model ảnh; sinh từng phần rời rồi rig tay.
- Art là asset tĩnh đã import (Base Technical Design v1.5, `ARCH-UI` 7.2): game không tạo art lúc chạy, kể cả fallback khi thiếu asset. Hậu xử lý ảnh (crop, resize, alpha, padding, căn 9-slice) không cần hỏi; tạo artwork bằng code, kể cả bake offline, phải được user duyệt trước. Chuyển động, particle, shader effect trên sprite theo Base Animation Design (`ANIM-*`); dùng shader hoặc procedural thay artwork tĩnh phải xin duyệt.
- Prompt gen ghi đủ: tên file, đường dẫn đích, kích thước px, nền trong suốt, border 9-slice nếu có, style.
- Đích trong Unity (đề xuất): `Assets/06Art/UI/`, `Assets/06Art/Characters/`, `Assets/06Art/World/`, `Assets/06Art/VFX/`. Thư mục chưa tạo.

Trạng thái:
| Mã | Nghĩa |
| --- | --- |
| Reuse | Dùng nguyên asset có sẵn |
| Modify | Sửa từ asset có sẵn (đổi màu, thêm lớp, vẽ lại theo cùng bố cục) |
| New | Sinh mới |
| Obsolete | Asset cũ bị thay; giữ tới khi asset mới vào scene rồi mới gỡ (không tự xóa) |
| Pending | Chưa chốt thiết kế |

Nguồn có sẵn:
- Repo: `Assets/Pixel UI pack 3/`, `Assets/ZombieShooter/Sprites/`, `Assets/JMO Assets/Cartoon FX Remaster/`.
- Gói art ngoài repo: `~/Personal/JustSurvive_Art/` (concept scribble, SVG prototype, sprite sheet quái sáp màu), `~/Personal/Just Survive Scribble Art Atlas.png` (concept, không phải sprite sheet production).

## 1. UI asset (theo `docs/UI-Design.md`)
| ID | Output | Kích thước nguồn | Cách làm | Trạng thái | Nguồn có sẵn / ghi chú |
| --- | --- | --- | --- | --- | --- |
| A01 | `paper_tile`, `paper_bg` | tile 512²; bg 1920×1080 | static | New | |
| A02 | `menu_jungle_stage` (không Hero, quái, UI), `ink_border` | stage 1024²; border 1920×1080 | static layers | New | Tham chiếu: `JustSurvive_Art/05_Environment/jungle_preview_prototype.svg` |
| A03 | `logo_ink_panic` | 1024×384 | static, chỉ chữ INK PANIC! | New | Thay `JustSurvive_Art/01_Branding/logo_candidate.png` (Obsolete, chữ JUST SURVIVE!) |
| A04 | `panel_paper`, `book_open`, `dim` (màu runtime), `tooltip_paper` | panel / book 1024²; tooltip 512² | 9-slice candidate | New | Thay panel `Assets/Pixel UI pack 3/*` (Obsolete) |
| A05 | `map_jungle`, `map_desert`, `map_dungeon` | 1024×640 mỗi ảnh | static, có mực bao quanh | Imported 2026-12-09 (gen theo `docs/Map-Art-Spec/07`, thu nhỏ bằng `_tools/map_thumbs_2026-12-09.sh`); `book_open` chưa gen | Từ `JustSurvive_Art/05_Environment/{jungle,desert,dungeon}_preview_prototype.svg` + thêm Ink River |
| A06 | `button_primary`, `button_secondary`, `card_upgrade`, `card_map`, `tab`, `selected_circle`, `lock` | nút 512×128; thẻ 512×640; tab 512×128; vòng 512²; khóa 128² | static + tween | New | Thay nút Pixel UI, `2D Gore UI/Button_*` (Obsolete) |
| A07 | `slot_weapon`, `slot_sticker`, `slot_empty`, `badge_level`, `powered_outline` | 256² mỗi cái; badge 128² | static + tween | New | |
| A08 | `bar_frame`, `bar_fill_hp`, `bar_fill_exp`, `bar_fill_star`, `radial_frame`, `jetpack_empty`, `jetpack_fill`, `star_icon` | bar 512×64; radial / jetpack / star 256² | static + mask / fill | New; `bar_fill_star` imported 2026-12-09 (đã cắt từ 2026-12-08 ở `_cut/Module01` nhưng bị sót khi import) | Thay `2D Gore UI/Gauge_*`, `ZombieShooter/Sprites/Objects&Tiles/UI.png` (Obsolete) |
| A09 | `input_frame`, `slider_track`, `slider_fill`, `slider_thumb` | input 512×96; track / fill 512×32; thumb 128² | static + tween | New | |
| A10 | `crosshair`, `back`, `close`, `rank_gold`, `rank_silver`, `rank_bronze`, `row_bg`, `separator` | icon 128²; row / separator 512×64 | static | New | Crosshair thay `ZombieShooter/Sprites/Character/crosshair.png` (Obsolete) |
| A11 | `status_loading`, `status_success`, `status_error`, `status_rejected`, `status_empty` | 128² mỗi cái | static / tween | New | |
| A12 | `water_splash`, `ink_splash`, `starburst`, `ink_edge`, `banner_ink`, `banner_water`, `scribble_stamp` | hiệu ứng 512²; edge 1920×1080; banner 1024×256 | sprite / particle | New | Particle có thể mượn hệ thống của `JMO Assets/Cartoon FX Remaster` với texture mới (audit trước); ánh xạ Shared VFX (FX-*) và starburst (gen ở Style Pilot): `docs/Combat-VFX-Spec/01` |
| A13 | `water_wipe_mask`, `ink_spill_mask`, `page_turn_layers` | mask 1024²; page 1920×1080 | shader / tween candidate | `water_wipe_mask` (512², hậu kỳ từ gen), `page_turn_layers` imported 2026-12-09; `ink_spill_mask` chờ gen lại theo v2; prompt §4.1 | Hậu kỳ: `~/Personal/INK-PANIC-Art/_tools/a13_postprocess_2026-12-09.sh` |
| A14 | Hero modular: body parts H01–H19 (head, hat, eyes ×4, torso, arms, hands, legs, shoes); jetpack EQ01–EQ05 (twin tanks, connector, straps, nozzles); VFX HV01–HV09 (water jet, bubble, ink stains, dizzy stars, drips...). Súng là W00 (A15), không thuộc A14 | Theo `docs/Hero-Art-Spec/01`, `02`, `06`; pilot trước khi sinh hàng loạt | Spine (TDD `6-ANIM-BACKEND`) + sprite attachment | New | Character Lock: `JustSurvive_Art/02_Characters/Hero/Chibi Worker Animation Sprite Sheet.png` (user chốt 2026-12-08); ID con, tiến độ ở `docs/Hero-Art-Spec/` |
| A15 | `weapon_icon_W00`..`W06` | 256² mỗi cái | static | Xem mục 1.1 | |
| A16 | `sticker_icon_T01`..`T12` | 256² mỗi cái | static | Xem mục 1.2 | `JustSurvive_Art/02_Characters/Tome/Crayon Spellbook Icon Grid.png` (Obsolete: concept sách, nay là sticker) |
| A17 | Font Mali Medium 500, SemiBold 600, Bold 700 → 3 TMP SDF Font Asset | TTF từ Google Fonts (SIL OFL) | TMP SDF; atlas, padding, fallback sau kiểm chứng | Imported 2026-12-09 (`Assets/06Art/UI/Fonts/Mali/`, kèm `OFL.txt`); glyph tiếng Việt, fallback, WebGL: Pending Validation | https://fonts.google.com/specimen/Mali; giữ file OFL kèm font |

### 1.1 Icon vũ khí (A15)
Phân biệt bằng silhouette, không chỉ bằng màu xanh. ID và cơ chế giữ nguyên.

| Asset | Item ID | Tên hiển thị | Hình | Trạng thái | Nguồn |
| --- | --- | --- | --- | --- | --- |
| W00 | `main` | Water Gun | Súng nước đồ chơi có bình | Modify | `JustSurvive_Art/03_Weapons/Main/Cartoon Crayon Pistol Illustration.png`, `pistol_prototype.svg` |
| W01 | `W01` | Splash Boomerang | Boomerang đồ chơi cong | Modify | `03_Weapons/boomerang_prototype.svg` |
| W02 | `W02` | Water Orb | Quả cầu nước xoáy | New | `fireball_prototype.svg` Obsolete (lửa) |
| W03 | `W03` | Bubble Aura | Vòng bong bóng | New | |
| W04 | `W04` | Splash Chain | Các tia nước nối nhau | New | `lightning_prototype.svg` Obsolete (sét) |
| W05 | `W05` | Water Blade | **Một** lưỡi nước cong, không vẽ thành vòng | New | |
| W06 | `W06` | Water Bomb | Bóng bay nước | New | |

### 1.2 Icon sticker (A16)
Sticker là tên hiển thị của Tome; giữ ID Tome và modifier.

| Asset | Tome | Hình | Trạng thái | Nguồn |
| --- | --- | --- | --- | --- |
| T01 | Damage | Tia nước mạnh | New | |
| T02 | Attack Speed | Đồng hồ tốc độ | New | |
| T03 | Projectile Count | Chùm giọt nước | New | |
| T04 | Knockback | Mũi tên đẩy | Modify | `JustSurvive_Art/04_Tomes/knockback_prototype.svg` |
| T05 | Area | Vòng lan rộng | Modify | `04_Tomes/area_prototype.svg` |
| T06 | Projectile Speed | Giọt nước bay nhanh | New | |
| T07 | Max HP | Trái tim | New | |
| T08 | HP Regen | Trái tim có dấu cộng | New | |
| T09 | Movement Speed | Giày | New | |
| T10 | Dash Cooldown | Jetpack + đồng hồ | New | |
| T11 | Magnet | Nam châm | New | |
| T12 | EXP | Ngôi sao sáp màu | New | |

## 2. World asset (theo `docs/Art-Direction.md`, ID đề xuất mới)
Chưa có trong đặc tả UI v1.1; thêm để Asset Production Agent có một nguồn. Kích thước chốt sau pilot Hero.
Hero (A14, G09 phần dash và giọt rỉ): `docs/Hero-Art-Spec/` (Active). Pickup (G08): `docs/Pickup-Art-Spec/` (Active). Combat VFX, Shared VFX Library (A12, A13, G05, G11–G13): `docs/Combat-VFX-Spec/` (Active). Đặc tả chi tiết và ID con: quái, boss, VFX quái ở `docs/Enemy-Art-Spec/` (G03, G04, G05, G11–G13); môi trường ở `docs/Map-Art-Spec/` (A01 nền giấy, A05 thumbnail, G01, G02, G07, G10, G14, G15; tiến độ ở `09-Production-Manifest.md`). Cả hai đang Queued.

| ID | Output | Cách làm | Trạng thái | Nguồn / ghi chú |
| --- | --- | --- | --- | --- |
| G01 | Ink River: lớp nền, mép sóng, bọt | Layered sprite + shader | New | Biên map (GDD `MAP-1`) |
| G02 | Spawn Puddle: vũng, gợn, quái trồi lên | Sprite animation | New | GDD `SPW-5` |
| G03 | Quái mực thường, quái mực khó, quái xuyên vật cản | Sprite sheet | Modify | `JustSurvive_Art/02_Characters/*Monster*`, `*Slime*`, `*Bat*`... vẽ lại bằng mực sống (palette ink) |
| G04 | Boss mực | Sprite sheet | Modify / Pending | `02_Characters/Boss/*`; catalog boss là GDD P30 |
| G05 | Ink Melt (quái chết) | Sprite animation / shader / hybrid candidate | New | Không máu, không xác |
| G06 | Đạn nước, hiệu ứng từng Sub Weapon | Sprite / particle | New | Thay đạn `Bullets_20x30_v1`, `Sprites - Lasers Bullets` (Obsolete khi thay) |
| G07 | Vật cản theo theme (cây, đá, tàn tích, tường) | Static | Modify | Từ concept trong Art Atlas |
| G08 | Item: sao (PK01 Star Sticker), hồi máu (PK02 Bandage); bóng, sparkle, trail, hiệu ứng nhặt (PK03–PK08) | Static + tween; VFX sprite + particle dùng chung | New | User chốt concept 2026-12-08; ID con, tiến độ ở `docs/Pickup-Art-Spec/`. Sprite cũ của `LittleStar`, `Heal` Obsolete khi thay |
| G09 | Water Jet (dash), giọt rỉ khi thua | Particle dùng sprite giọt nước tĩnh | New | |
| G10 | Boss Gate: base, swirl, warning, emergence | Sprite / animation | New (đề xuất) | GDD `SPW-7`; `docs/Map-Art-Spec/03` |
| G11 | VFX quái trồi lên (Emerging) | Sprite / particle | New (đề xuất) | GDD `SPW-6`; `docs/Enemy-Art-Spec/06` |
| G12 | Telegraph skill boss (tròn, đường, quạt, tròn nhắm) | Shape / mask tĩnh: gen AI; tạo bằng code (kể cả bake offline) phải xin duyệt | Pending | Chờ skill boss (P30) |
| G13 | Bóng quái, boss | Static | New (đề xuất) | |
| G14 | Ink Stain (nhỏ, vừa, lớn) | Static | New (đề xuất) | `docs/Map-Art-Spec/02` |
| G15 | Ground tile, patch theo map | Static, tileable | New (đề xuất) | `docs/Map-Art-Spec/04`, `05` |

## 3. Obsolete khi asset mới vào scene
Không tự xóa; gỡ cùng commit thay thế sau khi user duyệt.
- `Assets/Pixel UI pack 3/` (panel, nút, checkmark).
- `Assets/ZombieShooter/Sprites/Objects&Tiles/UI.png`, `Assets/ZombieShooter/Sprites/Character/crosshair.png`.
- Sprite zombie, Rifle trong `Assets/ZombieShooter/` (sau khi G03 và W00 thay).
- Font mặc định LiberationSans SDF: các màn đã dựng dùng Mali (2026-12-09); gỡ khi không còn text nào tham chiếu.
- `Assets/2D Gore UI/` đã gỡ (2026-12-09, user duyệt xóa object Main Menu cũ `Quit`, `LEFT`, `TOP_LEFT`, `TOP`, `BOTTOM_RIGHT`). Pixel UI pack 3 còn ở `LittleStar` (prefab, anim; chờ Pickup art) và `BossZombie`.

## 4. Prompt template (mỗi asset một prompt)
```
Create [asset ID], isolated [object], [source dimensions/aspect], transparent background.
Match supplied Childlike Scribble reference: genuinely messy overlapping black crayon strokes,
uneven wax coloring, asymmetric hand-drawn shape, paper grain within colored regions.
Palette [tokens]. Silhouette readable at [display size]. [layers/state/pivot requirements].
No text/numbers unless logo, no clean vector, no glossy/3D, no extra objects, no baked UI layout.
Output one asset.
```
- Kèm theo prompt: đường dẫn đích trong Unity và border 9-slice (px) nếu asset co giãn.
- Sprite sheet animation: ghi số frame / lưới, ô bằng nhau, pivot cố định, không nhãn, mô tả từng pose.
- Hero modular: tư thế trung tính, tỉ lệ nhất quán, khớp chồng lên nhau, biểu cảm và vòi jetpack tách riêng; không bake tia nước.
- Agent sinh prompt không tự quyết rig cuối, không ghi đã kiểm chứng runtime.

### 4.1 Prompt A13 – mask chuyển màn (2026-12-09, v2)
Dùng cho layer Transition của UI-Design (0,0,1920,1080, trên cùng): shader / tween đọc độ xám của mask làm ngưỡng lộ dần (đen lộ trước, trắng lộ sau). Đích `Assets/06Art/UI/Transition/`; import Single channel (R), không nén, không mipmap. Mask là ảnh kỹ thuật nhưng nét phải là nét sáp, không vector trơn. v2 sau lần gen đầu `ink_spill_mask`: nền ngoài vết mực trắng phẳng, mép vết mực là bậc cứng, vân chéo quá đậm. Lỗi nhẹ còn lại xử lý bằng hậu kỳ ảnh (làm mờ vân, kéo dải xám, thêm lớp tối dần về góc); tạo mask hoàn toàn bằng code phải xin duyệt. Tải file gốc, không dùng ảnh chụp màn hình.
```
[INK PANIC! — A13 transition masks — SINGLE — v2]
OUTPUT PROTOCOL (strict): EXACTLY ONE image per reply, in order from #1; above it write "#<n> <filename> <width>x<height>"; no text, letters, numbers, UI or watermark inside the image; wait for "next"; "redo" regenerates the same number.

WHAT A MASK IS: a grayscale "reveal order" map for a screen wipe. A shader shows the new screen wherever the mask value is below a threshold that rises from 0 to 255 over time. So the gray value of every pixel = WHEN that pixel is revealed: pure black (0) first, pure white (255) last.

MASK RULES (#1 and #2):
- Grayscale only, fully opaque, square 1024x1024, edge to edge, no border or frame.
- Values change CONTINUOUSLY across the whole canvas: no flat white or flat gray areas, no plateau larger than ~5 % of the image; pure white appears only where the wipe ends.
- No hard steps between shapes and background: every shape edge is a soft gradient band about 40 px wide, so the moving edge never jumps.
- Use the full range 0–255 roughly evenly (similar area for dark, mid and light values).
- Crayon character comes from the SHAPE (wobbly organic outlines, bulges, drips) plus a very subtle wax grain (only ±8 gray levels, fine and random). No diagonal hatching, no stroke lines, no paper lines, no visible texture in the light areas.
- At any threshold the revealed area is one main connected organic shape; small separate droplets are allowed and should be revealed slightly later than the edge next to them.

#1 water_wipe_mask.png 1024x1024 — water sloshes across the screen from LEFT to RIGHT. Pure black along the left edge, rising steadily to pure white along the right edge (value ≈ x position). The iso-lines are not straight: they are a wavy splash front with 4–6 big rounded water bulges and a few rounded droplets just ahead of the front (droplets slightly darker than their surroundings). Top and bottom behave the same as the middle (no vertical gradient).

#2 ink_spill_mask.png 1024x1024 — an ink blot spreads from the CENTER to the four corners. Pure black at the center, getting lighter outward continuously all the way to pure white exactly at the four corners (the middle of each edge is light gray, not white). The iso-lines have the shape of an irregular ink splat with 6–8 rounded tendrils and a few drips; tendrils are darker than the space between them. 8–12 small splatter islands sit around the blot, each a soft dark spot slightly darker than the gray around it. The background outside the blot is NOT white — it keeps the outward gradient.

#3 page_turn_layers.png 1920x1080 — COLOR, transparent background (not a mask): one notebook page curl overlay for a page-turn transition, seen from the front. The lower-right corner of a cream page (#FFF4DC, faint pale-blue ruled lines, soft wax grain) is lifted and curling toward the upper-left along a diagonal, showing the slightly darker page back (#E9D8B8) and a soft plum shadow (#49334F at ~25 %) under the curl. Wobbly crayon outline #302630 on the curl edge only. Everything outside the page is fully transparent. No text, no doodles.

Acceptance: exact sizes; #1 and #2 grayscale with no flat areas, no hard edges, subtle grain, black and white only at the start and end of the wipe; #3 RGBA with clean alpha.
```

## 5. Theo dõi
| ID | Đường dẫn Unity | Pivot | 9-slice | Duyệt style | Ghi chú |
| --- | --- | --- | --- | --- | --- |
| A04 `panel_paper` | `Assets/06Art/UI/Common/panel_paper.png` | giữa | 160 mọi cạnh, vẽ ở 1/1,25 (`pixelsPerUnitMultiplier` 1,25; cao hơn thì mép rách bị kéo phẳng) | Đã duyệt (UI Module 01) | Pause, Settings, Level Up, Game Over; mép rách ~70 px nguồn (2026-12-09) |
| A06 `button_primary` | `Assets/06Art/UI/Common/button_primary.png` | giữa | L/R 48, T/B 40 | Đã duyệt | Pause Resume |
| A06 `button_secondary` | `Assets/06Art/UI/Common/button_secondary.png` | giữa | L/R 48, T/B 40 | Đã duyệt | Pause, Settings |
| A09 `slider_track` | `Assets/06Art/UI/Common/slider_track.png` | giữa | L/R 12 | Đã duyệt | Settings |
| A09 `slider_fill` | `Assets/06Art/UI/Common/slider_fill.png` | giữa | L/R 12 | Đã duyệt | Settings |
| A09 `slider_thumb` | `Assets/06Art/UI/Common/slider_thumb.png` | giữa | – | Đã duyệt | Settings |
| A08 `bar_frame` | `Assets/06Art/UI/Common/bar_frame.png` | giữa | L/R 28 | Đã duyệt | HUD HP, EXP (2026-12-08) |
| A08 `bar_empty` | `Assets/06Art/UI/Common/bar_empty.png` | giữa | L/R 28 | Đã duyệt | HUD |
| A08 `bar_fill_hp` | `Assets/06Art/UI/Common/bar_fill_hp.png` | giữa | L/R 28 (Image Filled) | Đã duyệt | HUD HP |
| A08 `bar_fill_exp` | `Assets/06Art/UI/Common/bar_fill_exp.png` | giữa | L/R 28 (Image Filled) | Đã duyệt | HUD EXP |
| A08 `bar_fill_star` | `Assets/06Art/UI/Common/bar_fill_star.png` | giữa | L/R 28 (Image Filled) | Đã duyệt (UI Module 01) | HUD StarPower; fill thụt 6 px trong khung (C07) |
| A08 `star_icon` (`star_master`) | `Assets/06Art/UI/Common/star_master.png` | giữa | – | Đã duyệt | HUD đếm sao |
| A06 `card_upgrade` | `Assets/06Art/UI/Common/card_upgrade.png` | giữa | 48 mọi cạnh | Đã duyệt | Level Up thẻ (2026-12-08) |
| A06 `card_tape` | `Assets/06Art/UI/Common/card_tape.png` | giữa | – | Đã duyệt | Level Up, băng dính trên thẻ |
| A12 `ink_edge` | `Assets/06Art/UI/GameOver/ink_edge.png` | giữa | – | Đã duyệt | Game Over khung mực (2026-12-09) |
| A06, A07, A08, A09, A10, A11 (phần còn lại) | `Assets/06Art/UI/Common/*.png` (slot, badge, viền Powered, radial, jetpack, wave_wax, input, tab, vòng khoanh, check, row, separator, huy chương, status, back, close, lock, card_map, lock_overlay, tooltip, panel_shadow, crosshair) | giữa | Theo `k_Borders` trong `Assets/Editor/UiSkinBuilder.cs` (input 24/20, tab 48/40, row và separator L/R 24, card_map và tooltip 48, panel_shadow 160) | Đã duyệt | Import 2026-12-09, chờ binding |
| A15, A16 | `Assets/06Art/UI/Icons/Weapon/weapon_icon_W00..W06.png`, `Icons/Sticker/sticker_icon_T01..T12.png` | giữa | – | Đã duyệt | Import 2026-12-09, chờ binding slot |
| Atlas UI | `Assets/06Art/UI/UI_Common.spriteatlasv2` (Common + Icons; không gồm ảnh toàn màn) | – | Không xoay, không tight packing, padding 4; sprite nguồn trong Common, Icons để không nén | – | Sprite Atlas V2 (project đã bật sẵn); chưa đo draw call |
| A17 Mali | `Assets/06Art/UI/Fonts/Mali/Mali-{Medium,SemiBold,Bold}.ttf` + `Mali-* SDF.asset` | – | – | U03 | SDFAA, sampling 90, padding 9, atlas 1024² Dynamic; tạo bởi `UiSkinBuilder.MaliFont` (2026-12-09) |
| A13 `water_wipe_mask` | `Assets/06Art/UI/Transition/water_wipe_mask.png` | – | – | Đã kiểm số (2026-12-09) | 512², Single Channel R, linear, không nén, không mipmap, Clamp (`UiSkinBuilder.ConfigureMask`); 4 nhóm xám 25 %, vùng phẳng lớn nhất 1,6 %, mép trái ≤3, phải ≥253 |
| A13 `page_turn_layers` | `Assets/06Art/UI/Transition/page_turn_layers.png` | – | – | Chờ duyệt | 1920×1080 RGBA, sprite nén (ngoài atlas); alpha trang kéo từ 252 lên 255; bóng dưới mép cong mờ |
| A05 `map_jungle`, `map_desert`, `map_dungeon` | `Assets/06Art/UI/MapSelection/map_*.png` | giữa | – | Chờ duyệt | 1024×640 từ ảnh gen 1585×992 (tỉ lệ 1,6 như ô art 496×310); thẻ map UI-02 |
| A01 `paper_bg` | `Assets/06Art/UI/MainMenu/paper_bg.png` | giữa | – | Đã duyệt | Main Menu nền (2026-12-08) |
| A02 `menu_jungle_stage` | `Assets/06Art/UI/MainMenu/menu_jungle_stage.png` | giữa | – | Đã duyệt | Main Menu, khung HeroStage |
| A02 `ink_border` | `Assets/06Art/UI/MainMenu/ink_border.png` | giữa | – | Đã duyệt | Main Menu phủ toàn màn |
| A03 `logo_ink_panic` | `Assets/06Art/UI/MainMenu/logo_ink_panic.png` | giữa | – | Đã duyệt | Main Menu |
