# 09 – Feedback Orchestration

GF07. Đây là phân loại presentation, không phải tier damage; số liệu chưa chốt trước playtest.

## Cường độ L1–L5 (candidate)
| Level | Nghĩa | Sự kiện | Kỹ thuật được phép (không bắt buộc dùng hết) |
| --- | --- | --- | --- |
| L1 | Micro | Di chuyển, nhặt sao, bắn thường | Tween nhỏ, particle ít, recoil nhỏ; không hitstop, không camera |
| L2 | Normal | Hit quái, chết thường | Flash, squash, particle vừa; không camera |
| L3 | Strong | Dash, Water Balloon, impact mạnh | Stretch, afterimage, có thể hitstop chọn lọc, camera nhẹ (candidate) |
| L4 | Major | Star Power bật, Level Up | Burst lớn, UI emphasis, camera candidate |
| L5 | Climactic | Boss death, sự kiện lớn | Bản mạnh nhất; vẫn không pause, không slow motion |
Mỗi level ghi: cường độ animation, mật độ particle, recoil, hitstop, camera, audio, UI (cột ở `11`).

## Ưu tiên P0–P4 (candidate, chờ review)
P0 thông tin sống còn: telegraph boss, nguy hiểm cho Hero, trạng thái bất tử, UI quan trọng · P1 đổi trạng thái lớn: Star Power, Level Up, boss death, Game Over · P2 hành động mạnh: Dash, impact mạnh, phản ứng quái quan trọng · P3 hành động thường: bắn, hit, chết thường, nhặt · P4 trang trí: particle nền, sparkle idle, trail phụ.
P0 không bao giờ bị cắt vì budget trang trí.

## Stacking
Shake: có trần, lấy theo ưu tiên · Recoil: có biên, không tích lũy vô hạn · Hitstop: không queue vô hạn · Flash: refresh / gộp · Particle trang trí: trần mật độ · Audio: trần số âm đồng thời · HUD pulse: gộp khi lặp.
Không bỏ gameplay event; chỉ giảm, gộp hoặc bỏ presentation phụ. Không tự tạo FeedbackManager hay đổi EventBus (Technical Design).

## Trạng thái (cần kiểm)
Level Up popup, Pause, Settings, Game Over, Boss Warning, Star Power active, Dash active. World feedback theo scaled time (dừng khi pause, GFC1); UI feedback theo UI-Contract. Hitstop không chặn Pause / Resume.
