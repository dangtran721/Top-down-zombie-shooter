# 01 – Archetype Pilot (ba silhouette)

Phụ thuộc: 00; GDD `ENM-5` (chức năng archetype), `ENM-7` (ngoại hình theo map); sprite sheet Mushroom, Rock, Ghost (README).
Trạng thái: chưa làm.

| Archetype | Pilot dùng | Silhouette | Không được gợi ý |
| --- | --- | --- | --- |
| Normal | Ink Mushroom (`G03-J-N`) | Thân tròn gọn, chân nhỏ, mắt cáu nhìn thẳng, dáng đi nhanh, đơn giản | |
| Heavy | Moss Rock (`G03-J-H`) | Trọng tâm thấp, rộng; chi dày; outline góc cạnh, chunky; dáng đi nặng | Giáp, cơ chế chống đòn |
| Phasing | Forest Ghost (`G03-J-P`) | Thân dưới bay, thon nhọn; không có chân chạm đất; ruột hơi trong nhưng outline đậm, rõ; loop trôi | Bất tử (Phasing vẫn nhận sát thương, `ENM-5`) |

## Cách làm
- Xem sheet Mushroom, Rock, Ghost có sẵn: giữ nếu style và pose hợp (Reuse), không thì sửa (Modify).
- Chỉ gen mẫu idle/move cho mỗi archetype trước; so ở cùng tỉ lệ màn hình với Hero.
- Duyệt silhouette, outline, palette, pivot trước khi làm đủ animation.
- Không gen boss hay toàn bộ map trong pilot.

## Nghiệm thu
- Ba archetype phân biệt được bằng silhouette ở cỡ gameplay, không cần màu.
- Tỉ lệ cao Normal : Heavy : Phasing ≈ 1 : 1,35 : 1 so với Hero.
- Pivot chân (hoặc điểm chiếu với Phasing) cố định qua 4 frame; không cắt chi; không bóng, không nền.
- Màu outline thống nhất với quyết định EA1.
