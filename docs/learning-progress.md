# FoodSphere Learning Progress & Technology Matrix

> Status legend: `Not started` | `Learning` | `Configuring` | `Implementing` | `Testing` | `Completed` | `Blocked`

---

## Technology Implementation Matrix

| Technology | Purpose | Current Status | Required Setup | Practical Implementation | Verification |
|---|---|---|---|---|---|
| **.NET 10 / ASP.NET Core** | Backend modular monolith API | Completed (Phase 1) | Local .NET 10 SDK (installed) | Solution & 5 projects, `Program.cs`, `RestaurantsController`, `/health`, `ProblemDetails` | `F5` & `/health` (`Healthy`) |
| **SQL Server & EF Core** | Primary transactional DB | Completed (Phase 1) | Local SQL Server + User Secrets | `AppDbContext`, `InitialCreate` migration, `DatabaseSeeder` (4 cuisines, 4 restaurants) | `Update-Database` & `GET /api/Restaurants` |
| **Swagger (Swashbuckle)** | API docs & interactive testing | Completed (Phase 1) | NuGet `Swashbuckle.AspNetCore` | Wired in `Program.cs` (Swagger only, no OpenAPI) | `/swagger` UI |
| **Angular 22** | Multi-role responsive frontend | Completed (Phase 1–6) | Local Node 24 / Angular CLI 22 | Responsive shell, Auth + OTP, Addresses, Menus, Cart, Checkout & Order History | `ng build` & browser verified |
| **JWT & RBAC** | AuthN / AuthZ | Completed (Phase 2) | User Secrets signing key | Register, Login, Refresh rotation, `PasswordHasher`, Roles, `authInterceptor`, `authGuard` | 5/5 `AuthServiceTests` + Swagger + Angular `/account` |
| **Redis** | Cache, OTP, transient state | Completed (Phase 5) | Redis Cloud 30 MB + User Secrets | Menu cache-aside + invalidation, hashed Email OTP w/ TTL, rate-limit cooldown | Redis Cloud + 12/12 tests + live email OTP |
| **MongoDB** | Flexible menu documents | Completed (Phase 7) | MongoDB Atlas M0 + User Secrets | Bounded `menu_item_profiles` collection, unique `MenuItemId` index, ownership check | Swagger + Atlas Data Explorer |
| **RabbitMQ** | Background task queues | Not started | CloudAMQP / Codespaces | Order/email background jobs (Phase 8) | Publish & consume test |
| **Apache Kafka** | Durable event streaming | Not started | Managed free tier / Codespaces | Order lifecycle event stream (Phase 9) | Producer/consumer replay |
| **Elasticsearch** | Full-text search & filters | Not started | Elastic Cloud trial / Codespaces | Restaurant & dish indexing (Phase 10) | Search & relevance test |
| **Apache Cassandra** | Delivery location history | Not started | DataStax Astra free / Codespaces | Partner GPS history writes (Phase 11) | Time-range query test |
| **Qdrant** | Vector search & AI recs | Not started | Qdrant Cloud free / Codespaces | Dish embeddings & similarity (Phase 12) | Semantic query test |
| **SignalR** | Real-time order & delivery | Not started | Built into ASP.NET Core + Angular | Order hub & live status UI (Phase 13) | Live multi-tab test |
| **Docker & Compose** | Containerization | Not started | GitHub Codespaces / Home Laptop | Dockerfiles + `docker-compose.yml` (Phase 14) | `docker compose up` |
| **xUnit & Testing** | Automated quality checks | Implementing (15 tests) | `thefoodystore.Tests` created | 3 Restaurant + 6 Auth/OTP + 2 Phase 3 + 1 Menu + 3 Order tests | Visual Studio Test Explorer (15/15 passed) |
| **Serilog / OTel / Grafana** | Logs, traces, metrics | Not started | Codespaces / Grafana Cloud free | Structured logs & dashboards (Phase 16) | Trace & metric check |
| **GitHub Actions** | CI/CD automation | Not started | `.github/workflows/` on GitHub | Build, test, lint on push/PR (Phase 17) | Green GitHub Actions run |
| **Kubernetes** | Container orchestration | Not started | Home laptop / Cloud lab | Deployments, Services, ConfigMaps (Phase 18) | `kubectl get pods` |

---

## Online Docker Lab Reference (Office Browser)
- **Primary:** **GitHub Codespaces** (120 core-hours/month & 15 GB storage free on personal GitHub; supports Docker Engine, `docker build`, `docker compose`, port forwarding, and persistent workspace between stops).
- **Backup:** **Killercoda** (free 1-hour disposable Linux VMs with Docker & Docker Compose pre-installed; no cross-session persistence).
