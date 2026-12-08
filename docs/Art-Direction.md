# Art Direction – INK PANIC!

Phiên bản: v1.0 (2026-12-04) · Theo GDD v2.3 Draft (mục "Art Direction", R3).
Chủ tài liệu: UI & Art Agent. Không phải luật gameplay: con số ở đây không ràng buộc gameplay; luật ở GDD. Layout UI ở `docs/UI-Design.md`; danh sách asset ở `docs/Asset-Manifest.md`; quyết định Spine theo `docs/Spine-Standard.md` (Draft).
Trạng thái: **Designed**; chưa có asset production nào trong Unity.

## 0. Reference đã duyệt (giữ nguyên)
- `~/Personal/JustSurvive_Art/00_ArtDirection/reference.html`: art direction đã duyệt (không phải UI production).
- `~/Personal/Just Survive Scribble Art Atlas.png`: concept; không phải sprite sheet production, không suy ra mechanic. Rifle trong atlas đã bị thay (GDD R2.10).
- Sprite sheet quái sáp màu trong `JustSurvive_Art/02_Characters/`: tham chiếu nét và cách tô.
- Gói art mang tên cũ JUST SURVIVE!; nét vẽ và cách tô vẫn là chuẩn, chỉ branding và chủ đề (mực / nước) đổi.
- Hero: reference chính thức `~/Personal/JustSurvive_Art/02_Characters/Hero/Chibi Worker Animation Sprite Sheet.png` (user chốt 2026-12-08); đặc tả production ở `docs/Hero-Art-Spec/` (Active).
- Đặc tả production chi tiết (Queued): quái và boss ở `docs/Enemy-Art-Spec/`; môi trường map ở `docs/Map-Art-Spec/`. Mục 3, 6 dưới đây là định hướng; chi tiết từng con, từng vật ở hai thư mục đó.

## 1. Branding
- Tên game: **INK PANIC!** (GDD R3). Tên cũ JUST SURVIVE! chỉ còn trong lịch sử.
- Art style: Childlike Scribble Cartoon. UI design system: Scribble Splash UI. World: Scribble Ink World. Hero: Water Kid.
- Tagline đề xuất: "Splash the Ink. Save the Drawing!"
- Typography: font **Mali** (Medium 500, SemiBold 600, Bold 700; SIL OFL), user chốt 2026-12-08 (U03); chi tiết `docs/UI-Design.md` §2.2.
- Chưa kiểm tra trùng tên, nhãn hiệu.

