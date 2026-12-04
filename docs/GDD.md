# GDD – Top-down Zombie Shooter

**Phiên bản:** v1.0 | **Ngày:** 2026-12-04 | **Readiness:** theo bảng Readiness
**Viết theo:** Base Game Design v0.2 (mốc tham chiếu, không phải khóa).

## 0. Thông tin và quy ước
- Genre: top-down shooter sinh tồn theo đợt (wave survival), một người chơi; kết quả mỗi lượt gửi lên leaderboard online chung.
- Reference: nhịp "đông quái, lên cấp chọn nâng cấp" kiểu survivor-like; người chơi tự ngắm và bắn bằng chuột, không auto-aim.
- Platform: Web (WebGL, phát hành trên itch.io), chơi bằng chuột + bàn phím trên máy tính. Orientation: ngang. Camera: top-down 2D bám theo player, lệch về phía con trỏ chuột.
- Input: WASD/mũi tên di chuyển, chuột ngắm, giữ chuột trái để bắn, `E` dash, `Esc` tạm dừng.
- Trạng thái C/P/B/F và ID: theo base.
- Tài liệu brownfield: v1.0 viết từ code hiện có (as-built). Luật ghi trong mục hệ thống mà không trỏ P là luật C, được user chốt khi duyệt GDD v1.0. Chỗ code khác luật đã chốt ghi ở `docs/Project Status.md` mục 3 (việc phải sửa), không ghi ở đây.

Nguồn:
| Mã | Nội dung chốt | Ngày |
| --- | --- | --- |
| D01 | Hồi máu không vượt HP tối đa | 2026-12-04 |
| D02 | Một lượt chơi là vô tận tới khi chết; Game Over hiển thị wave đạt được (không lưu) | 2026-12-04 |
| D03 | Zombie gây sát thương liên tục theo nhịp khi còn chạm player | 2026-12-04 |
| D04 | Đợt boss spawn đủ số boss một lần, không hồi sinh; giảm quái thường chỉ trong đợt boss | 2026-12-04 |
| D05 | Map Dungeon hiện trong danh sách nhưng bị khóa ("Sắp ra mắt") | 2026-12-04 |
| D06 | Kích hoạt star power khi đang có Rifle thì đặt lại thời gian về đủ | 2026-12-04 |
| D07 | Player bất tử trong lúc dash | 2026-12-04 |
| D08 | Boss có lượt nghỉ cố ý; thưởng của boss lớn hơn zombie thường | 2026-12-04 |
| D09 | Không lưu tiến trình giữa các lượt; trên máy người chơi chỉ lưu cài đặt âm thanh và tên nhập gần nhất | 2026-12-04 |
| D10 | Kết quả mỗi lượt gửi lên một leaderboard online chung cho mọi người chơi trên mọi máy; tách theo map; mỗi lượt một dòng; hiển thị top 10 | 2026-12-04 |
| D11 | Xếp hạng theo wave đạt được, bằng wave thì thời gian sống dài hơn đứng trên | 2026-12-04 |
| D12 | Người chơi nhập tên trước khi vào lượt, cùng màn chọn map | 2026-12-04 |
| D13 | Gửi kết quả thất bại: Game Over báo lỗi và có nút Gửi lại; rời Game Over thì bỏ kết quả đó | 2026-12-04 |
| D14 | Kết quả bất hợp lý bị server từ chối (chặn cơ bản, không chống gian lận triệt để) | 2026-12-04 |

## 1. Vision, pillars, core loop
Pillars:
1. Bị bao vây là mối nguy chính: quái đến từ mọi phía, ngày càng dày.
2. Kỹ năng tay: tự ngắm, tự né, dash đúng lúc.
3. Mạnh lên trong lượt: mỗi lần lên cấp chọn một nâng cấp, nhặt sao để có súng mạnh tạm thời.

Người chơi mục tiêu: người chơi web (itch.io) trên máy tính, thích game hành động ngắn và đua top. Độ dài một phiên: tới khi chết (không giới hạn).

