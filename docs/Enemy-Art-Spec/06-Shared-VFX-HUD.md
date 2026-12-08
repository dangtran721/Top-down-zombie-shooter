# 06 – Shared VFX và HUD

Phụ thuộc: 00; UI Spec v0.4 module 04, 09; `docs/UI-Design.md` (UI-03, UI-10, C07); `docs/UI-Contract.md` (mục 3 cảnh báo Boss Gate, mục 7 Presentation hook). Dùng lại component hiện có, không thêm màn.

## HUD (không gen asset mới)
- Tọa độ tham chiếu 1920×1080, top-left (đề xuất, chưa kiểm chứng Unity): EXP 48,24,1824,32; Wave W4 760,76,400,80; Boss name 600,168,720,36; Boss HP 500,208,920,28.
- Tên boss: TMP động, canh giữa. Thanh boss: fill sáp đỏ dài, track kem, outline tối tách riêng; không cần chân dung. Dùng `bar_*` của UI Module 01.
- Ẩn khi không có boss theo contract. Bố cục nhiều boss: Pending (U05), không tự đặt giới hạn.
- HP quái thường: chiếu theo world, trên bounds thân, canh giữa; khoảng cách đề xuất 8 px, cỡ compact 64×8 px; scale / hiện ẩn kiểm lại theo contract; không bake tên hay số. HP world của boss theo contract, không tự nhân đôi.
- Không timer gameplay; giữ nguyên HUD còn lại.

## Boss Gate và Spawn Puddle
- Hình cổng, vũng (base, swirl, warning) thuộc `docs/Map-Art-Spec/03` (README, EA3). Module này chỉ làm VFX trồi lên.
- Boss Gate do map designer đặt trong world, không phải tọa độ màn hình. Warning trước khi trồi: vòng / nhịp mực bất quy tắc, viền nguy hiểm rõ; Emerging: mực dâng lên từ cổng; Active: bỏ cảnh báo. Art không quyết collision hay timing.
- Spawn Puddle khác Death Puddle; Death Puddle chỉ là hình ảnh.

## VFX chung (đề xuất ID `G11`, `G05`, `G13`, `G12`)
- Trồi lên (quái thường): splash mực dùng lại được.
- Ink Melt (`G05`): 4–6 frame (ứng viên), lớp mặt đất riêng; không có xác. Death đã chốt (2026-12-08): M1 + M2 mặc định, M3 khi W02 / W05 kết liễu; hit và death chi tiết ở `docs/Combat-VFX-Spec/07`.
- Trúng đòn: vệt mực / splash nước ngắn; tránh nháy trắng che telegraph.
- Bóng (`G13`) dưới thân. Cảnh báo trên mặt đất nằm trên địa hình, dưới nhân vật và projectile; vẫn đọc được khi VFX dày.
- Telegraph boss (`G12`): asset hình / mask riêng (tròn, đường thẳng, quạt, tròn nhắm mục tiêu), gen hoặc procedural tùy loại; kích thước và timing thật lấy từ Logic, không bake. Nguồn đề xuất 256² hoặc 512² trong suốt; không nhãn, không nền đặc.
- Banner boss xuất hiện / chết: dùng lại UI-10 (banner Module 09), tên động, không thêm UI cố định.
- Không thêm event mới; thiếu dependency contract thì báo.

## Nghiệm thu
Kiểm ở zoom gameplay, cảnh đông quái, trên mọi nền map; không chồng lên Wave / EXP, không che Hero hay cảnh báo. Không ghi đã test Unity khi chưa test.

## Game Feel
Hit reaction theo loại quái, local hitstop, cảm giác chết hàng loạt: `docs/Game-Feel-Spec/04`, `05`.
