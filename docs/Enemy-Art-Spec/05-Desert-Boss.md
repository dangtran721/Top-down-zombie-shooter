# 05 – Desert boss

Phụ thuộc: 00. Một boss mỗi batch; duyệt silhouette gốc trước. Boss ID theo GDD `BOS-4`; hướng skill ở GDD là Proposed (P30).

Mỗi boss làm: base idle/move, emerging, phản hồi trúng đòn, melt. Ô nguồn đề xuất 512², pivot chân, bóng riêng.
**Chặn tới khi Logic duyệt skill:** pose skill và VFX skill ghi dưới đây chỉ là đề xuất, không gen.

| Boss | Thân | Pose skill đề xuất (chặn) | VFX đề xuất (chặn) | Ứng viên dùng lại |
| --- | --- | --- | --- | --- |
| B04 Cactus King | Xương rồng xanh cao, chunky, nhiều tay, đế màu đất vàng, gai tối thưa | Dang tay; ngắm quạt; xoay | Đạn gai; dạng tỏa / quạt làm ở runtime | Sheet Cactus Monster (tham khảo) |
| B05 Ink Scorpion | Thân cam nhiều đốt, càng khổng lồ, đuôi mực tím cong; silhouette mặt đất rộng | Giơ càng; cuộn / chích đuôi; cúi người lao | Va chạm càng, vệt đuôi, vệt lao | |
| B06 Sand Worm | Giun nhiều đốt màu đất vàng, miệng tròn kiểu cartoon, viền mực tím; chỉ phần thân đã trồi lên | Trồi lên; rút xuống; mở miệng | Bụi cát / mực, phun trào, giọt rơi | `Boss/Crayon Worm Enemy Sprite Sheet-2.png` |

Không bake telegraph hay projectile vào thân. Pose phải đọc được từ camera top-down; chừa lề cho chi vươn ra hoặc tách thành attachment. Không gợi ý vùng sát thương hay timing.