Core loop: di chuyển và bắn → giết zombie → nhận EXP và rơi sao → lên cấp chọn nâng cấp / đủ sao thì đổi Rifle → sống qua wave dày hơn và đợt boss → chết → Game Over (xem wave đạt được, kết quả gửi lên leaderboard) → chơi lại hoặc về menu.

## 2. Design direction và non-goals
- Không có điều kiện thắng; không có meta progression hay mở khóa giữa các lượt (D02, D09).
- Không lưu tiến trình; điểm chỉ tồn tại ở leaderboard online (D09, D10).
- Không multiplayer; online chỉ dùng cho leaderboard.
- Không tài khoản, không đăng nhập; tên là chữ tự nhập, không định danh người chơi.
- Không chống gian lận triệt để (D14).
- Không hỗ trợ touch / mobile trong MVP.
- Không auto-aim.

## 3. Scope
- MVP: 2 map chơi được (Jungle, Desert), 3 loại địch (zombie thường, zombie khó, boss), 2 súng (Pistol, Rifle), 4 loại nâng cấp, 2 loại item rơi (sao, hồi máu), đủ flow menu → nhập tên, chọn map → chơi → Game Over → leaderboard online theo map.
- Sau MVP: map Dungeon (F01).

## 4. Player `PLY`
- Mục đích: pillar 2.
- Di chuyển 8 hướng theo input, tốc độ không đổi (B01). Player bị giữ trong biên của map đang chơi.
- `PLY-1` Dash: bấm `E` khi hết hồi chiêu; tốc độ tăng thêm (B02) trong một khoảng ngắn (B03), sau đó bắt đầu hồi chiêu (B04). Dash đi theo hướng đang di chuyển. Xem P01.
- `PLY-2` Trong lúc dash, player không nhận sát thương từ bất kỳ nguồn nào (D07).
- `PLY-3` HP: bắt đầu lượt với HP đầy (B05). Mọi nguồn hồi máu không đưa HP vượt HP tối đa (D01).
- `PLY-4` HP về 0 thì player chết, lượt chơi kết thúc (`FLW-3`).
- Chưa chốt: P01, B01–B05.

## 5. Vũ khí `WPN`
- Mục đích: pillar 2, 3.
- Ngắm theo con trỏ chuột; giữ chuột trái thì bắn liên tục theo nhịp bắn của súng đang cầm.
- Mỗi viên đạn bay thẳng theo hướng ngắm, tốc độ và thời gian sống cố định (B06), trúng mục tiêu đầu tiên của phe địch thì gây sát thương và biến mất (`CMB-1`).
- `WPN-1` Mặc định cầm Pistol.
- `WPN-2` Khi star power kích hoạt (`ITM-3`), đổi sang Rifle trong một khoảng thời gian (B07), hết thời gian về Pistol.
- `WPN-3` Star power kích hoạt lại khi đang cầm Rifle: thời gian Rifle đặt lại về đủ B07, không cộng dồn (D06).
- Mỗi súng có sát thương, nhịp bắn riêng (B08). Nâng cấp Damage (`LVL-3`) áp cho cả hai súng.
- Chưa chốt: B06–B08.

## 6. Chiến đấu `CMB`
- Mục đích: pillar 1, 2.
- Hai phe: Player và Enemy. Đạn và đòn đánh không gây sát thương cho cùng phe; đạn đi xuyên qua đơn vị cùng phe.
- `CMB-1` Đạn trúng đơn vị phe kia: trừ HP đúng bằng sát thương của viên đạn, viên đạn biến mất. Một viên gây sát thương một lần.
- `CMB-2` Sát thương chạm: khi zombie còn chạm player, cứ mỗi nhịp (B09) gây sát thương một lần; sát thương mỗi lần lấy ngẫu nhiên trong khoảng của loại zombie đó (B11) (D03). Xem P08.
- HP của địch về 0: địch chết ngay, rơi item (`ITM-1`), cho EXP (`LVL-1`). Mỗi lần chết chỉ thưởng một lần.
- Chưa chốt: P08, B09.

