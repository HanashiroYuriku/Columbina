# Roadmap Enhancement — Columbina

Baseline: tag `v1.0.0` / branch `v1` (commit `b98b2b1`). Sampai E2 dikerjakan di branch `feat/...`/`fix/...` lalu di-merge; sejak 2026-12-14 langsung di `main` (satu atau beberapa commit per stage).

Status: ⬜ belum · 🟡 jalan · ✅ selesai · ⏸ ditunda

## Ringkasan stage

| # | Stage | Branch | Isi temuan | Status |
|---|-------|--------|------------|--------|
| E0 | Fondasi: tag `v1.0.0`, branch `v1`, roadmap | – | – | ✅ |
| H1 | Hotfix bug kritis | `fix/critical` | B1, B2, K1, B8 | ✅ |
| E1 | Strict build & rapikan paket/template | `feat/strict-build` | T1, K9 | ✅ |
| E2 | Infrastruktur test (unit + integration) | `feat/tests` | P1, A5, K10 | ✅ |
| E3 | CI (GitHub Actions) | `main` | – | ⬜ |
| E4 | Error handling & logging | `main` | B3, B4, B9, L4, P2, P5 | ⬜ |
| E5 | Domain invariant & batas layer | `main` | B5, B6, B7, L1, L2, L3, L5, L6 | ⬜ |
| E6 | Docker & konfigurasi | `main` | K2, K6, P4 | ⬜ |
| E7 | Hardening auth | `main` | K3, K4, K5, K7, K8 | ⬜ |

Urutan: bug kritis dulu (H1) → strict build → test + CI sebelum refactor perilaku (E4–E5) supaya regresi tertangkap → Docker → hardening auth (butuh test yang sudah ada).

## Catatan lanjut (update 2026-12-14)

### Sudah
- E0: tag `v1.0.0` + branch `v1` (commit `b98b2b1`) sudah di GitHub.
- H1 (`fix/critical`) dan E1 (`feat/strict-build`) sudah di-merge ke `main`.
- Build: strict 0 warning, `dotnet format --verify-no-changes` bersih, 0 paket rentan.
- E2 (`feat/tests`) selesai 2026-12-14: 40 unit test, 14 integration test (MySQL 8.4 via Testcontainers), 7 architecture test, semua lolos. Integration test sekaligus memverifikasi poin 1–4 di bawah terhadap MySQL sungguhan (migration, seed admin, 403 untuk role `User`, pagination).

### Belum terverifikasi (butuh MySQL)
Poin 1–4 sudah dicakup integration test E2 (container MySQL 8.4). Yang belum: menjalankannya manual terhadap MySQL lokal (Laragon 8.4.3 di laptop ini).
H1 dan E1 baru diuji tanpa database (cek model vs snapshot, SQL migration, API start). Setelah MySQL siap, cek:
1. `dotnet ef database update` jalan dan tabel `Users` punya kolom `CreatedAt` (bukan `CreateAt`).
2. API start dengan `SeedAdmin__Password` → log "First admin account ... created".
3. Login admin → `POST /api/v1/user` berhasil; login sebagai role `User` → endpoint yang sama 403.
4. `GET /api/v1/user?pageNumber=1&pageSize=10` jalan (query pakai `CreatedAt`, MySqlConnector 2.6.2 / Pomelo 8.0.3).

### Setup laptop (sekali per laptop)
1. Install **MySQL Server 8.4 LTS** (Community, MSI; butuh *Visual C++ Redistributable 2015–2022 x64*). Hindari versi 9.x/26.x: Pomelo 8 dibuat untuk MySQL 8.x. Jangan install di laptop kantor (butuh admin, ikut aturan IT).
2. Buat DB & user (laptop yang DB-nya sudah ada: **drop dulu**, karena `InitialCreate` berubah):
   ```sql
   DROP DATABASE IF EXISTS columbina_db;
   CREATE DATABASE columbina_db CHARACTER SET utf8mb4;
   CREATE USER IF NOT EXISTS 'columbina'@'localhost' IDENTIFIED BY 'ColumbinaPassword';
   GRANT ALL PRIVILEGES ON columbina_db.* TO 'columbina'@'localhost';
   ```
   DBeaver: kalau muncul `Public Key Retrieval is not allowed`, set driver property `allowPublicKeyRetrieval=true` (dan `useSSL=false` untuk lokal).
