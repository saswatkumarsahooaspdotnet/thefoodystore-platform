# FoodSphere Platform (`foodsphere-platform`)

A responsive, multi-role food ordering and delivery platform built with **Angular**, **ASP.NET Core Web API**, **Entity Framework Core**, and **Microsoft SQL Server**.

> **Project Guide:** See [docs/FOODSPHERE_PROJECT_GUIDE.txt](docs/FOODSPHERE_PROJECT_GUIDE.txt) for full architecture, scope, and working rules.

---

## Architecture Overview

- **Initial Architecture:** Modular monolith with clear module boundaries (Customer, Restaurant, Menu, Cart, Order, Payment, Delivery, Administration).
- **Frontend:** Angular (TypeScript, SCSS, CSS Grid/Flexbox).
- **Backend:** ASP.NET Core Web API (.NET 10), Entity Framework Core, SQL Server.
- **Local Development:** Runs natively on Windows without Docker. Secrets (such as SQL Server Authentication credentials) are stored in **ASP.NET Core User Secrets**, never committed to Git.

---

## Verified Local Tooling

- **.NET SDKs:** 9.0.314, 10.0.300, 11.0.101 (target: `.NET 10`)
- **Node.js / npm:** v24.21.0 / 11.19.0
- **Angular CLI:** 22.2.0
- **IDEs:** Visual Studio 2026 (including Git/GitHub integration) & VS Code 1.145.3
- **Database:** Microsoft SQL Server (local instance via SSMS)

---

## Implementation Checklist

- [x] **Phase 0:** Machine & environment inspection, `.gitignore`, `AGENTS.md`, `README.md`, and `docs/FOODSPHERE_PROJECT_GUIDE.txt`
- [ ] **Phase 0 (User Action):** Create & push `foodsphere-platform` repository to GitHub via Visual Studio
- [ ] **Phase 1:** Angular workspace & responsive app shell + ASP.NET Core solution, EF Core, first migration, health endpoint, Swagger/OpenAPI, seed data, and tests
- [ ] **Phase 2:** Identity, JWT auth, role-based access, customer profile & address CRUD
- [ ] **Phase 3:** Restaurant & menu management (categories, items, variants, availability)
- [ ] **Phase 4:** Cart & order placement with server-side price snapshots and idempotency
- [ ] **Phase 5:** Search & caching (SQL search fallback first, Redis/Elasticsearch later)
- [ ] **Phase 6:** Payments (sandbox/mock) & outbox/events
- [ ] **Phase 7:** Restaurant order workflow, delivery partner portal & SignalR updates
- [ ] **Phase 8:** AI search & recommendations
- [ ] **Phase 9:** Super-admin portal, reports, accessibility & performance polish
- [ ] **Phase 10:** CI/CD (GitHub Actions) & portfolio deployment