## 7. Địch `ENM`
- Mục đích: pillar 1.
- Zombie thường và zombie khó: đuổi thẳng về phía player, dừng lại khi tới gần (B10), gây sát thương chạm (`CMB-2`). Khác nhau ở HP, tốc độ, sát thương (B11).
- `ENM-1` Boss: đuổi player như zombie; cứ mỗi chu kỳ (B12) chọn ngẫu nhiên một trong ba lượt: ném cây, dash, nghỉ. Không chọn trùng lượt vừa chọn. Lượt nghỉ là cố ý (D08).
- `ENM-2` Ném cây: boss đứng yên một lúc (báo hiệu), rồi ném một số cây liên tiếp nhắm vào vị trí player lúc ném (B13). Cây là đạn phe Enemy.
- `ENM-3` Dash: boss đứng yên báo hiệu, rồi lao thẳng về hướng player lúc bắt đầu lao trong khoảng ngắn, sau đó hồi chiêu (B14). Đang trong một kỹ năng thì không bắt đầu kỹ năng khác.
- `ENM-4` Boss cho EXP và vật phẩm rơi lớn hơn zombie thường (D08, B15).
- Chưa chốt: B10–B15.

## 8. Spawner và wave `SPW`
- Mục đích: pillar 1.
- Wave tăng 1 sau mỗi khoảng thời gian cố định (B16), bắt đầu từ wave 1. HUD hiển thị wave hiện tại.
- Zombie spawn ngoài mép màn hình, ngẫu nhiên một trong bốn cạnh. Mỗi lần spawn chọn zombie thường hoặc zombie khó theo tỉ lệ (B17). Xem P07.
- `SPW-1` Nhịp spawn nhanh dần theo wave, không nhanh hơn mức sàn (B18).
- `SPW-2` Số zombie còn sống không vượt giới hạn hiện tại; giới hạn tăng dần khi đã đầy (B19). Xem P05.
- `SPW-3` Đợt boss: cứ mỗi B20 wave là một đợt boss. Đầu đợt spawn đủ số boss của đợt đó một lần (B21); boss bị giết không hồi sinh trong đợt (D04). Xem P09.
- `SPW-4` Trong đợt boss, giới hạn zombie và nhịp spawn giảm (B22); hết đợt boss, hai giá trị này trở về mức trước đợt (D04).
- Chưa chốt: P05, P07, P09, B16–B22.

## 9. EXP, cấp, nâng cấp `LVL`
- Mục đích: pillar 3.
- `LVL-1` Giết địch cho EXP (B15, B23). EXP đầy thanh thì lên cấp; EXP thừa chuyển sang cấp sau; EXP cần cho cấp sau tăng theo hệ số (B24). Xem P04.
- `LVL-2` Lên cấp: gameplay dừng, hiện popup 3 lựa chọn khác nhau, rút ngẫu nhiên từ 4 loại nâng cấp. Chọn một thì đóng popup, gameplay chạy tiếp. Không có nút bỏ qua.
- `LVL-3` Bốn loại nâng cấp (B25):
  - Damage: cộng sát thương cho cả hai súng.
  - Dash cooldown: giảm thời gian hồi dash theo tỉ lệ, không giảm dưới mức sàn.
  - Max HP: tăng HP tối đa theo tỉ lệ. Xem P02.
  - Full HP: hồi đầy HP.
- Nâng cấp có hiệu lực tới hết lượt. Xem P03.
- Chưa chốt: P02–P04, B23–B25.

