# 04 – Jungle boss

Phụ thuộc: 00. Một boss mỗi batch; duyệt silhouette gốc trước. Boss ID theo GDD `BOS-4`; hướng skill ở GDD là Proposed (P30).

Mỗi boss làm: base idle/move, emerging, phản hồi trúng đòn, melt. Ô nguồn đề xuất 512², pivot chân, bóng riêng.
**Chặn tới khi Logic duyệt skill:** pose skill và VFX skill ghi dưới đây chỉ là đề xuất, không gen.

| Boss | Thân | Pose skill đề xuất (chặn) | VFX đề xuất (chặn) | Ứng viên dùng lại |
| --- | --- | --- | --- | --- |
| B01 Mushroom King | Mũ đỏ cam khổng lồ, thân kem dày, vết mực, tay ngắn; mặt giữa, dưới mũ | Mũ dẹt xuống để đập; mở miệng bắn quạt; cử chỉ triệu hồi | Giọt mực hình quạt, vòng đập, vũng triệu hồi | Sheet Mushroom (phóng lớn) |
| B02 Ink Bloom | Lá xanh rộng, miệng hoa tím đỏ, thân như mọc rễ nhưng đế di chuyển được, hai dây leo xoắn | Dây cuộn rồi vươn; rễ nhấc lên; mở miệng | Dải dây quất, rễ trồi, đạn hạt | Sheet Rosebud (tham khảo) |
| B03 Moss Golem | Thân xám góc cạnh, rêu xanh trên vai, nắm tay quá cỡ, chân ngắn | Giơ nắm tay rồi đập; tay ném; cúi người lao | Sóng chấn động, đạn đá, vệt lao | `Boss/Golem Rock Monster…-4.png` |

Không bake telegraph hay projectile vào thân. Pose phải đọc được từ camera top-down; chừa lề cho chi vươn ra hoặc tách thành attachment. Không gợi ý vùng sát thương hay timing.
