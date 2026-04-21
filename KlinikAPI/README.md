Nama : Novelia Dwi Arisanti
NIM : 242410102093
Kelas : PAA B
Link Vidio : https://youtu.be/asufASfIQLs



KlinikAPI
Sistem REST API untuk manajemen klinik yang mencakup pengelolaan data Dokter, Pasien, dan Jadwal Praktik. Dibangun menggunakan ASP.NET Core Web API dengan autentikasi JWT dan koneksi ke database relasional.

Deskripsi Project
KlinikAPI adalah REST API yang dirancang untuk mendukung operasional klinik secara digital. API ini memungkinkan pengelolaan data dokter, pendaftaran pasien, serta penjadwalan praktik dokter secara terstruktur. Semua endpoint dilindungi autentikasi JWT dan menggunakan parameterized query untuk keamanan database.
Domain: Sistem Manajemen Klinik

Teknologi yang Digunakan
1. Bahasa: C#
2. Framework: ASP.NET Core Web API (.NET 8)
3. Database: PosgreSQL
4. Dokumentasi: APISwagger UI

Langkah Instalasi & Cara Menjalankan
1. Menginstall:
- .NET 8 SDK
- MySQL Server atau SQL Server
- Visual Studio 2022 (atau VS Code)
- Git

2. Konfigurasi Connection String
Buka file appsettings.json dan sesuaikan connection string dengan konfigurasi database lokal

3. Menjalankan Project
Via Visual Studio 2022:
- Buka file KlinikAPI.sln
- Tekan F5 atau klik tombol Run

4. Membuka Swagger UI
Setelah aplikasi berjalan, buka browser dan akses:
https://localhost:7235

Daftar Endpoint
A. Dokter : Get, Post, Get(id), Put, Delete
B. Pasien : Get, Post, Get(id), Put, Delete
C. Jadwal : Get, Post, Get(id), Put, Delete

Format Response
Semua endpoint mengembalikan response JSON dengan format konsisten:
	-Sukses:
			json{
				"status": "success",
				"data": { }
				}
	-Error:
			json{
				"status": "error",
				"message": "Pesan error yang informatif"
				}
Struktur Project
KlinikAPI/
├── KlinikAPI/
│   ├── Controllers/
│   │   ├── DokterController.cs
│   │   ├── PasienController.cs
│   │   ├── JadwalController.cs
│   │   └── AuthController.cs
│   ├── Models/
│   │   ├── Dokter.cs
│   │   ├── Pasien.cs
│   │   └── Jadwal.cs
│   ├── Data/
│   │   └── DatabaseContext.cs
│   ├── appsettings.json
│   ├── Program.cs
│   └── KlinikAPI.csproj
├── database.sql
├── KlinikAPI.sln
└── README.md





