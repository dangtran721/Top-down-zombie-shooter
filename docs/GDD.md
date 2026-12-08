# GDD – INK PANIC!

**Phiên bản:** v2.14 Draft | **Ngày:** 2026-12-08 | **Readiness:** theo bảng Readiness (chưa phạm vi nào Ready for Production)
**Viết theo:** Base Game Design v0.2 (mốc tham chiếu, không phải khóa).

## 0. Thông tin và quy ước
- Tên game: **INK PANIC!** (R3). Tên cũ JUST SURVIVE! dùng tới v2.2, chỉ còn trong lịch sử. Tên repo (Top-down Zombie Shooter), productName, Map ID, Item ID, save key, leaderboard namespace không đổi.
- Genre: Hybrid Survivor-like / top-down action roguelite shooter, một người chơi. Kết quả mỗi lượt gửi lên leaderboard online chung.
- Reference: Vampire Survivors, Megabonk, 20 Minutes Till Dawn. Khác các game này: vũ khí chính tự ngắm, tự bắn bằng chuột; chỉ vũ khí phụ tự đánh.
- Engine và platform: Unity 6, URP 2D, WebGL trên itch.io, chuột + bàn phím trên máy tính. Orientation: ngang. Camera: top-down 2D bám theo player.
- Input: WASD/mũi tên di chuyển, chuột ngắm, giữ chuột trái bắn vũ khí chính, `E` dash, `Esc` tạm dừng (xem P15).
- Trạng thái C/P/B/F và ID: theo base. **Provisional** trong tài liệu này nghĩa là "hướng thử đang dùng để prototype" của một dòng P hoặc giá trị thử của một dòng B; không phải luật.
- Tài liệu brownfield: v1.0 viết từ code as-built; v2.0 hợp nhất Requirement v2.01–v2.08 (mã nguồn R2). Luật trong mục hệ thống không trỏ P là luật C. Chỗ code khác luật ghi ở `docs/Project Status.md` mục 3, không ghi ở đây.
- Hệ thống không bị R2 thay thế giữ nguyên luật v1.x.

Nguồn:
| Mã | Nội dung chốt | Ngày |
| --- | --- | --- |
| D01 | Hồi máu không vượt HP tối đa | 2026-12-04 |
| D02 | Một lượt chơi là vô tận tới khi chết; Game Over hiển thị wave đạt được | 2026-12-04 |
| D03 | Zombie gây sát thương liên tục theo nhịp khi còn chạm player | 2026-12-04 |
| D04 | Đợt boss spawn đủ số boss một lần, không hồi sinh; giảm quái thường chỉ trong đợt boss | 2026-12-04 |
| D05 | Map Dungeon hiện trong danh sách nhưng bị khóa ("Sắp ra mắt") | 2026-12-04 |
| D06 | Kích hoạt star power khi đang Powered thì đặt lại thời gian về đủ | 2026-12-04 |
| D07 | Player bất tử trong lúc dash | 2026-12-04 |
| D08 | Boss có lượt nghỉ cố ý; thưởng của boss lớn hơn zombie thường | 2026-12-04 |
| D09 | Không lưu tiến trình giữa các lượt; trên máy người chơi chỉ lưu cài đặt âm thanh và tên nhập gần nhất | 2026-12-04 |
| D10 | Leaderboard online chung mọi người chơi trên mọi máy; tách theo map; mỗi lượt một dòng; hiển thị top 10 | 2026-12-04 |
| D11 | Xếp hạng theo wave đạt được, bằng wave thì thời gian sống dài hơn đứng trên | 2026-12-04 |
| D12 | Người chơi nhập tên trước khi vào lượt, cùng màn chọn map | 2026-12-04 |
| D13 | Gửi kết quả thất bại: Game Over báo lỗi và có nút Gửi lại; rời Game Over thì bỏ kết quả đó | 2026-12-04 |
| D14 | Kết quả bất hợp lý bị server từ chối (chặn cơ bản, không chống gian lận triệt để) | 2026-12-04 |
| D15 | Không có nút Quit (trên web trang không tự đóng được) | 2026-12-04 |
| D16 | Pause có nút Settings; Back ở Settings về màn đã mở nó (Main Menu hoặc Pause) | 2026-12-04 |
| D17 | Settings có Quality Low / High (mặc định High), đổi được ở Main Menu và Pause, lưu trên máy người chơi; game không tự đổi Quality theo FPS (R5) | 2026-12-05 |
| R2 | Requirement v2.01–v2.08 ("JUST SURVIVE! — Game Design Update & Gameplay Implementation"), user gửi ngày 2026-12-04. Các luật dưới đây ghi R2 là từ tài liệu này | 2026-12-04 |
| R2.10 | Requirement Delta v2.10 – Weapon Mechanics & Star Power: user **tạm chốt** P18, P18-B, P19, P20, P21, P26, P27, P37; bỏ Pistol → Rifle. P20, P21 bị R6 thay ở v2.5 | 2026-12-04 |
| R3 | Branding & World Direction "INK PANIC!" (user duyệt 2026-12-04): đổi tên game; world Scribble Ink World (Ink River làm biên map, quái sinh từ Ink River và Spawn Puddle, quái là mực sống, chết bằng Ink Melt, không máu, không xác); Hero là Water Kid dùng đồ chơi nước, jetpack nước cho dash (không nhiên liệu); đổi tên hiển thị vũ khí, Tome → Sticker, zombie → quái mực. ID và cơ chế khác giữ nguyên | 2026-12-04 |
| R2.09 | Requirement Delta v2.09 – Core Logic: user **tạm chốt** P01, P02, P04, P08, P09, P22, P24, P25 để tiếp tục làm; xem lại sau playtest | 2026-12-04 |
| R4 | Hybrid Spawning v3 (user duyệt 2026-12-05): ba nguồn spawn Off-camera / Ink River / Spawn Puddle, Emerging, Boss Gate với Warning → Emerging → Active; đóng P45. Số là Provisional (B48–B53) | 2026-12-05 |
| R5 | Graphics Settings & Hybrid Animation LOD (user chốt 2026-12-05): Quality Low / High (D17); animation backend, LOD, culling không ảnh hưởng gameplay. Phần kỹ thuật ở TDD | 2026-12-05 |
| R6 | Weapon Catalog & Tome (user chốt 2026-12-06): giữ Main Weapon, W01, W04; W02 → Eraser (giữ cơ chế), W03 → Water Zone (chỉ đổi hình ảnh), W05 → Erasing Hand (cơ chế mới, thay Water Blade), W06 → Water Balloon (cơ chế mới, thay Water Bomb); giữ nguyên danh sách và chức năng 12 Tome, hiển thị là Sticker, hình từng Sticker chưa chốt | 2026-12-06 |
| R7 | Enemy & Boss Catalog (user chốt 2026-12-06): Common Enemy chỉ 3 archetype Normal / Heavy / Phasing dùng chung mọi map, ngoại hình theo map; mỗi map 3 boss (B01–B09); hướng skill boss là Proposed; Dungeon tiếp tục là Future | 2026-12-06 |
| R8 | Map Environment (user chốt 2026-12-06): phân nhóm đối tượng map Ground / Decoration / Obstacle / Ink River / Ink Stain / Spawn Puddle / Boss Gate; Decoration, Ink Stain chỉ là hình ảnh; Phasing xuyên Obstacle nhưng không vượt biên map; bản sắc từng map; không thêm cơ chế địa hình chỉ vì có asset | 2026-12-06 |
| R9 | Hero Design (user chốt 2026-12-08): Hero là Water Kid, ngoại hình theo ảnh đã duyệt; Main Weapon luôn là Water Gun, là trang bị hình ảnh tách khỏi thân; Jetpack hai bình nước sau lưng phục vụ dash, lực đẩy nước, không nhiên liệu; Water Bubble hiện đúng lúc Hero bất tử; thua thì ngồi bệt, mắt xoáy, lấm mực, chóng mặt, Jetpack rỉ nước; Jetpack chỉ là trang bị hình ảnh, không có hệ thống trang bị; gameplay không phụ thuộc animation | 2026-12-08 |
| R10 | Pickup Visual Identity (user chốt 2026-12-08): Sao dùng hình S02 Star Sticker, item hồi máu dùng hình H03 Bandage; chỉ đổi hình ảnh, mọi luật Pickup giữ nguyên; S02, H03 là mã thiết kế hình ảnh, không phải ID gameplay | 2026-12-08 |
| R11 | Combat VFX & Enemy Death Presentation (user chốt 2026-12-08): hướng Combat VFX là Playful Scribble Splash, vẫn trong Childlike Scribble Cartoon; quái chết mặc định Melt Down + Ink Pop, bị hạ bởi vũ khí gôm tẩy (W02 Eraser, W05 Erasing Hand) thì Erase Away; chỉ là hình ảnh, không đổi luật chiến đấu | 2026-12-08 |
| R12 | Game Feel Direction (user chốt 2026-12-08): GF01 Bouncy & Punchy, GF02 Responsive Movement, GF03 Selective Camera Shake, GF04 Selective Local Visual Hitstop, GF05 Destruction Satisfaction, GF06 Dash Feedback, GF07 Feedback Stacking; chỉ là presentation, không đổi luật gameplay | 2026-12-08 |
| R13 | Map Layout (user chốt 2026-12-08): ML01 Jungle Forest Islands, ML02 Desert Scattered Ruins, ML03 kích thước pilot 4 × 4 viewport, ML04 mật độ vật cản pilot, ML05 map thủ công cố định, ML06 boss đánh trong map, ML07 điểm xuất phát Hero cố định, ML08 biên Ink River cố định | 2026-12-08 |
| R14 | Chốt P47 Erasing Hand (user 2026-12-08): mục tiêu ngẫu nhiên không trùng trong Targeting Range, tay xuất hiện tại mục tiêu và bám theo, sát thương một lần lúc impact, không knockback, không AoE; thuộc tính Damage, Attack Speed, Projectile Count, Targeting Range; Sticker T01, T02, T03, T05 (T05 tăng Targeting Range); Super Erasing Hand khi Powered; số liệu B54 Provisional | 2026-12-08 |
| R15 | Weapon Interaction WS01–WS08 (user chốt 2026-12-08, tất cả phương án A) và bảng Sticker × Weapon baseline: T02 tăng Tick Rate của Water Zone; T05 tăng Chain Range, T03 tăng số mục tiêu trong một chuỗi của Splash Chain; Splash Chain không giảm sát thương qua mỗi lần truyền; hướng Powered của từng vũ khí; snapshot modifier lúc tạo đòn (Water Zone cập nhật liên tục); Water Gun bắn tuần tự cố định hướng đầu lượt; Water Balloon cho bóng dư ném trùng khi thiếu cụm riêng | 2026-12-08 |
| R16 | W06 Water Balloon WB01–WB12 (user chốt P48, 2026-12-08): ném vào cụm quái đông nhất trong Targeting Range (điểm rơi ứng viên là vị trí từng quái hợp lệ, đếm quái trong Explosion Radius thực tế, hòa thì tâm gần Hero hơn); nhiều bóng ưu tiên cụm riêng, hạn chế chồng vùng nổ (bóng dư ném trùng khi thiếu cụm riêng theo WS08); điểm rơi cố định lúc ném, bay vòng cung qua vật cản, chạm đất nổ ngay; sát thương đồng đều, xuyên vật cản, mỗi quả một lần trên mỗi quái, nhiều quả cộng dồn; Radial Knockback; không có mục tiêu thì chờ; thuộc tính và Sticker cả 6 (Area tăng Explosion Radius, không tăng Targeting Range; Projectile Speed giảm thời gian bay); Giant Balloon; nổ trong Ink River vẫn gây sát thương, quái vào sau impact không nhận, nước đọng chỉ là VFX, chết dùng Death VFX mặc định | 2026-12-08 |
| R17 | Weapon Final Rules WR01–WR08 (user chốt 2026-12-08), tổng hợp cùng EH01–EH10 (R14), WB01–WB12 (R16), WS01–WS08 (R15) thành Weapon System: duyệt ma trận Weapon × Obstacle (`WPN-8`); nổ của Eraser xuyên vật cản; Knockback của Water Zone có cooldown riêng trên từng quái, độc lập nhịp sát thương, không theo Attack Speed, chỉ kích hoạt ở nhịp sát thương hợp lệ (đề xuất thử 0,5 s); Splash Boomerang và Eraser dồn toàn bộ projectile vào quái gần nhất (thay hướng N quái gần nhất); targeting chỉ xét phạm vi, không phụ thuộc camera / LOD; Ink River không chặn vũ khí; Splash Chain chọn quái chưa trúng gần nhất từ mục tiêu trước, hết mục tiêu thì dừng; Projectile Count = Base + Weapon Upgrade + Sticker + Powered Bonus, cộng số nguyên | 2026-12-08 |
| R18 | Sửa ma trận Weapon × Obstacle (user 2026-12-09): W01 Splash Boomerang đập vật cản thì dội ngược lại (lượt về: bật lại rồi biến mất, chốt P64); W04 Splash Chain bị vật cản chặn: không nhận ra mục tiêu ở sau tường quá dày | 2026-12-09 |

## 1. Vision, pillars, core loop
Vision: player bắt đầu yếu, phải né và giết quái để sống. Trong lượt, player nhặt EXP, nhận Weapon và Tome, nâng Build; dần chuyển từ bị săn đuổi sang tiêu diệt hàng loạt. Áp lực quái tiếp tục tăng tới khi player không sống nổi (R2).

World concept (R3): thế giới là những bức tranh trong trí tưởng tượng của trẻ con. Water Kid dùng đồ chơi nước và đồ tẩy xóa (R6) chống lại quái làm từ mực sống tràn ra từ Ink River bao quanh bức tranh. Chi tiết hình ảnh: `docs/Art-Direction.md`.

Pillars (R2):
1. **Combat Skill**: tự ngắm, di chuyển, chọn vị trí, dash.
2. **Power Fantasy**: sức mạnh tăng rõ rệt trong một lượt.
3. **Build Variety**: nhiều tổ hợp Weapon và Tome.
4. **Spatial Strategy**: tận dụng địa hình, xử lý quái có hành vi khác nhau.
5. **Competitive Replayability**: thử build và đua leaderboard.

Người chơi mục tiêu: người chơi web (itch.io) trên máy tính, thích game hành động ngắn và đua top. Độ dài một phiên: tới khi chết.

Core loop: di chuyển và ngắm bắn → giết quái → nhận EXP, sao, vật phẩm → lên cấp → nhận hoặc nâng Weapon/Tome → build mạnh hơn → kích hoạt Star Power → giết nhiều hơn → đối đầu wave và boss khó hơn → chết → Run Summary (Game Over) → gửi leaderboard → Retry hoặc Main Menu.

## 2. Design direction và non-goals
- Không có điều kiện thắng (D02).
- Không permanent progression giữa các lượt: build, cấp, modifier đều reset khi bắt đầu lượt mới (D09, R2).
- Không multiplayer, tài khoản, shop, tiền tệ, equipment rarity, permanent upgrade, permanent unlock (R2).
- Không có hệ thống trang bị: không Equipment System, inventory, ô trang bị, đổi trang bị hay skin progression. Jetpack chỉ là trang bị hình ảnh gắn trên Hero; Water Gun thuộc Main Weapon (`WPN-1`); Sub Weapon và Tome / Sticker giữ hệ thống hiện hành (R9).
- Không Weapon Evolution, Fusion, Rarity (R2).
- Không level cap, không stat cap về mặt thiết kế (R2). Giới hạn kỹ thuật nếu cần thì đề xuất cho user, không tự thêm.
- Không chống gian lận triệt để (D14).
- Không touch / mobile.
- Vũ khí chính không auto-aim; chỉ vũ khí phụ tự nhắm.

## 3. Scope
- Bản đầu (MVP v2): map Jungle, Desert (Dungeon hiện trong danh sách nhưng khóa, D05); Main Weapon Water Gun; 6 Sub Weapon W01–W06; 12 Tome; level up theo Upgrade Pool; Star Power cho mọi vũ khí; vật cản và điều hướng; 3 archetype quái Normal, Heavy, Phasing (`ENM-5`); 6 boss catalog của Jungle, Desert (`BOS-4`; skill chờ P30, boss prototype dùng tạm để thử); Run Statistics; leaderboard online kèm Final Build.
- Sau MVP (Future): Dungeon và 3 boss B07–B09 (R7), loại quái thường khác (F02), minimap (F04).