### 1.1 Logo (A03 `logo_ink_panic`)
- Chữ chính xác `INK PANIC!`, hai dòng: INK / PANIC!.
- Chữ sáp màu nguệch ngoạc như trẻ con viết, không đều.
- Nền là một vết mực tím đậm (ink #49334F); chữ INK màu kem (paper #FFF4DC), chữ PANIC! màu vàng (star #F5D45C); vài giọt nước cyan (water #70C8CA) điểm xuyết.
- Ngoài vết mực trong suốt; không bake tagline; không thêm chữ khác.
- Nguồn 1024×384; vừa rect 780×260 của Main Menu, không méo. Giữ Asset ID A03.

## 2. Style
- Nét đen chồng, lệch, thật sự nguệch ngoạc như trẻ con vẽ; tô sáp không kín, lem nhẹ, có vân giấy trong vùng màu.
- Không phải clean vector phủ texture sáp; không glossy, 3D, realistic, pixel art.
- Mood: vui nhộn, hỗn loạn, năng động, kiểu truyện tranh; không kinh dị. **Không có máu, không có xác.**
- Bốn lớp nghĩa dùng chung cho world và UI: Sketchbook (giấy, nét bút), Ink Chaos (nguy hiểm, quái, thua), Toy Box (vũ khí, sticker, trang bị Hero), Water (hành động tích cực, sức mạnh).
- Palette baseline ở `docs/UI-Design.md` mục 2.1; world dùng cùng token. So với reference trước khi khóa (pack v1.0: ink #302c28, paper #f5edd9, green #91ad6d, orange #e78049, purple #b39acb, yellow #f4c95c).
- Đọc được gameplay quan trọng hơn trang trí (GDD ART-05): Hero, quái, đạn, item, telegraph boss phải tách khỏi nền bằng outline và độ tương phản.

## 3. World: Scribble Ink World
- Mỗi map là một bức tranh trong trí tưởng tượng của trẻ con, vẽ trên giấy. Theme giữ theo GDD `MAP`: Jungle (mở), Desert (mở), Dungeon (khóa).
- **Ink River** bao quanh toàn bộ map: là biên map (GDD `MAP-1`); Hero không vào được.
- **Spawn Puddle**: vũng mực nằm trong map, nơi quái trồi lên (GDD `SPW-5`).
- Camera theo Hero (GDD mục 0). Sông mực có thể hiện ở mọi mép camera, nên HUD không đặt panel đặc ở mép (UI-03).
- Vật cản vẽ theo theme (cây, đá, tàn tích, tường), dễ nhận ra là không đi qua được (GDD `MAP-2`).
- Bố cục (user chốt ML01–ML08, 2026-12-08): Jungle là Forest Islands (đảo cây, đá giữa vùng trống), Desert là Scattered Ruins (mở, tàn tích thưa); map làm tay cố định; chi tiết `docs/Map-Layout-Spec/`.

## 4. Hero: Water Kid
- Đứa trẻ chiến đấu bằng đồ chơi nước. Cầm Water Gun (Main Weapon).
- **Ngoại hình khóa theo reference Chibi Worker** (user chốt 2026-12-08; chi tiết, palette ở `docs/Hero-Art-Spec/00-Character-Lock.md`): đầu chibi lớn, thân nhỏ, tay chân ngắn; mũ vàng có vành; mặt chỉ có hai mắt đen oval, không miệng; áo cam, quần nâu, giày nâu đậm; outline nâu đậm. Không thêm kính bơi, tóc, miệng, phụ kiện ngoài reference. Concept "Dizzy Water Kid" cũ là Obsolete.
- Đeo **hai bình nước phản lực** sau lưng phục vụ dash; tia nước phụt ngược hướng dash, không phụ thuộc hướng ngắm. Không có cơ chế nhiên liệu.
- Jetpack (hai bình, dây đeo, vòi phun) và Water Gun là trang bị rời, không vẽ dính vào thân.
- Hết HP: bị sặc mực, ngồi bệt, chóng mặt (sao xoay), jetpack rỉ nước. Chỉ là trình diễn; gameplay kết thúc theo `FLW-3` không chờ animation.
- Pivot world: dưới chân.

## 5. Vũ khí nước (Toy Box)
Tên hiển thị theo GDD R3; ID và cơ chế giữ nguyên.

| ID | Tên hiển thị | Hình trong world | Khi Powered (luật ở GDD `STP-4`) |
| --- | --- | --- | --- |
| `main` | Water Gun | Súng nước đồ chơi có bình; đạn là giọt / tia nước | Súng phóng to (chỉ hình, không đổi collider, `STP-2`) |
| W01 | Splash Boomerang | Boomerang đồ chơi, vệt nước theo sau | Thêm boomerang |
| W02 | Water Orb | Quả cầu nước xoáy, vỡ tung khi nổ | Vùng nổ lớn hơn |
| W03 | Bubble Aura | Vòng bong bóng quanh Hero | Vòng to, bong bóng dày |
| W04 | Splash Chain | Tia nước nối từ địch này sang địch khác | Chuỗi dài hơn |
| W05 | Water Blade | Lưỡi nước cong xoay quanh Hero (icon chỉ vẽ một lưỡi) | Thêm lưỡi, quay nhanh |
| W06 | Water Bomb | Bóng bay nước, nổ thành vũng nước | Nổ nhiều lần |

Sticker (Tome) là sticker dán trong vở; hình icon ở `docs/Asset-Manifest.md` mục 1.2.

## 6. Quái mực (Ink Chaos)
- Quái tạo từ mực sống; sinh ra từ Ink River và Spawn Puddle.
- Giữ ba vai trò theo GDD `ENM`: quái mực thường (đông, đuổi), quái mực khó (Heavy, to, chịu đòn), quái xuyên vật cản (lỏng như mực, trôi qua vật cản). Silhouette phải phân biệt được vai trò.
- Boss: quái mực lớn; catalog boss là GDD P30. Telegraph skill dùng màu danger, không bị VFX che.
- Chết: **Ink Melt** (tan thành vũng mực rồi biến mất); không máu, không xác.

## 6.1 Pickup (Toy Box / Sketchbook)
User chốt 2026-12-08; chi tiết ở `docs/Pickup-Art-Spec/`. Luật nhặt, hút ở GDD `ITM`.
- **Star Sticker** (sao): ngôi sao vàng năm cánh hơi lệch, cánh bo nhẹ, viền giấy cắt màu kem; cùng nhận diện với icon Star Power trên HUD.
- **Bandage** (hồi máu): băng cá nhân chéo 30–35°, hai đầu beige có lỗ, đệm kem, dấu cộng đỏ; không máu, không chi tiết y tế thật.
- Sprite + tween, không Spine; không sáng hơn telegraph combat.

## 7. VFX và animation
Phong cách VFX: **Playful Scribble Splash** (user chốt 2026-12-08): VFX như trẻ con vẽ bằng sáp, bút chì, mực; 6 nhóm nghĩa Water / Ink / Eraser / Star / Healing / Warning. Quái chết mặc định M1 + M2 (giọt mực bắn, thân tan thành vũng mực); bị W02, W05 kết liễu thì M3 (bị chà xóa). Chi tiết, Shared VFX Library: `docs/Combat-VFX-Spec/`.
Không mặc định Spine cho mọi thứ. Gameplay state và timing không phụ thuộc animation backend (GDD Constraints).
Chọn cách làm chuyển động và VFX theo Base Animation Design v0.1 (`ANIM-USAGE`, Draft). Particle, procedural, shader chỉ là chuyển động / hiệu ứng trên sprite tĩnh; không thay artwork tĩnh khi chưa được duyệt (`ARCH-UI` 7.2).

| Đối tượng | Cách làm | Ghi chú |
| --- | --- | --- |
| Hero body | Spine candidate | Pilot một Hero trước, theo cổng quyết định ở `docs/Spine-Standard.md`; Main Menu, gameplay, Game Over dùng chung rig nếu tương thích |
| Water Gun | Sprite attachment | |
| Water Jetpack | Sprite attachment + bone | |
| Water Jet (dash) | Particle (sprite giọt nước tĩnh) | |
| Ink Stain trên Hero | Sprite attachment | |
| Dizzy Stars | Sprite tĩnh + procedural animation | |
| UI component | Sprite + tween | Không Spine |
| Ink Melt | Sprite animation / shader / hybrid candidate | Độc lập lifecycle gameplay (pool) |
| Ink River | Layered sprite + shader | |
| Water Wipe (chuyển cảnh) | Shader / mask | |
| Ink Spill (Game Over) | Sprite animation / shader | |
| Quái mực | Sprite sheet | Loop trang trí ở Main Menu dùng lại sheet |

Game feel: **Bouncy & Punchy Scribble** (user chốt GF01–GF07, 2026-12-08): input tức thời, quán tính chỉ ở lớp hình, shake và hitstop chọn lọc, stacking có giới hạn; chi tiết `docs/Game-Feel-Spec/`. Danh sách cũ dưới đây là ý tưởng ban đầu: splash nước khi bắn trúng, comic hit, squash & stretch, vệt tốc độ khi knockback, tia nước khi dash, mực văng khi quái chết, highlight Star Power, banner cảnh báo boss, stamp khi lên cấp. Chỉ gắn vào event có trong `docs/UI-Contract.md` mục 7.

## 8. Chuẩn production asset
- Theo `docs/Asset-Manifest.md` mục 0 (kích thước nguồn, trong suốt, pivot, 9-slice, không bake text).
- Kiểm ở kích thước hiển thị thật trong WebGL trước khi duyệt cả batch.
- Spine: chỉ cài sau khi pilot qua cổng ở `docs/Spine-Standard.md` và user duyệt (license, version, WebGL).
