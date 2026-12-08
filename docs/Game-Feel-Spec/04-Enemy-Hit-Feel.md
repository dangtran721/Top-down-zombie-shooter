# 04 – Enemy Hit Feel & Local Visual Hitstop

Cần: `00`; VFX hit ở `docs/Combat-VFX-Spec/07`; knockback hiện có (`KnockbackReceiver`, GDD `CMB`). Hit khác Death; hit chỉ là presentation, theo knockback thật nếu có, không tạo thêm displacement.

## Hit reaction (Proposed)
| Loại | Phản ứng |
| --- | --- |
| Normal (**pilot**) | Flash nhỏ, squash / stretch nhanh, phản ứng có hướng nhỏ, impact nước hoặc tẩy tương ứng |
| Heavy | Phản ứng "nặng" hơn: ít dịch chuyển hình, nhấn impact mạnh hơn chút; không thêm knockback resistance |
| Phasing | Méo nhẹ, gợn mực ngắn; giữ silhouette rõ; không đổi khả năng xuyên vật cản |
| Boss | Phản ứng cục bộ dễ đọc; không ngắt animation / skill nếu gameplay không cho; không shake, không hitstop liên tục |

Flash nhiều lần liên tiếp: refresh, không chồng (`09`). Flash không trắng toàn thân che telegraph.

## Local Visual Hitstop (GF04)
- Chỉ giữ / làm chậm **lớp pose / reaction hình** của đối tượng được chọn. Simulation, input, damage, collision, cooldown, AI, wave, timer vẫn chạy.
- Dùng cho: impact mạnh được chọn, đòn nặng được chọn, phản ứng quái / boss quan trọng được chọn. Không mặc định cho mọi viên đạn, tick W03, mỗi chain hit, mọi cái chết, mọi va chạm particle.
- Không freeze transform gameplay; không dùng `Time.timeScale`; không queue nhiều hitstop trên cùng đối tượng (lần mới thay lần cũ, có trần).
- **Pending technical (README GFC1):** cần lớp view per-object để giữ pose; chưa có thì chưa bật hitstop.
Tuning: `11` (EH-*, HS-*).