3. Dari folder repo: `dotnet tool restore` lalu `dotnet ef database update --project src/Columbina.Infrastructure --startup-project src/Columbina.API`.
4. Jalankan API dengan password seed lewat env var: `$env:SeedAdmin__Password = "..."` (PowerShell), lalu login `admin@columbina.local`.
5. Untuk E2 (integration test via Testcontainers) perlu **Docker Desktop** di laptop yang dipakai.

### Berikutnya: E3 — CI
1. GitHub Actions di runner ubuntu (Docker sudah ada untuk Testcontainers): `dotnet tool restore` → `dotnet format --verify-no-changes` → `dotnet build` → `dotnet test` → `dotnet list package --vulnerable --include-transitive` (gagalkan job kalau ada temuan).
2. SDK dari `global.json` (`actions/setup-dotnet` dengan `global-json-file`). Catatan: `global.json` di repo `8.0.423`; di laptop ini sempat diubah lokal ke `10.0.400` (tidak di-commit).
3. Opsional: `dotnet new install .` + `dotnet new columbina` + build & test hasil generate.

---

## H1 — Hotfix bug kritis
- **B1** migration tidak sinkron dengan model.
- **B2** batas panjang email.
- **K1** celah otorisasi create user.
- **B8** seed admin pertama.

## E1 — Strict build
- `Directory.Build.props`: `TargetFramework`, `Nullable`, `ImplicitUsings`, `TreatWarningsAsErrors`, `AnalysisLevel=8.0-recommended`, `EnforceCodeStyleInBuild` (+ `GenerateDocumentationFile` supaya IDE0005 jalan saat build, CS1591 dimatikan). Duplikasi dihapus dari tiap `.csproj`.
- `.editorconfig`: IDE0005 (using tak terpakai), file-scoped namespace, `_camelCase` untuk field privat → warning. CA1848 & CA1725 diturunkan ke suggestion, CA1000 dimatikan (alasan ditulis di file). Folder `Migrations/` dianggap generated code.
- Central Package Management (`Directory.Packages.props`) + transitive pinning:
  - ASP.NET Core & EF Core semua 8.0.34 (sebelumnya campur 8.0.11 dan 8.0.34 dari wildcard `8.0.*`).
  - `Microsoft.Extensions.*` di 9.0.23: tidak bisa 8.x karena Cortex.Mediator 3.x butuh ≥ 9.0.3.
  - `Microsoft.IdentityModel.*` semua 8.21.0 (sebelumnya `Protocols.OpenIdConnect` tertinggal di 7.1.2).
  - Serilog kembali ke jalur 8.x; Application pakai `*.Abstractions`, bukan paket DI penuh.
  - Paket tak terpakai dihapus: `Microsoft.Extensions.Diagnostics.HealthChecks.EntityFrameworkCore`, `Microsoft.Extensions.DependencyInjection` (Application & Infrastructure).
- `dotnet-ef` di-pin per repo (`.config/dotnet-tools.json`, 8.0.34).
- Warning analyzer yang muncul diperbaiki: CA1805 (`BaseEntity`), CA1816 (`DbTransactionManager`), CS1587 (`GlobalExceptionHandler`), CA1305 (`Program.cs`), IDE0005 (`CreateUser.cs`).
- `dotnet format` diterapkan (baris akhir file di 42 file) → `dotnet format --verify-no-changes` bersih, siap untuk CI.
- **T1** exclude template, **K9** paket rentan.

