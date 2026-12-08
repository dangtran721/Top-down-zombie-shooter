# Bản build WebGL

Ngân sách: TDD mục 7. File này ghi số đo chi tiết; Project Status chỉ ghi tóm tắt.

## Lần 1 — 2026-12-09

**Điều kiện:** commit `e975a8c`, Unity 6000.3.30f1, build Release (`BuildOptions.None`), nén Brotli (cài đặt project), một scene `NewScene.unity`. Build trên một bản clone riêng (`~/.cache/ink-panic-webgl/proj`) để project chính giữ nguyên nền tảng Linux. Lệnh:

```
Unity -batchmode -projectPath <clone> -buildTarget WebGL -executeMethod WebGLBuild.Run -quit -logFile <log> -webglOutput <out> -webglReport <file>
```

**Kết quả build:** Succeeded, 0 lỗi, 0 cảnh báo; thời gian build 1561 s (thêm khoảng 8 phút import project lần đầu trên bản clone).

| File | Dung lượng (nén Brotli) |
| --- | --- |
| `out.data.br` | 21,4 MB |
| `out.wasm.br` | 9,5 MB |
| `out.framework.js.br` | 0,08 MB |
| `out.loader.js` | 0,03 MB |
| **Tổng** | **≈ 31 MB** |

So với ngân sách "Dung lượng build ≤ ~50 MB nén": **đạt**.

Asset người dùng chưa nén 33,1 MB: Textures 17,4 MB (52,5%), Sounds 13,3 MB (40,3%), Shaders 0,9 MB, khác 1,0 MB. Lớn nhất:

| Asset | Chưa nén |
| --- | --- |
| `04AudioSound/MenuMusic/electro-zombies-371569.mp3` | 3,5 MB |
| `04AudioSound/MenuMusic/post-apocalypse-music-238598.mp3` | 3,2 MB |
| `04AudioSound/egypt-egyptian-desert-music-263086.mp3` | 2,7 MB |
| Splash Screen Unity Logo (built-in) | 2,7 MB |
| `06Art/UI/GameOver/ink_edge.png` | 2,1 MB |
| `06Art/UI/MainMenu/ink_border.png` | 2,0 MB |
| `Minifantasy_Dungeon_Music/.../Goblins_Den_(Regular).wav` | 1,4 MB |
| `ZombieShooter/.../spookybass.wav` | 1,3 MB |
| `Minifantasy_Dungeon_Music/.../Goblins_Dance_(Battle).wav` | 1,2 MB |

Gợi ý nếu cần giảm (chưa làm, cần duyệt): nhạc nền dạng streaming hoặc nén mạnh hơn, hai file `.wav` của nhạc cũ, kích thước texture UI lớn (`ink_edge`, `ink_border`).

**Chưa đo được:** trình duyệt tích hợp của app không có WebGL ("Your browser does not support WebGL"), nên chưa có số FPS, frame time, RAM, thời gian tải tới Main Menu. Bản Release không có phím test (F1–F6 chỉ có trong Editor / Development build), nên kịch bản đo của TDD (3 Sub Weapon, 3 Sticker cấp cao, Powered, 300 quái trên Jungle) cần một chế độ benchmark hoặc một Development build riêng.
