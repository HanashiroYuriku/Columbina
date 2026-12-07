# Roadmap Enhancement — Columbina

Baseline: tag `v1.0.0` / branch `v1` (commit `b98b2b1`). Semua perubahan dikerjakan di branch `feat/...` atau `fix/...` → merge ke `main`.

Status: ⬜ belum · 🟡 jalan · ✅ selesai · ⏸ ditunda

## Ringkasan stage

| # | Stage | Branch | Isi temuan | Status |
|---|-------|--------|------------|--------|
| E0 | Fondasi: tag `v1.0.0`, branch `v1`, roadmap | – | – | ✅ |
| H1 | Hotfix bug kritis | `fix/critical` | B1, B2, K1, B8 | ✅ |
| E1 | Strict build & rapikan paket/template | `feat/strict-build` | T1 | ⬜ |
| E2 | Infrastruktur test (unit + integration) | `feat/tests` | P1, A5 | ⬜ |
| E3 | CI (GitHub Actions) | `feat/ci` | – | ⬜ |
| E4 | Error handling & logging | `feat/exception-handler` | B3, B4, L4, P2, P5 | ⬜ |
| E5 | Domain invariant & batas layer | `feat/domain-invariants` | B5, B6, B7, L1, L2, L3, L5, L6 | ⬜ |
| E6 | Docker & konfigurasi | `feat/docker` | K2, K6, P4 | ⬜ |
| E7 | Hardening auth | `feat/auth-hardening` | K3, K4, K5, K7, K8 | ⬜ |

Urutan: bug kritis dulu (H1) → strict build → test + CI sebelum refactor perilaku (E4–E5) supaya regresi tertangkap → Docker → hardening auth (butuh test yang sudah ada).

---

## H1 — Hotfix bug kritis
- **B1** migration tidak sinkron dengan model.
- **B2** batas panjang email.
- **K1** celah otorisasi create user.
- **B8** seed admin pertama.

## E1 — Strict build
- `Directory.Build.props` di root: `Nullable`, `ImplicitUsings`, `TargetFramework`, `TreatWarningsAsErrors`, `EnforceCodeStyleInBuild`, `AnalysisLevel` — hapus duplikasinya dari tiap `.csproj`.
- `.editorconfig` (README sudah menyebutnya, file-nya belum ada).
- Versi paket diselaraskan lewat Central Package Management (`Directory.Packages.props`): sekarang proyek net8 campur `Microsoft.Extensions.*` 10.x, `Serilog.AspNetCore` 10.x, `AspNetCore.HealthChecks.*` 9.x, dan wildcard `8.0.*` (build tidak reproducible).
- Application cukup `Microsoft.Extensions.DependencyInjection.Abstractions`, bukan paket DI penuh.
- Baseline `v1.0.0`: `dotnet build` = 0 error, 0 warning (SDK 8.0.424). Warning yang muncul setelah analyzer aktif diperbaiki di stage ini.
- **T1** exclude template.

## E2 — Infrastruktur test
- Pecah `tests/Columbina.Tests` (placeholder) jadi `Columbina.UnitTests` (domain + handler, tanpa I/O), `Columbina.IntegrationTests` (`WebApplicationFactory` + MySQL via Testcontainers), dan opsional `Columbina.ArchitectureTests` (NetArchTest).
- Prasyarat: **P1** (koneksi DB saat registrasi service).
- Test awal: login/refresh, create user, get by id (404), pagination, bentuk respons ProblemDetails, dan satu test yang memastikan model EF sinkron dengan migration (mencegah B1 terulang).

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
| A5 | Project test hanya mereferensi API, belum ada pemisahan unit/integration. | – | E2 |

## Keputusan
- 2026-12-07 — Komentar kode berbahasa Inggris.
- 2026-12-07 — File terkait AI tidak masuk repo (di-ignore di `.gitignore`).
- 2026-12-07 — B1 diperbaiki dengan mengedit `InitialCreate` langsung, bukan menambah migration rename: belum ada database yang perlu dipertahankan (DB lama di-drop). Database yang terlanjur dibuat dengan kolom `CreateAt` harus di-drop dan dibuat ulang.

- 2026-12-07 — `docs/` di-exclude dari template (`dotnet new`), dikerjakan di E1 (T1).
- 2026-12-07 — Gagal validasi aturan (FluentValidation) → **422**; request rusak (JSON tidak valid, tipe/route salah) tetap **400**. Dikerjakan di E4 bersama B4.
- 2026-12-07 — Multi-device session (K4): tabel `RefreshToken` per sesi (hash token, expiry, revokedAt, replacedBy, info perangkat) + rotasi + deteksi reuse (revoke seluruh rantai). Dikerjakan di E7.

## Keputusan terbuka
- _(kosong)_

## Backlog (refactor di luar scope, dicatat dulu)
- _(kosong)_