## 4. Player `PLY`
- Mục đích: pillar 1.
- Di chuyển 8 hướng tự do trong map, tốc độ theo stat Movement Speed (B01). Không vượt biên map, không đi xuyên vật cản (`NAV-1`).
- `PLY-1` Dash: bấm `E` khi hết hồi chiêu **và đang có input hướng di chuyển**; không có hướng thì không dash, không tốn hồi chiêu (R2.09, P01). Tốc độ tăng thêm (B02) trong một khoảng ngắn (B03) theo hướng đang di chuyển; không xuyên vật cản. Hồi chiêu (stat Dash Cooldown, B04) **bắt đầu khi dash kết thúc** (R2.09, P25).
- `PLY-2` Trong lúc dash, player không nhận sát thương từ bất kỳ nguồn nào (D07). Lúc bất tử thực tế được hiển thị bằng Water Bubble quanh Hero: hiện khi bắt đầu bất tử, tắt đúng lúc hết; hình ảnh không quyết định thời gian bất tử (R9). Dash dùng Jetpack nước, không có nhiên liệu (R3, R9).
- `PLY-3` HP: bắt đầu lượt với HP đầy (B05). Mọi nguồn hồi máu không đưa HP vượt HP tối đa (D01).
- `PLY-4` HP về 0 thì player chết, lượt chơi kết thúc (`FLW-3`).
- `PLY-5` HP Regen: hồi HP liên tục theo thời gian với lượng HP/giây bằng stat HP Regen (B32); vẫn hồi khi đang nhận sát thương; theo `PLY-3` (R2).
- `PLY-6` Player stat trong một lượt: Max HP, Current HP, HP Regen, Movement Speed, Dash Cooldown, Magnet Range, EXP Modifier. Giá trị đầu lượt là giá trị cơ bản (B01, B04, B05, B28, B32); Tome (`TOM`) thay đổi chúng theo `STAT-1`.
- `PLY-7` Max HP tăng thì Current HP tăng thêm đúng phần chênh lệch, không vượt Max HP mới (R2.09, P02).
- `STAT-1` Công thức stat (R2.09, P22): `Stat = (Base + tổng Flat) × (1 + tổng %)`. Star Power nhân sau cùng với stat tương thích (cách cường hóa theo `STP-4`, hệ số B39). Riêng hai stat nhịp:
  - Attack Interval = Base Interval / (1 + tổng % Attack Speed) (R2.09, P24).
  - Dash Cooldown = Base Cooldown / (1 + tổng % Dash Cooldown Modifier); không có sàn (R2.09, P25).
- Không có stat cap, level cap (`BLD-4`).
- Chưa chốt: B01–B05, B32.

## 5. Build `BLD`
- Mục đích: pillar 3.
- `BLD-1` Mỗi lượt có 1 Main Weapon (luôn có), 3 ô Sub Weapon, 3 ô Tome; tối đa 7 thành phần (R2).
- `BLD-2` Ô Weapon và ô Tome độc lập. Sub Weapon và Tome chỉ nhận qua lên cấp (`LVL-5`).
- `BLD-3` Không thay thế hay bỏ Weapon/Tome đã nhận trong cùng lượt. Đầy ô Sub Weapon thì không còn lựa chọn nhận Sub Weapon mới; đầy ô Tome thì không còn lựa chọn nhận Tome mới. Thứ đã có vẫn nâng cấp được.
- `BLD-4` Mỗi Weapon và Tome có cấp riêng, bắt đầu từ cấp 1 khi nhận, không giới hạn cấp; thuộc tính không có trần thiết kế.
- `BLD-5` Toàn bộ build, cấp, modifier reset khi bắt đầu lượt mới (`FLW-4`). Build cuối lượt chỉ lưu như dữ liệu thống kê (`RUN-3`).
- Chưa chốt: rủi ro tăng trưởng không giới hạn ghi ở TDD; chưa có P.

## 6. Vũ khí `WPN`
- Mục đích: pillar 1, 2, 3. Hybrid combat: Main Weapon tự ngắm tự bắn; Sub Weapon tự đánh (R2).
- `WPN-1` Main Weapon là Water Gun (ID `main`; tên trong code: Pistol).
- `WPN-2` (đã bỏ ở v2.2: Pistol đổi sang Rifle khi Powered; xem Changelog. Pistol là tên cũ của Water Gun.) Main Weapon luôn là Water Gun (R2.10).
- `WPN-3` Star Power kích hoạt lại khi đang Powered: thời gian đặt lại về đủ (D06; luật gốc ở `STP-3`).
- `WPN-4` Main Weapon có một cấp, một lịch sử nâng cấp và modifier riêng trong cả lượt; vào hay ra Star Power không tạo vũ khí mới, không mất cấp hay nâng cấp (R2.10).
- `WPN-5` Đạn Main Weapon bay theo hướng ngắm, gây sát thương lên địch đầu tiên trúng phải rồi biến mất; mặc định không xuyên.
- `WPN-9` Projectile Count của Main Weapon: mỗi lượt tấn công bắn đủ số viên **lần lượt**, cùng một hướng; mỗi viên vẫn chỉ trúng một địch (R2.10, chốt tạm P27). Nhịp giữa hai viên trong lượt (Shot Interval, B47) khác nhịp giữa hai lượt (Attack Interval). Hướng của cả lượt lấy lúc bắt đầu lượt (không theo chuột từng viên); Shot Interval thực = min(B47, Attack Interval / số viên), không hàng đợi, không bỏ viên (WS07). Không có trần số viên.
- Mỗi dạng có sát thương, nhịp bắn, tốc độ đạn riêng (B06, B08).
- `WPN-6` Sub Weapon: tự tấn công theo Attack Interval riêng. Vũ khí cần mục tiêu chỉ nhắm địch trong Targeting Range riêng của vũ khí (B43); chỉ xét khoảng cách, không phụ thuộc camera hay LOD: địch ngoài màn hình nhưng trong tầm vẫn bị nhắm (R17). Không có mục tiêu hợp lệ thì chờ, không tốn lượt (R2.10, R17). Splash Boomerang và Eraser dồn toàn bộ projectile của một lượt vào một địch gần player nhất (R17); Splash Chain đánh địch gần player nhất rồi truyền theo W04; Erasing Hand chọn ngẫu nhiên các mục tiêu không trùng trong Targeting Range của nó (R14). Water Zone không cần mục tiêu. Water Balloon ném vào cụm quái đông nhất trong Targeting Range của nó; không có địch nào trong phạm vi thì chờ (R16).
- `WPN-7` Nâng cấp Weapon (cả Main Weapon): +1 cấp và tăng **một** thuộc tính rút ngẫu nhiên trong danh sách thuộc tính hợp lệ của vũ khí đó; không tăng thuộc tính không tương thích; mức tăng mỗi thuộc tính lấy từ cấu hình (B33). Hai vũ khí cùng cấp có thể có thuộc tính khác nhau. Danh sách thuộc tính từng vũ khí: P16.
- `WPN-8` Vũ khí và vật cản, Ink River (R17). Ground, Decoration, Ink Stain không chặn vũ khí nào (`MAP-3`); Ink River không chặn vũ khí nào:

| Vũ khí | Vật cản | Ink River |
| --- | --- | --- |
| W00 Water Gun | Đạn bị chặn, biến mất | Không chặn |
| W01 Splash Boomerang | Lượt đi đập vật cản thì dội ngược lại: quay về player ngay, quãng bay còn lại bỏ. Lượt về đập vật cản thì bật lại rồi biến mất tại đó (R18) | Không chặn |
| W02 Eraser | Cục tẩy bị chặn và nổ tại chỗ; vụ nổ gây sát thương xuyên vật cản | Không chặn |
| W03 Water Zone | Không bị ảnh hưởng; sát thương xuyên vật cản | Không chặn |
| W04 Splash Chain | Bị chặn: không nhận ra mục tiêu nếu đoạn thẳng tới nó đi qua vật cản dày quá ngưỡng (B58); tường mỏng hơn ngưỡng không chặn. Áp cho cả mục tiêu đầu (từ player) và mỗi lần truyền (R18) | Không chặn |
| W05 Erasing Hand | Bỏ qua vật cản | Không chặn |
| W06 Water Balloon | Bay vòng cung qua vật cản; vụ nổ xuyên vật cản | Không chặn |
- Star Power cường hóa mọi vũ khí, mỗi vũ khí theo cách riêng (`STP-4`).

### Catalog Sub Weapon
| ID | Tên | Luật đã chốt | Chưa chốt |
| --- | --- | --- | --- |
| W01 | Splash Boomerang | Mọi boomerang của một lượt bay về phía một địch gần player nhất (R17); bay ra rồi quay về **vị trí hiện tại** của player, đập vật cản ở lượt đi thì quay về ngay, ở lượt về thì biến mất (R18); xuyên địch; mỗi boomerang gây sát thương tối đa một lần lên cùng một địch ở lượt đi và một lần ở lượt về | Thuộc tính chính thức (P16); số liệu B35 |
| W02 | Eraser | Cục tẩy chì (R6). Mọi cục tẩy của một lượt bay về phía một địch gần player nhất (R17); bay tới, nổ khi chạm địch hoặc vật cản; vụ nổ xuyên vật cản (R17); sát thương nổ đồng đều trong vùng nổ; không có sát thương trúng trực tiếp riêng. Cơ chế giữ như trước v2.5; chỉ đổi hình ảnh: hiệu ứng tẩy xóa và vụn gôm thay hiệu ứng nước | P16; B36 |
| W03 | Water Zone | Vùng nước làm tan mực của quái (R6, chỉ đổi hình ảnh). Luôn bao quanh player khi sở hữu, đi theo player; gây sát thương định kỳ lên địch trong vùng; không chọn mục tiêu. Sticker T02 Attack Speed tăng Tick Rate (WS01). Knockback chỉ kích hoạt ở nhịp sát thương hợp lệ và có cooldown riêng trên từng địch, độc lập nhịp sát thương, không theo Attack Speed (R17) | Cooldown knockback (B57); P16; B37 |
| W04 | Splash Chain | Tự đánh theo Attack Interval; đánh địch gần player nhất trong Targeting Range, rồi truyền sang địch chưa trúng gần mục tiêu trước nhất trong Chain Range (R17); địch ở sau vật cản dày quá ngưỡng không được tính là mục tiêu (R18, `WPN-8`); không đánh trùng địch trong một chuỗi; dừng khi đủ Chain Count hoặc hết mục tiêu; không có mục tiêu đầu thì không tốn lượt (R2.10, chốt tạm P19). Không giảm sát thương qua mỗi lần truyền (WS04). Sticker T05 Area tăng Chain Range, không tăng Targeting Range của mục tiêu đầu (WS02); Sticker T03 Projectile Count tăng số mục tiêu trong một chuỗi (Chain Count), không tạo thêm chuỗi (WS03) | Thuộc tính Knockback của W04 (P63); B44 |
| W05 | Erasing Hand | Thay hoàn toàn Water Blade (R6, R14). Tự tấn công theo Attack Interval: chọn ngẫu nhiên các địch trong Targeting Range quanh player, không trùng trong cùng một lượt; số tay = Projectile Count (mặc định 1), thiếu mục tiêu thì ít tay hơn; mỗi lượt chọn lại. Tay xuất hiện ngay tại mục tiêu, bám theo mục tiêu, bỏ qua vật cản, không khóa di chuyển của địch. Gây sát thương đúng một lần lúc impact (sau Wind-up); không knockback, không AoE, không sát thương theo nhịp; không phải đòn tiêu diệt tức thì. Tầm chỉ kiểm lúc chọn: mục tiêu ra khỏi tầm sau đó vẫn bị bám và tẩy; mục tiêu chết trước impact thì bỏ sát thương, không chọn mục tiêu khác. Không có mục tiêu thì chờ, không tốn lượt (`WPN-6`). Hạ địch bằng W05 dùng hiệu ứng Erase Away (R11) | Số liệu B54 (Provisional) |
| W06 | Water Balloon | Thay Water Bomb (R6, R16). Tự đánh theo Attack Interval; chọn cụm quái đông nhất trong Targeting Range: mỗi vị trí quái hợp lệ là một điểm rơi ứng viên, đếm số quái trong Explosion Radius thực tế quanh nó, hòa thì chọn điểm gần Hero hơn. Projectile Count là số bóng mỗi lượt: các bóng ưu tiên cụm riêng, hạn chế chồng vùng nổ; thiếu cụm riêng thì bóng dư ném trùng, sát thương cộng dồn (WS08). Điểm rơi cố định lúc ném; Hero di chuyển, Dash hay mục tiêu chết không đổi điểm rơi. Bóng bay vòng cung qua vật cản, chạm đất nổ ngay: sát thương đồng đều trong Explosion Radius, xuyên vật cản, mỗi quả một lần trên mỗi quái; Radial Knockback hướng ra xa tâm nổ theo luật va chạm và kháng knockback hiện hành. Nổ trong Ink River vẫn gây sát thương; quái vào vùng nổ sau impact không nhận sát thương; nước đọng chỉ là VFX; quái chết dùng Death VFX mặc định. Area tăng Explosion Radius, không tăng Targeting Range; Projectile Speed giảm thời gian bay | Bóng dư ném trùng vào cụm nào (Provisional: cụm đông nhất); lực knockback (B55); số liệu B55 |

- Chưa chốt: P16, P63, B06, B08, B33, B35–B37, B43, B44, B47, B54, B55.

## 7. Tome (hiển thị: Sticker) `TOM`
- Mục đích: pillar 3. Tome là nâng cấp thuộc tính dùng chung cho build (R2). Tên hiển thị cho người chơi là **Sticker** (R3); tài liệu và code giữ thuật ngữ Tome, ID T01–T12.
- `TOM-1` Tối đa 3 Tome mỗi lượt (`BLD-1`); nhận và nâng qua lên cấp; không thay thế; cấp không giới hạn.
- `TOM-2` Mỗi Tome tăng một thuộc tính cố định; mỗi cấp tăng một lượng cố định (B34). Phần trăm cộng dồn tuyến tính theo cấp (cấp n = n lần mức một cấp).
- `TOM-3` Modifier áp lên Player hoặc lên mọi Weapon tương thích, kể cả Main Weapon. Vũ khí nào chịu Tome nào: bảng `TOM-6`; không mặc định mọi Tome ảnh hưởng mọi vũ khí.
- `TOM-4` Tome vẫn xuất hiện trong Upgrade Pool dù player chưa có vũ khí tương thích.
- `TOM-5` Danh sách và chức năng 12 Tome dưới đây giữ nguyên ở v2.5 (R6). Tên hiển thị chung vẫn là Sticker; tên và hình ảnh riêng của từng Sticker chưa chốt, thiết kế riêng ở Art Direction (không phải luật gameplay).
- `TOM-7` Projectile Count của mọi vũ khí = Base + Weapon Upgrade + Sticker + Powered Bonus, đều cộng số nguyên (R17). Không có trần số viên.
- `TOM-6` Sticker × Weapon baseline (R15). Một Sticker áp lên một thuộc tính của vũ khí đúng một lần, kể cả khi thuộc tính đó mang tên khác (không cộng hai lần):

| Vũ khí | T01 Damage | T02 Attack Speed | T03 Projectile Count | T04 Knockback | T05 Area | T06 Projectile Speed |
| --- | --- | --- | --- | --- | --- | --- |
| W00 Water Gun | Có | Có | Có | Có | Không | Có |
| W01 Splash Boomerang | Có | Có | Có | Có | Không | Có |
| W02 Eraser | Có | Có | Có | Có | Có | Có |
| W03 Water Zone | Có | Có (tăng Tick Rate) | Không | Có | Có | Không |
| W04 Splash Chain | Có | Có | Có (tăng số mục tiêu trong chuỗi) | Không | Có (tăng Chain Range) | Không |
| W05 Erasing Hand | Có | Có | Có (số tay) | Không | Có (tăng Targeting Range) | Không |
| W06 Water Balloon | Có | Có | Có | Có | Có | Có |


| ID | Tome | Thuộc tính | Áp lên | Ghi chú |
| --- | --- | --- | --- | --- |
| T01 | Damage | Sát thương | Weapon tương thích | |
| T02 | Attack Speed | Tốc độ tấn công | Weapon tương thích | `STAT-1` |
| T03 | Projectile Count | Số projectile | Weapon tương thích | `WPN-9` |
| T04 | Knockback | **Lực** đẩy lùi, không phải xác suất | Weapon tương thích | P26 |
| T05 | Area | Vùng ảnh hưởng | Weapon tương thích | |
| T06 | Projectile Speed | Tốc độ projectile | Weapon tương thích | |
| T07 | Max HP | HP tối đa | Player | `PLY-7` |
| T08 | HP Regen | HP hồi mỗi giây, **cộng thẳng** | Player | `PLY-5` |
| T09 | Movement Speed | Tốc độ di chuyển | Player | |
| T10 | Dash Cooldown | Rút ngắn hồi chiêu dash theo `STAT-1`, không âm, không sàn | Player | |
| T11 | Magnet | Tầm hút vật phẩm | Player | |
| T12 | EXP | Lượng EXP nhận | Player | `LVL-6` |

- Chưa chốt: P63, B34.

