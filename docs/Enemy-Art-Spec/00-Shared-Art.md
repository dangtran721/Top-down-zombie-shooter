# 00 – Shared visual standard (quái, boss)

Style chung theo `docs/Art-Direction.md` mục 2; mục này chỉ ghi phần riêng của quái.

## Style
- Childlike Scribble Cartoon: nét đậm chồng, lệch, nguệch ngoạc; tô sáp không kín; vân giấy trong vùng màu; silhouette chunky; mặt nghịch ngợm, cáu kỉnh.
- Không clean vector phủ noise, glossy 3D, horror thực tế, máu, xác.
- Bám sprite có sẵn đã duyệt, không bám ảnh mạng.
- Palette ứng viên: ink #302c28, paper #f5edd9, green #91ad6d, orange #e78049, purple #b39acb, yellow #f4c95c; ink danger #49334F, warning #E56D65. Màu outline chốt ở pilot (README, EA1).
- Mỗi con là một hình vẽ bằng mực sống: thêm vết mực tím ở mép, có chừng mực; không tô tím toàn thân.
- Tránh viền trắng, nền giấy đặc, quá nhiều particle.

## Góc nhìn, pivot, kích thước
- World top-down 3/4, khớp Hero; nhìn thẳng hơi chúc xuống camera. Chỉ lật gương khi hình cho phép; kiểm tra quy ước hướng hiện có trước khi vẽ thêm hướng.
- Pivot: điểm chạm đất, giữa dưới. Quái bay: điểm chiếu xuống đất. Bóng là lớp riêng.
- Không bake HP, tên, chữ, mặt đất, bóng, hình cảnh báo vào sprite thân.
- Giữ scale thân và pivot qua mọi frame.
- Source đề xuất: ô 256×256 (quái thường), 512×512 (boss); PNG RGBA trong suốt. Pilot: sheet 4 frame 2×2, ô bằng nhau, không gutter, không nhãn; tách thành frame rời trước khi import.
- Kích thước thật, PPU, số frame: đối chiếu Manifest và Unity, không suy từ hitbox.
- Chiều cao silhouette tham chiếu (chỉ là đề xuất hình ảnh): Normal = 1, Heavy = 1,35, Phasing = 1, Boss = 2,5–3.
- Đầu và thân trong 80% giữa ô, chừa lề cho chi; chân ở 85% chiều cao ô. VFX tách riêng, không cắt mất chi.
- Ở cỡ gameplay nhỏ silhouette vẫn rõ; so với Hero và quái hiện có trên nền Jungle, Desert.

## State
- idle/move, emerging, hit, death (Ink Melt). Dùng lại VFX chung khi được; không mặc định cần animation hit riêng.
- Asset wind-up / active / recovery của boss chỉ làm sau khi skill được duyệt; thời lượng animation không phải timing gameplay.
- Không quyết rig / Spine.
- Art không quyết collision, tốc độ, HP, sát thương, spawn, bất tử (luật ở GDD `ENM`, `BOS`, `SPW`).
