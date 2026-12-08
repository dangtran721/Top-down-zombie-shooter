# 07 – Hero Start & Spawning

## Hero Start (`MAP-6`, ML07)
Mỗi map một điểm cố định. Ghi: Map ID, tọa độ chuẩn hóa, tọa độ world, hướng ban đầu (nếu cần), clearance vật cản / biên, đường tới vùng chính, phụ thuộc an toàn spawn, khung camera đầu. Không thêm safe zone, bất tử, hay random vị trí giữa các lượt.

| Map | World | Chuẩn hóa (u, v) | Clearance | Trạng thái |
| --- | --- | --- | --- | --- |
| M01 Jungle | (0, −0,5) | (0,500, 0,482) | ≥ 4,5 u không vật cản; cách biên vùng chơi 10,7 u | Provisional |
| M02 Desert | (0, 0) | (0,500, 0,500) | ≥ 5,5 u không vật cản; cách biên vùng chơi 11,2 u | Provisional |

## Spawn (Hybrid Spawning giữ nguyên, `SPW-5..7`, TDD `6-SPAWN`)
Map cố định không có nghĩa quái spawn ở điểm cố định. Không đổi số lượng, nhịp, khoảng cách an toàn spawn.

| Loại | Jungle pilot | Ghi chú |
| --- | --- | --- |
| Off-camera | Toàn vùng đi được ngoài khung camera (động) | Theo code hiện có |
| Ink River | Toàn dải sông 2,5 u (R1) | Theo code |
| Spawn Puddle | Ứng viên SP1 (−19, 1), SP2 (1, −9,3), SP3 (19,5, −2,5), SP4 (−9,5, 9) | Số lượng và vị trí cuối: P34, P59 |
| Boss Gate | Ứng viên BG1 (−11, −9), BG2 (11,5, 9,2), BG3 (19, 8,5) | Cạnh combat space; P34, P59 |
| Desert: Spawn Puddle | SP1 (−19,5, −8), SP2 (19,6, 0), SP3 (−2, 9,6), SP4 (9, −9,6) | Provisional |
| Desert: Boss Gate | BG1 (−16, 3), BG2 (15, 7,4), BG3 (2,5, −9,4) | Provisional |
Mỗi vị trí ghi: loại, quan hệ với biên, clearance vật cản, đường vào, khả năng nhìn thấy, quan hệ với Hero Start, phụ thuộc camera (`11`).