## 8. Chiến đấu `CMB`
- Mục đích: pillar 1, 2.
- Hai phe: Player và Enemy. Đạn và đòn đánh không gây sát thương cho cùng phe; đạn đi xuyên qua đơn vị cùng phe.
- `CMB-1` Đạn Main Weapon trúng đơn vị phe kia: trừ HP đúng bằng sát thương của viên, viên biến mất (`WPN-5`). Sub Weapon theo luật riêng trong catalog.
- `CMB-2` Sát thương chạm: khi player nằm trong tầm đánh của quái (B10), cứ mỗi nhịp (B09) quái gây sát thương một lần; collider không cần chạm thật (R2.09, P08). Sát thương mỗi lần ngẫu nhiên trong khoảng của loại quái (B11) (D03).
- `CMB-3` Knockback: đòn có lực knockback đẩy địch lùi ra xa nguồn đòn. Boss chịu knockback nhưng lực giảm theo hệ số kháng cố định, không mặc định miễn nhiễm (R2.10, chốt tạm P26); quái thường cũng có thể có kháng (B42). Knockback khi boss đang dùng skill: P42.
- HP của địch về 0: chết ngay, rơi item (`ITM-1`), cho EXP (`LVL-1`), cộng 1 kill (`RUN-1`). Mỗi lần chết chỉ thưởng một lần, kể cả khi nhiều đòn trúng cùng frame.
- Hiệu ứng chết chỉ phát sau khi gameplay đã xác nhận địch chết. Địch rời gameplay ngay lúc chết (không va chạm, không gây sát thương, không bị nhắm); không kéo dài để chờ hiệu ứng (R11). Kiểu hiệu ứng theo vũ khí kết liễu (mục Art Direction); vũ khí nào tính là kết liễu khi nhiều đòn cùng lúc: P60.
- Chưa chốt: P42, B09, B42.

## 9. Địch `ENM`
- Mục đích: pillar 1, 4. Quái là mực sống (R3); không giới hạn ở một hình dạng (R2).
- `ENM-5` Common Enemy chỉ có 3 archetype, dùng chung cho mọi map (R7):
  - **Normal** (trong code: Zombie): đuổi Hero, không xuyên vật cản (đi vòng); gây áp lực bằng số lượng.
  - **Heavy** (trong code: ZombieHard): đuổi Hero, không xuyên vật cản; HP cao hơn Normal, tốc độ chậm hơn Normal một chút.
  - **Phasing** (trong code: quái gắn `ObstaclePhasing`): đuổi Hero, xuyên được vật cản, tốc độ bằng Normal; gây áp lực lên Hero đang núp địa hình. Xuyên vật cản không có nghĩa là miễn nhiễm sát thương: Phasing nhận sát thương như quái khác.
- `ENM-7` Mỗi map dùng ngoại hình quái hợp chủ đề môi trường, chức năng giữ đúng archetype; không phải 9 cơ chế khác nhau. Tên hiển thị không đổi internal ID (R7). Danh sách ngoại hình định hướng (Art Direction chi tiết hóa):

| Map | Normal | Heavy | Phasing |
| --- | --- | --- | --- |
| Jungle (M01) | Ink Mushroom | Moss Rock | Forest Ghost |
| Desert (M02) | Sand Bug | Sandstone | Sand Spirit |
| Dungeon (M03, Future) | Ink Slime | Dark Rock | Ink Phantom |

- Quái dừng lại khi tới gần player (B10), gây sát thương chạm (`CMB-2`). Khác nhau ở HP, tốc độ, sát thương, kháng knockback (B11, B42).
- `ENM-6` Quái không được kẹt vĩnh viễn ở vật cản và không chồng lên nhau bất hợp lý (`NAV-3`).
- Không thêm Runner, Ranged, Explosive, Summoner, Splitter, Support, Charger vào Common Enemy trong phạm vi hiện tại (R7, F02).
- Chưa chốt: P05, P29, B10, B11, B17, B41, B42.

## 10. Boss `BOS`
- Mục đích: pillar 1, 2.
- `BOS-1` Có nhiều loại boss, mỗi loại một bộ skill riêng. Mỗi map có Boss Pool riêng gồm 3 boss (R7). Boss của một đợt chọn ngẫu nhiên từ pool của map (R2; user mở lại thứ tự, cách chọn và số boss đồng thời: P51). Hệ thống cho phép nhiều boss cùng lúc nếu wave yêu cầu (R2).
- `BOS-4` Boss catalog (R7). Cột ID là Boss ID, khác ID Balancing cùng dạng `Bxx` (P55):

| Map | Boss ID | Boss | Hướng skill (Proposed, chưa phải luật) |
| --- | --- | --- | --- |
| Jungle (M01) | B01 | Mushroom King | Fan Projectile, Body Slam, Summon Normal |
| Jungle (M01) | B02 | Ink Bloom | Vine Strike, Targeted Root Burst, Ink Seed |
| Jungle (M01) | B03 | Moss Golem | Ground Smash, Rock Throw, Charge |
| Desert (M02) | B04 | Cactus King | Radial Projectile, Fan Projectile, Spinning Shot |
| Desert (M02) | B05 | Ink Scorpion | Claw Smash, Tail Strike, Charge |
| Desert (M02) | B06 | Sand Worm | Burrow, Eruption, Ink Rain |
| Dungeon (M03, Future) | B07 | Phantom King | Obstacle-phasing Chase, Radial Projectile, Summon Phasing |
| Dungeon (M03, Future) | B08 | The Watcher | Straight Beam, Sweeping Beam, Projectile Barrage |
| Dungeon (M03, Future) | B09 | Ink Titan | Ink Slam, Persistent Ink Pool, Summon Normal / Heavy |

  - Danh sách boss và việc mỗi map 3 boss là Confirmed. Hướng skill chỉ để thiết kế tiếp (P30); ưu tiên dùng lại cùng dạng skill giữa các boss khi hợp (ví dụ Fan Projectile, Charge, Summon). Chưa quyết kiến trúc implementation.
- `BOS-2` Boss prototype hiện có (trong code: MiniBoss / "Zombie Boss", ID code `BOSS_PROTO`, P55) không thuộc catalog; chỉ dùng để chạy thử đợt boss tới khi boss catalog có skill được chốt (P30). Các luật dưới đây (`ENM-1..3`, giữ ID cũ) chỉ áp cho boss prototype này, không phải yêu cầu cho boss catalog:
  - `ENM-1` Đuổi player; cứ mỗi chu kỳ (B12) chọn ngẫu nhiên một trong ba lượt: ném cây, dash, nghỉ. Không chọn trùng lượt vừa chọn. Lượt nghỉ là cố ý (D08).
  - `ENM-2` Ném cây: đứng yên báo hiệu, rồi ném một số cây liên tiếp nhắm vị trí player lúc ném (B13). Cây là đạn phe Enemy.
  - `ENM-3` Dash: đứng yên báo hiệu, rồi lao thẳng về hướng player lúc bắt đầu lao trong khoảng ngắn, sau đó hồi chiêu (B14). Đang trong một skill thì không bắt đầu skill khác.
- `ENM-4` Mọi boss cho EXP và vật phẩm rơi lớn hơn quái thường (D08, B15). Thưởng của quái do boss triệu hồi: P52.
- `BOS-3` Skill có báo hiệu (telegraph) trước khi gây sát thương, đủ để người chơi đọc được. Boss có khoảng nghỉ cố ý giữa các đòn (D08). Thời lượng telegraph, wind-up, active, recovery, cooldown: P49.
- Chưa chốt: P30–P32, P42, P49–P55, B12–B15, B56.

## 11. Spawner và wave `SPW`
- Mục đích: pillar 1. Giữ wave của v1.x làm baseline; R2 chưa thiết kế lại, giá trị hiện tại chỉ là thử (P33).
- Wave tăng 1 sau mỗi khoảng thời gian cố định (B16), bắt đầu từ wave 1. HUD hiển thị wave hiện tại.
- `SPW-5` Nguồn spawn quái thường (R3, R4): mỗi lượt spawn chọn một trong ba nguồn, rồi chọn loại quái theo tỉ lệ (B17). Vị trí spawn phải hợp lệ: quái đi vào được vùng chơi, không nằm trong vật cản (`NAV-2`).
  - **Off-camera:** vị trí thực sự nằm ngoài khung camera. Về hình ảnh vẫn là quái mực tràn ra từ Ink River, chỉ là sinh ngoài tầm nhìn. Không có Emerging.
  - **Ink River:** đoạn sông (`MAP-1`) đang nằm trong khung camera, không quá xa Hero (B49); không có khoảng an toàn tối thiểu. Quái trồi lên tại chỗ (`SPW-6`), rồi tự bò lên bờ và đuổi Hero. Hero không vào sông nhưng bắn chết được quái trong sông.
  - **Spawn Puddle:** vũng mực đặt sẵn trong map (`MAP-1`) nằm trong khung camera nới thêm một lề, không quá gần và không quá xa Hero (B49). Quái trồi lên tại vũng (`SPW-6`).
  - Tỉ lệ: Off-camera một phần cố định, phần còn lại chia đều cho Ink River và Spawn Puddle đang có vị trí hợp lệ; chỉ một nguồn hợp lệ thì nguồn đó nhận cả phần; cả hai không hợp lệ thì toàn bộ là Off-camera (B48).
  - Không tìm được vị trí Off-camera hợp lệ thì hoãn lượt spawn đó; quái không bị đặt vào chỗ sai.
- `SPW-6` Emerging (R4): quái sinh từ Ink River hoặc Spawn Puddle trồi lên trong một khoảng ngắn (B51). Trong lúc trồi: đứng yên, nhận sát thương, không gây sát thương. Hết lúc trồi mà quái đang chạm Hero thì gây sát thương chạm một lần theo `CMB-2`, rồi tiếp tục như bình thường. Knockback trong lúc trồi vẫn đẩy quái, quái vẫn đứng yên tới hết lúc trồi (Provisional).
- Quái, boss ngoài camera vẫn di chuyển, va chạm, gây và nhận sát thương như trong camera; không bị despawn, dịch chuyển hay thu hồi để thay bằng con mới (R4, R5).
- (đã thay ở v2.3: "Quái spawn ngoài vùng camera"; v2.4 thêm lại Off-camera làm một trong ba nguồn, xem Changelog.)
- `SPW-1` Nhịp spawn nhanh dần theo wave, không nhanh hơn mức sàn (B18).
- `SPW-2` Số quái còn sống không vượt giới hạn hiện tại; giới hạn tăng dần khi đã đầy (B19). Xem P05.
- `SPW-3` Đợt boss: cứ mỗi B20 wave là một đợt boss. Đợt boss là một wave như mọi wave, wave vẫn tăng theo thời gian (R2.09, P09). Đầu đợt, đủ số boss của đợt (B21) được chọn từ Boss Pool của map (`BOS-1`) và bắt đầu xuất hiện theo `SPW-7` (không đủ cổng cho cùng lúc: P46); boss bị giết không hồi sinh trong đợt (D04). Boss chưa chết vẫn ở lại khi sang wave sau, kể cả khi đợt boss kế bắt đầu (đợt kế vẫn spawn đủ số boss của nó). Boss đang chờ, đang cảnh báo hay đang trồi lên khi đổi wave vẫn xuất hiện bình thường, không bị mất (R4).
- `SPW-4` Trong đợt boss, giới hạn quái và nhịp spawn giảm (B22); hết wave của đợt boss, hai giá trị trở về mức trước đợt (D04), không phụ thuộc boss còn sống.
- `SPW-7` Boss Gate (R4): boss xuất hiện ở Boss Gate đặt tay trong map (`MAP-1`); mỗi boss trong cùng đợt ra ở một cổng riêng. Không có giới hạn khoảng cách tới Hero: Hero đứng sát cổng thì boss vẫn ra ở đó. Mỗi boss qua ba bước:
  1. **Warning** (B52): báo hiệu tại cổng; boss chưa có mặt, chưa va chạm, chưa bị bắn.
  2. **Emerging** (B52): boss có mặt tại cổng, đứng yên, nhận sát thương, không gây sát thương, chưa dùng skill (Provisional, cùng quy tắc `SPW-6`).
  3. **Active**: dùng skill, gây sát thương, tự đi tới Hero.
  - Chọn cổng, số boss nhiều hơn số cổng, map chưa có cổng: P46.
- Chưa chốt: P05, P32, P33, P46, B16–B22, B48–B53.

## 12. EXP, cấp, Upgrade Pool `LVL`
- Mục đích: pillar 2, 3.
- `LVL-1` Giết địch cho EXP (B15, B23), nhân với EXP Modifier của player. EXP đầy thanh thì lên cấp; EXP thừa chuyển sang cấp sau; EXP cần cho cấp sau tăng theo hệ số (B24). Một lần nhận EXP đủ cho nhiều cấp thì lên đủ số cấp (R2.09, P04).
- `LVL-6` Nhiều cấp đang chờ: hiện từng popup liên tiếp; sau mỗi lựa chọn, rút lại Upgrade Pool theo build mới; gameplay chỉ chạy tiếp khi hết hàng đợi (R2.09, P04).
- `LVL-2` Lên cấp: gameplay dừng, hiện 3 lựa chọn ngẫu nhiên từ Upgrade Pool dùng chung; chọn một thì áp nâng cấp, đóng popup, gameplay chạy tiếp. Không có nút bỏ qua. Pool không đủ 3 lựa chọn hợp lệ: P36.
- `LVL-3` (đã bỏ ở v2.0: bốn nâng cấp Damage / Dash cooldown / Max HP / Full HP; xem Changelog).
- `LVL-4` Bốn loại lựa chọn: New Weapon, Weapon Upgrade, New Tome, Tome Upgrade. Không còn Full Heal. Nâng cấp stat player cũ chuyển thành Tome.
- `LVL-5` Luật Upgrade Pool:
  - Sub Weapon chưa có xuất hiện khi còn ô Sub Weapon; Tome chưa có xuất hiện khi còn ô Tome (`BLD-3`).
  - Weapon và Tome đã có xuất hiện dưới dạng Upgrade; Main Weapon xuất hiện dưới dạng Weapon Upgrade.
  - Một Weapon có thể có nhiều thẻ trong cùng lần lên cấp nếu mỗi thẻ tăng thuộc tính khác nhau; không có hai thẻ trùng cả vật phẩm lẫn thuộc tính. Thuộc tính của thẻ Weapon Upgrade được rút khi tạo thẻ và hiển thị trên thẻ.
  - Trọng số, xác suất, phân bố theo loại: P28.
- Nâng cấp có hiệu lực tới hết lượt (`BLD-5`).
- Chưa chốt: P28, P36, B23, B24.

## 13. Star Power `STP`
- Mục đích: pillar 2. Trạng thái cường hóa tạm thời của hệ thống vũ khí (R2).
- `STP-1` Nhặt sao (`ITM-3`); cứ đủ số sao (B29) thì tự kích hoạt Star Power trong một khoảng thời gian (B07). Giá trị thử: 20 sao, 5 giây (baseline v1.x, không phải số chốt).
- `STP-2` Khi Powered: Main Weapon (Water Gun) phóng to về hình ảnh và được cường hóa; mọi Sub Weapon được cường hóa theo `STP-4`. Hết Star Power: mọi vũ khí về kích thước và trạng thái thường; cấp, nâng cấp, modifier giữ nguyên. Phóng to hình ảnh không đổi collider gameplay (R2.10).
- `STP-3` Kích hoạt lại khi đang Powered: thời gian đặt lại về đủ, không cộng dồn (D06).
- `STP-4` Mỗi vũ khí có cách cường hóa riêng, cấu hình theo từng vũ khí; không dùng một modifier chung cho mọi vũ khí. Hệ số: B39 (R2.10, chốt tạm P18).

| Vũ khí | Khi Powered |
| --- | --- |
| Main Weapon | Water Gun phóng to; Damage + Attack Speed (WS05) |
| Splash Boomerang | Damage + Projectile Count (WS05) |
| Eraser | Damage + Area (vùng nổ) (WS05) |
| Water Zone | Damage + Area (WS05) |
| Splash Chain | Damage + Chain Count (WS05) |
| Erasing Hand | Super Erasing Hand: Damage + Count (thêm tay) (WS05), tăng sát thương, gôm to hơn về hình ảnh; vẫn không trùng mục tiêu trong một lượt (R14; hệ số B39, B54) |
| Water Balloon | Giant Balloon: Damage + Explosion Radius (WS05, R16), bóng to hơn (chỉ hình ảnh) |

- `STP-5` Nhận vũ khí mới khi đang Powered: vũ khí đó được cường hóa ngay, dùng thời gian Star Power còn lại; không reset hay kéo dài Star Power. Cường hóa được áp và gỡ đúng một lần mỗi lần Powered, không cộng dồn khi refresh (R2.10, chốt tạm P18-B). Modifier của đòn (kể cả Powered) được chụp lúc tạo đòn: projectile, bóng nước, bàn tay, chuỗi giữ giá trị lúc tạo; riêng Water Zone cập nhật liên tục (WS06).
- Chưa chốt: B07, B29, B39, B54 (Powered W05), B55 (Powered W06).