## 10. Item và nam châm `ITM`
- Mục đích: pillar 3.
- `ITM-1` Mỗi địch chết rơi 1 sao; có xác suất rơi thêm 1 item hồi máu (B26).
- `ITM-2` Item hồi máu: chạm vào thì hồi một lượng HP cố định (B27), theo `PLY-3`. Không bị nam châm hút.
- `ITM-3` Sao: vào vùng nam châm quanh player thì bị hút về player (B28); chạm player thì được nhặt, bộ đếm sao tăng 1 sau khi chạy hiệu ứng nhặt. Cứ mỗi B29 sao kích hoạt star power (`WPN-2`). Xem P06.
- Item còn trên map bị xóa khi lượt chơi kết thúc.
- Chưa chốt: P06, B26–B29.

## 11. Flow một lượt `FLW`
- `FLW-1` Main Menu → màn Chọn map (nhập tên + chọn map) → bắt đầu lượt trên map đã chọn. Map khóa không bắt đầu được (D05). Ô tên điền sẵn tên nhập gần nhất (D12). Xem P12.
- `FLW-2` Tạm dừng: `Esc` khi đang chơi thì dừng gameplay, `Esc` lần nữa hoặc Resume thì chạy tiếp; từ Pause có thể về Main Menu (bỏ lượt). `Esc` không có tác dụng ở popup lên cấp và Game Over.
- `FLW-3` Player chết: gameplay dừng, hiện Game Over kèm wave đạt được (D02) và gửi kết quả lượt lên leaderboard (`LDB-1`). Retry chơi lại đúng map đó từ đầu, cùng tên; Main Menu về menu.
- `FLW-4` Bắt đầu lượt mới (kể cả Retry): wave, giới hạn spawn, cấp, EXP, bộ đếm sao, HP, nâng cấp, súng đều về trạng thái đầu; item và địch còn lại bị xóa.

| Từ | Sự kiện | Sang | Hệ quả |
| --- | --- | --- | --- |
| Main Menu | Start | Chọn map | — |
| Main Menu | Settings | Settings | — |
| Main Menu | Quit | (thoát) | Xem P10 |
| Settings / Chọn map | Back | Main Menu | — |
| Chọn map | Start (map mở, tên hợp lệ) | Đang chơi | `FLW-4` |
| Đang chơi | `Esc` | Pause | Gameplay dừng |
| Pause | `Esc` / Resume | Đang chơi | Gameplay chạy |
| Pause | Main Menu | Main Menu | Bỏ lượt |
| Đang chơi | Lên cấp | Popup lên cấp | Gameplay dừng |
| Popup lên cấp | Chọn nâng cấp | Đang chơi | Áp nâng cấp |
| Đang chơi | HP = 0 | Game Over | Gameplay dừng, gửi kết quả (`LDB-1`) |
| Game Over | Gửi thất bại → Gửi lại | Game Over | Gửi lại kết quả đó (D13) |
| Game Over | Retry | Đang chơi | `FLW-4`, cùng map |
| Game Over | Main Menu | Main Menu | — |

## 12. Leaderboard `LDB`
- Mục đích: đua top giữa người chơi (D10).
- `LDB-1` Kết quả một lượt gồm: tên, map, wave đạt được, thời gian sống. Gửi đúng một lần khi player chết (`FLW-3`). Lượt bỏ giữa chừng: xem P13.
- `LDB-2` Thời gian sống tính từ lúc bắt đầu lượt tới lúc chết. Xem P14.
- `LDB-3` Mỗi lượt là một dòng riêng; cùng tên có thể xuất hiện nhiều lần (D10).
- `LDB-4` Mỗi map một bảng. Thứ tự: wave cao hơn đứng trên; bằng wave thì thời gian sống dài hơn đứng trên (D11). Xem P14.
- `LDB-5` Bảng hiển thị top 10 của map. Xem P11.
- `LDB-6` Gửi thất bại (mất mạng, server lỗi): Game Over báo không gửi được và hiện nút Gửi lại; Retry hoặc Main Menu thì bỏ kết quả đó (D13). Không có mạng vẫn chơi được bình thường.
- `LDB-7` Server từ chối kết quả bất hợp lý: wave vượt mức có thể đạt trong thời gian sống đã gửi, tên sai quy tắc, map không tồn tại, gửi dồn dập (D14, B31). Bị từ chối thì Game Over báo như gửi thất bại nhưng không có Gửi lại.
- Chưa chốt: P11–P15, B30, B31.

