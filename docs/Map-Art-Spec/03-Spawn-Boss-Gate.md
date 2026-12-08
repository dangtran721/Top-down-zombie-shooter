# 03 – Spawn Puddle và Boss Gate

Phụ thuộc: 00, 02; GDD `SPW-5` (nguồn spawn), `SPW-6` (Emerging), `SPW-7` (Boss Gate: Warning → Emerging → Active), `MAP-1`. VFX quái trồi lên, Ink Melt thuộc `docs/Enemy-Art-Spec/06` (MA3).

## ENV-S04 Spawn Puddle (Manifest G02)
- Vũng mực trên mặt giấy, oval bất quy tắc, top-down; tâm đậm, mép gợn sóng; idle ripple nhẹ.
- Tách: base puddle, ripple, emerging VFX (emerging dùng chung với Enemy spec 06).
- Khác Death Puddle (vũng khi quái chết, chỉ là VFX, `MAP-1`).
- Source 512², pivot giữa.

## ENV-S05 Boss Gate (đề xuất Manifest G10)
- Điểm mực lớn, dạng xoáy hoặc vũng đậm hơn Spawn Puddle; silhouette đủ khác Spawn Puddle. Không phải cổng đá fantasy.
- Trạng thái hình ảnh: inactive, warning, active. Warning dễ nhận ra giữa combat.
- Tách: base, swirl, warning, emergence effect.
- Art không quyết timing hay phạm vi cảnh báo (thời lượng là B52 và code; event `BossGateWarning` theo `docs/UI-Contract.md` mục 3).
- Source 512², pivot giữa.

- Ranh giới nghĩa giữa các hiệu ứng mực (Spawn Puddle, Death Puddle, Boss Gate Warning, Telegraph): `docs/Combat-VFX-Spec/09`.
