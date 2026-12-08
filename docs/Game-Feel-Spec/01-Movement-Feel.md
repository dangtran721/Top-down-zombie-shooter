# 01 – Movement Feel (Pilot)

Cần: `00`; rig và state ở `docs/Hero-Art-Spec/05`, `08`. GF02: input tức thời; không thêm acceleration, friction, inertia vào gameplay movement.

| Pha | Presentation (Proposed) | Không được |
| --- | --- | --- |
| Start | Nghiêng tới trước nhẹ, kéo dãn thân ngắn, Run bắt đầu ngay; mũ và jetpack có secondary motion nhẹ | Trễ di chuyển thật |
| Chạy liên tục | Nhún nhịp nhàng, chân luân phiên, trang bị follow-through nhỏ, tâm hình ổn định | Nhún làm lệch pivot chân |
| Đổi hướng | Hướng hình đổi nhanh; thân, trang bị follow-through ngắn | Trì hoãn hướng thật |
| Dừng | Overshoot nhỏ, settle ngắn, về Idle | Trượt vị trí gameplay |
| Ngắm khi chạy | Thân dưới chạy, thân trên / súng ngắm (track riêng) | Run làm sai góc súng; recoil làm lệch ngắm gameplay |

Interruption: Dash hoặc Hit cắt ngang mọi pha. Pause: theo scaled time (README GFC1).
Tuning: `11` (MV-*). Dependency: rig Hero (GFC6).
