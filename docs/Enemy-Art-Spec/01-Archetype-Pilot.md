# 01 – Archetype Pilot (ba silhouette)

Phụ thuộc: 00; GDD `ENM-5` (chức năng archetype), `ENM-7` (ngoại hình theo map); sprite sheet Mushroom, Rock, Ghost (README).
Trạng thái: prompt xong (2026-12-08), chưa gen. Death dùng M1 + M2 chung (`docs/Combat-VFX-Spec/07`), không vẽ frame chết riêng; hit dùng VFX chung (`docs/Game-Feel-Spec/04`).

| Archetype | Pilot dùng | Silhouette | Không được gợi ý |
| --- | --- | --- | --- |
| Normal | Ink Mushroom (`G03-J-N`) | Thân tròn gọn, chân nhỏ, mắt cáu nhìn thẳng, dáng đi nhanh, đơn giản | |
| Heavy | Moss Rock (`G03-J-H`) | Trọng tâm thấp, rộng; chi dày; outline góc cạnh, chunky; dáng đi nặng | Giáp, cơ chế chống đòn |
| Phasing | Forest Ghost (`G03-J-P`) | Thân dưới bay, thon nhọn; không có chân chạm đất; ruột hơi trong nhưng outline đậm, rõ; loop trôi | Bất tử (Phasing vẫn nhận sát thương, `ENM-5`) |

## Cách làm
- Xem sheet Mushroom, Rock, Ghost có sẵn: giữ nếu style và pose hợp (Reuse), không thì sửa (Modify).
- Chỉ gen mẫu idle/move cho mỗi archetype trước; so ở cùng tỉ lệ màn hình với Hero.
- Duyệt silhouette, outline, palette, pivot trước khi làm đủ animation.
- Không gen boss hay toàn bộ map trong pilot.

## Nghiệm thu
- Ba archetype phân biệt được bằng silhouette ở cỡ gameplay, không cần màu.
- Tỉ lệ cao Normal : Heavy : Phasing ≈ 1 : 1,35 : 1 so với Hero.
- Pivot chân (hoặc điểm chiếu với Phasing) cố định qua 4 frame; không cắt chi; không bóng, không nền.
- Màu outline thống nhất với quyết định EA1.

## Audit sheet cũ (`~/Personal/JustSurvive_Art/02_Characters/`)
| Sheet | Phân loại | Lý do |
| --- | --- | --- |
| Mushroom-4 | Modify | Silhouette Normal tốt; mặt hiền, thiếu vệt mực sống |
| Rock-5 | Modify | Thấp, dẹt hơn Normal → trái tỉ lệ Heavy 1,35; cần cao, khối hơn |
| Ghost-4 | Modify | Silhouette Phasing tốt; trắng đục, cần ruột hơi trong và mép mực |
Frame chết (mắt X, vỡ vụn) trong sheet cũ không dùng (M1 + M2).

## Prompt pilot (một prompt, 3 ảnh)
Đính kèm: 3 sheet cũ (Mushroom-4, Rock-5, Ghost-4), reference Hero Chibi Worker (chỉ để so nét và tỉ lệ), `_cut/Module02/ink_splash.png` (màu và chất mực).
Đích Unity (đề xuất): `Assets/06Art/Characters/Enemy/Jungle/`. Mình cắt mỗi sheet thành 4 frame 256² (`g03_j_n_move_0..3.png`, `g03_j_h_…`, `g03_j_p_…`), cùng hệ số scale cho cả 3 con, rồi ghép cạnh Hero để duyệt.

```
[INK PANIC! — Enemy Module 01 — Archetype Pilot — SINGLE]
OUTPUT PROTOCOL (strict):
- Output EXACTLY ONE image per reply, in order, starting with #1. Never combine the three monsters in one image.
- Above the image write: "#<n> <filename> <width>x<height>"; name the file exactly <filename>.
- No text, label, number or watermark inside the image.
- REAL transparent alpha (PNG RGBA, alpha = 0 outside the drawings) — not white, not paper, not a painted checkerboard. If you cannot output real transparency, say so.
- After the image, wait for "next". "redo" = regenerate the same number.

FORMAT (all three): 1024x1024 sprite sheet, 2x2 grid of equal 512x512 cells, no gutters, no grid lines. Four frames of ONE looping move/idle cycle, left-to-right, top-to-bottom. The same monster at the SAME scale in every frame; the ground contact point (pivot) at the SAME spot in every cell: horizontally centered, 85% down the cell. Body inside the central 80% of the cell; no limb cut by the cell edge. No shadow, no ground, no dust, no motion lines, no VFX, no HP bar.
SCALE (identical across #1–#3, so they can be compared): Normal body height = 46% of the cell height; Heavy = 62% (1.35x Normal); Phasing = 46% measured from the pivot point under it to the top of its head.
VIEW: top-down game, 3/4 front view (looking slightly down at the monster), facing the viewer, symmetrical enough to mirror.
REFERENCES: the attached old sheets = silhouette and personality to KEEP for each monster; attached Chibi Worker hero = line weight and how big a character reads in this game (do NOT copy the hero); attached ink_splash = the living-ink purple and its crayon texture.
STYLE: Childlike Scribble Cartoon — a child's wax-crayon drawing on paper. Bold, wobbly, irregular outline #302630 (2–3 overlapping strokes); uneven wax-crayon fill that does not fully reach the outline; visible paper grain; flat lighting; chunky silhouettes; mischievous / grumpy faces, playful not scary.
LIVING INK: each monster is made of living ink — a few dark-purple (#49334F) ink drips and blotches along its lower edge and outline only (about 10–15% of the outline), never covering the whole body.
NEVER: blood, gore, realistic horror, armor, weapons, glossy 3D, clean vector, pixel art, white sticker border, paper background, text.

#1 g03_j_n_move.png 1024x1024 — Normal "Ink Mushroom": same silhouette as the old Mushroom sheet — round pink-orange spotted cap (#E78049 with cream spots), short cream stem body, two tiny feet, grumpy narrowed eyes looking forward. Move cycle: quick little hopping steps (frame 1 contact, 2 up, 3 contact other foot, 4 up), cap bouncing slightly.
#2 g03_j_h_move.png 1024x1024 — Heavy "Moss Rock": based on the old Rock sheet but TALLER and bulkier: a heavy, low-center-of-gravity boulder body, wide base, thick stubby arms, mossy green (#91AD6D) patches on top, angular chunky outline, angry heavy brow. Move cycle: slow heavy stomping waddle, body tilting side to side, no visible jumping.
#3 g03_j_p_move.png 1024x1024 — Phasing "Forest Ghost": same silhouette as the old Ghost sheet — rounded head, body tapering into a pointed wavy tail that never touches the ground (floats ~10% of the cell above the pivot point), slightly see-through pale body (cream #F5EDD9 at ~80% opacity) but a bold, fully opaque outline, sulky face. Move cycle: gentle floating bob and tail sway.

Acceptance: 1024x1024 each; real alpha; four frames, constant scale and pivot; the three monsters are clearly different by silhouette alone (round hopper / wide heavy boulder / floating tapered ghost); Heavy is visibly ~1.35x the Normal height; living-ink accents present but limited; no shadows, no text.
```
