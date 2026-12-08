# 05 – Boundary & Ink River

Hình sông: `docs/Map-Art-Spec/02`; ranh giới nghĩa với Spawn / Death Puddle: `docs/Combat-VFX-Spec/09`.

| Vùng | Nội dung | Đi được |
| --- | --- | --- |
| A – Outer Ink River | Mực tím đậm, mép lỏng bất quy tắc; biên map | Hero không (`MAP-1`); quái có |
| B – Ink Bleeding / Stain | Mực loang nhẹ trên giấy, gradient bất quy tắc | Có; không sát thương, không làm chậm (`MAP-4`) |
| C – Main Ground | Cỏ / cát | Có |

- Biên va chạm hiện là chữ nhật (Hero clamp 2,5 u từ mép bounds). Mép hình của vùng A uốn lượn **trong** dải 2,5 u: không để tường vô hình xa mép hình quá nửa dải (≤ 1,25 u, Provisional); không cần khớp từng giọt mực (README MLC1).
- Người chơi phải nhận ra vùng đi được: vùng B nhạt, không giống vùng A.
- Biên không đổi theo thời gian; animation sông không đổi collider.
- Tái sử dụng thân, mép, gợn, giọt, mask của Map-Art-Spec 02 và Combat VFX; không gen ảnh biên khổng lồ cả map.