## E2 — Infrastruktur test
- **P1**: `ServerVersion.AutoDetect` diganti `ServerVersion.Parse(configuration["Database:ServerVersion"])` (default `8.4.0-mysql` di `appsettings.json`; startup gagal dengan pesan jelas kalau kosong).
- `tests/Columbina.Tests` (placeholder) dihapus, diganti:
  - `Columbina.UnitTests` (Domain + Application, mock NSubstitute): `User`, validator & handler `CreateUser`, `GetUserById`, `Login`, `RefreshToken`, `PagedList`.
  - `Columbina.IntegrationTests` (API + MySQL 8.4 via Testcontainers): satu container + satu `WebApplicationFactory` per run (`ApiTestGroup` collection), migration dijalankan sebelum host start supaya `AdminSeeder` jalan. Test: login/refresh (rotasi, token lama ditolak, tanpa cookie), create (201, duplikat, 401, 403 role `User`), get by id 404 ProblemDetails, pagination, health. Data unik per test, bukan reset DB.
  - `MigrationSnapshotTests`: model EF vs snapshot migration terakhir (cegah B1), tanpa DB. Sudah dicoba gagal saat `UpdatedAt` dibuat nullable tanpa migration.
  - `Columbina.ArchitectureTests` (NetArchTest): arah dependensi antar layer + cek konstanta namespace cocok dengan assembly.
- `public partial class Program;` di `Program.cs` untuk `WebApplicationFactory<Program>`.
- Paket test: xunit.v3 4.0.4, xunit.runner.visualstudio 4.0.2, Microsoft.NET.Test.Sdk 18.13.0, coverlet.collector 10.1.1, NSubstitute 6.2.0, Microsoft.AspNetCore.Mvc.Testing 8.0.34, Testcontainers.MySql 4.17.0, NetArchTest.Rules 1.3.2. Pin `System.Net.Http`/`System.Text.RegularExpressions` dihapus (tidak ditarik lagi). Tanpa FluentAssertions (v8 berlisensi komersial).
- `tests/Directory.Build.props` (pengaturan bersama, `OutputType=Exe` untuk xunit v3) dan `tests/.editorconfig` (CA1707 off: nama test `Method_Scenario_Result`).
- `global.json`: `"test": { "runner": "Microsoft.Testing.Platform" }`. SDK 10 menolak `dotnet test` mode VSTest untuk xunit v3; SDK 8 mengabaikan setting ini.
- **K10** di-pin di stage ini karena ditemukan saat cek paket rentan.
- Test yang mengunci perilaku sekarang dan **harus diubah** di stage berikutnya: validasi gagal → 400 (E4 jadi 422), email duplikat → 400 (E5/L2 jadi 409).

## E3 — CI
- GitHub Actions: restore → `dotnet format --verify-no-changes` → build (strict) → test (runner ubuntu sudah punya Docker untuk Testcontainers).
- Opsional: `dotnet new install .` + `dotnet new columbina` + build hasil generate, supaya template-nya ikut teruji.

## E4 — Error handling & logging
Di [GlobalExceptionHandler.cs](../src/Columbina.API/Handlers/GlobalExceptionHandler.cs) dan sekitarnya:
- Semua exception di-log `LogError` termasuk 4xx → warning untuk 4xx, error hanya 5xx.
- Satu error tercatat sampai 3 kali (`RequestLoggingMiddleware`, `Command/QueryLoggingBehavior`, handler) → lihat **P5**.
- `WriteAsJsonAsync` → content-type `application/json`, bukan `application/problem+json`; tidak ada `traceId`. Pakai `IProblemDetailsService` (sudah ada `AddProblemDetails()`).
- Mapping exception → status dirapikan; tambah `ForbiddenException`; link `type` ke RFC 9110; hapus komentar `///` nyasar.
- `AuthController.Refresh` mengembalikan objek anonim (typo `messsage`) → ProblemDetails.
- `Program.cs`: `Log.Fatal("...{err}", e)` → exception jadi argumen pertama supaya stack trace tercatat.

## E5 — Domain invariant & batas layer
- [User](../src/Columbina.Domain/Entities/User.cs): constructor dan method update belum menjaga apa pun (string kosong, email tidak valid, expiry lampau). Tambah guard → domain exception (jenis & status ditentukan lewat ADR).
- Normalisasi email/username (trim + lowercase) di entity.
- [BaseEntity](../src/Columbina.Domain/Common/BaseEntity.cs): `Id`, `CreatedAt`, `IsDeleted`, dll. masih `public set` → `private`/`protected set`.
- `CreateUserCommand.Role` jadi enum `Role` (model binding + `JsonStringEnumConverter` sudah ada), hapus `Enum.Parse` di handler.
- `TimeProvider` menggantikan `DateTime.UtcNow` supaya invariant waktu bisa dites.

