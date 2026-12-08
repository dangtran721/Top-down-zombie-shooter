# 08 – Camera & Screen Feedback

Cần: `00`, `09`. GF03. Không đổi kiến trúc camera (Cinemachine + `CameraTarget` nhìn trước theo chuột).

## Follow
Giữ Hero và vùng quan trọng dễ thấy; chỉnh smoothing chỉ sau review readability.

## Shake (chọn lọc)
- Candidate: AoE mạnh, Hero bị trúng quan trọng, Dash, Star Power activation, impact skill boss, boss death. Không bật mặc định tất cả; chọn sau playtest.
- Không shake: bắn thường, hit thường, chết thường, tick W03, nhặt sao, mỗi chain hit.
- Mỗi shake có: trần biên độ, trần thời lượng, trần tần suất, luật stacking (lấy mạnh nhất, không cộng vô hạn), luật hồi.
- Không rung HUD. Không làm sai ngắm chuột: **Pending technical (README GFC5)** trước khi bật.

## Zoom
Pending; chỉ xét cho sự kiện đặc biệt; không đổi view size thường xuyên; không làm mất telegraph hay quái.

## Screen feedback (candidate)
Ink edge khi Hero bị trúng (dùng `ink_edge` / `ink_border` đã cắt); Low HP cue chỉ khi có ngưỡng trong GDD / Contract (GFC4); accent khi Star Power bật. Không flash toàn màn mạnh hoặc liên tục. Tùy chọn giảm shake / reduced motion: đề xuất riêng, không tự thêm Settings.
