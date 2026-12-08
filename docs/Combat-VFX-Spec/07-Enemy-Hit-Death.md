# 07 – Enemy Hit & Death

Cần: `00`, `01`; `docs/Enemy-Art-Spec/06` (G05, G11, G13, bóng, HP world); GDD `ENM`, `ITM-1`. Trạng thái: chờ duyệt Style Pilot. Áp cho Normal, Heavy, Phasing, Boss.

## Hit (quái còn sống)
- Nước: splash nhỏ (FX-W02 thu nhỏ) + vài đốm mực (FX-I01). Tẩy: vụn tẩy nhỏ (FX-E01) + vệt chà ngắn (FX-E03), dấu xóa cục bộ.
- Không dissolve cả thân, không phát Death VFX, không làm mất silhouette. Hit flash, squash, knockback, timing chờ Game Feel spec sau.
- Hook: `k_EnemyHit` (Kế hoạch, README CV4).

## Default Death M1 + M2 (đã chốt)
Gameplay xác nhận chết → vài giọt mực bắn ra (FX-I01) → thân co xuống, tan thành mực (FX-I05 melt mask + scale / deform) → vết mực trên giấy (FX-I03 Death Puddle) → nhạt dần, biến mất (tween).
- Vui, hữu cơ, nét sáp; không máu, không xác, không kinh dị. Không bắt buộc sprite sheet death riêng từng quái. Boss: bản lớn hơn hoặc nhiều lớp, vẫn đọc rõ.
- Death Puddle chỉ là hình: không sát thương, không cản đường, không sinh quái; phải khác Spawn Puddle (`docs/Map-Art-Spec/03`) và Ink River (bảng ở `09`).

## Eraser Death M3 (đã chốt)
Áp khi nguồn kết liễu là W02 hoặc W05: nét chà xuất hiện (FX-E03) → thân biến mất theo erase mask bất quy tắc (FX-E04) → vài vụn tẩy rơi (FX-E01) → vụn mờ dần.
- Không instant kill, không xóa terrain / vật cản, không để lỗ vĩnh viễn trên map.
- **Dependency (README CV3):** `k_EnemyDied` chưa có nguồn kết liễu. Chưa có thì dùng M1 + M2 cho mọi quái; art không tự tạo damage attribution.

## Asset mới của module (sau pilot)
FX-I01 Ink Droplet, FX-I03 Death Puddle, FX-I05 Ink Melt Mask (grayscale), FX-E04 Erase Mask (grayscale), FX-M02 Impact Stroke. Mask grayscale opaque nếu shader yêu cầu; kiểm channel theo TDD khi Batch làm shader.

## Prompt batch VFX-A (sprite) và VFX-B (mask) – 2026-12-08
Đính kèm: `_cut/Module02/ink_splash.png`, `water_splash.png`, `_cut/Module10/eraser_crumbs.png`, `w05_hit_rub.png`, `_cut/Module09/starburst.png` (style đã duyệt). Đích Unity: `Assets/06Art/VFX/Shared/`.

```
[INK PANIC! — Combat VFX — batch VFX-A — SINGLE sprites]
OUTPUT PROTOCOL (strict): EXACTLY ONE image per reply, in order from #1; above it write "#<n> <filename> <width>x<height>"; no text inside; REAL transparent alpha (alpha = 0 outside the drawing — not white, not paper, not a painted checkerboard; say so if you cannot); wait for "next"; "redo" regenerates the same number.
STYLE: "Playful Scribble Splash" — a child's wax-crayon and ink drawing on paper, matching the attached ink_splash, water_splash, eraser_crumbs and starburst exactly (outline weight, crayon hatching, flat lighting). Ink purple #49334F, outline #302630, water #70C8CA / #619FD3, paper #FFF4DC. Pivot = center. No blood, no gore, no glow, no gradient, no 3D, no clean vector, no text.

#1 fx_ink_droplet.png 128x128 — FX-I01: one small ink droplet / fleck, dark purple teardrop with a tiny highlight scribble, thick wobbly outline; centered, ~70% of canvas. Used many times as a particle, so simple and readable when tiny.
#2 fx_death_puddle.png 512x512 — FX-I03: a flat, irregular ink puddle seen from above, left on paper where an ink monster melted: dark purple wax-crayon fill with a slightly lighter center, wavy organic edge with 4–6 small satellite drops, thin outline; flat on the ground, no depth, no bubbles, no face, no bones. Must look different from a Spawn Puddle (no ripples, no swirl) and from the Ink River.
#3 fx_impact_stroke.png 256x256 — FX-M02: a comic "hit" mark made of 5–7 short scribbled crayon strokes radiating from the center like a cartoon impact star, dark outline color #302630 with a few cream strokes, center empty; no explosion, no fire.
#4 w03_water_zone.png 512x512 — W03 Water Zone ground sprite: an irregular shallow water puddle seen from above, semi-transparent cyan fill (~45% opacity) with a hand-drawn wavy water boundary (opaque outline in #619FD3, not dark), 3–4 thin ripple arcs and a few flowing strokes inside; round overall (it is scaled to the real Area in-engine). Must NOT look like a shield or bubble: flat on the ground, no highlight dome, no rim glow.

Acceptance: exact sizes; real alpha; same style as the attached approved effects; #2 clearly a flat ink stain; #4 flat ground water, see-through.
```

```
[INK PANIC! — Combat VFX — batch VFX-B — SINGLE grayscale masks]
OUTPUT PROTOCOL (strict): as batch VFX-A, but these are shader masks: GRAYSCALE ONLY, fully OPAQUE (no transparency), no color, no outline, no texture drawing.

#1 fx_ink_melt_mask.png 512x512 — FX-I05: dissolve threshold map for an ink monster melting DOWN into a puddle: white at the top of the image, black at the bottom, but at EVERY gray level the boundary is a wavy, dripping ink contour with drips hanging down (cut at 25 %, 50 %, 75 % brightness gives a dripping edge at different heights). Soft values, no flat bands.
#2 fx_erase_mask.png 512x512 — FX-E04: dissolve threshold map for being rubbed out by an eraser: diagonal back-and-forth scrub bands at slightly different angles, each band with its own soft gradient, so the shape disappears in irregular rubbing strokes (cut at any brightness gives scrubby, streaky holes). No circles, no noise filter look.

Acceptance: 512x512, pure grayscale, opaque; wavy / scrubby contour at every brightness level, not a straight or radial gradient.
```
