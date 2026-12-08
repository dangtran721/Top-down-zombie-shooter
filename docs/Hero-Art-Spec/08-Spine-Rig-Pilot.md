# 08 – Spine Rig Pilot

Cần: Module 01–05. Trạng thái: chờ asset; chặn bởi Spine license / version (TDD `6-ANIM-BACKEND`, Pending của user).
Quyết định kỹ thuật thuộc TDD (Batch 11: Hero + một Common Monster). Module này chỉ là candidate phía art; không ghi đè TDD.

## Hierarchy candidate
Root → Body → Head → Hat; Body → Arm L, Arm R → Hand / Weapon; Root → Leg L, Leg R; Body → Jetpack Mount → Nozzle L, Nozzle R.

## Kiểm
Joint overlap; draw order theo hướng (Module 04); attachment alignment (grip, muzzle, nozzle); súng xoay 360°; Equipment tách được; Run kết hợp Aim; Defeat pose; nét scribble không méo khi xoay / deform; tái sử dụng rig cho Main Menu, gameplay, Game Over; WebGL performance theo TDD (`6-ANIM-LOD`, ngân sách ở Project Status).

## Không làm
Không yêu cầu AI gen ảnh tạo skeleton Spine. Không tuyên bố có rig khi mới có PNG. Không cài Spine khi chưa có duyệt license, version.