## Economy
| Tài nguyên | Nguồn | Tiêu hao | Giới hạn | Mất khi chết hoặc thoát? |
| --- | --- | --- | --- | --- |
| EXP | Giết địch (`LVL-1`) | Lên cấp | Thanh EXP theo cấp (B24) | Mất, theo lượt |
| Sao | Rơi khi địch chết (`ITM-1`) | Không tiêu; mỗi B29 sao kích hoạt star power | Không | Mất, theo lượt |
| HP | Item hồi máu, nâng cấp Full HP | Sát thương | HP tối đa (`PLY-3`) | Theo lượt |

## Lưu trữ và thời gian offline
| Dữ liệu hoặc timer | Vĩnh viễn hay theo phiên | Chạy khi offline? | Ghi chú |
| --- | --- | --- | --- |
| Âm lượng Master, Music, SFX | Vĩnh viễn, trên máy người chơi | Không | D09 |
| Tên nhập gần nhất | Vĩnh viễn, trên máy người chơi | Không | D12 |
| Kết quả các lượt (leaderboard) | Vĩnh viễn, trên server, chung mọi người chơi | — | D10 |
| Mọi thứ trong lượt chơi | Theo lượt | Không | D09 |

## UI chức năng
- Main Menu: Start, Settings, Quit; lối vào leaderboard (xem P11).
- Chọn map: ô nhập tên (điền sẵn tên gần nhất); danh sách Jungle, Desert, Dungeon (khóa, ghi "Sắp ra mắt"); Start; Back.
- Settings: thanh âm lượng Master, Music, SFX; Back.
- HUD khi chơi: HP (thanh và số hiện tại / tối đa), thanh EXP, wave hiện tại, số sao. Con trỏ chuột thay bằng tâm ngắm.
- Thanh máu trên đầu mỗi địch; boss có thanh máu riêng.
- Popup lên cấp: 3 lựa chọn, mỗi lựa chọn ghi tên nâng cấp.
- Pause: Resume, Main Menu.
- Game Over: wave đạt được, thời gian sống, trạng thái gửi kết quả (đang gửi / đã gửi / lỗi kèm Gửi lại / bị từ chối), Retry, Main Menu.
- Leaderboard: chọn map, top 10 gồm hạng, tên, wave, thời gian sống; trạng thái đang tải / lỗi tải.

