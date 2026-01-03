# 🏢 CAFM_OWN – Computer Aided Facility Management System

<p align="center">
  <img src="https://img.shields.io/github/languages/top/INZAMAMULHAQ000/CAFM_OWN?color=brightgreen" />
  <img src="https://img.shields.io/github/repo-size/INZAMAMULHAQ000/CAFM_OWN?color=blue" />
  <img src="https://img.shields.io/github/last-commit/INZAMAMULHAQ000/CAFM_OWN?color=orange" />
  <img src="https://img.shields.io/github/issues/INZAMAMULHAQ000/CAFM_OWN" />
  <img src="https://img.shields.io/badge/Status-Backend%20Completed-success" />
</p>

<p align="center">
  <b>A scalable, modular, enterprise-grade CAFM backend built with Clean Architecture principles.</b>
</p>

---

## 🌈 Overview

**CAFM_OWN** is a robust **Computer Aided Facility Management (CAFM)** backend system designed to manage buildings, assets, maintenance operations, workforce, and compliance—efficiently and at scale.

This repository focuses on the **backend architecture**, enabling future integrations with:

* 📱 Mobile Applications
* 🌐 Web Dashboards
* 🔌 Third-party ERP / IoT systems

---

## 🧱 Architecture at a Glance

```text
┌─────────────┐
│   API       │  → Controllers, Auth, Endpoints
├─────────────┤
│ Application │  → Business Logic, Use Cases
├─────────────┤
│ Domain      │  → Core Entities & Rules
├─────────────┤
│ Infrastructure │ → DB, External Services
└─────────────┘
```

✨ Built using **Clean Architecture** to ensure:

* Separation of concerns
* High testability
* Long-term maintainability

---

## 📂 Repository Structure

| Folder                | Description                                       |
| --------------------- | ------------------------------------------------- |
| `CAFM.API`            | REST API layer (Controllers, Filters, Middleware) |
| `CAFM.Application`    | Application services, DTOs, CQRS handlers         |
| `CAFM.Domain`         | Core business entities & domain rules             |
| `CAFM.Infrastructure` | Database access, repositories, integrations       |
| `CAFM`                | Shared / root project                             |

---

## 🧩 High-Level CAFM Modules

Below are the **core functional modules** typically supported by an enterprise CAFM system and architecturally supported by this backend:

---

### 🏢 1. Facility & Space Management

* Building hierarchy (Sites → Buildings → Floors → Rooms)
* Space allocation & utilization tracking
* Area measurements & occupancy data

📊 *Supports optimization of space usage and planning*

---

### 🧰 2. Asset Management

* Asset registry with lifecycle tracking
* Equipment categorization & tagging
* Warranty, depreciation & condition tracking

📈 *Improves asset visibility and reduces downtime*

---

### 🛠️ 3. Maintenance Management (CMMS)

* Preventive & corrective maintenance
* Work orders & job scheduling
* Maintenance history & SLA tracking

⏱️ *Ensures timely maintenance and compliance*

---

### 👷 4. Workforce & Technician Management

* Technician profiles & skill mapping
* Task assignment & workload distribution
* Performance & productivity tracking

👥 *Optimizes manpower and response time*

---

### 📦 5. Inventory & Spare Parts Management

* Spare parts catalog
* Stock levels & reorder alerts
* Vendor & procurement linkage

📉 *Reduces stock-outs and excess inventory*

---

### 📄 6. Contracts & Vendor Management

* AMC / SLA contract tracking
* Vendor profiles & service scopes
* Expiry alerts & compliance monitoring

📜 *Improves vendor accountability*

---

### 🔔 7. Service Requests & Helpdesk

* User-raised service tickets
* Priority & category-based routing
* Status tracking & notifications

🎫 *Enhances tenant and user satisfaction*

---

### 🔐 8. User, Role & Access Management

* Role-based access control (RBAC)
* Secure authentication & authorization
* Multi-tenant ready design

🛡️ *Enterprise-grade security foundation*

---

### 📊 9. Reporting & Analytics

* Operational KPIs
* Maintenance & cost reports
* Export-ready datasets

📈 *Data-driven facility decisions*

---

### 🔌 10. Integration & Extensibility

* API-first design
* ERP / Accounting system readiness
* IoT & sensor data extensibility

🔗 *Future-proof and integration-ready*

---

## 📊 Technology Stack

| Layer        | Technology                |
| ------------ | ------------------------- |
| Backend      | ASP.NET Core (.NET)       |
| Language     | C#                        |
| Architecture | Clean Architecture        |
| API Style    | RESTful APIs              |
| Database     | Pluggable (EF Core ready) |

---

## 📈 Project Statistics (Visual)

🟩 C# **98.9%**
⬜ Other **1.1%**

```text
C#        ████████████████████████████████████████ 98.9%
Other     ▌ 1.1%
```

---

## 🚀 Project Status

* ✅ Backend Architecture Completed
* ✅ Core Modules Structured
* 🔄 API Enhancements Ongoing
* ⏳ Frontend & Mobile Integration Planned

---

## 🤝 Contribution

This project is actively evolving. Contributions, suggestions, and architectural discussions are welcome.

---

## 👨‍💻 Author

**Inzamam Ul Haq**
Full Stack Developer | CAFM & Enterprise Systems Architect

🌐 GitHub: `@INZAMAMULHAQ000`

---

<p align="center">
  <b>🏗️ Building the future of smart facility management</b>
</p>
