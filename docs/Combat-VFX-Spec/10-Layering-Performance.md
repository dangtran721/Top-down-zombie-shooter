# 10 – Layering & Performance

## World layer (candidate; không áp cứng, không đổi sorting / collider hiện hành)
1 Ground / Paper · 2 Ground decoration · 3 Ink stains · 4 Ground VFX (Water Zone, Death Puddle) · 5 Pickup shadow · 6 Pickup · 7 Hero / Enemy · 8 Projectile · 9 Contact VFX · 10 Character state overlay · 11 Floating feedback · 12 HUD.
Boss Telegraph luôn đọc được trên Water Zone, Death Puddle, particle (đặt trên lớp 4 và có viền rõ; vị trí lớp cuối cùng chốt khi dựng).

## Mẫu đặc tả mỗi VFX
Coordinate space · Anchor · Pivot · Attachment · Draw layer · Relative scale · Orientation · Spawn condition · End condition.

## Performance
- Ưu tiên: atlas chung, material chung, pooling, particle preset dùng lại, tween đơn giản, shader chung, line renderer cho tia (W04), LOD / culling hiện hành (TDD `6-ANIM-LOD`, `6-CULL`, `7-QUALITY`).
- Không Spine cho projectile, splash, vụn, telegraph đơn giản. Không material instance riêng cho từng quái / particle. Không particle system phức tạp cho mỗi viên đạn.
- Ngân sách lấy từ TDD mục 7 (đang Provisional). Số particle, thời lượng, số hiệu ứng đồng thời, ngưỡng LOD: ghi Provisional tới khi benchmark (Batch 12).
- Giảm chất lượng (Quality Low): được bớt particle phụ, trail trang trí, sparkle; **không** bớt telegraph, không làm sai phạm vi hay trạng thái gameplay.
