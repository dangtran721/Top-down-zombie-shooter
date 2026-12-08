# 00 – Game Feel Direction

## Bouncy & Punchy Scribble
Nền: Childlike Scribble Cartoon, Playful Scribble Splash (`docs/Combat-VFX-Spec/00`), nét sáp, outline tay, chuyển động vui.
Mục tiêu trải nghiệm: phản hồi nhanh, đàn hồi, có lực, đã tay, dễ đọc, vui chứ không bạo lực.
Nguyên tắc cốt lõi: **phóng đại phần trình bày, không làm chậm gameplay.** Không nặng nề, realistic, cinematic hay hỗn loạn.

## GF01–GF07 (Confirmed)
| Mã | Hướng | Module |
| --- | --- | --- |
| GF01 | Bouncy & Punchy | Mọi module |
| GF02 | Input tức thời; quán tính chỉ ở lớp hình (lean, overshoot, follow-through) | 01, 02, 06 |
| GF03 | Camera shake chỉ cho sự kiện mạnh được chọn, có giới hạn | 08 |
| GF04 | Local visual hitstop chọn lọc, chỉ lớp hình của đối tượng được chọn | 04 |
| GF05 | Phá hủy dùng M1 + M2 và M3 của Combat VFX | 05 |
| GF06 | Dash bằng jetpack nước, biểu cảm | 06 |
| GF07 | Stacking có giới hạn, có ưu tiên | 09 |

## Tách gameplay / presentation
- Không dùng animation để quyết lại kết quả gameplay; không chờ animation mới gây damage hay nhận input (trừ khi GDD yêu cầu).
- Không đổi collider theo scale hình; anticipation không tạo delay; recoil hình không dời vị trí gameplay.
- Mỗi effect đặc tả: trigger, anticipation, action, peak, follow-through, recovery, interruption, khi kích hoạt lặp, khi pause (mẫu ở `11`).

## Curve
Ease-out cho phản hồi nhanh; ease-in-out cho chuyển động mềm; overshoot nhỏ cho hồi đàn hồi; decay ngắn cho impact; bounce có kiểm soát cho pickup. Không một curve cho mọi effect; overshoot không làm méo silhouette.
