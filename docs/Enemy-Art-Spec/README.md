# Enemy & Boss Art Spec – INK PANIC!

Phiên bản: v0.1 (user giao 2026-12-06) · Phụ lục của UI Production Spec v0.4, không thay thế. Theo GDD v2.5 (R7: `ENM-5`, `ENM-7`, `BOS-1`, `BOS-4`), `docs/Art-Direction.md` v1.0, `docs/Asset-Manifest.md` v1.0.
Trạng thái: **Active** – Module 01 Archetype Pilot có prompt (2026-12-08), chưa gen.

## Phạm vi
- Soạn prompt gen asset production cho quái thường, boss, animation và VFX của quái. Không làm gameplay logic, không code.
- Đã chốt (GDD R7): 3 archetype Normal / Heavy / Phasing dùng chung mọi map, ngoại hình theo map; mỗi map 3 boss. Tên, chi tiết hình ảnh ở các module là **đề xuất production**.
- Jungle, Desert là phạm vi hiện tại; Dungeon là Future (module 07, chỉ làm khi user cho phép).
- Skill boss là Proposed tới khi Logic session duyệt (GDD P30): chỉ làm base character, không làm pose skill, VFX skill.

## Quy trình agent
1. Đọc README này và `00-Shared-Art.md` một lần mỗi session.
2. Chỉ đọc module được giao và dependency trực tiếp (Art Direction, Asset Manifest, sprite sheet, Art Atlas đã duyệt). Không đọc lại Base, toàn bộ GDD hay module không liên quan.
3. Kiểm tra asset có sẵn (mục "Asset có sẵn" dưới đây), phân loại Reuse / Modify / New / Pending; không gen lại asset đã đạt.
4. Trả: bảng mapping Asset ID (giữ ID cũ), phân loại, prompt tiếng Anh theo nhóm nhỏ, danh sách file kỳ vọng, checklist nghiệm thu.
5. Mỗi prompt ghi đủ: Asset ID và mục đích; silhouette, hình khối, biểu cảm, màu, chất liệu; góc nhìn, hướng, tỉ lệ, bố cục; source size, nền trong suốt, pivot, margin; state, frame layout, nhất quán giữa frame; layer tách; negative; tiêu chí nghiệm thu.
6. Dừng sau mỗi batch chờ duyệt. Ghi quyết định production vào thư mục này (và trạng thái vào `docs/Asset-Manifest.md`), không ghi vào Base.

## Thứ tự
00 → 01 Pilot (một Normal, Heavy, Phasing) → 02 Jungle common → 03 Desert common → 04 Jungle boss (một boss mỗi batch) → 05 Desert boss → 06 Shared VFX / HUD → 07 Dungeon (chỉ khi được phép). Batch sau dùng lại asset pilot.

## Asset ID (mapping với `docs/Asset-Manifest.md` mục 2)
ID cha giữ nguyên; ID con là **Proposed**, chốt khi pilot được duyệt.

| ID cha | ID con đề xuất | Nội dung | Module |
| --- | --- | --- | --- |
| G03 | `G03-J-N` Ink Mushroom, `G03-J-H` Moss Rock, `G03-J-P` Forest Ghost | Quái thường Jungle | 01, 02 |
| G03 | `G03-D-N` Sand Bug, `G03-D-H` Sandstone, `G03-D-P` Sand Spirit | Quái thường Desert | 03 |
| G03 | `G03-M-N` Ink Slime, `G03-M-H` Dark Rock, `G03-M-P` Ink Phantom | Dungeon, Future | 07 |
| G04 | `G04-B01` … `G04-B09` | Boss theo Boss ID của GDD `BOS-4` | 04, 05, 07 |
| G05 | (giữ) | Ink Melt / Death Puddle | 06 |
| G02 | (giữ) | Spawn Puddle: hình vũng thuộc `docs/Map-Art-Spec/03`; module 06 chỉ làm VFX trồi lên | 06 |
| mới | `G11` Emerging VFX, `G12` telegraph boss, `G13` bóng quái | Proposed | 06 |