## E6 — Docker & konfigurasi
- `Dockerfile` multi-stage (sdk → aspnet, user non-root), `.dockerignore`, `docker-compose.yml` (API + MySQL + healthcheck), konfigurasi via env var.
- Strategi migrasi di container (`dotnet ef migrations bundle` atau migrate saat start khusus Development) — catat di ADR.

## E7 — Hardening auth
Lihat K3–K8.

---

## Daftar temuan

### Bug (B)
| # | Temuan | Prioritas | Stage |
|---|--------|-----------|-------|
| B1 | **Migration tidak sinkron dengan model.** Commit `46ef381` me-rename `BaseEntity.CreateAt` → `CreatedAt` tanpa migration baru; `InitialCreate` + snapshot masih membuat kolom `CreateAt`. Database yang dibuat dari migration tidak punya kolom `CreatedAt`, padahal EF memakainya di `INSERT` dan `GetAllAsync` (`OrderByDescending(u => u.CreatedAt)`) → error SQL → 500. | Kritis | H1 |
| B2 | Validator `CreateUser` tidak membatasi panjang email, sedangkan kolom `varchar(150)` → email > 150 karakter lolos validasi lalu gagal di DB → 500. Batas panjang ditulis dua kali (validator & EF config) dan sudah tidak sama. | Tinggi | H1 |
| B3 | Input pagination tidak divalidasi: `pageSize=0` → pembagian nol di `PagedList` (`TotalPages` jadi nilai aneh); `pageNumber<=0` → `Skip` negatif, kemungkinan 500. `ValidationBehavior` hanya terpasang untuk command, tidak untuk query. | Tinggi | E4 |
| B4 | Bentuk respons 400 tidak seragam: body JSON rusak, `id` bukan GUID, atau tipe salah ditangani otomatis oleh `[ApiController]` (format `ValidationProblemDetails` bawaan), beda dengan format dari `GlobalExceptionHandler`. Route `{id}` juga belum `{id:guid}`. | Sedang | E4 |
| B5 | `GetAllAsync` hanya order by `CreatedAt` → kalau ada nilai sama, urutan antar halaman tidak stabil (data bisa dobel/hilang). Tambah `ThenBy(Id)`. Komentarnya juga salah ("Order by username"). | Sedang | E5 |
| B6 | `UpdatedAt` non-nullable dengan default `DateTime.MinValue` → baris baru tersimpan `0001-01-01`. Jadikan `DateTime?`. | Rendah | E5 |
| B7 | Soft delete setengah jadi: `IsDeleted` tidak pernah difilter (tidak ada global query filter), sementara `IUserRepository.Delete` melakukan hard delete. Audit `CreatedBy`/`UpdatedBy` tidak pernah diisi. Usulan: `SaveChangesInterceptor` + `ICurrentUserService` + query filter. | Sedang | E5 |
| B8 | Tidak ada akun awal: membuat user butuh login, tapi database baru tidak punya user sama sekali. Setelah K1 (khusus Admin) jadi tidak bisa dipakai. Solusi: `AdminSeeder` membuat admin pertama dari konfigurasi `SeedAdmin` saat startup kalau belum ada Admin; password lewat env var. | Kritis | H1 |
| B9 | `appsettings.json` meminta enricher Serilog `WithMachineName` dan `WithThreadId`, tapi paket `Serilog.Enrichers.Environment`/`Serilog.Enrichers.Thread` tidak terpasang → kedua field tidak pernah muncul di log. Pasang paketnya atau hapus dari konfigurasi. | Rendah | E4 |

