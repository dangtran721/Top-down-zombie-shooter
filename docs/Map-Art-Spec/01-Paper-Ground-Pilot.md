# 01 – Paper & Ground Pilot

Phụ thuộc: 00; UI A01 `paper_tile` (UI Module 02, chờ duyệt); Art Atlas phần Environment.
Trạng thái: chưa làm. Chỉ chuẩn bị prompt pilot cho 3 asset dưới đây, chờ duyệt rồi mới sang module 02.

| ID | Asset | Source | Pivot | Yêu cầu |
| --- | --- | --- | --- | --- |
| ENV-S01 | Paper Base | 1024×1024 | giữa | Giấy kem, texture nhẹ, nét chì và sợi giấy rất nhẹ. Không vật thể, chữ, viền, vết mực lớn. Lặp / phủ toàn map không lộ đường nối. Xem MA1 trước khi gen |
| J01 | Grass Ground (Jungle) | 512×512 | giữa | Ground tile sáp xanh trên giấy, vẫn thấy vân giấy; lặp liền mạch; không phủ kín bằng xanh đậm |
| D01 | Yellow Sand Ground (Desert) | 512×512 | giữa | Ground tile cát tô sáp vàng không đều, thấy vân giấy; lặp liền mạch; vệt cát không gây nhiễu combat |

## Nghiệm thu
- Tile 2×2 không lộ đường nối, không lặp mẫu rõ.
- Đặt Hero, quái (sheet cũ) và projectile lên trên: vẫn đọc rõ; nền kém nổi bật hơn nhân vật.
- Cùng palette, độ đậm nét, vân giấy giữa ENV-S01, J01, D01.
