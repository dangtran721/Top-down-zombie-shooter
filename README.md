# 🧟‍♂️ Top Down Zombie Shooter

Một game **bắn súng top-down** được phát triển bằng **Unity**, nơi người chơi chiến đấu sống sót trước các đợt tấn công của zombie và boss.  
Dự án này được xây dựng với mục tiêu rèn luyện kỹ năng lập trình C#, tổ chức kiến trúc code trong Unity và áp dụng các **Design Pattern chuyên nghiệp** như EventBus, Singleton, Object Pooling và State Pattern.

---

## 🎮 Gameplay Overview
- **Mục tiêu:** sống sót qua các **wave** zombie và đánh bại **mini boss** xuất hiện định kỳ.  
- **Cơ chế chiến đấu:** người chơi có thể **di chuyển, dash, đổi súng**, nhặt vật phẩm và **nâng cấp chỉ số nhân vật** khi lên cấp.  
- **Mục tiêu ẩn:** thu thập đủ **50 ngôi sao** để kích hoạt chế độ **Cuồng Nộ — chuyển sang súng đặc biệt trong 5s rồi trở lại súng lục.

---

## 🧩 Core Features

### ⚔️ Combat System
- **2 loại quái:** chỉ số khác nhau.  
- **Mini Boss:** có khả năng **bắn đạn** và **dash** tấn công người chơi.  
- **Damage System:** xử lý sát thương qua **EventBus**, tách biệt logic UI – gameplay.  

### 🔫 Weapon System
- **2 loại súng chính** (pistol, shotgun/machinegun).  
- Sử dụng **ScriptableObject** để lưu thông tin (damage, rate, ammo type,...).  
- **Enum WeaponType** để switch nhanh giữa các súng.  
- Thu thập 50 ngôi sao → tự động chuyển sang súng đặc biệt trong 5 giây.

### 👤 Player System
- **Dash cơ bản** (vượt qua kẻ địch hoặc né đạn).  
- **Nhặt vật phẩm:**  
  - ❤️ **Máu:** hồi HP.  
  - ⭐ **Ngôi sao:** tích điểm cuồng nộ.  
- **EXP & Level Up:** khi đủ exp → hiển thị **popup 3 lựa chọn nâng cấp chỉ số** (tốc độ, damage, hoặc max hp).  

### 🧠 UI & State System
- Sử dụng **State Pattern** để quản lý **UI State** (MainMenu, Gameplay, Pause, Upgrade,...).  
- Popup, HUD, và XP bar được xử lý bằng **EventBus** → tách biệt với gameplay logic.

### ⚙️ Architecture
- **EventBus Pattern:** quản lý đa số sự kiện (damage, UI update, level up,...)  
- **Object Pooling:** tái sử dụng zombie, bullet, item → tối ưu performance.  
- **Singleton:** cho các manager (AudioManager, GameManager, UIManager, PoolManager).  
- **ScriptableObject:** quản lý dữ liệu vũ khí và nâng cấp.  

---

## 🧰 Technology Stack
- **Unity 2022.3 LTS**  
- **C# (.NET 4.x)**  
- **Cinemachine** (camera follow)  
- **Particle System** (vfx trúng đạn, dash, nổ,...)  
- **TextMeshPro** (UI nâng cấp)  

---

## 🚀 How to Run
1. Clone repository:
   ```bash
   git clone https://github.com/Zen721/Top-down-zombie-shooter.git