## 14. Map `MAP`
- Mục đích: pillar 4 (R2).
- `MAP-1` Map top-down hữu hạn, có biên. Biên map là **Ink River** bao quanh toàn bộ map: một dải sông (bề rộng B53) nằm giữa vùng Hero đi được và mép map; quái đi được trong sông, Hero không vào được, kể cả khi dash; camera bám theo Hero và khi Hero sát biên thì thấy trọn dải sông (R3, R4). Map thiết kế tay không đặt vật cản trong sông. Mỗi map có các Spawn Puddle (`SPW-5`) và Boss Gate (`SPW-7`) đặt tay, số lượng và vị trí theo layout (P34). Vũng mực khi quái chết (Death Puddle) chỉ là VFX, không phải nguồn spawn. Mỗi map có hình dạng, kích thước, layout thiết kế thủ công, cố định: không sinh thủ tục (procedural), không đặt vật cản ngẫu nhiên giữa các lượt (ML05); điểm xuất phát cố định của player, Map ID ổn định, Boss Pool riêng, leaderboard riêng. Map cố định không có nghĩa thứ tự spawn cố định: quái, boss, pickup vẫn theo hệ thống hiện hành (`SPW`, `ITM`). Biên Ink River cố định suốt lượt: không thu hẹp theo thời gian, không mở rộng theo wave, không đổi khi boss xuất hiện, không có vùng thu hẹp (ML08).
- `MAP-2` Ràng buộc layout: không có chỗ an toàn tuyệt đối mà quái không tới được; khu chơi có đường đi hợp lý; hạn chế ngõ cụt gây chết không tránh được; đủ chỗ cho boss dùng skill và cho quái spawn, di chuyển; vật cản dễ nhận diện. Thêm (R13): Hero tới được mọi vùng gameplay chính; không có vùng chơi bị cô lập ngoài chủ đích; không có ngõ cụt do đặt collider; Normal, Heavy luôn có đường tới Hero; Decoration không tạo collision ngoài ý muốn. Kiểm tra điều hướng bằng vùng va chạm thật của vật cản, không bằng hình sprite.
- `MAP-5` Boss đánh ngay trong map, dùng khoảng trống tự nhiên giữa các cụm vật cản: không có đấu trường riêng, không khóa cửa, không dịch chuyển Hero, không dọn vật cản, không đổi biên map khi boss xuất hiện; spawn, điều hướng, skill boss, wave theo luật hiện hành (ML06). Khoảng trống cần cho boss: P31, P34.
- `MAP-6` Mỗi map có một điểm xuất phát Hero cố định: trong vùng chơi, không chồng vật cản, đủ chỗ di chuyển, có đường tới các vùng chính, theo luật an toàn spawn hiện hành; không thêm thời gian bất tử hay vùng cấm spawn mới (ML07). Khoảng cách với vật cản, vũng, cổng: P59.
- `MAP-3` Nhóm đối tượng trên map (R8). Mọi map dùng chung các nhóm và luật này; mỗi map chỉ khác môi trường và hình ảnh:

| Nhóm | Là gì | Cản di chuyển | Tác dụng gameplay |
| --- | --- | --- | --- |
| Ground | Nền map | Không | Không |
| Decoration | Vật trang trí | Không | Không; thuần hình ảnh |
| Ink Stain | Mực loang trên giấy | Không | Không; thuần hình ảnh, đi qua được |
| Obstacle | Vật cản gameplay | Có, theo `NAV-1`, `NAV-2` | Chặn Hero, Normal, Heavy; projectile theo `NAV-4` |
| Ink River | Dải biên map (`MAP-1`) | Hero không vào được; không ai ra khỏi map qua sông | Nguồn spawn quái (`SPW-5`); quái trồi lên trong sông rồi lên bờ (R4). Chi tiết di chuyển, va chạm: P56 |
| Spawn Puddle | Điểm sinh Common Enemy (`SPW-5`) | Không | Nguồn spawn |
| Boss Gate | Điểm sinh boss (`SPW-7`) | Không | Nguồn spawn boss |

  - Một asset thuộc nhóm nào do layout từng map quyết định, không suy ra từ hình ảnh (P57). Death Puddle (`MAP-1`) cũng chỉ là hình ảnh.
- `MAP-4` Phạm vi hiện tại không có cơ chế địa hình: không vùng làm chậm, không vùng gây sát thương, không phá vật cản (`NAV-1`). Có asset tương ứng không tự tạo ra cơ chế; thêm cơ chế địa hình phải qua GDD (R8).

| ID | Map | Theme | Layout | Vật cản | Mật độ thử | Lối chơi | Trạng thái |
| --- | --- | --- | --- | --- | --- | --- | --- |
| M01 | Jungle | Rừng rậm | Forest Islands (ML01): bán mở; cây, đá, vật cản gom thành cụm rải rác; nhiều đường vòng quanh cụm; không mê cung, không hành lang hẹp toàn map | Cây, đá, bụi cây, cụm vật cản (nhóm nào là Obstacle: P57) | B40 | Ưu tiên di chuyển, né tránh, kéo quái | Mở |
| M02 | Desert | Sa mạc | Scattered Ruins (ML02): mở; đá, xương rồng, tàn tích phân bố thưa; có landmark và vài cụm nhỏ; phần lớn diện tích để di chuyển, giao tranh; mật độ thấp hơn Jungle | Xương rồng, đá sa thạch, tàn tích (P57) | B40 | Ưu tiên giao tranh trực diện, đàn quái lớn | Mở |
| M03 | Dungeon | Hầm ngục | Nhiều phòng nối nhau | Tường, cột đá | B40 | Kiểm soát không gian, lối hẹp | Khóa "Sắp ra mắt" (D05); Future, không mở ở bản đầu (R7) |

- Kích thước pilot Jungle, Desert (ML03, Provisional): rộng = 4 × bề rộng viewport camera gameplay tham chiếu, cao = 4 × bề cao viewport đó, tại tỉ lệ màn hình mục tiêu. Chưa chốt orthographic size, kích thước theo unit (P34).
- Mật độ vật cản pilot (ML04, Provisional, B40): Jungle 10–20%, Desert 5–10%. Đo đề xuất: diện tích hợp nhất các vùng va chạm vật cản (không cộng trùng chỗ chồng nhau) chia diện tích vùng chơi trong biên; không tính Decoration không có collision, Ink Stain, bóng, phần tán cây hay sprite vượt ra ngoài collider, Ink River ngoài biên vùng chơi.
- Kích thước, hình dạng, mật độ, độ rộng lối đi còn chờ playtest (B40, P34). Khoảng cách giữa Obstacle, Spawn Puddle, Boss Gate và điểm xuất phát của Hero: P59. Dungeon (M03) vẫn là Future; không có phòng, cửa, bẫy, mê cung trong phạm vi hiện tại.

## 15. Vật cản và điều hướng `NAV`
- Mục đích: pillar 4 (R2).
- `NAV-1` Vật cản (Obstacle) không phá được. Player không đi xuyên vật cản, kể cả khi dash. Ground, Decoration, Ink Stain không cản ai (`MAP-3`).
- `NAV-2` Normal và Heavy không xuyên vật cản, tìm đường vòng; Phasing đi xuyên vật cản nhưng không vượt biên map (R7, R8). Quái spawn ở vị trí hợp lệ.
- `NAV-3` Hạn chế quái bị kẹt và chồng lên nhau bất hợp lý. Không yêu cầu mỗi quái tự tìm đường đầy đủ mỗi frame (cách làm ở TDD).
- `NAV-4` Projectile tương tác Obstacle tùy vũ khí theo ma trận `WPN-8` (R17); không tương tác Ground, Decoration, Ink Stain (`MAP-3`); Ink River không chặn vũ khí (R17). Vật phẩm có cơ chế hút được hút xuyên vật cản.
- Boss di chuyển và dùng skill trong địa hình, với vật cản: P31.

## 16. Item và nam châm `ITM`
- Mục đích: pillar 2, 3.
- `ITM-1` Mỗi địch chết rơi 1 sao; có xác suất rơi thêm 1 item hồi máu (B26).
- `ITM-2` Item hồi máu: chạm thì hồi lượng HP cố định (B27), theo `PLY-3`. Không bị nam châm hút.
- `ITM-3` Sao: vào tầm nam châm của player (stat Magnet Range, B28) thì bị hút về player, xuyên vật cản; chạm player thì được nhặt, bộ đếm sao tăng 1 sau hiệu ứng nhặt; đủ ngưỡng thì kích hoạt Star Power (`STP-1`). Sao không cho EXP.
- Item còn trên map bị xóa khi lượt kết thúc.
- Hình ảnh (R10, chỉ hình ảnh, chi tiết ở Art Direction): sao là S02 Star Sticker; item hồi máu là H03 Bandage. Star Sticker không phải Tome / Sticker nâng cấp (`TOM-5`); Bandage hồi máu ngay khi chạm theo `ITM-2`, không dùng thủ công, không hồi theo thời gian. Không có loại Pickup nào khác.
- Chưa chốt: B26–B28.

## 17. Run Statistics `RUN`
- Mục đích: dữ liệu cho Game Over và leaderboard; tách khỏi UI (R2).
- `RUN-1` Mỗi lượt ghi: tên người chơi, Map ID, wave đạt được, thời gian sống, tổng số kill, cấp player, Final Build, phiên bản game.
- `RUN-2` Thời gian sống chỉ tính lúc gameplay thực sự chạy; không tính Pause, popup lên cấp, Game Over, thời gian ở menu.
- `RUN-3` Final Build là ảnh chụp lúc lượt kết thúc: ID và cấp của Main Weapon, ID và cấp của Sub Weapon từng ô, ID và cấp của Tome từng ô. Không lưu lịch sử nâng cấp. Lưu thêm thuộc tính cuối của vũ khí: đề xuất, chưa bắt buộc.
- `RUN-4` Lượt bỏ giữa chừng (Pause → Main Menu) không tạo kết quả.

## 18. Leaderboard `LDB`
- Mục đích: pillar 5 (D10).
- `LDB-1` Khi player chết, kết quả lượt (`RUN-1`) tự động gửi đúng một lần (`FLW-3`). Lượt bỏ giữa chừng không gửi (`RUN-4`).
- `LDB-2` Thời gian sống theo `RUN-2`.
- `LDB-3` Mỗi lượt là một dòng; cho phép trùng tên; không cần tài khoản (D10).
- `LDB-4` Mỗi map một bảng. Thứ tự: wave cao hơn; bằng wave thì thời gian sống dài hơn; bằng cả hai thì kết quả gửi trước đứng trên (D11, R2). Kill, cấp, Final Build không tham gia xếp hạng.
- `LDB-5` Bảng hiển thị top 10 của map. Xem từ Main Menu và từ Game Over; Game Over hiện hạng của lượt vừa rồi nếu có. Màn chọn map có thể có lối xem leaderboard nếu hợp UI (không bắt buộc).
- `LDB-6` Gửi thất bại (mất mạng, server lỗi): Game Over báo lỗi và hiện Gửi lại; Gửi lại không tạo dòng trùng cho cùng một lượt; rời Game Over khi chưa gửi thành công thì bỏ kết quả (D13). Không có mạng vẫn chơi bình thường.
- `LDB-7` Server kiểm tra hợp lý cơ bản: tên, Map ID, wave so với thời gian sống, tần suất gửi, dữ liệu kết quả (D14, B31). Bị từ chối thì Game Over báo Rejected, không có Gửi lại.
- `LDB-8` Tên người chơi: 1–12 ký tự sau khi bỏ khoảng trắng đầu và cuối; cho phép chữ cái có dấu và chữ số; không lọc từ tự động (R2, chốt P12). Lưu tên nhập gần nhất trên máy.
- `LDB-9` Mỗi kết quả lưu phiên bản game. Reset, lưu trữ, tách bảng theo phiên bản: P35.
- Chưa chốt: P35, B31.

## 19. Flow một lượt `FLW`
- `FLW-1` Main Menu → màn Chọn map (nhập tên, chọn map, xem trước map, trạng thái khóa) → bắt đầu lượt. Map khóa không bắt đầu được (D05). Ô tên điền sẵn tên gần nhất (D12), tên theo `LDB-8`.
- `FLW-2` Tạm dừng: `Esc` khi đang chơi thì dừng gameplay, `Esc` lần nữa hoặc Resume thì chạy tiếp; từ Pause có thể mở Settings hoặc về Main Menu (bỏ lượt, `RUN-4`). `Esc` không có tác dụng ở popup lên cấp và Game Over. Đổi Quality trong Settings mở từ Pause thì gameplay chỉ chạy tiếp sau khi hình ảnh theo Quality mới đã sẵn sàng (D17). Trên trình duyệt: P15.
- `FLW-3` Player chết: gameplay dừng ngay khi HP về 0, không chờ animation thua chạy xong (R9); tạo ảnh chụp kết quả (`RUN-1`), hiện Game Over, gửi kết quả (`LDB-1`), hiện trạng thái gửi và hạng nếu có. Retry chơi lại đúng map đó, cùng tên; Main Menu về menu; xem Leaderboard.
- `FLW-4` Bắt đầu lượt mới (kể cả Retry): reset toàn bộ gameplay state: wave, spawn, cấp, EXP, sao, Star Power, HP, build, run statistics; xóa quái, item, projectile còn lại.

| Từ | Sự kiện | Sang | Hệ quả |
| --- | --- | --- | --- |
| Main Menu | Play | Chọn map | — |
| Main Menu | Leaderboard | Leaderboard | — |
| Main Menu | Settings | Settings | — |
| Chọn map | Back | Main Menu | — |
| Settings | Back | Màn đã mở Settings | D16 |
| Leaderboard | Back | Màn đã mở Leaderboard | Cùng quy tắc với Settings |
| Chọn map | Start (map mở, tên hợp lệ) | Đang chơi | `FLW-4` |
| Đang chơi | `Esc` | Pause | Gameplay dừng |
| Pause | `Esc` / Resume | Đang chơi | Gameplay chạy; nếu vừa đổi Quality thì chỉ chạy sau khi hình ảnh đã sẵn sàng theo Quality mới (D17) |
| Pause | Settings | Settings | Gameplay vẫn dừng (D16) |
| Pause | Main Menu | Main Menu | Bỏ lượt, không gửi (`RUN-4`) |
| Đang chơi | Lên cấp | Popup lên cấp | Gameplay dừng |
| Popup lên cấp | Chọn nâng cấp | Đang chơi (hoặc popup kế, `LVL-6`) | Áp nâng cấp |
| Đang chơi | HP = 0 | Game Over | Gameplay dừng, chụp kết quả, gửi (`LDB-1`) |
| Game Over | Gửi lỗi → Gửi lại | Game Over | Gửi lại cùng kết quả, không tạo dòng trùng (`LDB-6`) |
| Game Over | Leaderboard | Leaderboard | Kết quả chưa gửi xong vẫn giữ khi quay lại Game Over |
| Game Over | Retry | Đang chơi | `FLW-4`, cùng map, cùng tên; bỏ kết quả chưa gửi |
| Game Over | Main Menu | Main Menu | Bỏ kết quả chưa gửi |

## Economy
| Tài nguyên | Nguồn | Tiêu hao | Giới hạn | Mất khi chết hoặc thoát? |
| --- | --- | --- | --- | --- |
| EXP | Giết địch × EXP Modifier (`LVL-1`) | Lên cấp | Thanh EXP theo cấp (B24) | Mất, theo lượt |
| Sao | Rơi khi địch chết (`ITM-1`) | Không tiêu; mỗi B29 sao kích hoạt Star Power | Không | Mất, theo lượt |
| HP | Item hồi máu, HP Regen | Sát thương | HP tối đa (`PLY-3`) | Theo lượt |
| Lựa chọn nâng cấp | Mỗi lần lên cấp: 3 thẻ | Chọn 1 thẻ | Ô build (`BLD-1`) | Theo lượt |

Không có tiền tệ, shop, mở khóa vĩnh viễn, kho trang bị.

## Lưu trữ và thời gian offline
| Dữ liệu hoặc timer | Vĩnh viễn hay theo phiên | Chạy khi offline? | Ghi chú |
| --- | --- | --- | --- |
| Âm lượng Master, Music, SFX | Vĩnh viễn, trên máy người chơi | Không | D09 |
| Quality (Low / High) | Vĩnh viễn, trên máy người chơi | Không | D17; bổ sung cho D09 |
| Tên nhập gần nhất | Vĩnh viễn, trên máy người chơi | Không | D12 |
| Kết quả các lượt kèm Final Build | Vĩnh viễn, trên server, chung mọi người chơi | — | D10, `RUN-1` |
| Build, cấp, modifier, mọi thứ trong lượt | Theo lượt | Không | D09, `BLD-5` |

