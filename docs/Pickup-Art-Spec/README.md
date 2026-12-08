# Pickup Art Spec – INK PANIC!

Phiên bản: v0.1 (user giao 2026-12-08) · Chi tiết của G08 (Item: sao, hồi máu) trong `docs/Asset-Manifest.md`. Theo GDD R10 (Pickup Visual Identity), `ITM-1..3`, `STP-1`, `PLY-3`, D01; `docs/Art-Direction.md`; `docs/UI-Design.md` C07, C09, UI-10; `docs/UI-Contract.md`.
Trạng thái: **Active** – đang ở bước 1–2 (prompt PK01, PK02 xong, chưa gen).

## Phạm vi
- Asset production và prompt cho hai Pickup user đã chốt: **Star Sticker** (concept S02) và **Bandage** (concept H03). Không tìm concept khác. S02, H03 chỉ là mã lựa chọn concept; Item ID trong code giữ nguyên (`LittleStar`, `Heal`).
- Không đổi gameplay: drop rate (B26), giá trị hồi (B27), tầm và điều kiện hút (B28, `ITM-3`), progression. Không sửa GDD, Base, Memory, code.
- Art là asset tĩnh (`ARCH-UI` 7.2): tween, particle, shader chỉ là chuyển động trên sprite; tạo hình bằng code (kể cả bake offline) phải xin duyệt.

## Quy trình agent
1. Đọc README và `00-Shared-Art.md` một lần mỗi session; chỉ đọc module được giao.
2. Audit asset có sẵn, phân loại Reuse / Modify / New / Pending; không gen lại asset đã duyệt.
3. Mỗi prompt tự chứa: Asset ID, filename, source size, đường dẫn Unity, visual identity, reference, palette, outline / crayon, silhouette, bố cục, padding, nền trong suốt, pivot, negative, acceptance. Mỗi asset một ảnh, không contact sheet.
4. Dừng sau mỗi batch chờ duyệt; ghi tiến độ vào `06-Production-Manifest.md`.

## Thứ tự production
1 Star Sticker pilot (01) → 2 Bandage pilot (02) → 3 Scale & readability review (00) → 4 Shared shadow (04) → 5 Idle & spawn (03) → 6 Magnet & collection VFX (03, 04) → 7 UI integration (05) → 8 Final verification (06).
Chưa gen VFX trước khi PK01, PK02 được duyệt.

## Mâu thuẫn và cách xử lý
| Mã | Mâu thuẫn | Xử lý |
| --- | --- | --- |
| PA1 | Spec ghi "outline nâu đậm" nhưng mã màu là `#302630` (tím than) | Dùng `#302630` như UI và icon Star Power đã duyệt; Hero riêng dùng nâu `#2F1F0F` (`docs/Hero-Art-Spec/00`) |
| PA2 | Spec cho phép hiệu ứng "procedural rendering" | Chuyển động bằng tween / particle trên sprite tĩnh thì được; vẽ hình bằng code phải xin duyệt (`ARCH-UI` 7.2) |
| PA3 | Healing number "nếu UI Contract hỗ trợ" | `docs/UI-Contract.md` chỉ có `k_HpUpdate` (HP hiện tại / tối đa), không có lượng hồi → không làm healing number; Pending phía Contract |
| PA4 | Hiệu ứng nhặt cần biết lúc nhặt | UI-Contract §7 chưa có event nhặt item → đề xuất hook (ví dụ `k_ItemCollected`), bàn giao Gameplay / Contract; art không tự thêm |
| PA5 | GDD `ITM-3`: bộ đếm sao tăng sau hiệu ứng nhặt | Thời lượng hiệu ứng nhặt theo code hiện hành; art không kéo dài hay thêm chờ |
| PA6 | Star Sticker có viền giấy kem giống icon Sticker (Tome) trong UI | Pickup là sprite world; icon T12 (EXP) là sao xanh lá nên không trùng; vẫn kiểm khi review |