Boss ID B01–B09 (GDD) khác ID code `B01` của boss prototype "Zombie Boss" (`BOS-2`, P55); art dùng Boss ID của GDD.

## Asset có sẵn (chưa kiểm tra kỹ, xem khi làm module)
Gói ngoài repo `~/Personal/JustSurvive_Art/02_Characters/`:

| File | Ứng viên cho |
| --- | --- |
| `Cute Mushroom Monster Animation Sprite Sheet-4.png` | `G03-J-N` Ink Mushroom (pilot Normal) |
| `Crayon Rock Monster Sprite Sheet-5.png` | `G03-J-H` Moss Rock (pilot Heavy), biến thể Sandstone |
| `Hand-Drawn Ghost Animation Sprite Sheet-4.png` | `G03-J-P` Forest Ghost (pilot Phasing), biến thể Sand Spirit |
| `Crayon Orange Bug Animation Sprite Sheet-1.png` | `G03-D-N` Sand Bug |
| `Cactus Monster Animation Sprite Sheet-6.png` | Tham khảo B04 Cactus King (môi trường thì không có mặt) |
| `Rosebud Monster Animation Sprite Sheet-6.png` | Tham khảo B02 Ink Bloom |
| `Boss/Golem Rock Monster Animation Sprite Sheet-4.png` | B03 Moss Golem |
| `Boss/Crayon Worm Enemy Sprite Sheet-2.png` | B06 Sand Worm |
| `Boss/Eye Lord Animation Sprite Sheet-5.png` | B08 The Watcher (Future) |
| `Boss/King Slime Crayon Animation Sheet-3.png`, `Lime Slime Animation Sprite Sheet-2.png` | Dungeon Ink Slime / B09 (Future) |
| `Hero/Chibi Worker Animation Sprite Sheet.png` | Reference Hero chính thức (Character Lock); dùng để so tỉ lệ |

Trong Unity: prefab `Assets/01Prefaps/Enemy/Zombie(new)`, `ZombieHard`, `BossZombie` dùng sprite zombie cũ (Obsolete khi G03, G04 thay, `docs/Asset-Manifest.md` mục 3).

## Mâu thuẫn với tài liệu hiện hành
| ID | Vấn đề | Đề xuất (chưa duyệt) | Chặn |
| --- | --- | --- | --- |
| EA1 | Spec 00 dùng outline nâu đậm và palette pack (#302c28, #f5edd9…); UI dùng token `outline` #302630 (`docs/UI-Design.md` 2.1, U04 chưa khóa) | Đề xuất (chờ duyệt ở pilot): quái dùng `#302630` như UI, VFX, Pickup; Hero giữ nâu `#2F1F0F` theo Character Lock để tách Hero khỏi quái | Pilot 01 |
| EA2 | (Đã xử lý 2026-12-08) Hero khóa theo reference Chibi Worker (`docs/Hero-Art-Spec/00`) | So tỉ lệ quái với sheet Chibi Worker; Hero dùng Hero-Art-Spec, không dùng sheet này làm sprite | – |
| EA3 | Spawn Puddle, Boss Gate có ở cả module 06 và `docs/Map-Art-Spec/03` | Hình vũng, cổng (base, swirl, warning) thuộc Map spec; module 06 chỉ làm VFX trồi lên, Ink Melt, hit, telegraph | 06 |
| EA4 | Thanh HP quái compact 64×8 (module 06) và component C07 của UI | Dùng lại C07 và asset bar của UI Module 01, không gen riêng | 06 |
| EA5 | Hook Emerging, banner boss chết ở UI-Contract mục 7 vẫn là "Kế hoạch"; `BossGateWarning` đã có | Asset gen được, gắn vào game chờ contract | 06 |

## Theo dõi
| Batch | Trạng thái | Ghi chú |
| --- | --- | --- |
| 01 Pilot | Prompt xong, chưa gen | Audit: 3 sheet cũ là Modify (thiếu chất mực sống, Heavy thấp hơn Normal) |