## Pending
| ID | Mức | Hệ thống | Vấn đề | Phương án đang xét (chưa duyệt) | Chặn phần việc nào | Mở | Chốt |
| --- | --- | --- | --- | --- | --- | --- | --- |
| P01 | Cao | PLY | Đứng yên bấm `E` vẫn tính là dash: không di chuyển nhưng vẫn bất tử (`PLY-2`) và tốn hồi chiêu. Kết hợp nâng cấp Dash cooldown thành bất tử định kỳ tại chỗ (exploit) | (a) Dash chỉ kích hoạt khi có input hướng; (b) đứng yên thì dash theo hướng ngắm; (c) chấp nhận | Triển khai `PLY-2` | 2026-12-04 | |
| P02 | Thấp | LVL | Nâng cấp Max HP chỉ tăng HP tối đa, không tăng HP hiện tại | (a) Giữ; (b) cộng HP hiện tại thêm đúng phần tăng | — | 2026-12-04 | |
| P03 | Thấp | LVL | Full HP vẫn xuất hiện khi HP đầy; Damage và Max HP cộng không giới hạn | (a) Giữ; (b) loại Full HP khỏi lượt rút khi HP đầy; (c) đặt trần theo B | — | 2026-12-04 | |
| P04 | Trung bình | LVL | Một lần nhận EXP đủ cho nhiều cấp (dễ xảy ra khi boss thưởng lớn, `ENM-4`) chỉ lên 1 cấp, EXP thừa vẫn vượt thanh | (a) Lên đủ số cấp, hiện popup lần lượt; (b) chặn EXP thừa ở mức đầy thanh cấp kế | Triển khai `ENM-4` | 2026-12-04 | |
| P05 | Trung bình | SPW | Giới hạn zombie tăng mãi, không có trần; Project Profile chọn 50–300 entity | (a) Trần cố định theo B; (b) trần theo map | Cân bằng wave muộn | 2026-12-04 | |
| P06 | Thấp | ITM | Sao chỉ dùng cho star power, không cho EXP | (a) Giữ; (b) sao cho EXP, bỏ EXP khi giết | — | 2026-12-04 | |
| P07 | Thấp | SPW | Zombie spawn theo mép camera nên có thể ở ngoài biên map, nơi player không tới được | (a) Giữ (zombie vẫn đi vào); (b) kẹp vị trí spawn trong biên map | — | 2026-12-04 | |
| P08 | Blocker | CMB | "Còn chạm" cho `CMB-2` chưa định nghĩa: zombie dừng ở khoảng cách B10, có thể không còn chồng collider với player | (a) Còn chạm = trong tầm đánh B10; (b) chồng collider, bỏ khoảng dừng | Triển khai `CMB-2` | 2026-12-04 | |
| P09 | Trung bình | SPW | Boss của đợt trước chưa chết khi tới đợt boss kế; boss còn sống khi đợt boss hết thì `SPW-4` có khôi phục ngay không | (a) Đợt boss kéo dài tới khi boss chết; (b) đợt boss theo thời gian như wave, boss còn sống vẫn ở lại | Triển khai `SPW-3`, `SPW-4` | 2026-12-04 | |
| P10 | Thấp | FLW | Nút Quit chưa có hành vi (bấm vào chỉ ẩn menu). Trên WebGL trang không tự đóng được | (a) Bỏ nút Quit ở bản WebGL; (b) giữ nút, về màn hình chào | — | 2026-12-04 | |
| P11 | Cao | LDB | Người chơi xem leaderboard ở đâu, lúc nào | (a) Nút Leaderboard ở Main Menu, và Game Over hiện top 10 của map vừa chơi kèm hạng của lượt vừa rồi; (b) chỉ ở Main Menu | UI leaderboard | 2026-12-04 | |
| P12 | Cao | LDB, FLW | Quy tắc tên: độ dài, cho phép rỗng không, ký tự nào, có lọc từ bậy không | (a) 1–12 ký tự sau khi bỏ khoảng trắng đầu cuối, chữ số và chữ cái có dấu, không lọc tự động, user xóa tay dòng xấu | Màn nhập tên, kiểm tra phía server | 2026-12-04 | |
| P13 | Trung bình | LDB | Lượt bỏ giữa chừng (Pause → Main Menu) có gửi kết quả không | (a) Không gửi; (b) gửi như lúc chết | — | 2026-12-04 | |
| P14 | Thấp | LDB | Thời gian sống có trừ lúc dừng (Pause, popup lên cấp) không; bằng cả wave và thời gian thì ai đứng trên | (a) Chỉ tính thời gian gameplay chạy; bằng nhau thì lượt gửi trước đứng trên | Công thức `LDB-2`, `LDB-4` | 2026-12-04 | |
| P15 | Trung bình | FLW | Trên trình duyệt, `Esc` dùng để thoát fullscreen và nhả con trỏ, có thể không tới được game | (a) Thêm phím `P` tạm dừng, giữ `Esc` khi trình duyệt cho phép; (b) tự tạm dừng khi tab mất focus | `FLW-2` trên WebGL | 2026-12-04 | |

## Balancing
Giá trị thử đang nằm trong data (prefab, ScriptableObject); xem `docs/TDD.md` mục 5. GDD chỉ giữ tên tham số.