## UI chức năng
Layout, component, asset: `docs/UI-Design.md`. UI chỉ hiển thị dữ liệu gameplay và gửi hành động; không tự tính sát thương, nâng cấp, cấp, xếp hạng, Star Power. Hợp đồng dữ liệu: `docs/UI-Contract.md`.
- Main Menu: Play, Leaderboard, Settings (không Quit, D15).
- Chọn map: ô nhập tên (điền sẵn), danh sách map kèm xem trước và trạng thái khóa, Start, Back.
- Settings: âm lượng Master, Music, SFX; Quality Low / High (mặc định High, D17); Back. Quality chỉ đổi hình ảnh, không đổi luật gameplay.
- HUD: HP hiện tại / tối đa, EXP, cấp player, wave, thời gian sống, hồi chiêu dash, Main Weapon và cấp, 3 ô Sub Weapon, 3 ô Sticker (Tome), thanh sao (tiến độ tới Star Power), trạng thái và thời gian còn lại của Star Power, trạng thái boss (tên, HP, có thể nhiều boss). Con trỏ thay bằng tâm ngắm.
- Thanh máu trên đầu mỗi địch; boss có thanh máu riêng.
- Popup lên cấp: 3 thẻ; mỗi thẻ có tên vật phẩm, loại, cấp hiện tại → cấp mới, thuộc tính tăng, giá trị hiện tại → mới, mô tả, đánh dấu vật phẩm mới.
- Báo hiệu skill boss, báo boss xuất hiện / chết, cảnh báo cổng sắp có boss (Warning, `SPW-7`).
- Pause: Resume, Settings, Main Menu.
- Game Over (Run Summary): wave, thời gian sống, tổng kill, cấp, Final Build, hạng nếu có, trạng thái gửi (đang gửi / đã gửi / lỗi + Gửi lại / Rejected), Retry, Main Menu, xem Leaderboard.
- Leaderboard: chọn map, top 10 (hạng, tên, wave, thời gian sống), chi tiết Final Build của một dòng, hạng của lượt vừa rồi; trạng thái đang tải / rỗng / lỗi mạng.
- Minimap: đề xuất, không bắt buộc (F04).

## Art Direction (không phải luật gameplay)
Mục này chỉ giữ định hướng tổng thể. Đặc tả chi tiết (palette, typography, nhân vật, quái, boss, vũ khí, môi trường, VFX, tiêu chuẩn asset) thuộc `docs/Art-Direction.md`; con số và thông số art ở đó không mặc định là luật gameplay.

### Art Vision
Childlike Scribble Cartoon (R3): thế giới là tranh trẻ con vẽ bằng bút và sáp màu trên giấy, nét thật sự nguệch ngoạc, không phải vector sạch phủ texture. World: Scribble Ink World; Hero: Water Kid; UI: Scribble Splash UI. Không máu, không xác: quái chết mặc định bằng Melt Down + Ink Pop (bắn vài giọt mực, tan thành vết mực trên giấy rồi nhạt dần); bị hạ bởi vũ khí gôm tẩy (W02 Eraser, W05 Erasing Hand) thì Erase Away (bị xóa dần, có vụn tẩy, nét chà) (R11); Hero thua thì ngồi bệt, mắt xoáy, lấm lem mực, chóng mặt, Jetpack rỉ nước (R9). Hero là Water Kid mang Water Gun và Jetpack hai bình nước; ngoại hình chuẩn theo ảnh user đã duyệt (chi tiết ở Art Direction).

### Mood & Tone
Playful, silly, chaotic, energetic, comic-like. Không hướng tới kinh dị chân thực. Không dùng pixel art hay realistic làm hướng chính. Combat VFX theo hướng Playful Scribble Splash: chỉ nói mức sinh động của hiệu ứng, không thay phong cách scribble (R11).

### Visual Pillars
- ART-01 Hand-drawn Imperfection: nét vẽ không đều có chủ đích.
- ART-02 Paper & Ink: ngôn ngữ hình ảnh giấy, mực, tô màu thủ công.
- ART-03 Playful Shapes: hình khối đơn giản, ngộ nghĩnh, dễ nhận diện.
- ART-04 Expressive Combat: phản hồi chiến đấu kiểu truyện tranh.
- ART-05 Gameplay Readability: ưu tiên đọc được gameplay hơn trang trí.

### Visual Reference
- Art Assets Pack v1.0 (mang tên cũ JUST SURVIVE!) do user cung cấp là tham chiếu nét vẽ chính; chủ đề mực / nước theo R3.
- Art Atlas (`Just Survive Scribble Art Atlas(1).png`) là concept, không phải sprite sheet production, không phải nguồn xác định mechanic.
- Rifle trong Art Atlas đã bị thay bởi R2.10: Main Weapon (Water Gun) phóng to khi Star Power (`STP-2`).

### Constraints
- Hình ảnh độc lập với gameplay state và collider; logic không phụ thuộc kích thước texture, animation, VFX.
- VFX và animation không tự quyết định luật gameplay; gameplay chỉ cung cấp event để gắn (`docs/UI-Contract.md` mục 7).
- Cách chạy animation (Spine runtime hay baked Sprite), LOD, culling và Quality không đổi di chuyển, va chạm, sát thương, Warning, Emerging (R5). Chi tiết kỹ thuật ở TDD.
- Không suy ra mechanic từ concept art.
- Không đánh đổi khả năng đọc gameplay để thêm chi tiết hình ảnh.
- Game feel (R12, GF01 Bouncy & Punchy): Hero nhẹ, linh hoạt, có độ nảy; đòn đánh phản hồi dứt khoát; trong Childlike Scribble Cartoon và Playful Scribble Splash. Luật presentation, áp cho mọi feedback:
  - Điều khiển phản hồi tức thì theo luật hiện hành; không thêm tăng tốc / giảm tốc thật chỉ để tạo cảm giác. Anticipation, follow-through, bounce, quán tính chỉ là hình ảnh và không làm chậm hành động gameplay (GF02).
  - Camera rung chỉ cho sự kiện đủ mạnh, có giới hạn cường độ và cộng dồn; không rung theo từng viên đạn hay mỗi quái chết (GF03).
  - Hitstop chỉ giữ hoặc làm chậm phản ứng hình ảnh của đối tượng được chọn; không dừng mô phỏng, AI, va chạm, xử lý sát thương, hồi chiêu, đồng hồ wave, input; không đổi `Time.timeScale` cho hitstop thông thường (GF04, P62).
  - Quái chết theo hiệu ứng đã chốt (R11); không rung hay zoom camera cho mọi lần quái chết (GF05).
  - Dash có hai tia nước từ Jetpack, kéo giãn hình, nét tốc độ nguệch ngoạc, afterimage nhẹ; luật dash giữ nguyên (`PLY-1`, `PLY-2`) (GF06).
  - Feedback cộng dồn có giới hạn, ưu tiên sự kiện quan trọng; feedback trang trí không được che thông tin gameplay quan trọng (ví dụ HP, cảnh báo boss, Water Bubble) (GF07).
  - Squash & stretch, giật súng chỉ là hình ảnh: không đổi collider, không đẩy Hero lùi. Rung, zoom camera, biến dạng hình không đổi việc nhắm mục tiêu hay phát hiện trúng.
  - Thông số (biên độ, thời lượng, độ ưu tiên) thuộc Game-Feel-Spec / TDD, không ghi ở GDD.

### Related Specifications
| Tài liệu | Nội dung | Trạng thái |
| --- | --- | --- |
| `docs/Art-Direction.md` | Đặc tả hình ảnh đầy đủ và tiêu chuẩn production asset | Có (v1.0) |
| `docs/UI-Design.md` | Layout, component, interaction, animation, responsive của UI | Có (v1.1) |
| `docs/Asset-Manifest.md` | Danh sách asset dùng chung cho sinh asset và dựng UI | Có (v1.0) |
| `docs/UI-Contract.md` | Dữ liệu, event, action giữa Gameplay và UI | Có (v0.4) |

Một thông tin, một nguồn: luật (ví dụ Water Gun phóng to khi Star Power) ở GDD; phóng to bao nhiêu, nét vẽ ra sao ở Art Direction; HUD thể hiện Powered thế nào ở UI Design; UI nhận trạng thái bằng event nào ở UI Contract; code làm thế nào ở TDD.

