# 05 – Destruction Feel (Pilot: M1 + M2)

Cần: `00`; hình và sequence ở `docs/Combat-VFX-Spec/07` (không chép lại). GF05: dùng death đã chốt.

## Cảm giác (Proposed)
- M1 + M2 (**pilot**): "pop" mực nhỏ có lực (ease-out nhanh) → thân co xuống, tan (ease-in) → vũng mực đọng → fade chậm hơn. Nhịp: nhanh lúc đầu, chậm lúc cuối để mắt kịp thấy.
- M3: nét chà → thân biến mất theo mask → vụn tẩy → biến mất. Cần nguồn kết liễu (README GFC8).

## Chết hàng loạt
- Mỗi quái vẫn có death nhận ra được; bớt particle trang trí khi đông.
- Không cộng dồn shake theo số quái chết; không phát mọi âm death ở âm lượng tối đa (audio dependency); không che Hero, telegraph.
- Không thêm nổ dây chuyền hay sát thương vùng khi chết.

## Boss death
Phiên bản mạnh hơn của death; L5 (`09`); không cinematic, không pause gameplay, không slow motion; đồng bộ wave và state thật.
Tuning: `11` (DT-*).
