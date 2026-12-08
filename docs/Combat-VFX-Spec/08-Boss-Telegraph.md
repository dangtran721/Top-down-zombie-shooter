# 08 – Boss Telegraph

Cần: `00`; G12 trong `docs/Asset-Manifest.md`, `docs/Enemy-Art-Spec/06`. Trạng thái: chờ skill catalog (GDD P30, P49); chỉ làm primitive dùng chung, không làm VFX skill riêng từng boss.

## Primitive
Circle, Line, Fan, Ring, Target marker, Sweeping sector.

## Art direction
Biên đỏ cam (`#E56D65`) vẽ tay, rõ; trong bán trong suốt; có thể viền đứt hoặc gạch sáp chéo; hình rõ, đọc tốt giữa VFX dày. Không bake bán kính sát thương cố định vào texture: asset là viền / mẫu gạch co giãn hoặc 9-slice theo kích thước gameplay.

## Cách làm
- Mặc định: sprite / mask tĩnh (gen AI) co giãn theo tham số gameplay.
- Procedural mesh hoặc shader vẽ hình telegraph là thay artwork tĩnh bằng code → phải đề xuất và chờ duyệt technical design + performance (`ARCH-UI` 7.2, README CV2).
- Telegraph phản ánh phạm vi, hướng, timing thật của skill; art không chốt thời lượng, pattern, vùng sát thương.
- Ưu tiên hiển thị cao: không bị Water Zone, Death Puddle, particle che (`10`).