## Pending
| ID | Mức | Hệ thống | Vấn đề | Phương án đang xét (chưa duyệt) | Chặn phần việc nào | Mở | Chốt |
| --- | --- | --- | --- | --- | --- | --- | --- |
| P01 | Cao | PLY | Đứng yên bấm `E` vẫn tính là dash: không di chuyển nhưng vẫn bất tử (`PLY-2`) và tốn hồi chiêu. Kết hợp Dash Cooldown Tome không giới hạn (P25) thành bất tử định kỳ tại chỗ | (a) Dash chỉ kích hoạt khi có input hướng; (b) đứng yên thì dash theo hướng ngắm; (c) chấp nhận | Triển khai `PLY-2` | 2026-12-04 | v2.1 (tạm, R2.09): (a) → `PLY-1` |
| P02 | Trung bình | PLY, TOM | Max HP tăng (T07) thì HP hiện tại có tăng theo không | (a) Giữ HP hiện tại; (b) cộng HP hiện tại thêm đúng phần tăng; (c) giữ tỉ lệ HP | Hoàn thiện T07 | 2026-12-04 | v2.1 (tạm, R2.09): (b) → `PLY-7` |
| P03 | Thấp | LVL | Full HP xuất hiện khi HP đầy; Damage và Max HP cộng không giới hạn | — | — | 2026-12-04 | v2.0: bỏ Full HP (`LVL-4`), không trần (`BLD-4`) |
| P04 | Trung bình | LVL | Một lần nhận EXP đủ cho nhiều cấp (boss thưởng lớn, EXP Tome) chỉ lên 1 cấp, EXP thừa vượt thanh | (a) Lên đủ số cấp, hiện popup lần lượt; (b) chặn EXP thừa ở mức đầy thanh cấp kế. **Provisional:** (a) | Triển khai `ENM-4`, T12 | 2026-12-04 | v2.1 (tạm, R2.09): (a), rút lại pool sau mỗi lựa chọn → `LVL-1`, `LVL-6` |
| P05 | Trung bình | SPW | Giới hạn quái tăng mãi, không có trần; Project Profile 50–300 entity | (a) Trần cố định theo B; (b) trần theo map. Không tự thêm trần chỉ để đạt FPS | Cân bằng wave muộn | 2026-12-04 | |
| P06 | Thấp | ITM | Sao chỉ dùng cho star power, không cho EXP | — | — | 2026-12-04 | v2.0: giữ (a), sao không cho EXP (`ITM-3`) |
| P07 | Thấp | SPW, MAP | Quái spawn theo mép camera nên có thể ở ngoài biên map hoặc trong vật cản | (a) Giữ ngoài biên nhưng phải đi vào được; (b) kẹp trong biên và bỏ ô vật cản. **Provisional:** (b) | Spawn hợp lệ (`NAV-2`) | 2026-12-04 | v2.3 (R3): thay bằng nguồn spawn Ink River / Spawn Puddle → `SPW-5`; chi tiết ở P45 |
| P08 | Blocker | CMB | "Còn chạm" cho `CMB-2` chưa định nghĩa: quái dừng ở khoảng B10, có thể không còn chồng collider với player | (a) Còn chạm = trong tầm đánh B10; (b) chồng collider, bỏ khoảng dừng | Triển khai `CMB-2` | 2026-12-04 | v2.1 (tạm, R2.09): (a) → `CMB-2` |
| P09 | Trung bình | SPW, BOS | Boss đợt trước chưa chết khi tới đợt boss kế; boss còn sống khi đợt boss hết thì `SPW-4` có khôi phục ngay không | (a) Đợt boss kéo dài tới khi boss chết; (b) đợt boss theo thời gian như wave, boss còn sống ở lại | Triển khai `SPW-3`, `SPW-4` | 2026-12-04 | v2.1 (tạm, R2.09): (b), boss ở lại cả khi đợt boss kế bắt đầu → `SPW-3`, `SPW-4` |
| P10 | Thấp | FLW | Nút Quit trên WebGL | — | — | 2026-12-04 | v1.1: (a) → D15 |
| P11 | Cao | LDB | Xem leaderboard ở đâu, lúc nào | — | — | 2026-12-04 | v2.0: Main Menu và Game Over, kèm hạng lượt vừa rồi → `LDB-5` |
| P12 | Cao | LDB | Quy tắc tên | — | — | 2026-12-04 | v2.0: (a) → `LDB-8` |
| P13 | Trung bình | LDB | Lượt bỏ giữa chừng có gửi không | — | — | 2026-12-04 | v2.0: (a) không gửi → `RUN-4` |
| P14 | Thấp | LDB | Thời gian sống có trừ lúc dừng; bằng nhau ai đứng trên | — | — | 2026-12-04 | v2.0: (a) → `RUN-2`, `LDB-4` |
| P15 | Trung bình | FLW | Trên trình duyệt, `Esc` dùng để thoát fullscreen và nhả con trỏ, có thể không tới được game | (a) Thêm phím `P` tạm dừng, giữ `Esc` khi trình duyệt cho phép; (b) tự tạm dừng khi tab mất focus | `FLW-2` trên WebGL | 2026-12-04 | |
| P16 | Cao | WPN | Danh sách thuộc tính nâng cấp hợp lệ của từng vũ khí (kể cả Main Weapon) | Provisional: Main = Damage, Attack Speed, Projectile Count, Projectile Speed, Knockback; Boomerang = Damage, Attack Speed, Projectile Count, Projectile Speed, Knockback, Travel Distance; Eraser (W02) = Damage, Attack Speed, Area, Projectile Count, Projectile Speed, Knockback; Water Zone (W03) = Damage, Tick Rate, Area, Knockback; Splash Chain (W04) = Damage, Attack Speed, Chain Count, Chain Range, Knockback (Knockback: P63). Erasing Hand (W05) = Damage, Attack Speed, Projectile Count (số tay), Targeting Range (R14, đã chốt); Water Balloon (W06) = Damage, Attack Speed, Projectile Count, Knockback, Area, Projectile Speed (R16, đã chốt) | Chốt `WPN-7` | 2026-12-04 | |
| P17 | Cao | WPN, NAV | Projectile từng vũ khí với vật cản: bị chặn, xuyên, hay nổ | Provisional: đạn Main Weapon và Eraser bị chặn (Eraser nổ tại chỗ); Splash Boomerang xuyên vật cản; Water Zone không bị ảnh hưởng. Erasing Hand bỏ qua vật cản (R14); Water Balloon bay vòng cung qua vật cản, sát thương nổ xuyên vật cản (R16). Ground, Decoration, Ink Stain không chặn projectile nào (`MAP-3`); projectile với Ink River: P56 | `WPN-8`, `NAV-4` | 2026-12-04 | v2.13 (R17, WR01, WR02, WR06): ma trận → `WPN-8` |
| P18 | Cao | STP | Star Power với Sub Weapon: dạng Powered riêng hay buff chung; hệ số sát thương, tốc đánh, số projectile, vùng; ngưỡng sao tăng dần; vũ khí nhận giữa lúc Powered; stacking | Provisional: buff chung cho mọi Sub Weapon (B39), vũ khí nhận giữa lúc Powered được buff ngay, ngưỡng sao cố định | Chốt `STP-4` | 2026-12-04 | v2.2 (tạm, R2.10): cường hóa riêng từng vũ khí, cấu hình theo vũ khí; vũ khí mới nhận ngay → `STP-2`, `STP-4`, `STP-5`. Ngưỡng sao giữ cố định (B29) |
| P19 | Trung bình | WPN | Cơ chế Lightning: cách đánh, số mục tiêu, chain, vùng | Provisional: đánh trúng ngay địch gần nhất, nhảy tới N địch kế cận | W04 | 2026-12-04 | v2.2 (tạm, R2.10) → W04 |
| P20 | Trung bình | WPN | Cơ chế Orbiting Blade: bán kính, tốc độ quay, nhịp sát thương, số lưỡi | Provisional: N lưỡi chia đều vòng tròn, sát thương mỗi địch theo nhịp | W05 | 2026-12-04 | v2.2 (tạm, R2.10) → W05. v2.5 (R6): bỏ, Water Blade bị thay bằng Erasing Hand → P47 |
| P21 | Trung bình | WPN | Cơ chế Bomb: chọn chỗ đặt, thời gian nổ chậm, cách nổ | Provisional: thả bom tại vị trí địch gần nhất, nổ sau fuse | W06 | 2026-12-04 | v2.2 (tạm, R2.10) → W06. v2.5 (R6): bỏ, Water Bomb bị thay bằng Water Balloon → P48 |
| P22 | Cao | PLY, WPN, TOM | Công thức tính stat cuối từ giá trị gốc, nâng cấp vũ khí, Tome, Star Power (thứ tự cộng / nhân) | Provisional: `(gốc + cộng thẳng) × (1 + tổng %)`, Star Power nhân sau cùng | Mọi stat | 2026-12-04 | v2.1 (tạm, R2.09): như Provisional; hệ số Star Power vẫn ở P18 → `STAT-1` |
| P23 | Cao | TOM, WPN | Ma trận tương thích Tome ↔ vũ khí | Provisional: theo danh sách thuộc tính của P16 (vũ khí có thuộc tính nào thì chịu Tome đó). Erasing Hand (R14, đã chốt): T01, T02, T03 (số tay), T05 (tăng Targeting Range) có; T04, T06 không. Water Balloon chưa có Provisional: P48 | `TOM-3` | 2026-12-04 | v2.11 (R15): bảng baseline `TOM-6` |
| P24 | Trung bình | TOM, WPN | Attack Speed tăng thì nhịp đánh tính thế nào; tăng không giới hạn thì nhịp tiến về 0 | Provisional: `nhịp = nhịp gốc / (1 + tổng %)` | T02 | 2026-12-04 | v2.1 (tạm, R2.09): như Provisional → `STAT-1` |
| P25 | Cao | TOM, PLY | Công thức Dash Cooldown không âm khi cấp không giới hạn. Mọi công thức tiệm cận 0 đều làm hồi chiêu ngắn hơn thời gian dash ở cấp cao → bất tử liên tục (`PLY-2`, exploit, xem P01) | Provisional: `hồi chiêu = gốc / (1 + mức × cấp)`; đề xuất user xét sàn bằng thời gian dash hoặc giảm bất tử | T10 | 2026-12-04 | v2.1 (tạm, R2.09): hồi chiêu bắt đầu sau khi dash kết thúc, `gốc / (1 + %)`, không sàn → `PLY-1`, `STAT-1`. Rủi ro bất tử gần liên tục ở cấp cao được chấp nhận, xem lại sau playtest |
| P26 | Trung bình | CMB, TOM | Knockback: lực gốc từng vũ khí, cách tính khi tăng, boss có chịu không, Water Zone (Aura) đẩy quái ra khỏi vùng có làm mất nhịp sát thương không | Provisional: `lực = gốc × (1 + tổng %)`, boss chịu 0 | `CMB-3`, T04 | 2026-12-04 | v2.2 (tạm, R2.10): boss chịu knockback giảm theo hệ số kháng (B42) → `CMB-3`; Aura với knockback vẫn theo dõi khi playtest. v2.13 (R17, WR03): Water Zone knockback có cooldown riêng trên từng địch → W03; cooldown thử B57 |
| P27 | Trung bình | WPN, TOM | Projectile Count: Tome cộng số nguyên hay %; nhiều viên xếp thế nào (tỏa quạt, nối tiếp) | Provisional: cộng số nguyên; Main Weapon tỏa quạt đều quanh hướng ngắm; Splash Boomerang / Eraser nhắm N địch gần nhất. Số tay của Erasing Hand là Projectile Count (R14); số bóng của Water Balloon là Projectile Count (R16) | T03, `WPN-5` | 2026-12-04 | v2.2 (tạm, R2.10): bắn lần lượt, cùng hướng → `WPN-9`; Tome cộng số nguyên (giữ Provisional). v2.13 (R17, WR04, WR08): cộng số nguyên → `TOM-7`; W01, W02 dồn vào một địch gần nhất → `WPN-6` |
| P28 | Trung bình | LVL | Trọng số và xác suất của Upgrade Pool, phân bố theo loại | Provisional: mọi thẻ hợp lệ cùng trọng số | `LVL-5` | 2026-12-04 | |
| P29 | Trung bình | ENM, SPW | Phân bố spawn 3 archetype theo map và theo wave: Heavy, Phasing xuất hiện từ wave nào, tỉ lệ từng archetype thay đổi theo wave và theo map ra sao | Provisional: mọi map cùng tỉ lệ; từ wave 5, 10% lượt spawn là Phasing (dựng trên Normal), phần còn lại Normal / Heavy 80 / 20 (B17, B41) | `ENM-5`, B17 | 2026-12-04 | Một phần v2.6 (R7): catalog chốt 3 archetype dùng chung mọi map (`ENM-5`); còn mở phân bố theo map và wave |
| P30 | Cao | BOS | Bộ skill chi tiết của từng boss catalog B01–B06 (B07–B09 Future): skill nào giữ, cơ chế từng skill, dạng skill nào dùng chung | Provisional: tới khi chốt, pool Jungle, Desert dùng boss prototype (`BOS-2`) để thử | `BOS-4` | 2026-12-04 | Một phần v2.6 (R7): danh sách boss, mỗi map 3 boss chốt (`BOS-4`); hướng skill là Proposed |
| P31 | Trung bình | BOS, NAV | Boss di chuyển và dùng skill trong địa hình: đi vòng hay xuyên vật cản; boss to có lọt lối hẹp không; Charge / Body Slam va vật cản; projectile, beam bị chặn không; Phantom King xuyên vật cản; skill cần chỗ trống (Burrow, Ground Smash) khi đứng giữa vật cản | Provisional (boss prototype): boss đi vòng như quái thường; dash dừng khi chạm vật cản; cây ném bị chặn. Boss catalog chưa có hướng thử | `BOS-1` trên map có vật cản | 2026-12-04 | |
| P32 | Trung bình | BOS, SPW | Tần suất boss, scaling boss, thưởng boss (giá trị) | Giữ baseline `SPW-3`, B15, B20 | Cân bằng boss | 2026-12-04 | |
| P33 | Trung bình | SPW | Wave scaling, đường cong độ khó, thành phần quái, tương quan sức mạnh player với quái | Giữ baseline v1.x tới khi playtest weapon/Tome | Cân bằng | 2026-12-04 | |
| P34 | Trung bình | MAP | Kích thước theo unit, layout cuối, tọa độ vật cản, mật độ vật cản, độ rộng lối đi tối thiểu, khoảng trống cho boss, số lượng và vị trí Spawn Puddle, Boss Gate của từng map; Dungeon có mở ở bản đầu không | Provisional: 4 × 4 viewport camera tham chiếu (ML03); mật độ theo `MAP` (ML04); Dungeon khóa | Map production | 2026-12-04 | v2.6 (R7): Dungeon là Future, không mở ở bản đầu; kích thước, layout Jungle, Desert vẫn mở |
| P35 | Thấp | LDB | Reset, lưu trữ, tách leaderboard theo phiên bản game khi đổi cân bằng | (a) Một bảng, lọc theo phiên bản khi cần; (b) bảng mới mỗi phiên bản lớn | — | 2026-12-04 | |
| P36 | Thấp | LVL | Pool không đủ 3 lựa chọn hợp lệ | Provisional: hiện số thẻ có được; không có thẻ nào thì bỏ qua popup | `LVL-2` | 2026-12-04 | |
| P37 | Trung bình | WPN | Tầm tìm mục tiêu của Sub Weapon (địch ngoài màn hình có bị nhắm không) | Provisional: chỉ nhắm địch trong tầm (B43), xấp xỉ khung camera | `WPN-6` | 2026-12-04 | v2.2 (tạm, R2.10): Targeting Range riêng mỗi vũ khí cần mục tiêu → `WPN-6`. v2.13 (R17, WR05): chỉ xét Targeting Range, không theo camera / LOD → `WPN-6` |
| P38 | Trung bình | STP | Projectile, bóng nước, bàn tay, đòn đánh đã tạo trước khi trạng thái Powered đổi: giữ giá trị lúc tạo hay đổi theo | Provisional: giữ giá trị lúc tạo; vũ khí tồn tại liên tục (Water Zone) đổi ngay | `STP-5` | 2026-12-04 | v2.11 (R15, WS06): snapshot lúc tạo đòn, Water Zone cập nhật liên tục → `STP-5` |
| P39 | Thấp | WPN | Lightning giảm sát thương qua mỗi lần truyền | Provisional: không giảm | W04 | 2026-12-04 | v2.11 (R15, WS04): không giảm → W04 |
| P40 | Thấp | WPN | Orbiting Blade: Attack Speed tác động gì (tốc độ quay, hồi chiêu trúng) | Provisional: Attack Speed rút ngắn Hit Cooldown; Rotation Speed là stat riêng | W05 | 2026-12-04 | v2.5 (R6): bỏ, Erasing Hand không xoay quanh player → P47 |
| P41 | Thấp | WPN | Bomb: xếp nhiều bom trong một lượt thả, khoảng cách giữa các lần nổ khi Powered | Provisional: bom thứ 2 trở đi đặt quanh vị trí player trên vòng bán kính 0,8 unit; nổ lại sau 0,25 s | W06 | 2026-12-04 | v2.5 (R6): bỏ, Water Balloon ném vào vị trí ngẫu nhiên → P48 |
| P42 | Trung bình | CMB, BOS | Knockback lên boss đang thực hiện skill (dash, ném cây; boss catalog: Charge, Burrow, beam...) | Provisional: boss đang dùng skill không bị đẩy | `CMB-3` | 2026-12-04 | |
| P43 | Trung bình | WPN | Main Weapon bắn lần lượt: hướng lấy lúc bắt đầu lượt hay theo chuột từng viên; chuỗi dài hơn Attack Interval thì sao | Provisional: snapshot hướng lúc bắt đầu lượt; Shot Interval thực = min(B47, Attack Interval / số viên) để chuỗi luôn xong trước lượt kế, không hàng đợi, không bỏ viên | `WPN-9` | 2026-12-04 | v2.11 (R15, WS07): như Provisional → `WPN-9` |
| P44 | Thấp | LDB | Tên có được chứa khoảng trắng ở giữa không (`LDB-8` chỉ nêu chữ cái có dấu, chữ số) | Provisional: cho phép khoảng trắng ở giữa | `LDB-8` | 2026-12-04 | |
| P45 | Trung bình | SPW, MAP | Chi tiết nguồn spawn `SPW-5`: chọn Ink River hay Spawn Puddle mỗi lần spawn thế nào; Spawn Puddle trong tầm camera có được spawn không; có báo hiệu (quái trồi lên) trước khi quái gây sát thương không; boss spawn từ đâu | Provisional: Ink River spawn ở đoạn sông ngoài camera gần player nhất như mép camera cũ; Spawn Puddle spawn cả trong camera, quái trồi lên trong một khoảng ngắn (không gây và không nhận sát thương khi đang trồi); tỉ lệ chọn nguồn là B mới; boss spawn từ Ink River | `SPW-5`, map prefab | 2026-12-04 | v2.4 (R4): thay bằng Hybrid Spawning → `SPW-5`, `SPW-6`, `SPW-7`; boss ra từ Boss Gate, không từ Ink River; quái đang trồi nhận sát thương |
| P46 | Trung bình | SPW, BOS, MAP | Boss Gate: chọn cổng nào cho boss nào; số boss của đợt nhiều hơn số cổng (B21 nhân đôi mỗi đợt); map chưa có cổng. Câu chữ D04 "spawn đủ số boss một lần" không còn đúng khi boss phải chờ cổng | Provisional: xáo ngẫu nhiên các cổng hợp lệ, mỗi boss một cổng khác nhau, không dựa vào khoảng cách; cổng đang có boss ở Warning / Emerging không nhận boss khác; boss dư chờ, cổng xong Emerging thì nhận boss kế; map chưa có cổng thì dùng vị trí Off-camera, vẫn đủ Warning → Emerging → Active; không có vị trí nào thì boss chờ lượt sau. Không bao giờ mất boss. D04 giữ nguyên câu chữ tới khi user chốt P46 | `SPW-7` | 2026-12-06 | |
| P47 | Cao | WPN, STP, TOM | Erasing Hand (W05, R6) còn thiếu: hai tay có được chọn cùng một mục tiêu không, nhất là khi số địch trong phạm vi ít hơn số tay; chọn lại mục tiêu vừa bị tẩy ở lượt trước không; bàn tay xuất hiện ở đâu, mất bao lâu từ lúc xuất hiện tới lúc gây sát thương; sát thương một lần hay theo nhịp trong lúc tẩy; có knockback không; thuộc tính nâng cấp ngoài số mục tiêu; cường hóa khi Powered; vật cản có chặn không; Tome nào tương thích | Chưa có hướng thử; không tự chốt | W05, `WPN-7`, `STP-4`, `TOM-3` | 2026-12-06 | v2.10 (R14): chốt toàn bộ cơ chế → W05, P16, P23, P27, `STP-4`; số liệu ở B54 (Provisional) |
| P48 | Cao | WPN, STP, TOM | Water Balloon (W06, R6) còn thiếu: nổ khi chạm đất hay sau thời gian bay / chờ; nhiều bóng một lượt rơi thế nào (trùng chỗ được không); có ném khi không có địch nào trong phạm vi không; sát thương đồng đều trong vùng nổ không; thuộc tính nâng cấp; cường hóa khi Powered; vật cản có chặn đường ném không; Tome nào tương thích | Chưa có hướng thử; không tự chốt | W06, `WPN-6`, `WPN-7`, `STP-4`, `TOM-3` | 2026-12-06 | v2.12 (R16): chốt theo WB01–WB12 → W06, `WPN-6`, P16, P17, `STP-4`, `TOM-6` |
| P49 | Cao | BOS | Skill boss catalog: chọn mục tiêu (vị trí Hero lúc nào, có dự đoán không), telegraph, wind-up, active, recovery, cooldown; cách boss chọn skill kế tiếp | Chưa có hướng thử (boss prototype: chu kỳ B12, không lặp lượt vừa chọn) | `BOS-3`, P30 | 2026-12-06 | |
| P50 | Trung bình | BOS | Boss có đổi pha theo HP không; cách di chuyển của từng boss (đuổi, đứng yên, giữ khoảng cách, đào đất) | Chưa có hướng thử | P30 | 2026-12-06 | |
| P51 | Trung bình | BOS, SPW | Thứ tự xuất hiện và cách chọn boss trong pool 3 boss (`BOS-1` hiện ghi ngẫu nhiên theo R2); số boss đồng thời (B21 đang nhân đôi mỗi đợt: 1, 2, 4...); có cho trùng boss trong một đợt không | Giữ `BOS-1` ngẫu nhiên và B21 tới khi user chốt | `BOS-1`, `SPW-3`, P46 | 2026-12-06 | |
| P52 | Trung bình | BOS, SPW, LVL | Skill triệu hồi (Summon Normal / Heavy / Phasing): giới hạn số quái triệu hồi, có tính vào giới hạn quái `SPW-2` không, có cho EXP, sao, item như quái thường không | Chưa có hướng thử | P30, `SPW-2`, `ENM-4` | 2026-12-06 | |
| P53 | Trung bình | BOS, CMB | Burrow (Sand Worm): lúc dưới đất có bất tử, có bị nhắm, có va chạm không | Chưa có hướng thử | B06 Sand Worm | 2026-12-06 | |
| P54 | Trung bình | BOS, PLY | Skill boss với dash và bất tử khi dash (`PLY-2`, D07): mọi skill đều bị né bằng dash, hay có skill bỏ qua bất tử (vùng mực tồn tại, beam kéo dài) | Giữ `PLY-2`: bất tử khi dash với mọi sát thương, tới khi user chốt | `PLY-2`, P30 | 2026-12-06 | |
| P55 | Thấp | BOS, tài liệu | Boss ID B01–B09 trùng dạng với ID Balancing B01–B55 trong GDD; boss prototype trong code cũng đang dùng ID `B01` (trùng Mushroom King) | Chưa đổi; tài liệu ghi rõ "Boss ID" khi nói tới boss. Hướng xét: đổi ID code của boss prototype (ví dụ `BOSS_PROTO`), hoặc thêm tiền tố cho Boss ID khi user duyệt | `BOS-4`, code `BossCatalog` | 2026-12-06 | 2026-12-08: user duyệt đổi ID code của boss prototype thành `BOSS_PROTO`; Boss ID catalog B01–B09 giữ nguyên |
| P56 | Trung bình | MAP, NAV, SPW | Ink River: quái có được đi dọc trong sông hay chỉ trồi lên rồi lên bờ; Phasing có được đi trong sông không; Hero dash sát mép sông thì dừng thế nào; boss có vào sông không. Đã chốt: Hero không vào sông, không ai ra khỏi map qua sông, quái spawn trong sông rồi lên bờ (`MAP-1`, R4, R8) | Hiện code: sông là vùng quái đi được như đất, Hero bị kẹp ngoài sông; projectile không có quy tắc riêng. Chưa duyệt | `MAP-1`, `MAP-3`, `NAV-4` | 2026-12-06 | v2.13 (R17, WR06): phần vũ khí đã chốt (Ink River không chặn vũ khí, `WPN-8`); các phần khác còn mở |
| P57 | Trung bình | MAP | Asset nào là Obstacle, asset nào là Decoration trên từng map (cây, bụi cây, đá, cụm cây ở Jungle; xương rồng, đá sa thạch, tàn tích ở Desert) | Chưa có hướng thử; vật cản placeholder hiện tại đều là Obstacle | `MAP-3`, map production | 2026-12-06 | |
| P58 | Trung bình | MAP, NAV | Vùng va chạm của Obstacle cao (cây, cột): chỉ phần gốc hay cả hình chiếu; Hero, quái có đi "sau" tán cây được không | Chưa có hướng thử | `NAV-1`, map production | 2026-12-06 | |
| P59 | Trung bình | MAP, SPW | Khoảng cách tối thiểu giữa Obstacle, Spawn Puddle, Boss Gate và điểm xuất phát của Hero khi đặt layout (khác khoảng cách lúc spawn B49) | Hiện code placeholder chừa bán kính 4 unit quanh điểm xuất phát, không có vật cản trong sông; cổng phải ở ô tự do, tới được. Chưa duyệt | `MAP-2`, `SPW-5`, `SPW-7` | 2026-12-06 | |
| P60 | Thấp | CMB, VFX | Nhiều đòn từ nhiều vũ khí trúng cùng lúc làm địch chết: vũ khí nào là "kết liễu" để chọn hiệu ứng chết (Erase Away hay mặc định) | Chưa có hướng thử. Hiện code: đòn được xử lý trước làm HP về 0 gây chết, các đòn sau bị bỏ qua (`CMB`, chết một lần); thứ tự xử lý trong cùng frame không được quy định. Từ 2026-12-08 mỗi đòn mang vũ khí gây ra và `k_EnemyDied` báo vũ khí của đòn được tính (UI-Contract mục 7); luật chọn vẫn chờ P60 | Hiệu ứng chết theo vũ khí (R11) | 2026-12-08 | |
| P61 | Thấp | BOS, VFX | Boss chết dùng chung hiệu ứng Melt Down + Ink Pop / Erase Away như quái thường hay có hiệu ứng riêng | Chưa có hướng thử | Hiệu ứng chết boss | 2026-12-08 | |
| P62 | Thấp | VFX, FLW | Có sự kiện nào được phép dừng toàn bộ gameplay ngắn (hitstop toàn cục) không, ví dụ boss chết, Star Power bắt đầu; GF04 chỉ nói không dừng mặc định | Chưa có hướng thử; hiện không có hitstop toàn cục | GF04 (R12) | 2026-12-08 | |
| P63 | Thấp | WPN, TOM | W04 Splash Chain có thuộc tính nâng cấp Knockback (P16 Provisional, code) nhưng baseline `TOM-6` ghi T04 Knockback Sticker không áp lên W04. Giữ thuộc tính Knockback trong Upgrade Pool của W04 hay bỏ | Chưa có hướng thử; code giữ thuộc tính, Sticker T04 không áp theo baseline | P16, `TOM-6` | 2026-12-08 | |
| P64 | Thấp | WPN | W01 Splash Boomerang ở lượt về gặp vật cản: xuyên qua, dội lại hay biến mất; dội ngược ở lượt đi có tính là đã hết quãng bay không | Code giữ như trước: lượt về xuyên vật cản; dội ở lượt đi thì về ngay, quãng bay còn lại bỏ | `WPN-8`, W01 | 2026-12-09 | 2026-12-09 (R18): lượt về đập vật cản thì bật lại rồi biến mất; dội ở lượt đi bỏ quãng bay còn lại → `WPN-8` |

