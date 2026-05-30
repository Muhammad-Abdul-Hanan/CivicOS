# CivicOS — Intelligent Urban Crisis & Incident Management Platform

A full-stack enterprise-level smart city incident management system built with .NET 8.

## Tech Stack
- **Frontend:** Blazor Web App (.NET 8)
- **Backend:** ASP.NET Core Web API
- **Database:** SQL Server + Entity Framework Core
- **Desktop:** WinForms with SQLite offline sync
- **Auth:** JWT Bearer tokens

## Features
- Citizen incident reporting with image support
- Intelligent Priority Engine (auto-calculates escalation scores)
- Role-based access: Citizen, Admin, SuperAdmin
- Real-time analytics dashboard
- Offline-capable WinForms field control center with auto-sync
- Public city incident feed with duplicate confirmation

## Architecture
Clean layered architecture with Repository Pattern, Service Layer, and DTOs.

## Default Credentials
- SuperAdmin: superadmin@civicos.com / Admin@123
- Admin: admin@civicos.com / Admin@123
