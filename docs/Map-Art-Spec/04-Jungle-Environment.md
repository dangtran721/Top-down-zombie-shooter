# 04 – Jungle environment (J01–J18)

Phụ thuộc: 00, pilot 01; GDD `MAP` (Jungle M01), `NAV-*` (vật cản); Art Atlas phần Environment / Jungle.
Chủ đề: rừng tô sáp xanh trên giấy. Palette: xanh lá, xanh rêu, nâu gỗ, vàng nhạt.

| ID | Asset | Nhóm | Source đề xuất |
| --- | --- | --- | --- |
| J01 | Grass Ground | Ground | 512² (pilot 01) |
| J02 | Bare Soil | Ground | 512² |
| J03 | Dark Grass Patch | Ground | 512² |
| J04 | Round Tree | Ứng viên vật cản | 512² |
| J05 | Wide Canopy Tree | Ứng viên vật cản | 512² |
| J06 | Tall Tree | Ứng viên vật cản | 512² |
| J07 | Small Rock | Ứng viên trang trí | 128² |
| J08 | Large Rock | Ứng viên vật cản | 256² |
| J09 | Moss Rock | Ứng viên vật cản | 256² |
| J10 | Small Bush | Ứng viên trang trí | 256² |
| J11 | Large Bush | Ứng viên vật cản | 256² |
| J12 | Fallen Log | Ứng viên vật cản | 512×256 |
| J13 | Tree Stump | Ứng viên vật cản | 256² |
| J14 | Grass Tuft | Trang trí | 128² |
| J15 | Small Flower | Trang trí | 128² |
| J16 | Fallen Leaves | Trang trí | 128² |
| J17 | Small Mushroom | Trang trí | 128² |
| J18 | Twig | Trang trí | 128² |

- Cây: tán nguệch ngoạc, thân gỗ đơn giản, không vẽ từng lá. Cần Y-sorting hoặc che nhân vật thì tách trunk và canopy thành hai layer.
- Nấm trang trí (J17) không có mắt, miệng, biểu cảm như quái Ink Mushroom.
- "Ứng viên vật cản" chỉ là gợi ý hình ảnh; vật nào là vật cản do map designer / code quyết (`NAV`).
- Vật cản phải nhìn ra là không đi qua được (`MAP-2`); trang trí không được trông như vật cản.
