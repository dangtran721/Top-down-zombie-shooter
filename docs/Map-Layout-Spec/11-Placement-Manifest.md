# 11 – Placement Manifest

Cột: Placement ID · Asset ID · Map ID · Position (world) · Rotation · Visual scale · Collision footprint · Pivot · Nhóm · Sorting dep. · Navigation dep. · Status.
Asset Jungle chưa gen (README MLC4): cột Asset ghi ứng viên Map-Art-Spec; footprint là đa giác trong `~/Personal/INK-PANIC-Art/_tools/jungle_layout_pilot.py`.

## M01 Jungle – pilot v0.1 (layout user duyệt 2026-12-08; tọa độ Provisional tới khi dựng trong Unity)
| ID | Asset ứng viên | Tâm (x, y) | Footprint (≈ rx × ry, u) | Nhóm | Status |
| --- | --- | --- | --- | --- | --- |
| I1 | J04, J05, J06 cụm cây | (−14,5, 5,2) | 4,1 × 2,5 | Obstacle | Provisional |
| I2 | J05 + J08 | (−4,5, 6,6) | 2,6 × 1,6 | Obstacle | Provisional |
| I3 | J04, J06 cụm cây | (7,5, 6,0) | 3,9 × 2,3 | Obstacle | Provisional |
| I4 | J08 + J04 | (16,5, 2,8) | 2,0 × 2,6 | Obstacle | Provisional |
| I5 | J05, J06 cụm cây | (−15,5, −5,2) | 3,3 × 2,6 | Obstacle | Provisional |
| I6 | J09 đá rêu | (−5,5, −6,4) | 2,2 × 1,5 | Obstacle | Provisional |
| I7 | J04, J05 cụm cây | (6,5, −6,2) | 3,6 × 2,0 | Obstacle | Provisional |
| I8 | J08 + J12 | (15,8, −6,8) | 2,1 × 1,5 | Obstacle | Provisional |
| R1, R2 | J08 | (−9, 1,6), (10,5, 0,8) | 1,0 × 0,9 | Obstacle | Provisional |
| SP1–SP4, BG1–BG3 | ENV-S04, ENV-S05 | `07` | – (không cản) | Spawn / Boss Gate | Provisional |
| HS | – | (0, −0,5) | – | Hero Start | Provisional |

## Reuse
Asset môi trường production: chưa có (J01–J18 Queued). Dùng được ngay: `paper_tile`, `paper_bg` (UI, `_cut/Module02`), concept Art Atlas (tham khảo hình), prefab `Jungle (new)` (camera, Player, bounds). Vật cản placeholder hiện tại do `PlaceholderObstacleLayout` dựng theo seed (B40) – sẽ thay bằng placement này khi dựng map.

## M02 Desert – pilot v0.1 (layout user duyệt 2026-12-08; tọa độ Provisional tới khi dựng trong Unity)
Asset ứng viên theo `docs/Map-Art-Spec/05` (D04–D18); footprint là đa giác trong `~/Personal/INK-PANIC-Art/_tools/desert_layout_pilot.py`.
| ID | Loại | Tâm (x, y) | Footprint (u) | Ghi chú |
| --- | --- | --- | --- | --- |
| W1 + P1 | Tường gãy + cột | (−12, 6), (−8,9, 6,6) | 5,0 × 0,8 rot 0,15; r 0,75 | Một khối liền |
| W2 + P3, P2 | Tường gãy + cột | (13, −1), (12,9, −3,7); (13,8, 4,2) | 0,8 × 4,4 rot −0,1; r 0,75 | W2 + P3 liền |
| B1 + B2 | Khối đá cổ | (−3, −7), (−1,3, −7,6) | 2,2 × 1,6; 1,4 × 1,2 | Một khối liền |
| S1, S2, S3 | Sa thạch lớn | (−15,6, −3,4), (6,8, 6,6), (16,6, −6,6) | 3,0 × 2,3; 2,7 × 1,8; 2,4 × 1,8 | |
| S4, S5 | Sa thạch nhỏ | (5, −3,6), (−8, −1,8) | 1,3 × 1,0 | |
| K1–K3 | Xương rồng tròn | (−13,6, 1,8), (8,8, 2,6), (1, 7,2) | r 0,6 | |
| T1–T3 | Xương rồng cao | (−18,4, 7,2), (18,2, 7), (−10, −7,6) | r 0,55 | |
| HS | Hero Start | (0, 0) | – | |