### Keamanan (K)
| # | Temuan | Prioritas | Stage |
|---|--------|-----------|-------|
| K1 | **Celah otorisasi**: `POST /api/v1/user` hanya `[Authorize]`, jadi user role `User` bisa membuat user `Admin`. | Kritis | H1 |
| K2 | Secret di repo: JWT secret dan password DB di `appsettings.json` → user-secrets / env var + validasi options saat startup (`ValidateOnStart`, panjang secret minimal). | Tinggi | E6 |
| K3 | Enumerasi user lewat timing: kalau email tidak ditemukan, `Login` langsung gagal tanpa BCrypt → respons jauh lebih cepat daripada email terdaftar dengan password salah. Verifikasi ke dummy hash supaya waktunya setara. | Sedang | E7 |
| K4 | Refresh token disimpan plaintext dan dicari langsung; satu token per user (login di perangkat lain memutus sesi sebelumnya); rotasi tanpa deteksi pemakaian ulang; tidak ada logout (`RevokeRefreshToken` belum dipakai); cookie tanpa `Path`. Usulan: simpan hash, entity `RefreshToken` terpisah kalau butuh multi-device, endpoint logout. | Sedang | E7 |
| K5 | Rate limiting untuk `/auth/login` dan `/auth/refresh` (built-in `AddRateLimiter`). | Sedang | E7 |
| K6 | `/api/health` anonim dengan `UIResponseWriter` → detail & pesan exception DB terbuka ke publik. Pisah `live` (anonim, tanpa detail) dan `ready` (detail, dibatasi). | Sedang | E6 |
| K7 | `ClockSkew` JWT default 5 menit → access token 15 menit efektif berlaku 20 menit. Set eksplisit. | Rendah | E7 |
| K9 | Paket rentan sejak v1: `MySqlConnector` 2.3.5 (password DB bisa bocor ke MITM pada mode TLS zero-config, GHSA-473q-m89c-ghf8, fix 2.6.1) di semua proyek; `System.Net.Http` 4.3.0 & `System.Text.RegularExpressions` 4.3.0 (High) di proyek test. Di-pin ke versi aman lewat CPM. | Tinggi | E1 |
| K10 | `Microsoft.Bcl.Cryptography` 10.0.2 (transitif dari `Microsoft.IdentityModel.Tokens` 8.21.0) kena advisory DoS High GHSA-jhxf-6qff-p2jg (terbit 2026-12-10, fix 10.0.16). Di-pin 10.0.16 lewat CPM. | Tinggi | E2 |
| K8 | `RequestLoggingMiddleware` percaya header `X-Forwarded-For` mentah (bisa dipalsukan) → `ForwardedHeaders` middleware dengan proxy tepercaya. Production belum `UseHsts`. | Rendah | E7 |

### Logika bocor antar layer (L)
| # | Temuan | Prioritas | Stage |
|---|--------|-----------|-------|
| L1 | Siklus hidup refresh token tersebar di handler: hitung expiry diduplikasi di `LoginCommandHandler` dan `RefreshTokenHandler`, cek kedaluwarsa ada di handler. Pindah ke `User` (mis. `IssueRefreshToken(token, expiresAt)` dan validasi token di entity); generator mengembalikan waktu expiry, bukan jumlah hari. | Sedang | E5 |
| L2 | Cek unik email/username dilakukan validator yang memanggil repository → validator punya efek I/O dan rawan race. Usulan: tangkap pelanggaran unique index → `ConflictException`; validator cukup aturan bentuk input. | Sedang | E5 |
| L3 | `trackChanges` di `IUserRepository` adalah konsep EF yang bocor ke Application, dan `Update()` cuma workaround change tracker. Usulan: method baca (no-tracking) dipisah dari method load-untuk-ubah; hapus `Update()`. | Sedang | E5 |
| L4 | `ValidationBehavior` mengubah nama properti ke camelCase pakai `JsonNamingPolicy` → aturan format JSON (presentation) ada di Application. Pindah ke exception handler. | Rendah | E4 |
| L5 | `ApiResponse<T>` (wrapper respons HTTP) ada di Application dan tidak dipakai → pindah ke API atau hapus. | Rendah | E5 |
| L6 | Konfigurasi JWT dibaca dua kali dengan cara berbeda: `AuthSetup` membaca `configuration["JwtSettings:Secret"]!` mentah, `JwtTokenGenerator` pakai `JwtSettings` options. Satu sumber (options tervalidasi) untuk keduanya. | Rendah | E5 |