| ID | Hệ thống | Tham số hoặc công thức | Đơn vị | Đổi hành vi hay data model? | Cách kiểm chứng (metric) |
| --- | --- | --- | --- | --- | --- |
| B01 | PLY | Tốc độ di chuyển | unit/s | Không | Cảm giác điều khiển, playtest |
| B02 | PLY | Tốc độ cộng thêm khi dash | unit/s | Không | Quãng dash đủ thoát vòng vây |
| B03 | PLY | Thời gian dash (cũng là thời gian bất tử) | s | Không | Như B02 |
| B04 | PLY | Hồi chiêu dash ban đầu | s | Không | Số lần dash mỗi phút |
| B05 | PLY | HP tối đa ban đầu | HP | Không | Wave trung bình khi chết |
| B06 | WPN | Tốc độ và thời gian sống của đạn | unit/s, s | Không | Tầm bắn hiệu quả |
| B07 | WPN | Thời gian Rifle của star power | s | Không | Tỉ lệ thời gian cầm Rifle |
| B08 | WPN | Sát thương, nhịp bắn của Pistol và Rifle | HP, s/phát | Không | Số phát để hạ từng loại địch |
| B09 | CMB | Nhịp sát thương chạm | s | Không | HP mất mỗi giây khi bị bao vây |
| B10 | ENM | Khoảng dừng khi tới gần player | unit | Có thể (P08) | — |
| B11 | ENM | HP, tốc độ, khoảng sát thương chạm của zombie thường, zombie khó, boss | HP, unit/s, HP | Không | Thời gian hạ, tỉ lệ trúng đòn |
| B12 | ENM | Chu kỳ chọn kỹ năng của boss | s | Không | — |
| B13 | ENM | Số cây, khoảng cách giữa hai cây, sát thương, tốc độ cây, thời gian báo hiệu | cái, s, HP, unit/s, s | Không | Tỉ lệ né được |
| B14 | ENM | Tốc độ, thời gian lao, hồi chiêu dash của boss | unit/s, s, s | Không | Tỉ lệ né được |
| B15 | ENM, LVL | EXP và vật phẩm rơi khi giết boss | EXP, item | Không | Số cấp nhận từ một đợt boss |
| B16 | SPW | Độ dài một wave | s | Không | — |
| B17 | SPW | Tỉ lệ zombie thường / zombie khó | % | Không | — |
| B18 | SPW | Nhịp spawn ban đầu, mức giảm mỗi wave, ngưỡng giảm nhanh, mức sàn | s | Không | Wave bắt đầu quá tải |
| B19 | SPW | Giới hạn zombie ban đầu, thời gian chờ và mức tăng khi đầy | con, s | Không | Số entity đỉnh so với Profile |
| B20 | SPW | Số wave giữa hai đợt boss | wave | Không | — |
| B21 | SPW | Số boss mỗi đợt và cách tăng qua các đợt | con | Không | Đợt boss thứ 3 còn vượt được không |
| B22 | SPW | Mức giảm giới hạn zombie và nhịp spawn trong đợt boss | hệ số, s | Không | — |
| B23 | LVL | EXP khi giết zombie thường, zombie khó | EXP | Không | Thời gian giữa hai lần lên cấp |
| B24 | LVL | EXP cần cho cấp 2, hệ số tăng mỗi cấp | EXP, hệ số | Không | Như B23 |
| B25 | LVL | Mức của từng nâng cấp; sàn hồi chiêu dash | HP, %, s | Không | Tỉ lệ chọn từng nâng cấp |
| B26 | ITM | Xác suất rơi item hồi máu | % | Không | Số item hồi máu mỗi lượt |
| B27 | ITM | Lượng HP hồi của item | HP | Không | — |
| B28 | ITM | Bán kính và tốc độ hút của nam châm | unit, unit/s | Không | — |
| B29 | ITM | Số sao để kích hoạt star power | sao | Không | Số lần star power mỗi lượt |
| B30 | LDB | Độ dài tên tối đa | ký tự | Không (sau khi chốt P12) | Tên dài nhất hiển thị không vỡ layout |
| B31 | LDB | Giới hạn tần suất gửi kết quả; biên dung sai khi kiểm tra wave theo thời gian sống | lần/phút, wave | Không | Số dòng bị từ chối nhầm |

