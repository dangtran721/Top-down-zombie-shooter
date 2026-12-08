# 04 – M02 Desert: Scattered Ruins (Functional Layout Pilot v0.1)

Cần: `00`, `01`, `02`, `06`, `07`. Trạng thái: **Functional Layout v0.1 user duyệt 2026-12-08**; số đo Provisional tới khi dựng và kiểm trong Unity; chưa có Art Composition.
Blueprint A + B (gộp): `blueprints/desert_functional_v0.1.svg`; số đo: `blueprints/desert_functional_v0.1_metrics.json`; công cụ: `~/Personal/INK-PANIC-Art/_tools/desert_layout_pilot.py`.

## Hướng (Confirmed ML02, ML04)
- Map mở; biên chữ nhật rộng hoặc hơi bất quy tắc (trong dải sông, README MLC1); không thành hành lang dài.
- Vật cản: cụm sa thạch nhỏ, sa thạch lớn, xương rồng tròn, xương rồng cao, cột đổ, tường gãy, khối đá cổ (asset D của `docs/Map-Art-Spec/05`). Tàn tích là landmark tạo điểm đi vòng; không ghép thành tường kín.
- Mật độ 5–10 %, thấp hơn Jungle; khoảng trống lấp bằng ground texture và decoration không va chạm, không tăng vật cản.
- Đường: rộng, nhiều hướng thoát, đường dài, đường vòng vật cản nhỏ; không ép một vòng lặp duy nhất.
- Hero Start gần giữa vùng mở, không sát tàn tích hay biên. Boss dùng vùng mở tự nhiên.
- Trang trí: cỏ khô, sỏi, vệt cát, xương trang trí, cành khô, đất nứt. Không bão cát, cát lún, sát thương nhiệt (`MAP-4`).

## Bố cục pilot
- Cùng kích thước và dải sông với Jungle (`01`); biên va chạm chữ nhật, mép mực hình uốn lượn trong dải (README MLC1).
- 18 vật cản nhỏ, thưa: 2 đoạn tường gãy có cột ở đầu (W1 + P1 tây bắc, W2 + P3 đông, kèm cột lẻ P2), 1 cụm khối đá cổ (B1 + B2 nam), 3 sa thạch lớn (S1 tây, S2 bắc, S3 đông nam), 2 sa thạch nhỏ (S4, S5), 3 xương rồng tròn (K1–K3), 3 xương rồng cao (T1–T3). Tàn tích là landmark để chạy vòng, không ghép thành tường kín.
- Combat space: C1 trung tâm (r ≈ 5,5 u, rộng hơn Jungle), C2 tây, C3 đông nam, C4 bắc, C5 đông.
- Đường: hai trục dọc biên trên, dưới; trục ngang giữa; trục dọc giữa; hai đường chéo vòng qua S1, S3, W2. Mọi hướng từ Hero Start đều thoát được.

## Số đo (Provisional, bán kính giả định – README MLC2)
| Chỉ số | Giá trị |
| --- | --- |
| Playable area | 975,3 u² |
| Obstacle footprint (union) | 65,8 u² |
| Walkable | 909,6 u² |
| **Mật độ** | **6,7 %** (mục tiêu 5–10 %; Jungle 12,7 %) |
| Vùng đi được | Một vùng liền; 100 % chỗ đứng vừa của Hero, Normal, Heavy, Boss nối tới Hero Start |
| Chỗ đứng vừa so với vùng đi được | Hero 93,3 % · Normal 88,5 % · Heavy 79,8 % · Boss (r 1,5) 52,3 % |
| Khe nhỏ nhất giữa khối riêng | P3–S3 2,1 u; S2–K2 2,1 u |
| Gần biên nhất | B2, S3 2,8 u; S2, T1 2,9 u |

## Xung đột / cần kiểm
- W1–P1, W2–P3, B1–B2 là **một khối liền** (khe ≤ 0,6 u): khi dựng phải chồng footprint lên nhau, không để khe hẹp trông như lối đi mà không đi được.
- Khe 2,1 u (P3–S3, S2–K2): Hero, Normal qua được; Heavy sát; Boss đi vòng (có đường vòng).
- B2, S3 cách biên 2,8 u (< 3 u khuyến nghị ở `06`): kiểm quái lên bờ (P56); dời vào trong nếu kẹt.
- Desert cát vàng: kiểm Star Sticker vàng trên nền cát (`09`, Pickup spec).
