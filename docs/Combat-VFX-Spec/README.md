# Combat VFX Spec – INK PANIC!

Phiên bản: v0.1 (user giao 2026-12-08) · Style: **Playful Scribble Splash** (nền Childlike Scribble Cartoon). Theo GDD (`WPN`, `ITM`, `PLY-2`, `STP`, `BOS`, `SPW`, `MAP-1`), TDD (`7-QUALITY`, `6-ANIM-LOD`, `6-CULL`, mục 7 Performance Budget), `docs/Art-Direction.md` §7, `docs/Asset-Manifest.md` (A12, A13, G05, G09, G11–G13), `docs/UI-Contract.md` §7.
Trạng thái: **Active** – Shared VFX Style Pilot (module 01); chưa làm Weapon VFX.

## Đã chốt (user)
Playful Scribble Splash; Default Enemy Death = M1 + M2 (giọt mực bắn ra + thân tan thành vũng mực); Eraser Enemy Death = M3 (xóa đi bằng nét chà); W02, W05 có hiệu ứng xóa mực riêng. Không tìm phong cách khác.

## Phạm vi
- Thiết kế Combat VFX, Shared VFX Library, prompt production. Không đổi gameplay, balancing, kiến trúc kỹ thuật; không sửa GDD, Base, Memory, code; không build Unity.
- Không chép lại Hero, Enemy, Map, Pickup spec: module ở đây trỏ ID gốc (bảng ID ở `01`).
- Art là asset tĩnh (`ARCH-UI` 7.2): particle, tween, shader effect là chuyển động trên sprite / mask đã gen. Dùng procedural mesh hoặc shader **thay** artwork tĩnh (ví dụ telegraph vẽ bằng mesh) phải xin duyệt technical design và performance; mặc định là asset tĩnh.

## Quy trình agent
1. Đọc README và `00-Visual-Language.md` một lần mỗi session; chỉ đọc module được giao và dependency trực tiếp.
2. Trước mỗi batch: audit asset (`01`), phân loại Reuse / Modify / New / Pending, chọn asset cần gen, viết prompt tiếng Anh độc lập, ghi acceptance, chờ user duyệt.
3. Prompt tự chứa: Asset ID, filename, source size, reference đã duyệt, mô tả chính xác, palette, texture scribble, bố cục, pivot, hướng, padding, trong suốt, frame layout (nếu có), negative, acceptance. Shader mask: grayscale, opaque nếu shader cần, không màu trang trí.
4. Mỗi VFX ghi: coordinate space, anchor, pivot, attachment, draw layer, relative scale, orientation, spawn / end condition (mẫu ở `10`).
5. Ghi tiến độ ở `11-Production-Manifest.md`; dừng sau mỗi batch.

## Module
| Module | Nội dung | Trạng thái |
| --- | --- | --- |
| 00 | Visual Language: style lock, palette, 6 nhóm nghĩa | Chốt |
| 01 | Shared VFX Library + **Style Pilot** | Đang làm |
| 02 | Water Gun | Chờ duyệt pilot |
| 03 | W01, W03, W04, W06 | Chờ duyệt pilot |
| 04 | W02, W05 | Chờ duyệt pilot |
| 05 | Hero VFX (trỏ `docs/Hero-Art-Spec/06`) | Chờ |
| 06 | Star Power | Chờ; VFX riêng từng Sub Weapon chờ Logic chốt Powered |
| 07 | Enemy Hit / Death (M1 + M2, M3) | Chờ; M3 chờ dependency CV3 |
| 08 | Boss Telegraph | Chờ skill catalog (GDD P30, P49) |
| 09 | Environmental VFX (trỏ `docs/Map-Art-Spec/02`, `03`) | Chờ |
| 10 | Layering & Performance | Tham chiếu |
| 11 | Production Manifest | Theo dõi |

## Mâu thuẫn và dependency
| Mã | Vấn đề | Xử lý |
| --- | --- | --- |
| CV1 | Spec nhắc "Weapon-Art-Spec"; repo không có thư mục này. Hình vũ khí nằm ở UI Production Spec v0.4 Module 10 (`~/Personal/INK-PANIC-Art/_cut/Module10/`) và `docs/Art-Direction.md` §5 | Trỏ Module 10 và Art-Direction; không tạo spec vũ khí mới |
| CV2 | Spec cho phép tạo asset bằng procedural / shader / mesh | Chuyển động thì được; thay artwork tĩnh bằng code phải xin duyệt (README Phạm vi) |
| CV3 | M3 cần biết nguồn kết liễu (W02, W05); `k_EnemyDied` chỉ có `Vector2 Position` (UI-Contract §7) | Dependency cho Logic; art không tạo damage attribution. Chưa có thì mọi quái chết dùng M1 + M2 |
| CV4 | Hook `k_EnemyHit`, `k_EnemyDied`, `k_WeaponFired`, `k_PlayerDashed`, `k_PlayerDamaged` đều "Kế hoạch" | VFX gắn vào hook khi Gameplay làm; không tự thêm event |
| CV5 | Spec gọi W01 là "lưỡi nước cong"; icon W01 và `w01_boomerang` đã duyệt là boomerang đồ chơi (thân cyan, đầu cam) | Giữ thân boomerang đã duyệt (không kim loại); phần "nước" là trail, splash. User xác nhận nếu muốn đổi thành lưỡi nước |
| CV6 | Starburst (A12): `Crayon Explosion Sticker Burst` là icon T01, `Crayon Yellow Starburst Frame` là `powered_outline`; starburst thật nằm trong sheet Module 09 (nguồn ~350 px) | Reuse `_cut/Module09/starburst.png`; prompt FX-S02 chỉ dùng nếu cần bản nét hơn |
| CV7 | Catalog FX trùng ID đã có (HV, PK, G05, G11–G13, A12) | Bảng ánh xạ ở `01`; giữ ID cũ |

## Game Feel
Thời điểm, cường độ L1–L5, ưu tiên và stacking của VFX do `docs/Game-Feel-Spec/` (`09`, `11`) điều phối; module này chỉ định nghĩa hình và vị trí.
