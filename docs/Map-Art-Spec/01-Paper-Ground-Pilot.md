# 01 – Paper & Ground Pilot

Phụ thuộc: 00; UI A01 `paper_tile` (UI Module 02, chờ duyệt); Art Atlas phần Environment.
Trạng thái: J01, D01 đã gen và hậu xử lý (2026-12-08), chờ user duyệt; script `~/Personal/INK-PANIC-Art/_tools/cut_ground_pilot_2026-12-08.sh`. Bản gen gốc quá bão hòa, cát trùng màu sao vàng; đã hòa lên giấy để lộ giấy và giảm tương phản. ENV-S01: **Reuse** `paper_tile` (`~/Personal/INK-PANIC-Art/_cut/Module02/paper_tile.png`, 512², ghép 2×2 không lộ nối; MA1). Chờ duyệt rồi mới sang module 02.

| ID | Asset | Source | Pivot | Yêu cầu |
| --- | --- | --- | --- | --- |
| ENV-S01 | Paper Base | 1024×1024 | giữa | Giấy kem, texture nhẹ, nét chì và sợi giấy rất nhẹ. Không vật thể, chữ, viền, vết mực lớn. Lặp / phủ toàn map không lộ đường nối. Xem MA1 trước khi gen |
| J01 | Grass Ground (Jungle) | 512×512 | giữa | Ground tile sáp xanh trên giấy, vẫn thấy vân giấy; lặp liền mạch; không phủ kín bằng xanh đậm |
| D01 | Yellow Sand Ground (Desert) | 512×512 | giữa | Ground tile cát tô sáp vàng không đều, thấy vân giấy; lặp liền mạch; vệt cát không gây nhiễu combat |

## Nghiệm thu
- Tile 2×2 không lộ đường nối, không lặp mẫu rõ.
- Đặt Hero, quái (sheet cũ) và projectile lên trên: vẫn đọc rõ; nền kém nổi bật hơn nhân vật.
- Cùng palette, độ đậm nét, vân giấy giữa ENV-S01, J01, D01.

## Prompt pilot (J01, D01)
Đính kèm: `paper_tile.png` (giấy nền đã duyệt), `paper_bg.png`, Art Atlas phần Environment (Jungle, Desert), `_cut/Module02/menu_jungle_stage.png` (màu cỏ sáp đã duyệt).
Đích Unity (đề xuất): `Assets/06Art/World/Ground/`. Tile đục (không alpha), lặp liền mạch; mình kiểm 2×2 và ghép thử Hero, quái, đạn lên trên ở cỡ camera thật.

```
[INK PANIC! — Map Art Module 01 — Paper & Ground Pilot — SINGLE]
OUTPUT PROTOCOL (strict):
- Output EXACTLY ONE image per reply, in order, starting with #1. Never combine assets.
- Above the image write: "#<n> <filename> <width>x<height>"; name the file exactly <filename>.
- No text, label or watermark inside the image.
- After the image, wait for "next". "redo" = regenerate the same number.

BOTH TILES: 512x512, fully OPAQUE (no transparency), SEAMLESS on all four edges — when repeated 2x2 or 10x10 there is no visible seam, no line, no repeating landmark. Top-down ground for a 2D game, flat lighting. It is the attached cream paper (#FFF4DC with its fine grain) colored over by a child with wax crayon: loose, uneven, mostly diagonal crayon strokes in a few slightly different directions; paper grain and small gaps of paper visible between strokes (~25–35% of the paper still shows). LOW CONTRAST and calm: this is background; characters (dark outline #302630), projectiles and warnings must read clearly on top. Even density across the tile — no darker corner, no vignette, no big blotch.
NEVER: objects, plants, rocks, flowers, bones, footprints, text, outlines of shapes, borders, shadows, gradients, photo texture, noise filter look, clean vector, pixel art, 3D, ink stains.

#1 j01_grass_ground.png 512x512 — Jungle grass ground: soft light-green wax crayon (#A8C75B mixed with a little #91AD6D), a few lighter yellow-green strokes; same green family as the attached menu_jungle_stage clearing, but paler and calmer.
#2 d01_sand_ground.png 512x512 — Desert sand ground: pale warm-yellow wax crayon (#EBCF8A with a few #DDB86A strokes), lighter than the star yellow #F5D45C so a yellow star pickup still stands out; a few very faint short horizontal sand strokes.

Acceptance: 512x512, opaque, seamless 2x2; paper grain visible; calm, low contrast; no objects; #1 and #2 share the same stroke style and paper.
```
