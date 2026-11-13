# Fictora

Fictora recommends the anime, movies, TV series, and books a user is most likely to enjoy. It learns from the user's taste, library, ratings, and feedback, and it ranks all four mediums together, so a strong match is recommended whatever its medium.

> **Status:** Phase 1 (in development). See [Phase 1 scope](#phase-1-scope) below.

---

## Key ideas

- **Balanced Discovery:** no medium gets an automatic bonus or penalty. A user's history is evidence about their interests, not a limit on future recommendations.
- **Candidates come from three sources:** planned titles, new discoveries, and other titles that fit the user's taste. They compete in one ranking.
- **Completed content is excluded** by default.
- **Scoring has four factors:** taste match (50%), content quality (30%), personal signals (15%), and discovery (5%). Weights are provisional and will be tuned after testing.
- **Signals are stored as records** with a source, a confidence, and one owning scoring factor, so each signal counts toward only one factor.

Full rules are in the design documents listed below.

---

## Tech stack

- **Language and framework:** C# with ASP.NET Core (.NET)
- **Data access:** Entity Framework Core
- **Database:** PostgreSQL
- **Tests:** xUnit

---

## Project structure

```
Fictora/
├── Fictora.Api/        ASP.NET Core Web API: controllers, EF Core DbContext, migrations
├── Fictora.Core/       Domain models and scoring logic (no database dependency)
│   ├── Domain/         Title, LibraryEntry, Signal, enums
│   └── Scoring/        Taste profile, quality, personal signals, discovery, ranking
└── Fictora.Tests/      Unit tests, including the scoring worked example
```

The scoring code in `Fictora.Core` is plain C# with no database access, so it can be tested without a running database.

---

## Getting started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) (check with `dotnet --version`)
- [Docker](https://www.docker.com/) (to run PostgreSQL locally)

### 1. Start the database

```bash
docker run --name fictora-db -e POSTGRES_PASSWORD=dev -e POSTGRES_DB=fictora -p 5432:5432 -d postgres:16
```

### 2. Configure the connection string

In `Fictora.Api/appsettings.Development.json`:

```json
"ConnectionStrings": {
  "Fictora": "Host=localhost;Database=fictora;Username=postgres;Password=dev"
}
```

Development credentials only. Do not use them in production.

### 3. Apply database migrations

```bash
dotnet ef database update --project Fictora.Api
```

If no migration exists yet, create one first:

```bash
dotnet ef migrations add InitialCreate --project Fictora.Api
```

### 4. Run the API

```bash
dotnet run --project Fictora.Api
```

### 5. Run the tests

```bash
dotnet test
```

---

## Phase 1 scope

Phase 1 builds the smallest working version of the system:

- Title catalogue across all four mediums, with external ratings
- Library management (planned, completed, dropped)
- Signal capture: ratings (1–10), likes, dislikes, planned interest, drops
- Taste profile from active signals
- Candidate retrieval across all mediums
- Eligibility filtering
- Four-factor scoring with cold-start blending
- Ranked results with template-based explanations
- Logging of recommendations and user feedback
- Privacy: inactive signals deleted after 12 months, and all user data deleted when an account is deleted

**Not in Phase 1:** AI reranking, AI-inferred attributes, AI-written explanations, evaluation and weight tuning, and the rewatch/reread setting.

---

## Design documents

| Document | Contents |
|---|---|
| `fictora-recommendation-decisions.md` | Product goals, Balanced Discovery, candidate sources, pipeline |
| `fictora-signal-data-model.md` | Signal records, ownership rules, confidence, update rules, retention |
| `fictora-scoring-formula.md` | Scoring factors, eligibility filter, cold start, worked example |
| `fictora-phase-1-plan.md` | Phase 1 scope, build order, acceptance criteria |

---

## Roadmap

1. **Phase 1:** core backend, scoring, and feedback logging (current)
2. **Phase 2:** evaluation plan and weight tuning, AI reranking of shortlists, AI-generated explanations
3. **Later:** rewatch and reread setting, improved provider reconciliation, expanded taste attributes
