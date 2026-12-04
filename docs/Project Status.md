# Project Status – Top-down Zombie Shooter

Cập nhật: 2026-12-04 · Build: chưa có build; `main` @ 7b31c06 · Theo TDD v1.0, GDD v1.0

## 1. Trạng thái kiểm chứng
Chưa test Play Mode sau các commit gần đây (e52cae9, 33cbbcb, 5b37bd8, 7b31c06); chỉ kiểm tra compile trong Unity 6000.3.30f1. "Đã triển khai" dưới đây nghĩa là code có, chưa phải đã kiểm chứng.

| Hệ thống / tính năng | Trạng thái | Kiểm chứng bằng | Ngày |
| --- | --- | --- | --- |
| PLY: di chuyển, dash, kẹp biên map, HP | Đã triển khai | Chưa | — |
| PLY: hồi máu không vượt max (`PLY-3`) | Đã sửa (e52cae9) | Chưa test Play Mode | — |
| PLY: bất tử khi dash (`PLY-2`) | Chưa làm (chờ P01) | — | — |
| WPN: Pistol, Rifle, star power | Đã triển khai | Chưa | — |
| WPN: nâng cấp Damage áp cho Pistol | Đã sửa (e52cae9) | Chưa test Play Mode | — |
| WPN: đặt lại thời gian Rifle (`WPN-3`) | Chưa làm | — | — |
| CMB: đạn, phe | Đã triển khai | Chưa | — |
| CMB: sát thương chạm liên tục (`CMB-2`) | Chưa làm (chờ P08); code đang gây 1 lần mỗi lần chạm | — | — |
| ENM: zombie, zombie khó, boss (ném cây, dash) | Đã triển khai | Chưa | — |
| ENM: boss lấy lại từ pool còn kỹ năng | Đã sửa (e52cae9) | Chưa test Play Mode | — |
| ENM: thưởng boss lớn hơn (`ENM-4`) | Chưa làm (B15, P04) | — | — |
| SPW: wave, nhịp spawn, sàn SpawnTime 0,1 s | Đã triển khai / sửa sàn (e52cae9) | Chưa | — |
| SPW: spawn đủ 4 cạnh, ngoài mép màn | Đã sửa (e52cae9) | Chưa test Play Mode | — |
| SPW: đợt boss theo GDD `SPW-3`, `SPW-4` | Chưa làm (chờ P09) | — | — |
| SPW, LVL: số tuning trong `SpawnConfig`, `ProgressionConfig` | Đã triển khai (7b31c06), chưa gán asset, đang chạy `Default` | Compile | 2026-12-04 |
| EventBus: key gom vào `EventKeys` | Đã triển khai (5b37bd8) | Compile | 2026-12-04 |
| LVL: EXP, lên cấp, popup 4 nâng cấp | Đã triển khai | Chưa | — |
| ITM: sao, hồi máu, nam châm | Đã triển khai | Chưa | — |
| FLW: menu, chọn map, pause, Game Over, Retry | Đã triển khai | Chưa | — |
| FLW: Game Over hiện wave (`FLW-3`) | Chưa làm | — | — |
| FLW: khóa Dungeon (`FLW-1`) | Chưa làm | — | — |
| Audio: SFX, nhạc menu / map, settings âm lượng | Đã triển khai | Chưa | — |
| Build WebGL | Chưa làm | — | — |
| LDB: nhập tên, đếm thời gian sống, gửi kết quả, Gửi lại | Chưa làm (chờ P12–P14) | — | — |
| LDB: bảng Supabase, hàm `submit_score`, RLS | Chưa làm | — | — |
| LDB: màn leaderboard top 10 theo map | Chưa làm (chờ P11) | — | — |

## 2. Số đo so với ngân sách
Chưa có số đo nào. Ngân sách ở TDD mục 7 đều Provisional.

| Ngày | Metric | Ngân sách (TDD) | Đo được | Máy · build · điều kiện | Đạt? |
| --- | --- | --- | --- | --- | --- |
| — | — | — | — | — | — |

## 3. Lỗi và vượt ngân sách còn mở
Code khác luật đã chốt trong GDD v1.0:

| Vấn đề | Mức | ID liên quan | Trạng thái |
| --- | --- | --- | --- |
| Game Over không hiển thị wave đạt được | Trung bình | GDD `FLW-3`, D02 | Mở |
| Chọn Dungeon rồi Start: `SpawnMap` đọc `MapPrefaps[2]` ngoài mảng (chỉ có 2 phần tử) → IndexOutOfRangeException, UI đứng ở màn chọn map; cũng chưa có nhạc Dungeon | Cao | GDD `FLW-1`, D05, F01 | Mở |
| Zombie chỉ gây sát thương một lần mỗi lần chạm | Cao | GDD `CMB-2`, D03, P08 | Mở, chờ P08 |
| Boss bị giết hồi sinh ngay trong đợt; MaxEnemy chia đôi vĩnh viễn, SpawnTime về 2 s không khôi phục; số boss nhân đôi mỗi đợt | Cao | GDD `SPW-3`, `SPW-4`, D04, P09 | Mở, chờ P09 |
| Star power kích hoạt chồng: coroutine cũ đổi về Pistol sớm | Thấp | GDD `WPN-3`, D06 | Mở |
| Dash không bất tử | Trung bình | GDD `PLY-2`, D07, P01 | Mở, chờ P01 |
| Boss cho EXP và vật phẩm rơi như zombie thường | Thấp | GDD `ENM-4`, D08, B15 | Mở |
| Nút Quit chỉ ẩn menu, không có state đích | Thấp | GDD P10 | Mở |

