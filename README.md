# Cutbitfarm - Platform Manajemen & Edukasi Ayam Ekor Lidi

Cutbitfarm adalah sebuah aplikasi web komprehensif berbasis **ASP.NET Core MVC** yang dirancang untuk memfasilitasi peternakan Ayam Ekor Lidi. Platform ini berfungsi ganda sebagai portal edukasi publik dan sistem manajemen inventaris katalog produk untuk administrator.

## Fitur Utama

### 1. Portal Publik (Pengunjung)
- **Halaman Edukasi:** Informasi lengkap mengenai karakteristik dan cara perawatan Ayam Ekor Lidi.
- **Katalog Produk:** Etalase dinamis yang menampilkan produk ayam (bahanan, indukan, dll). Pemesanan terintegrasi langsung dengan WhatsApp (Direct WhatsApp Link).
- **Galeri Video Edukasi:** Menampilkan video pembelajaran dari YouTube. Video yang pertama kali ditambahkan secara otomatis menjadi **Video Unggulan** di posisi teratas, sedangkan video lainnya akan masuk ke dalam *grid* koleksi.
- **Desain Modern & Responsif:** Antarmuka pengguna (UI) dibangun dengan Bootstrap 5, menampilkan desain *flat/border-gray-200*, sudut melengkung halus (*md-radius*), tipografi **Poppins**, dan efek *hover* yang dinamis.

### 2. Admin Panel (Manajemen Backend)
- **Otentikasi & Keamanan:** Menggunakan ASP.NET Core Identity dengan sistem *Role-Based Access Control* (hanya untuk "Admin"). Sesi login bersifat persisten (tetap aktif) hingga 30 hari (*Sliding Expiration*). Otomatis mengarahkan admin yang sudah *login* kembali ke dashboard jika mengakses halaman login.
- **Dashboard Data Real-time:** Menampilkan ringkasan statistik yang akurat, seperti Total Produk, Total Video Edukasi, dan Total Administrator yang terdaftar.
- **Kelola Katalog (CRUD Produk):** 
  - Penambahan, pengeditan, dan penghapusan produk menggunakan sistem **Modals** (tanpa berpindah halaman).
  - Mendukung unggah gambar (*Image Upload*) dengan validasi format (.jpg, .png) dan batasan ukuran memori maksimal 2MB.
- **Kelola Video (CRUD Video):**
  - Manajemen *link* video edukasi dari YouTube menggunakan Modals.
  - **Auto-Converter:** Admin cukup melakukan *copy-paste* link reguler YouTube atau link "Share" pendek, sistem di *backend* akan secara otomatis mengonversinya menjadi URL "Embed" yang aman untuk dimuat di *iframe*.
- **Notifikasi Global:** Menggunakan **Toastr.js** untuk memberikan umpan balik visual (*Success/Error*) yang elegan di setiap interaksi data.

## Teknologi yang Digunakan

*   **Framework:** .NET 8 / ASP.NET Core MVC
*   **Database:** MySQL (via Pomelo.EntityFrameworkCore.MySql)
*   **ORM:** Entity Framework Core (EF Core)
*   **Authentication:** ASP.NET Core Identity
*   **Frontend:** HTML5, CSS3, JavaScript
*   **UI Library:** Bootstrap 5, Bootstrap Icons
*   **Font:** Google Fonts (Poppins)
*   **Notifikasi:** Toastr.js

## Persyaratan Sistem (*Prerequisites*)

Pastikan sistem Anda sudah menginstal perangkat lunak berikut:
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download) atau versi terbaru.
- [MySQL Server](https://dev.mysql.com/downloads/mysql/) (Dapat menggunakan Laragon, XAMPP, atau langsung).
- Code Editor seperti Visual Studio 2022 atau Visual Studio Code.

## Panduan Instalasi & Menjalankan Proyek

**1. Kloning Repositori**
```bash
git clone https://github.com/NauvalAssidq/cutbitfarm_ta.git
cd cutbitfarm_ta
```

**2. Konfigurasi Database**
Buka file `appsettings.json` dan pastikan konfigurasi `DefaultConnection` sudah sesuai dengan kredensial MySQL lokal Anda:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Port=3306;Database=cutbitfarm_db;User=root;Password=;"
}
```

**3. Migrasi Database**
Buka terminal di root direktori proyek, lalu jalankan perintah Entity Framework Core untuk membuat skema tabel database:
```bash
dotnet ef database update
```
*(Catatan: Migrasi ini juga akan menjalankan fungsi Seeding yang secara otomatis membuat satu akun Admin default).*

**4. Menjalankan Aplikasi**
Jalankan proyek menggunakan .NET CLI:
```bash
dotnet run
```
Akses aplikasi melalui browser di alamat yang tertera pada terminal (biasanya `http://localhost:5xxx` atau `https://localhost:7xxx`).

## Kredensial Akses Default (Administrator)

Sistem akan melakukan generate akun secara otomatis (*Seeder*) saat pertama kali aplikasi dijalankan. 
- **Email:** `admin_ikhsan@cutbitfarm.com`
- **Password:** `admin_21_Cutbitfarm_ikhsan`
*(Gunakan kredensial ini untuk login melalui `/Account/Login` dan masuk ke halaman Dashboard).*

## Struktur Arsitektur Utama

- `/Controllers/` - Berisi logika aplikasi (*HomeController* untuk publik, *AdminController*, *KatalogController*, *VideoController*, dan *AccountController*).
- `/Views/Shared/` - Berisi tata letak utama (`_Layout.cshtml` untuk publik, `_LayoutAdmin.cshtml` untuk backend) serta komponen modular seperti `_Sidebar.cshtml` dan `_Topbar.cshtml`.
- `/Views/Katalog/` & `/Views/Video/` - Berisi tampilan untuk manajemen data yang diimplementasikan menggunakan arsitektur Modal pada halaman *Index*.
- `/Models/` - Skema entitas database (`Product.cs`, `Video.cs`).
- `/wwwroot/` - Berisi aset statis, termasuk CSS dan direktori *upload* gambar produk.

---
**Dibuat untuk memajukan peternakan dan pengetahuan tentang Ayam Ekor Lidi di Indonesia.**
