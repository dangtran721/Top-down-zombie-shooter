# 03 – M01 Jungle: Forest Islands (Functional Layout Pilot v0.1)

Cần: `00`, `01`, `02`, `06`, `07`. Trạng thái: **Functional Layout v0.1 user duyệt 2026-12-08**; số đo Provisional tới khi dựng và kiểm trong Unity; chưa có Art Composition.
Blueprint A + B (gộp): `blueprints/jungle_functional_v0.1.svg`; số đo: `blueprints/jungle_functional_v0.1_metrics.json`.

## Bố cục
- Biên: dải sông chữ nhật 2,5 u (va chạm); mép mực hình ảnh uốn lượn trong dải (README MLC1). Không góc hẹp, không vùng bị cô lập.
- 8 đảo vật cản (I1–I8: cụm cây, cụm đá, đá + gỗ đổ) + 2 đá lớn lẻ (R1, R2), kích thước và hình khác nhau, không xếp lưới. Footprint là vùng va chạm của cả cụm; tán cây vượt ra ngoài footprint là vùng che (Occlusion), không tính vào mật độ.
- Combat space tự nhiên: C1 trung tâm (r ≈ 4,5 u, quanh Hero Start), C2 tây, C3 đông (r ≈ 3,5 u), C4 bắc (r ≈ 2,6 u).
- Đường chính (không vẽ trên nền): hai vòng dọc biên trên, dưới; trục ngang giữa qua C1; trục dọc giữa; hai trục dọc quanh C2, C3. Mỗi đảo có đường vòng quanh.

## Số đo (Provisional, bán kính giả định – README MLC2)
| Chỉ số | Giá trị |
| --- | --- |
| Playable area | 975,3 u² |
| Obstacle footprint (union) | 123,8 u² |
| Walkable | 851,5 u² |
| **Mật độ** | **12,7 %** (mục tiêu 10–20 %) |
| Vùng đi được lớn nhất | Một vùng liền (100 % chỗ đứng vừa của Hero, Normal, Heavy, Boss đều nối được tới Hero Start) |
| Chỗ đứng vừa so với vùng đi được | Hero 92,6 % · Normal 87,3 % · Heavy 77,9 % · Boss (r 1,5) 49,9 % |
| Khe hẹp nhất giữa cụm | I1–R1 2,8 u; I3–R2 2,8 u; I4–R2 3,5 u |
| Cụm gần biên nhất | I8 2,9 u; I3 3,1 u; I2, I7 3,2 u |

## Xung đột / cần kiểm
- Khe I1–R1, I3–R2 (2,8 u) nhỏ hơn đường kính Boss giả định (3 u): boss phải đi vòng; đường vòng có (100 % nối) nhưng cần kiểm khi có collider boss thật và P31.
- Đảo cách biên ~3 u: Hero, Normal đi được; Boss (r 1,5) sát giới hạn → kiểm cùng sông (quái đi trong sông, P56).
- Hero Start cách C1 không vật cản trong 4,5 u; Spawn Puddle gần nhất cách ≥ 9 u (B49 tối thiểu 3 u).
- Mật độ khu vực: phía trên trái (I1, I2, R1) dày hơn; xem lại khi có art.

## Bước kế (sau duyệt)
Art Composition (Blueprint C), Camera Scale Review với sprite thật (Blueprint D), tọa độ production chốt (MA5, P34, P59).