## Balancing
Giá trị thử nằm trong data (prefab, ScriptableObject); xem `docs/TDD.md` mục 5. GDD chỉ giữ tên tham số.

| ID | Hệ thống | Tham số hoặc công thức | Đơn vị | Đổi hành vi hay data model? | Cách kiểm chứng (metric) |
| --- | --- | --- | --- | --- | --- |
| B01 | PLY | Movement Speed gốc | unit/s | Không | Cảm giác điều khiển |
| B02 | PLY | Tốc độ cộng thêm khi dash | unit/s | Không | Quãng dash đủ thoát vòng vây |
| B03 | PLY | Thời gian dash (cũng là thời gian bất tử) | s | Không | Như B02 |
| B04 | PLY | Dash Cooldown gốc | s | Không | Số lần dash mỗi phút |
| B05 | PLY | Max HP gốc | HP | Không | Wave trung bình khi chết |
| B06 | WPN | Tốc độ và thời gian sống của đạn Main Weapon | unit/s, s | Không | Tầm bắn hiệu quả |
| B07 | STP | Thời gian Star Power | s | Không | Tỉ lệ thời gian Powered |
| B08 | WPN | Sát thương, nhịp bắn của Pistol | HP, s/phát | Không | Số phát để hạ từng loại địch |
| B09 | CMB | Nhịp sát thương chạm | s | Không | HP mất mỗi giây khi bị bao vây |
| B10 | ENM | Tầm đánh của quái (cũng là khoảng dừng; `CMB-2`) | unit | Không | — |
| B11 | ENM | HP, tốc độ, khoảng sát thương chạm của từng archetype (Normal, Heavy, Phasing) và boss prototype; ràng buộc R7: Heavy HP > Normal, tốc độ chậm hơn Normal một chút; Phasing tốc độ = Normal | HP, unit/s, HP | Không | Thời gian hạ |
| B12 | BOS | Chu kỳ chọn skill của boss prototype | s | Không | — |
| B13 | BOS | Boss prototype: số cây, khoảng cách hai cây, sát thương, tốc độ cây, thời gian báo hiệu | cái, s, HP, unit/s, s | Không | Tỉ lệ né được |
| B14 | BOS | Boss prototype: tốc độ, thời gian lao, hồi chiêu dash | unit/s, s, s | Không | Tỉ lệ né được |
| B15 | BOS, LVL | EXP và vật phẩm rơi khi giết boss | EXP, item | Không | Số cấp nhận từ một đợt boss |
| B16 | SPW | Độ dài một wave | s | Không | — |
| B17 | SPW | Tỉ lệ 3 archetype khi spawn, có thể theo map và wave (P29) | % | Không | — |
| B18 | SPW | Nhịp spawn ban đầu, mức giảm mỗi wave, ngưỡng giảm nhanh, mức sàn | s | Không | Wave bắt đầu quá tải |
| B19 | SPW | Giới hạn quái ban đầu, thời gian chờ và mức tăng khi đầy | con, s | Không | Số entity đỉnh |
| B20 | SPW | Số wave giữa hai đợt boss | wave | Không | — |
| B21 | SPW | Số boss mỗi đợt và cách tăng | con | Không | Đợt boss thứ 3 còn vượt được không |
| B22 | SPW | Mức giảm giới hạn quái và nhịp spawn trong đợt boss | hệ số, s | Không | — |
| B23 | LVL | EXP khi giết từng loại quái | EXP | Không | Thời gian giữa hai lần lên cấp |
| B24 | LVL | EXP cần cho cấp 2, hệ số tăng mỗi cấp | EXP, hệ số | Không | Như B23 |
| B25 | LVL | (đã bỏ v2.0 cùng `LVL-3`; thay bằng B33, B34) | — | — | — |
| B26 | ITM | Xác suất rơi item hồi máu | % | Không | Số item hồi máu mỗi lượt |
| B27 | ITM | Lượng HP hồi của item | HP | Không | — |
| B28 | ITM, PLY | Magnet Range gốc, tốc độ hút | unit, unit/s | Không | — |
| B29 | STP | Số sao để kích hoạt Star Power (cố định mỗi lần) | sao | Không | Số lần Star Power mỗi lượt |
| B30 | LDB | (đã chốt v2.0: 12 ký tự, xem Số đã chốt) | — | — | — |
| B31 | LDB | Giới hạn tần suất gửi; dung sai wave theo thời gian sống | lần/phút, wave | Không | Số dòng bị từ chối nhầm |
| B32 | PLY | HP Regen gốc | HP/s | Không | — |
| B33 | WPN | Mức tăng mỗi thuộc tính khi nâng cấp, theo từng vũ khí | theo thuộc tính | Không | Tỉ lệ chọn từng vũ khí |
| B34 | TOM | Mức tăng mỗi cấp của T01–T12 (ví dụ R2: +10%/cấp, HP Regen +10 HP/s/cấp, không phải số chốt) | %, HP/s | Không | Tỉ lệ chọn từng Tome |
| B35 | WPN | Boomerang gốc: sát thương, nhịp, số boomerang, tốc độ, knockback, quãng bay | HP, s, cái, unit/s, lực, unit | Không | DPS so với Main Weapon |
| B36 | WPN | Eraser (W02, trong code: Fireball) gốc: sát thương, nhịp, bán kính nổ, số quả, tốc độ, knockback | HP, s, unit, cái, unit/s, lực | Không | Như B35 |
| B37 | WPN | Water Zone (W03, trong code: Magic Aura) gốc: sát thương, nhịp sát thương, bán kính, knockback | HP, s, unit, lực | Không | Như B35 |
| B38 | WPN | (đã thay bằng B44–B46) | — | — | — |
| B39 | STP | Hệ số Powered của từng vũ khí theo hướng `STP-4` (WS05; thử: Damage +50% cho mọi vũ khí, kèm thuộc tính thứ hai như code) và tỉ lệ phóng to hình Water Gun | hệ số, cộng thẳng | Không | DPS khi Powered |
| B40 | MAP | Kích thước, mật độ vật cản, độ rộng lối đi tối thiểu từng map (pilot mật độ: Jungle 10–20%, Desert 5–10% theo ML04, cách đo ở `MAP`; Dungeon 20–35% thử; lối đi chưa có số) | unit, %, unit | Không | Tỉ lệ kẹt, cảm giác không gian |
| B41 | ENM | Thông số (HP, sát thương) và wave xuất hiện của Phasing; tốc độ = Normal (R7) | HP, unit/s, wave | Không | — |
| B42 | CMB | Hệ số kháng knockback từng loại quái, boss (`Final = Raw × (1 − kháng)`) | 0–1 | Không | Boss có bị đẩy khỏi vị trí skill không |
| B43 | WPN | Targeting Range của Splash Boomerang, Eraser, Splash Chain (riêng từng vũ khí); phạm vi của Erasing Hand, Water Balloon ở B54, B55 | unit | Không | — |
| B44 | WPN | Lightning gốc: sát thương, nhịp, Chain Count, Chain Range | HP, s, lần, unit | Không | Số địch trúng mỗi chuỗi |
| B45 | WPN | (đã bỏ v2.5 cùng Water Blade; thay bằng B54) | — | — | — |
| B46 | WPN | (đã bỏ v2.5 cùng Water Bomb; thay bằng B55) | — | — | — |
| B47 | WPN | Shot Interval của Main Weapon (giữa hai viên trong một lượt) | s | Không | — |
| B48 | SPW | Tỉ lệ nguồn spawn Off-camera / Ink River / Spawn Puddle (thử: 30 / 35 / 35) | % | Không | Tỉ lệ nguồn đo được khi playtest; cảm giác bị quây |
| B49 | SPW | Khoảng cách tối đa từ Hero tới điểm spawn River / Puddle; lề nới khung camera cho Puddle; khoảng cách tối thiểu tới Puddle (thử: 9 / 2 / 3) | unit | Không | Số lần bị đánh ngay sau khi quái trồi |
| B50 | SPW | Tốc độ quái khi bò từ sông lên bờ (thử: bằng tốc độ của loại quái) | unit/s | Không | Thời gian từ lúc trồi tới lúc chạm Hero |
| B51 | SPW | Thời gian Emerging của quái thường (thử: 0,5) | s | Không | Người chơi kịp phản ứng với quái trồi gần |
| B52 | SPW, BOS | Thời gian Warning và Emerging của boss (thử: 2 / 1) | s | Không | Người chơi kịp nhận ra cổng sắp có boss |
| B53 | MAP | Bề rộng dải Ink River (thử: 2,5) | unit | Không | Quái trong sông nhìn thấy và bắn được |
| B54 | WPN | Erasing Hand (W05) gốc (thử, R14): Damage 25, Attack Interval 2 s, Targeting Range 4 unit, Wind-up 0,2 s, số tay 1; Powered thêm 2 tay, Damage × 1,5 (đề xuất thử, chưa phải balancing) | HP, s, unit, s, tay | Có (cơ chế mới) | DPS so với Main Weapon; số địch bị tẩy mỗi phút |
| B55 | WPN | Water Balloon (W06) gốc (thử, R16): Damage 30, nhịp 3 s, Explosion Radius 1,5 unit, Targeting Range 5 unit, thời gian bay 0,8 s ở Projectile Speed gốc, 1 bóng; Powered Damage ×1,5 và Radius ×1,5 (đề xuất thử). Lực knockback chưa chốt (code tạm dùng 3); mức tăng mỗi lần nâng cấp theo B33 | s, unit, unit, HP, cái, lực | Có | Tỉ lệ bóng trúng ít nhất một địch |
| B56 | BOS | Chỉ số từng boss catalog (Boss ID B01–B09): HP, tốc độ, sát thương chạm, kháng knockback; thông số từng skill sau khi chốt P30, P49. Chưa có giá trị thử | HP, unit/s, HP, 0–1 | Có (boss mới, chưa có code) | Thời gian hạ boss; tỉ lệ né được |
| B57 | WPN | Cooldown knockback của Water Zone (W03) trên từng địch (thử 0,5 s; không theo Attack Speed, R17) | s | Có | Quái có bị khóa trong vùng không |
| B58 | WPN | Ngưỡng độ dày vật cản chặn tầm nhìn của W04 Splash Chain: tổng chiều dài đoạn thẳng (từ điểm đánh tới mục tiêu) nằm trong vật cản (thử: 1 unit, bằng một ô lưới; dày hơn thì chặn) | unit | Có | Chuỗi có bị đứt quá nhiều trên map nhiều vật cản không |

### Số đã chốt
| Tham số | Giá trị | Từ phiên bản |
| --- | --- | --- |
| Số dòng hiển thị mỗi bảng leaderboard | 10 | v1.0 |
| Số ô Main Weapon / Sub Weapon / Tome | 1 / 3 / 3 | v2.0 |
| Số thẻ mỗi lần lên cấp | 3 | v2.0 |
| Số loại Tome | 12 (T01–T12) | v2.0 |
| Độ dài tên người chơi | 1–12 ký tự sau trim | v2.0 |

## Giả thuyết
| ID | Giả thuyết | Tiêu chí thành công | Cách kiểm chứng |
| --- | --- | --- | --- |
| H01 | Power fantasy: người chơi thấy rõ mình mạnh lên trong lượt | Thời gian hạ một quái thường giảm rõ giữa phút 1 và phút 8; playtester tự nhận ra | Playtest, log DPS theo phút |
| H02 | Build variety: không có một tổ hợp áp đảo | Không vũ khí nào được chọn ở > 70% số lần có thể chọn | Thống kê Final Build trên leaderboard |

## Future
| ID | Nội dung | Điều kiện xem lại |
| --- | --- | --- |
| F01 | (đã chuyển: Dungeon là M03, Future theo R7) | — |
| F02 | Quái thường Runner, Ranged, Explosive, Summoner, Splitter, Support, Charger | Không thuộc phạm vi hiện tại (R7); chỉ xem lại khi user mở rộng Common Enemy |
| F03 | (đã thay v2.6: concept Brute, Summoner, Phantom, Destroyer → boss catalog `BOS-4`) | — |
| F04 | Minimap (biên map, vị trí player, boss) | Khi UI cần; không mở rộng gameplay chỉ để phục vụ mockup |

## Thuật ngữ
| Thuật ngữ | Nghĩa trong game | Tên hiển thị (nếu khác) |
| --- | --- | --- |
| Wave | Mốc thời gian của lượt, tăng đều; độ khó tăng theo wave | Wave |
| Đợt boss | Wave chia hết cho B20 | — |
| Boss | Địch lớn có bộ skill riêng; catalog B01–B09 (`BOS-4`); boss prototype ném cây và dash (trong code: MiniBoss) chỉ để thử | Tên theo `BOS-4` |
| Archetype | Chức năng của quái thường: Normal, Heavy, Phasing (`ENM-5`); ngoại hình đổi theo map (`ENM-7`) | Normal / Heavy / Phasing |
| Build | Main Weapon + tối đa 3 Sub Weapon + tối đa 3 Tome của một lượt | Build |
| Main Weapon | Vũ khí tự ngắm, tự bắn; luôn là Water Gun (trong code: Pistol), khi Powered phóng to và mạnh hơn | Main Weapon |
| Sub Weapon | Vũ khí tự đánh trong 3 ô phụ | Weapon |
| Tome | Nâng cấp thuộc tính dùng chung, một thuộc tính mỗi Tome | Sticker |
| Upgrade Pool | Tập thẻ hợp lệ để rút khi lên cấp | — |
| Star Power / Powered | Trạng thái cường hóa tạm thời, mỗi vũ khí một cách riêng, khi đủ sao | Star Power |
| Lượt chơi (run) | Từ lúc bắt đầu trên một map tới Game Over hoặc về menu | Run |
| Kết quả lượt | Dữ liệu `RUN-1` của một lượt | Run Result |
| Final Build | Ảnh chụp build lúc lượt kết thúc (`RUN-3`) | Final Build |
| Vật cản | Vật thể không phá được, chặn Hero, Normal, Heavy; Phasing xuyên qua (`MAP-3`, `NAV-2`) | Obstacle |
| Ground | Nền map, không có tác dụng gameplay (`MAP-3`) | — |
| Decoration | Vật trang trí thuần hình ảnh, không cản (`MAP-3`) | — |
| Ink Stain | Mực loang trên giấy, thuần hình ảnh, đi qua được (`MAP-3`) | — |
| Leaderboard | Bảng xếp hạng online theo map, chung mọi người chơi | Leaderboard (nút: Scores, xem `docs/UI-Design.md` U06) |
| Ink River | Dải mực bao quanh map, là biên map; quái đi được, player không vào được; nguồn spawn quái (`MAP-1`, `SPW-5`) | Ink River |
| Spawn Puddle | Vũng mực đặt sẵn trong map, nguồn spawn quái (`SPW-5`) | — |
| Off-camera spawn | Nguồn spawn ngoài khung camera, không có Emerging (`SPW-5`) | — |
| Emerging | Khoảng quái hoặc boss trồi lên: đứng yên, nhận nhưng không gây sát thương (`SPW-6`, `SPW-7`) | — |
| Boss Gate | Điểm đặt tay trong map, nơi boss xuất hiện qua Warning → Emerging → Active (`SPW-7`) | — |
| Death Puddle | Vết mực khi quái chết, nhạt dần rồi biến mất; chỉ là VFX: không gây sát thương, không cản đường, không sinh quái; không phải Spawn Puddle hay Ink River (R11) | — |
| Quality | Mức hình ảnh Low / High trong Settings (D17) | Quality |
| Hero | Nhân vật người chơi điều khiển (player) | Water Kid |
| Quái mực | Địch thường, thuộc một trong 3 archetype (trong code và v1.x: zombie) | Ink Monster; tên theo map ở `ENM-7` |
| Tên vũ khí (R3, R6) | Tên trong code → tên hiển thị: Pistol → Water Gun; W01 Boomerang → Splash Boomerang; W02 Fireball → Eraser; W03 Magic Aura → Water Zone; W04 Lightning → Splash Chain; W05 Orbiting Blade → Erasing Hand (cơ chế R14); W06 Bomb → Water Balloon (cơ chế R16). Tên hiển thị v2.3–v2.4 đã thay: Water Orb, Bubble Aura, Water Blade, Water Bomb | Như cột trái |
| Sticker | Tên hiển thị của Tome; tên và hình từng Sticker chưa chốt (`TOM-5`) | Sticker |
| Sao (pickup) | Vật phẩm rơi khi địch chết, đếm để kích hoạt Star Power (`ITM-3`); hình S02 Star Sticker, không phải Tome / Sticker (R10) | — |
| Item hồi máu | Vật phẩm hồi HP cố định khi chạm (`ITM-2`); hình H03 Bandage (R10) | — |

