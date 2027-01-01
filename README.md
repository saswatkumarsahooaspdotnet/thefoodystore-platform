# FoodSphere Platform (`foodsphere-platform` / `thefoodystore`)

A portfolio-grade, multi-role food ordering and delivery platform built with **Angular 22**, **ASP.NET Core (.NET 10)**, **Entity Framework Core**, **SQL Server**, and a full distributed systems & DevOps stack.

> **Docs:** [Project Guide](docs/FOODSPHERE_PROJECT_GUIDE.txt) | [Learning Progress & Tech Matrix](docs/learning-progress.md)

---

## Architecture & Environment Strategy

- **Solution:** Modular monolith (`backend/thefoodystore/thefoodystore.slnx`) with clean layer boundaries (`Domain`, `Application`, `Infrastructure`, `Api`, `Tests`).
- **Frontend:** Angular 22 workspace (`frontend/`, upcoming).
- **Office PC (Intel Core i3 2nd Gen):** Runs `.NET 10`, `Angular 22`, and `SQL Server` natively. **No local Docker/WSL2/Kubernetes** on the office PC. Docker & Docker Compose are practised in the browser via **GitHub Codespaces** (primary) or **Killercoda** (backup).
- **Home Laptop:** Used for local Docker Desktop, Docker Compose, and heavier container/Kubernetes labs against the same GitHub repository.
- **Git & GitHub:** Managed directly through **Visual Studio 2026's built-in GitHub integration** (no separate Git installation required). Both Visual Studio and VS Code operate on `e:\TheFoodyStore`.
- **Secrets:** Stored locally in **ASP.NET Core User Secrets** (including SQL Server Authentication). Never committed to Git.

---

## Verified Local Tooling

- **.NET SDKs:** 9.0.314, 10.0.300, 11.0.101 (target: `net10.0`)
- **Node.js / npm:** v24.21.0 / 11.19.0
- **Angular CLI:** 22.2.0
- **IDEs:** Visual Studio 2026 (with built-in Git/GitHub) & VS Code 1.145.3
- **Database:** Microsoft SQL Server (local instance via SSMS)

---

## Implementation Roadmap (Phases 0–19)

- [x] **Phase 0:** Repository & environment audit, GitHub repo setup via Visual Studio, `.gitignore`, `AGENTS.md`, `README.md`, `docs/learning-progress.md`
- [x] **Phase 1:** Project foundation (ASP.NET Core + Swagger + EF Core/SQL Server + xUnit + Angular 22 shell)
- [x] **Phase 2:** Authentication (Register, Login, JWT, Refresh Tokens, RBAC)
- [x] **Phase 3:** Customer & Restaurant management
- [x] **Phase 4:** Menu & Food management
- [x] **Phase 5:** Redis (caching, OTP storage, cart/transient state)
- [x] **Phase 6:** Cart & Checkout (order price snapshots, SQL transactions, idempotency)
- [x] **Phase 7:** MongoDB (flexible menu/document store)
- [ ] **Phase 8:** RabbitMQ (background messaging & task processing)
- [ ] **Phase 9:** Apache Kafka (durable event streaming)
- [ ] **Phase 10:** Elasticsearch (full-text restaurant & food search)
- [ ] **Phase 11:** Apache Cassandra (delivery location history)
- [ ] **Phase 12:** Qdrant (vector search & AI recommendations)
- [ ] **Phase 13:** SignalR (real-time order updates & delivery tracking)
- [ ] **Phase 14:** Docker & Docker Compose (GitHub Codespaces in office + Docker Desktop at home)
- [ ] **Phase 15:** Testing (unit, integration, API, Postman, performance/load, security)
- [ ] **Phase 16:** Observability (Serilog, OpenTelemetry, Grafana)
- [ ] **Phase 17:** GitHub Actions (CI/CD workflows)
- [ ] **Phase 18:** Kubernetes (container orchestration lab)
- [ ] **Phase 19:** Production readiness (security, reliability, backups, monitoring)
