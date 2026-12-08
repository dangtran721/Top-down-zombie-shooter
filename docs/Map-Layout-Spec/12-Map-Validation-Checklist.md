# 12 – Map Validation Checklist

Không ghi Playtested / Ready for Production khi chưa kiểm trong Unity. Kết quả tóm tắt ở `docs/Project Status.md`.

## Gameplay
- [ ] Mật độ trong khoảng ML04 (đo bằng footprint thật).
- [ ] Một vùng đi được liền; Hero tới mọi vùng chính (`MAP-2`, R13); không chỗ an toàn tuyệt đối.
- [ ] Normal, Heavy không kẹt; Phasing không vượt biên; boss tới được Hero ở mọi combat space.
- [ ] Không ngõ cụt gây chết không tránh được; khe hẹp đã kiểm với collider thật.
- [ ] Hero Start đúng `MAP-6`; spawn theo luật hiện hành, không đổi khoảng cách an toàn.
- [ ] Tường vô hình không xa mép sông hình ảnh (`05`).

## Art
- [ ] Ground, decoration kém nổi hơn gameplay object; telegraph, pickup, projectile đọc rõ (`09`).
- [ ] Đảo không trông copy-paste; vật cản nhìn ra là không đi qua; trang trí không giống vật cản.

## Performance
- [ ] Sprite tĩnh, atlas, material dùng chung; không hàng trăm GameObject / collider thừa; không ảnh nền khổng lồ một khối.
- [ ] Không đặt ngân sách mới khi chưa benchmark (TDD mục 7).
