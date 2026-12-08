# Chỉ dẫn cho agent

File này dành cho agent (Claude, Codex...), không phải tài liệu thiết kế, và là điểm vào duy nhất của dự án. Quy tắc chung (phạm vi, Git, commit, tiết kiệm token, CodeGraph, tách session) nằm ở `~/.agents/AGENT.md`; ở đây chỉ có phần riêng của dự án. `CLAUDE.md` và `AGENTS.md` chỉ trỏ về file này.

## Quy tắc riêng (nạp sẵn)
Chỉ ghi điều agent phải biết ở mọi session của dự án này. Giữ ngắn; thứ chỉ cần khi làm một việc cụ thể thì để ở mục dưới.

- Nguồn gốc: Kế thừa · Source: code cũ của chính repo này (các commit trước 2026-12) · Baseline: `3406586` (2025-10-10, commit cuối trước 2026-12)
- Unity 6000.3.30f1, URP 2D, một scene `Assets/Scenes/NewScene.unity`; map là prefab Instantiate / Destroy. Code ở `Assets/00Script` (bỏ qua `CallBackTest`).
- Code dùng Input Manager cũ; tên event của `EventBus` lấy từ `EventKeys`, không gõ chuỗi.
- Luật gameplay không tự chốt: chỗ thiếu hoặc code khác GDD thì thêm dòng P vào `docs/GDD.md` và hỏi user.

## Mở khi làm đúng việc đó
- `docs/TDD.md` (nếu có): mở khi thiết kế hoặc thêm tính năng; bảng "Đã chốt" là điều không hỏi lại.
- `docs/Project Status.md` (nếu có): mở khi build, test, đo hoặc cần biết hiện trạng; ghi trạng thái và kết quả tóm tắt vào đây (xem "Ghi tài liệu"), không ghi vào TDD. Mẫu: `~/.agents/rules/unity-tech-design/C-template-project-status.md`. Khi bắt đầu session tiếp tục phát triển dự án, đọc mục 3–4 của Project Status để biết hiện trạng bàn giao. Mục 1–2 chỉ đọc khi task cần. Task độc lập không cần biết hiện trạng thì không bắt buộc đọc Project Status.
- `docs/GDD.md`: mở khi làm hoặc đổi gameplay; đọc bảng Readiness, mục hệ thống đang làm và các dòng Pending, Balancing của nó. Pending không phải luật.
- `docs/UI-Contract.md`: mở khi gameplay cần cung cấp dữ liệu, event cho UI hoặc UI cần đọc gameplay state.
- `docs/Art-Direction.md`, `docs/UI-Design.md`, `docs/Asset-Manifest.md`: mở khi làm hình ảnh, VFX, layout UI, sinh asset; agent gameplay không cần đọc. Luật gameplay vẫn chỉ ở GDD. Soạn prompt asset Hero, trang bị, VFX Hero: `docs/Hero-Art-Spec/`; Pickup (sao, hồi máu): `docs/Pickup-Art-Spec/`; Combat VFX, VFX dùng chung: `docs/Combat-VFX-Spec/`; Game Feel (recoil, hit, dash, camera, stacking): `docs/Game-Feel-Spec/`; quái, boss: `docs/Enemy-Art-Spec/`; môi trường map: `docs/Map-Art-Spec/`; bố cục map (kích thước, vật cản, Hero Start, spawn): `docs/Map-Layout-Spec/` (đọc README và 00 của thư mục, rồi chỉ module được giao). Tên game hiển thị là INK PANIC!; không đổi repo, productName, ID khi chưa được duyệt.

## Ghi tài liệu
Nguồn quy tắc: `ARCH-WHERE-TO-WRITE` (`~/.agents/rules/unity-tech-design/00-cach-dung.md`). Ghi theo sự kiện, chỉ vào tài liệu bị ảnh hưởng và đã có (tài liệu nào chưa có thì tạo khi lần đầu cần), không chép cùng nội dung sang nơi khác:
- Project Status: trạng thái, kết quả tóm tắt, link báo cáo; tách "đã triển khai" với "đã kiểm chứng".
- Báo cáo hiệu năng (ví dụ `docs/performance/<chủ đề>.md`): số liệu chi tiết, điều kiện và cách đo, BEFORE/AFTER.
- Plan của task lớn: tiến độ, blocker, bước tiếp theo.
- TDD: thiết kế kỹ thuật hiện hành; Decision Log: quyết định quan trọng, lý do, trade-off.
- `~/.agents/bases/CANDIDATES.md`: bài học mới dùng lại được cho dự án khác (repo riêng, commit riêng).

Tài liệu đi cùng commit của thay đổi; trước khi commit, rà lại danh sách trên.
