# 10 – Performance & Quality

WebGL; ngân sách ở TDD mục 7 (Provisional); không đặt ngân sách mới khi chưa benchmark.
- Ưu tiên: animation nhẹ, VFX dùng chung (`docs/Combat-VFX-Spec/10`), pooling hiện có, preset feedback dùng lại, giới hạn effect đồng thời, LOD / culling hiện có (`6-ANIM-LOD`, `6-CULL`), bớt trang trí khi tải cao.
- Quality Low (`7-QUALITY`) được giảm: số afterimage, mật độ particle trang trí, trail phụ, sparkle nền, méo trang trí. Không giảm tới mức mất P0.
- Không flash quá mức. Tùy chọn accessibility (giảm shake, reduced motion) đề xuất riêng, chờ user duyệt.