Rủi ro kỹ thuật đã biết, chưa sửa (chi tiết ở TDD mục 8):

| Vấn đề | Mức | ID liên quan | Trạng thái |
| --- | --- | --- | --- |
| `PlayerLevel` singleton trong map prefab, Retry dựa vào Destroy trễ cuối frame | Trung bình | TDD mục 8 | Mở |
| Event `EnemyHpBar` gửi tới mọi thanh máu mỗi lần trúng đạn (O(N)) | Trung bình | TDD mục 8, `PERF-BUDGET` | Mở, chưa đo |
| `AudioManager.GetSound` tạo coroutine + `WaitUntil` mỗi phát bắn | Trung bình | TDD mục 8 | Mở, chưa đo |
| `AudioManager.LoopMusic` không phát bài kế tiếp | Thấp | TDD mục 8 | Mở |
| Chưa có trần số zombie | Trung bình | GDD P05 | Mở |
| `SpawnConfig`, `ProgressionConfig` chưa có asset gán trong scene và 4 map prefab | Thấp | TDD mục 5 | Mở |

## 4. Việc tiếp theo
- [ ] Test Play Mode các bản sửa e52cae9, 33cbbcb và refactor 5b37bd8, 7b31c06 (Retry nhiều lần, đợt boss wave 10, nhặt hồi máu khi gần đầy).
- [ ] User chốt P01, P08, P09 (đang chặn `PLY-2`, `CMB-2`, `SPW-3`/`SPW-4`).
- [ ] Sửa các mục Ready for TDD: Game Over hiện wave, khóa Dungeon, star power đặt lại thời gian.
- [ ] Tạo asset `SpawnConfig`, `ProgressionConfig` và gán vào scene, map prefab.
- [ ] User chốt P11–P15 (leaderboard, tên, phím tạm dừng trên WebGL).
- [ ] Build WebGL đầu tiên, chạy thử trên itch.io (bản nháp riêng tư): input, audio, `Esc`.
- [ ] Tạo project Supabase, bảng `scores`, hàm `submit_score`, RLS; thử khóa anon không sửa / xóa được.
- [ ] Làm nhập tên, gửi kết quả, màn leaderboard.
- [ ] Đo lần đầu trên máy dev theo TDD mục 7 (build WebGL, wave nặng nhất), ghi vào mục 2.

## Phụ lục: giá trị thử đang dùng (ảnh chụp 2026-12-04)
Nguồn chính thức là data (TDD mục 5); bảng này chỉ để đọc nhanh, có thể cũ.

| B | Giá trị |
| --- | --- |
| B01–B04 | Tốc độ 4; dash +7 trong 0,15 s; hồi 3 s |
| B05 | HP 100 |
| B06 | Đạn 20 unit/s, sống 2 s |
| B07 | Rifle 5 s |
| B08 | Pistol 50 dmg, 0,4 s/phát; Rifle 50 dmg, 0,2 s/phát |
| B10 | `_enemyAtkRange` 0,5 (bình phương, ≈ 0,71 unit) |
| B11 | Zombie 100 HP, 3 unit/s, 10–15; zombie khó 150 HP, 2 unit/s, 18–25; boss 500 HP, 2 unit/s, 20–25 |
| B12 | 4 s |
| B13 | 3 cây, cách 0,5 s, 20 dmg, 5 unit/s, báo hiệu 1,5 s |
| B14 | Lao 10 unit/s trong 0,25 s, hồi 2 s |
| B15 | 10 EXP, 1 sao, 0,9% hồi máu (như zombie) |
| B16 | 10 s |
| B17 | 80% thường / 20% khó |
| B18 | Bắt đầu 2 s, −0,2 s mỗi wave, thêm −0,1 s khi ≤ 0,5 s, sàn 0,1 s |
| B19 | Bắt đầu 20 con; +5 sau 5 s khi đầy |
| B20 | 10 wave |
| B21 | 1 boss, ×2 mỗi đợt (as-built) |
| B22 | MaxEnemy ÷ 2, SpawnTime = 2 s |
| B23, B24 | 10 EXP mỗi zombie; cấp 2 cần 100 EXP, ×1,2 mỗi cấp |
| B25 | Damage +1; dash cooldown −5% tới sàn 1,5 s; Max HP +10% |
| B26, B27 | 0,9% (roll 0–999 > 990); hồi 50 HP |
| B28 | Hút 3 unit/s; bán kính theo collider trên prefab |
| B29 | 20 sao |