## Changelog
| Phiên bản | Ngày | Thay đổi | Luật cũ → luật mới | Nguồn |
| --- | --- | --- | --- | --- |
| v2.14 Draft | 2026-12-09 | Sửa ma trận `WPN-8` (R18): W01 dội ngược khi đập vật cản ở lượt đi; W04 bị tường dày chặn tầm nhìn; thêm và đóng P64 (lượt về đập tường thì biến mất), thêm B58 | W01 xuyên vật cản → dội ngược; W04 không bị chặn → bị tường dày chặn | R18 |
| v2.13 Draft | 2026-12-08 | Weapon Final Rules (R17, WR01–WR08): `WPN-6` targeting chỉ theo phạm vi, W01 / W02 dồn vào một địch; `WPN-8` thành ma trận vật cản / Ink River; W01–W04 cập nhật; thêm `TOM-7`, B57; đóng P17, P27, P37; ghi chú P26, P56 (phần vũ khí); P16 thêm W04 | W01 / W02 nhắm N địch gần nhất (Provisional P27) → dồn vào một địch; vật cản theo từng vũ khí (P17 Provisional) → ma trận chốt; Water Zone knockback mỗi nhịp → có cooldown riêng | R17 |
| v2.12 Draft | 2026-12-08 | W06 Water Balloon (R16, WB01–WB12, WS08): viết lại W06, `WPN-6`; P16, P17, P27 thêm W06; `STP-4` Giant Balloon; đóng P48; B55 có giá trị thử | Water Balloon ném ngẫu nhiên trong phạm vi (R6) → ném vào cụm quái đông nhất; cơ chế chờ P48 → chốt | R16 |
| v2.11 Draft | 2026-12-08 | Weapon Interaction (R15, WS01–WS07; WS08 ghi cùng W06): thêm `TOM-6` bảng Sticker × Weapon; W03, W04 thêm luật Sticker; bảng `STP-4` theo WS05; `STP-5` snapshot; đóng P23, P38, P39, P43; thêm P63 | Tương thích suy từ thuộc tính (P23 Provisional) → bảng baseline; Powered một thuộc tính mỗi vũ khí → Damage + một thuộc tính; Splash Chain giảm sát thương (chưa chốt) → không giảm | R15 |
| v2.10 Draft | 2026-12-08 | Chốt P47 (R14): W05 Erasing Hand đầy đủ cơ chế; sửa `WPN-6`, bảng `STP-4`, P16, P23, P27; B54 có giá trị thử; Readiness W05 lên Ready for TDD | Erasing Hand chỉ có hướng chung, nhiều câu hỏi mở → mục tiêu không trùng, tay bám mục tiêu, sát thương một lần lúc impact, không knockback; Powered chưa chốt → Super Erasing Hand | R14 |
| v2.9 Draft | 2026-12-08 | Map Layout (R13, ML01–ML08): bố cục Jungle Forest Islands, Desert Scattered Ruins; `MAP-1` map thủ công cố định, biên cố định; `MAP-2` thêm ràng buộc điều hướng; thêm `MAP-5` boss đánh trong map, `MAP-6` điểm xuất phát Hero; kích thước pilot 4 × 4 viewport, cách đo mật độ; mở rộng P34, B40 | Bố cục chỉ mô tả chung → Forest Islands, Scattered Ruins; "khoảng 4 × 4 khung camera" → định nghĩa theo viewport tham chiếu; mật độ chưa có cách đo → diện tích hợp nhất vùng va chạm / vùng chơi | R13 |
| v2.8 Draft | 2026-12-08 | Hero Design (R9): `PLY-2` thêm Water Bubble hiện đúng lúc bất tử, dash dùng Jetpack nước; `FLW-3` gameplay dừng ngay khi chết, không chờ animation; non-goal không có hệ thống trang bị; Art Vision tư thế thua đầy đủ | Bất tử không có chỉ báo → Water Bubble; thua: sặc mực, ngồi bệt, chóng mặt → thêm mắt xoáy, Jetpack rỉ nước | R9 |
| v2.7 Draft | 2026-12-06 | Map Environment (R8): thêm `MAP-3` nhóm đối tượng map, `MAP-4` không có cơ chế địa hình; sửa `NAV-1`, `NAV-2`, `NAV-4`, bảng Map (Jungle, Desert, Dungeon); mở rộng P17, P31, P34, B40; thêm P56–P59; thuật ngữ | Đối tượng map chỉ có vật cản / sông / vũng / cổng → thêm Ground, Decoration, Ink Stain không cản, không tác dụng; Phasing xuyên vật cản (không nói về biên) → không vượt biên map; Desert "xương" → xương rồng, đá sa thạch | R8 |
| v2.6 Draft | 2026-12-06 | Enemy & Boss Catalog (R7): `ENM-5` 3 archetype Normal / Heavy / Phasing, thêm `ENM-7` ngoại hình theo map; `BOS-1` pool 3 boss mỗi map, thêm `BOS-4` catalog B01–B09 kèm hướng skill Proposed; `BOS-2` đổi thành boss prototype chỉ để thử; Scope, bảng Map, Future (F02, F03); thu hẹp P29, P30, P34; sửa P31, P32, P42; thêm P49–P55, B56; sửa B11–B14, B17, B41 | Quái thường / quái khó / quái xuyên vật cản chung chung → 3 archetype có ràng buộc tốc độ, HP, Phasing không miễn nhiễm; boss hiện có là baseline của mọi pool → boss prototype không thuộc catalog, catalog 9 boss; Dungeon "có mở ở bản đầu không" (P34) → Future; concept boss Brute, Summoner, Phantom, Destroyer → catalog `BOS-4`; quái Runner, Ranged... chờ P29 → ngoài phạm vi hiện tại | R7 |
| v2.5 Draft | 2026-12-06 | Weapon Catalog & Tome (R6): W02 Eraser, W03 Water Zone (giữ cơ chế, đổi hình); W05 Erasing Hand, W06 Water Balloon (cơ chế mới); sửa `WPN-6`, bảng `STP-4`, P16, P17, P23, P26, P27, P38; bỏ P20, P21, P40, P41, B45, B46; thêm `TOM-5`, P47, P48, B54, B55; World concept thêm đồ tẩy xóa | Water Orb → Eraser; Bubble Aura → Water Zone; Water Blade (lưỡi xoay quanh player, P20, P40) → Erasing Hand (tay tẩy mục tiêu ngẫu nhiên trong phạm vi, mặc định 1 tay, thêm tay khi nâng số mục tiêu); Water Bomb (thả tại vị trí player, nổ sau Fuse, P21, P41) → Water Balloon (ném vào vị trí ngẫu nhiên trong phạm vi, không khóa mục tiêu, nổ diện rộng); Powered của W05, W06 (số lưỡi, tốc độ quay; số lần nổ) → chưa chốt | R6 |
| v2.4 Draft | 2026-12-06 | Hybrid Spawning (R4): viết lại `SPW-5`, thêm `SPW-6` Emerging, `SPW-7` Boss Gate, sửa `SPW-3`, `MAP-1`; đóng P45, thêm P46, B48–B53. Graphics Settings (R5): thêm D17 Quality, Settings, Lưu trữ, `FLW-2` Resume sau khi đổi Quality; animation backend, LOD, culling không ảnh hưởng gameplay | Quái chỉ sinh từ Ink River / Spawn Puddle → thêm Off-camera làm nguồn thứ ba; boss ra từ Ink River (Provisional P45) → ra ở Boss Gate qua Warning → Emerging → Active; quái đang trồi không nhận sát thương (Provisional P45) → có nhận; Settings chỉ có âm lượng → thêm Quality | R4, R5 |
| v2.3 Draft | 2026-12-04 | Đổi tên game JUST SURVIVE! → INK PANIC! (R3); thêm World concept, `SPW-5`, Ink River trong `MAP-1`; đổi tên hiển thị vũ khí, Tome → Sticker, zombie → quái mực; Art Direction theo Childlike Scribble Cartoon; đóng P07, thêm P45 | Quái spawn ngoài vùng camera → spawn từ Ink River và Spawn Puddle; biên map không mô tả → Ink River, Hero không vào được | R3 |
| v2.2 Draft | 2026-12-04 | Tạm chốt P18, P18-B, P19, P20, P21, P26, P27, P37 (R2.10); thêm `WPN-9`, `STP-5`; thêm P38–P43, B44–B47 | Pistol đổi Rifle khi Powered → luôn Pistol, phóng to và cường hóa; nhiều viên tỏa quạt (Provisional) → bắn lần lượt cùng hướng; một modifier chung cho Sub Weapon (Provisional) → cường hóa riêng từng vũ khí; boss miễn knockback (Provisional) → chịu knockback giảm theo kháng; W04–W06 chưa có cơ chế → có luật | R2.10 |
| v2.1 Draft | 2026-12-04 | Tạm chốt P01, P02, P04, P08, P09, P22, P24, P25 (R2.09); thêm `PLY-7`, `STAT-1`, `LVL-6` | Dash đứng yên vẫn kích hoạt → cần input hướng; hồi chiêu dash tính từ lúc bấm → từ lúc dash kết thúc; Max HP tăng giữ HP hiện tại → cộng phần chênh lệch; chạm = chồng collider → trong tầm đánh; nhiều cấp một lần chỉ lên 1 cấp → lên đủ, popup liên tiếp; đợt boss chờ boss chết (chưa định) → theo thời gian, boss sống ở lại | R2.09 |
| v2.0 Draft | 2026-12-04 | Hợp nhất Requirement v2.01–v2.08: đổi tên JUST SURVIVE!, pillars mới; thêm Build, Sub Weapon (W01–W06), Tome (T01–T12), Upgrade Pool, Star Power cho mọi vũ khí, Map catalog, vật cản và điều hướng, quái xuyên vật cản, Boss system, Run Statistics, Final Build trên leaderboard, Art direction. Chốt P03, P06, P11–P14. Thêm P16–P37; B32–B43; H01, H02; F02–F04 | 2 súng (Pistol/Rifle) → Main Weapon hai dạng chung cấp + 3 Sub Weapon tự đánh; 4 nâng cấp (Damage, Dash cooldown, Max HP, Full HP) → Upgrade Pool Weapon/Tome, bỏ Full HP, stat player thành Tome; Star Power chỉ đổi Rifle → cường hóa mọi vũ khí; map trống → map có vật cản, quái đi vòng; một boss → Boss Pool theo map; kết quả lượt (tên, map, wave, thời gian) → thêm kill, cấp, Final Build, phiên bản; Main Menu Start/Settings → Play/Leaderboard/Settings; Dungeon F01 → M03 (P34) | R2 |
| v1.1 | 2026-12-04 | Chốt P10: bỏ nút Quit; thêm Settings vào Pause | Main Menu có Quit → không có Quit; Pause chỉ Resume / Main Menu → thêm Settings, Back về Pause | D15, D16 |
| v1.0 | 2026-12-04 | Baseline đầu tiên, viết từ code as-built và câu trả lời của user; thêm leaderboard online, đổi nền tảng sang WebGL | Hồi máu vượt max → không vượt max; sát thương chạm 1 lần mỗi lần chạm → liên tục theo nhịp; boss hồi sinh trong đợt, giảm quái vĩnh viễn → spawn một lần, giảm quái chỉ trong đợt; Dungeon bấm Start gây lỗi → khóa; star power chồng nhau → đặt lại thời gian; dash không bất tử → bất tử; PC offline, chỉ lưu âm lượng → WebGL, leaderboard online, lưu thêm tên | D01–D14 |

## Readiness
Không phạm vi nào Ready for Production. "Ready for TDD" chỉ nghĩa là thiết kế đủ để làm kỹ thuật.

| Hệ thống (hoặc phạm vi) | Mức | P đang chặn | Ghi chú |
| --- | --- | --- | --- |
| PLY: di chuyển, HP, HP Regen, stat (`PLY-3..7`, `STAT-1`) | Ready for TDD | — | |
| PLY: dash, bất tử khi dash (`PLY-1`, `PLY-2`) | Ready for TDD | — | Exploit P25 được chấp nhận tạm |
| BLD: ô build, reset (`BLD-1..5`) | Ready for TDD | — | |
| WPN: Main Weapon (`WPN-1`, `WPN-3..5`, `WPN-9`) | Ready for TDD | — | WS07 chốt cách bắn tuần tự |
| WPN: Sub Weapon chung, W01–W03 (Splash Boomerang, Eraser, Water Zone) | Ready for TDD | — | R17 chốt targeting, vật cản, Ink River; danh sách thuộc tính P16 vẫn Provisional (không chặn code); W02, W03 chỉ đổi tên và hình (R6) |
| WPN: Splash Chain (W04) | Ready for TDD | — | WS02–WS04 chốt; P63 không chặn |
| WPN: Erasing Hand (W05) | Ready for TDD | — | Cơ chế chốt (R14); B54 Provisional |
| WPN: Water Balloon (W06) | Ready for TDD | — | R16; số liệu B55 Provisional, lực knockback chưa chốt |
| TOM | Ready for TDD | — | `STAT-1` đã chốt tạm; P26, P27 dùng Provisional qua data; danh sách giữ nguyên (`TOM-5`); bảng tương thích `TOM-6` chốt (R15) |
| LVL: Upgrade Pool, nhiều cấp (`LVL-1`, `LVL-2`, `LVL-4..6`) | Ready for TDD | — | P28, P36 dùng Provisional |
| STP: kích hoạt, thời gian, phóng to Water Gun (`STP-1..3`) | Ready for TDD | — | |
| STP: cường hóa từng vũ khí, vũ khí mới (`STP-4`, `STP-5`) | Ready for TDD | — | Hướng WS05, snapshot WS06 chốt; hệ số B39 Provisional |
| CMB: sát thương chạm theo tầm đánh (`CMB-2`) | Ready for TDD | — | |
| CMB: knockback, kháng (`CMB-3`) | Ready for TDD | — | P42 Provisional |
| ENM: 3 archetype, ngoại hình theo map (`ENM-5..7`) | Ready for TDD | — | Chỉ số B11, B41, B42 Balancing; phân bố theo map, wave (P29) là Balancing, không chặn |
| BOS: nền tảng, pool 3 boss mỗi map (`BOS-1..4`) | Baseline | P51 | Data model Boss Definition / Skill Set / Pool không phụ thuộc catalog |
| BOS: skill boss catalog B01–B06 | Concept | P30, P31, P49, P50, P52–P54 | Chỉ có hướng skill (Proposed); B07–B09 Future |
| SPW: đợt boss (`SPW-3`, `SPW-4`) | Ready for TDD | — | |
| SPW: scaling | Baseline | P33 | P05 không chặn |
| SPW: Hybrid Spawning, Emerging (`SPW-5`, `SPW-6`) | Ready for TDD | — | B48–B53 Provisional. Spawn Puddle và biên sông trên Jungle, Desert chờ map production (P34), không chặn code |
| SPW: Boss Gate (`SPW-7`) | Ready for TDD | — | P46 Provisional; Boss Gate trên map chờ map production |
| Settings: Quality (D17) | Ready for TDD | — | Chỉ hình ảnh; kỹ thuật ở TDD |
| MAP, NAV | Baseline | P34 (layout), P31, P56–P59 | Hạ tầng map, vật cản, điều hướng làm được; dải Ink River theo B53; nhóm đối tượng `MAP-3`, bố cục và luật layout ML01–ML08 đã chốt; kích thước, mật độ là pilot |
| ITM | Baseline | — | |
| RUN | Ready for TDD | — | |
| LDB: gửi, xếp hạng, hiển thị (`LDB-1..8`) | Ready for TDD | — | P35 không chặn |
| FLW | Ready for TDD | — | P15 chỉ chặn bản WebGL |