### Performa & memori (P)
| # | Temuan | Prioritas | Stage |
|---|--------|-----------|-------|
| P1 | `ServerVersion.AutoDetect(connectionString)` dipanggil di dalam lambda `AddDbContext`; lambda itu jalan setiap kali `DbContextOptions` dibuat (default scoped = per request) → kemungkinan ada koneksi ekstra ke DB di setiap request. Juga bikin startup/test gagal kalau DB belum siap. Ganti dengan versi server dari konfigurasi atau deteksi sekali. | Tinggi | E2 |
| P2 | `JwtMiddleware` membuat `new JsonSerializerOptions` di setiap respons 401/403 → cache metadata serializer dibangun ulang tiap kali (mahal). Jadikan `static readonly`, atau tulis lewat `IProblemDetailsService`. | Rendah | E4 |
| P3 | `JwtTokenGenerator` (singleton) membuat `SymmetricSecurityKey` + handler di setiap panggilan → cukup dibuat sekali di constructor. | Rendah | backlog |
| P4 | `DbTransactionManager` hanya `IDisposable` (dispose transaksi secara sync) dan `Begin/Commit/Rollback` tidak dipakai di mana pun. Pilih: pakai lewat pipeline behavior transaksi untuk command, atau hapus; implement `IAsyncDisposable`. | Rendah | E6/backlog |
| P5 | Log berlebih: satu request gagal menghasilkan ±3 baris log level error/warning dengan isi sama. | Sedang | E4 |

### Arsitektur & template (A / T)
| # | Temuan | Prioritas | Stage |
|---|--------|-----------|-------|
| T1 | `template.json` belum punya `sources.exclude` → `docs/` (dan mungkin `.git/`, perlu dicek) ikut ter-copy ke proyek hasil `dotnet new`. | Tinggi | E1 |
| A1 | `IJwtTokenGenerator` (Common) bergantung ke `AuthResult` di `Features/Auth` → interface common tergantung slice. | Rendah | E7 |
| A2 | `JwtMiddleware` sebenarnya `JwtBearerEvents`, bukan middleware → nama & folder menyesatkan. | Rendah | E4 |
| A3 | Swagger security scheme pakai `ApiKey` → `Http` + `bearer`. | Rendah | backlog |
| A4 | README tidak sinkron (struktur `tests/`, folder yang belum ada, "Unit Testing not implemented yet"). Update di akhir tiap stage. | Rendah | tiap stage |
| A5 | Project test hanya mereferensi API, belum ada pemisahan unit/integration. ✅ | – | E2 |

## Keputusan
- 2026-12-07 — Komentar kode berbahasa Inggris.
- 2026-12-07 — File terkait AI tidak masuk repo (di-ignore di `.gitignore`).
- 2026-12-07 — B1 diperbaiki dengan mengedit `InitialCreate` langsung, bukan menambah migration rename: belum ada database yang perlu dipertahankan (DB lama di-drop). Database yang terlanjur dibuat dengan kolom `CreateAt` harus di-drop dan dibuat ulang.

- 2026-12-07 — `docs/` di-exclude dari template (`dotnet new`), dikerjakan di E1 (T1).
- 2026-12-07 — Gagal validasi aturan (FluentValidation) → **422**; request rusak (JSON tidak valid, tipe/route salah) tetap **400**. Dikerjakan di E4 bersama B4.
- 2026-12-07 — Multi-device session (K4): tabel `RefreshToken` per sesi (hash token, expiry, revokedAt, replacedBy, info perangkat) + rotasi + deteksi reuse (revoke seluruh rantai). Dikerjakan di E7.

- 2026-12-14 — Test: xunit v3 + assert bawaan xunit + NSubstitute; integration test pakai MySQL asli (Testcontainers), bukan SQLite/InMemory, supaya perilaku Pomelo/MySQL ikut teruji.

- 2026-12-14 — Tidak pakai branch per stage lagi: proyek dikerjakan sendiri, jadi stage berikutnya di-commit langsung ke `main`. Syarat sebelum push: build, format, test, dan cek paket rentan bersih.

## Keputusan terbuka
- _(kosong)_

## Backlog (refactor di luar scope, dicatat dulu)
- _(kosong)_
