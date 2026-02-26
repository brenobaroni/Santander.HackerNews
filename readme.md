# Santander – Hacker News Best Stories API

## Overview

This project implements a REST API using ASP.NET Core that returns the first **quantity of best stories** from the official Hacker News API, ordered by score in descending order.

It consumes the following endpoints:

- `/v0/beststories.json` – returns the IDs of the current best stories
- `/v0/item/{id}.json` – returns the details of a specific item

Official documentation:
https://github.com/HackerNews/API

Only items with `"type": "story"` are considered. Other item types (comments, jobs, polls, etc.) are ignored.

---

## Architecture

The project is structured using a simplified Clean Architecture approach:

- **Domain** – Core entities and interfaces
- **Application** – Use case orchestration logic
- **Infrastructure** – External integrations (Hacker News API, caching)
- **Api** – Controllers and HTTP layer

The goal was to keep responsibilities separated and make the business logic testable without depending on ASP.NET or HTTP.

---

## How to Run

### Run locally (without Docker)

```bash
dotnet restore
dotnet run --project Santander.HackerNews.Api
```

### Run locally (with Docker)

```bash
docker compose up -d
```

### How to try

**URLs for testing**

- `http://localhost:5000/api/stories/21233041?quantity=10`
- `http://localhost:5000/api/stories/21233041?quantity=100` - \*max 100 items.
- `http://localhost:5000/api/stories/21233041` - returns default 10 items.
