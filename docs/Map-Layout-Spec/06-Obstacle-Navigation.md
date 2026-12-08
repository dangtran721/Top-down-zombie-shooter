# 06 – Obstacle Footprint, Density & Navigation

## Ba vùng của một vật cản
Visual Bounds (toàn sprite) · Collision Footprint (vùng không đi qua) · Occlusion Area (vùng sprite có thể che Hero, quái, pickup). Không lấy visual bounds làm collider mặc định (ví dụ tán cây rộng hơn gốc). Không tự chốt shape collider, physics khi chưa review TDD.

## Mật độ
`Mật độ = diện tích hợp (union) các Collision Footprint / diện tích trong Playable Boundary × 100 %`. Không cộng trùng chỗ chồng; không tính decoration, ground, bóng, Ink Stain, sông ngoài biên, vật di động.
Báo cáo mỗi map: playable area, obstacle area, walkable area, mật độ, vùng đi được lớn nhất, các khe hẹp. Mật độ không thay kiểm tra navigation.

## Clearance (Provisional – README MLC2)
| Mục | Đề xuất | Cơ sở |
| --- | --- | --- |
| Khe tối thiểu (Hero, Normal) | 2 u | 2 ô `NavGrid`; bán kính 0,35 / 0,5 |
| Khe khuyến nghị | 3 u | Heavy (r 0,75) đi thoải mái, đỡ dồn quái |
| Vật cản – biên vùng chơi | ≥ 3 u | Không kẹt quái lên bờ (sông 2,5 u) |
| Vật cản – vật cản | ≥ 2,8 u (đo pilot) | – |
| Quanh Hero Start | ≥ 4 u không vật cản | – |
| Boss di chuyển | Đường kính boss + 1 u; chờ collider boss, P31 | Pending |
| Quanh Spawn Puddle, Boss Gate | Theo B49, P59 | Pending |
Không chốt số unit cuối khi chưa đo collider thật trong Unity. Đường hợp lệ cho Hero chưa chắc hợp lệ cho Heavy hay boss; boss không tới được Hero ở vùng nào thì ghi xung đột, không cho boss xuyên vật cản.

## Kiểm
Hero di chuyển, dash; Normal, Heavy (flow field, không xuyên); Phasing (xuyên vật cản, không vượt biên); boss; tương thích flow field (TDD `6-NAV`).