### Số đã chốt
| Tham số | Giá trị | Từ phiên bản |
| --- | --- | --- |
| Số dòng hiển thị mỗi bảng leaderboard | 10 | v1.0 |

## Future
| ID | Nội dung | Điều kiện xem lại |
| --- | --- | --- |
| F01 | Map Dungeon (prefab, nhạc riêng) | Khi có prefab map |

## Thuật ngữ
| Thuật ngữ | Nghĩa trong game | Tên hiển thị (nếu khác) |
| --- | --- | --- |
| Wave | Mốc thời gian của lượt chơi, tăng đều; độ khó tăng theo wave | Wave |
| Đợt boss | Wave chia hết cho B20 | — |
| Boss | Zombie lớn có kỹ năng ném cây và dash (trong code: MiniBoss) | — |
| Star power | Đổi sang Rifle tạm thời khi đủ sao | — |
| Lượt chơi | Từ lúc bắt đầu trên một map tới Game Over hoặc về menu | — |
| Kết quả lượt | Tên, map, wave đạt được, thời gian sống của một lượt | — |
| Leaderboard | Bảng xếp hạng online theo map, chung mọi người chơi | Leaderboard |

## Changelog
| Phiên bản | Ngày | Thay đổi | Luật cũ → luật mới | Nguồn |
| --- | --- | --- | --- | --- |
| v1.0 | 2026-12-04 | Baseline đầu tiên, viết từ code as-built và câu trả lời của user; thêm leaderboard online, đổi nền tảng sang WebGL | Hồi máu vượt max → không vượt max; sát thương chạm 1 lần mỗi lần chạm → liên tục theo nhịp; boss hồi sinh trong đợt, giảm quái vĩnh viễn → spawn một lần, giảm quái chỉ trong đợt; Dungeon bấm Start gây lỗi → khóa; star power chồng nhau → đặt lại thời gian; dash không bất tử → bất tử; PC offline, chỉ lưu âm lượng → WebGL, leaderboard online, lưu thêm tên | D01–D14 |

## Readiness
| Hệ thống (hoặc phạm vi) | Mức | P đang chặn | Ghi chú |
| --- | --- | --- | --- |
| PLY: di chuyển, HP | Baseline | — | Đã chạy; chưa có thay đổi sắp làm |
| PLY: bất tử khi dash (`PLY-2`) | Baseline | P01 | |
| WPN: star power đặt lại thời gian (`WPN-3`) | Ready for TDD | — | |
| CMB: sát thương chạm liên tục (`CMB-2`) | Baseline | P08 | |
| ENM: phần thưởng boss (`ENM-4`) | Baseline | P04 | B15 cần giá trị thử |
| SPW: đợt boss (`SPW-3`, `SPW-4`) | Baseline | P09 | |
| SPW: còn lại | Baseline | — | P05, P07 không chặn |
| LVL | Baseline | — | P02, P03 không chặn |
| ITM | Baseline | — | |
| FLW: Game Over hiện wave, khóa Dungeon (`FLW-1`, `FLW-3`) | Ready for TDD | — | |
| FLW: nút Quit | Baseline | P10 | |
| FLW: tạm dừng trên WebGL | Baseline | P15 | |
| LDB: gửi kết quả, server lưu và kiểm tra (`LDB-1..4`, `LDB-6`, `LDB-7`) | Baseline | P12, P13, P14 | Data model ổn định: tên, map, wave, thời gian sống, thời điểm gửi |
| LDB: hiển thị (`LDB-5`) | Baseline | P11 | |
