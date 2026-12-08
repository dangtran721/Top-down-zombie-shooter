# 07 – Map Selection art

Phụ thuộc: 04, 05 đã duyệt; `docs/UI-Design.md` UI-02 và C05 (ô art 496×310 trong card 544×480); UI Spec v0.4 module 03; Manifest A05 (MA2).

| ID | Asset | Source | Nội dung |
| --- | --- | --- | --- |
| A05 `map_jungle` | Thumbnail Jungle | 1024×640 | Cây, đá, nền xanh, biên mực |
| A05 `map_desert` | Thumbnail Desert | 1024×640 | Cát, xương rồng, tàn tích, biên mực |
| A05 `map_dungeon` | Thumbnail Dungeon | 1024×640 | Concept Future, chưa production; card vẫn hiện (khóa, "Coming soon") theo UI-02 |

- Không bake tên map, icon khóa hay trạng thái chọn (khóa là `lock`, `lock_overlay` của UI Module 01; vòng khoanh là `selected_circle`).
- Dựng thumbnail từ asset môi trường đã duyệt để nhất quán; bố cục phải còn đọc được khi thu về 496×310.
- UI Module 03 chỉ giữ layout, rect; không gen A05 ở đó.

## Prompt (2026-12-08, user yêu cầu gen sớm)
Gen trước khi có asset môi trường production: thumbnail là overview cách điệu theo layout đã duyệt (`docs/Map-Layout-Spec/10`); làm lại từ asset thật khi module 04, 05 xong nếu lệch style. Quyển vở `book_open` (A04) đi cùng màn này.
Đính kèm: `_cut/Map/j01_grass_ground.png`, `d01_sand_ground.png`, `_cut/Module02/menu_jungle_stage.png`, `paper_bg.png`, `ink_border.png`, blueprint `docs/Map-Layout-Spec/blueprints/jungle_functional_v0.1.svg` và `desert_functional_v0.1.svg` (ảnh PNG ở `~/Personal/INK-PANIC-Art/Map/`), Art Atlas phần Environment.
Đích Unity: `Assets/06Art/UI/MapSelection/`.

```
[INK PANIC! — Map Selection art — SINGLE]
OUTPUT PROTOCOL (strict): EXACTLY ONE image per reply, in order from #1; above it write "#<n> <filename> <width>x<height>"; no text, letters, numbers or labels inside the image; wait for "next"; "redo" regenerates the same number.
STYLE LOCK: Childlike Scribble Cartoon — a child's wax-crayon drawing in a notebook that ink is invading. Bold wobbly outline #302630 (2–3 overlapping strokes), uneven wax fill with visible strokes and paper grain, flat lighting, playful organic shapes. Ink purple #49334F, paper #FFF4DC. No glossy, 3D, realistic, clean vector, pixel art, photo texture.

#1 book_open.png 1824x984 — A04 Map Selection background: an open spiral-free school notebook seen straight from above, two cream pages (#FFF4DC) with faint blue ruled lines and a soft shadowed center fold, slightly worn page edges, a couple of tiny crayon doodles and small ink smudges only near the outer corners. Pages fill the canvas with a thin brown cover rim visible around them. The middle of both pages stays calm and empty (three map cards and a name field sit on top in-engine). Fully opaque. No text, no title, no cards drawn.
#2 map_jungle.png 1024x640 — A05 Jungle "Forest Islands" thumbnail: top-down overview of a semi-open jungle on light-green crayon ground (like the attached j01 tile): 6–8 separate islands of crayon trees and mossy rocks with open grassy spaces between them, a clear open area in the middle; a dark-purple ink river frames all four edges. Readable when shrunk to 496x310. Fully opaque. No characters, no UI, no text.
#3 map_desert.png 1024x640 — A05 Desert "Scattered Ruins" thumbnail: top-down overview of an open pale-sand desert (like the attached d01 tile): a few scattered sandstone rocks, round and tall cacti, two short broken stone walls with pillars, lots of open sand; a dark-purple ink river frames all four edges. Sparser than the jungle. Fully opaque. No characters, no UI, no text.
#4 map_dungeon.png 1024x640 — A05 Dungeon thumbnail (future, locked in-game): top-down overview of a crayon-drawn stone dungeon floor with a few pillars, crates and crystals, dim but still cheerful, ink river around the edges. It will be covered by lock_overlay in-engine, so keep it simple. Fully opaque. No text.

Acceptance: exact sizes; opaque; no text; same crayon style; #2 and #3 clearly show Forest Islands vs Scattered Ruins at 496x310.
```
