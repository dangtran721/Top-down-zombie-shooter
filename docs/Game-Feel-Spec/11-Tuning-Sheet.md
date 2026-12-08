# 11 – Tuning Sheet

Trạng thái: **Confirmed** (direction user chốt) · **Proposed** (cách làm) · **Provisional** (số thử) · **Pending** (chờ dependency) · **Playtested** (đã thử thật). Không ghi Provisional thành Confirmed. Chưa có dòng nào Playtested.
Cột đầy đủ: Effect ID · Trigger · Target · Level · Animation type · Duration · Peak amplitude · Recovery · Easing · Camera · Hitstop · Particle preset · Audio · Stacking · Quality · Status · Playtest notes. Bảng dưới gộp cột cho gọn.

## Pilot (số Provisional, đơn vị: giây, tỉ lệ scale)
| ID | Trigger | Target | Lv | Kiểu / curve | Thời lượng · biên độ · hồi | Camera / hitstop | Stacking | Quality Low | Status |
| --- | --- | --- | --- | --- | --- | --- | --- | --- | --- |
| MV-01 Start lean | Bắt đầu di chuyển | Hero body | L1 | Rotate + stretch, ease-out | 0,08 · nghiêng 6°, scale Y 1,05 · 0,10 | Không / không | Restart | Giữ | Provisional; Pending rig (GFC6) |
| MV-02 Run bounce | Đang chạy | Hero body | L1 | Loop theo chu kỳ bước | Chu kỳ theo animation Run · nhún 3–4% chiều cao | Không / không | – | Giữ | Provisional |
| MV-03 Stop settle | Dừng | Hero body | L1 | Overshoot nhỏ | 0,12 · 3° / 3% · 0,10 | Không / không | Restart | Giữ | Provisional |
| WG-01 Recoil | Mỗi phát (`k_WeaponFired`) | Gun + tay | L1 | Lùi dọc nòng, ease-out; hồi overshoot nhỏ | 0,05 · 6% chiều dài súng · 0,10 | Không / không | Đè lên recoil cũ, trần 1× biên độ | Giữ | Provisional; Pending hook (GFC2) |
| WG-02 Muzzle | Mỗi phát | Muzzle | L1 | Splash nhỏ (Combat VFX 02) | 0,10 · – · – | Không | Tối đa 1 đang chạy / súng | Giữ | Proposed |
| EH-01 Normal hit | `k_EnemyHit` | Quái Normal | L2 | Flash + squash, ease-out | Flash 0,06 · squash 0,9 / 1,1 · 0,10 | Không / không | Refresh | Giữ flash, bớt particle | Provisional; Pending hook |
| DT-01 M1 + M2 | `k_EnemyDied` | Quái | L2 | Pop → melt → puddle → fade | Pop 0,08 · melt 0,25 · puddle giữ 0,5 · fade 0,6 | Không / không | Trần particle khi chết đông | Bớt giọt mực | Provisional; Pending hook |
| DS-01 Dash stretch | `k_PlayerDashed` | Hero body | L3 | Stretch theo hướng, ease-out → hồi ease-in-out | Suốt dash · scale dọc hướng 1,15 / ngang 0,9 · 0,10 | Camera nhẹ candidate / không | Restart | Giữ | Provisional; Pending rig, hook |
| DS-02 Afterimage | Trong dash | Hero | L3 | Bản sao hình mờ dần | 2–3 bản, mỗi bản 0,12 | Không | Trần 3 bản | 1 bản | Provisional |
| DS-03 Jets + lines | Trong dash | Nozzle, Hero | L3 | HV01, HV04 | Theo dash · – · fade 0,15 | – | 1 bộ / Hero | Bớt speed line | Proposed |
