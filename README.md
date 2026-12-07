# TrainingPlanService

Microservice for bounded context **Træningsplan** i FitLife Digital (træningsplaner, øvelser, tildeling af personlig træner samt pause/genoptagelse).

## Kør med Docker Compose

```bash
docker compose up --build -d
```

- **API:** `http://localhost:5065`
- **Health check (inkl. PostgreSQL):** `http://localhost:5065/health`
- **OpenAPI 3.0-kontrakt:** `http://localhost:5065/openapi/v1.json` (og eksporteret i `openapi/trainingplanservice-openapi.json`)

## Endpoints

| Metode | Sti | Beskrivelse | Adgangskrav (JWT) |
| :--- | :--- | :--- | :--- |
| `GET` | `/health` | Health check inkl. forbindelse til PostgreSQL | Offentlig |
| `POST` | `/api/trainingplans` | Opret ny træningsplan med øvelser | Kun `Trainer` |
| `GET` | `/api/trainingplans` | Hent planer (filtrer evt. med `?trainerId=` eller `?memberId=`) | Egen `Trainer`, eget `Member` eller `Service` |
| `GET` | `/api/trainingplans/{id}` | Hent specifik træningsplan | Tilknyttet `Trainer`, `Member` (selv) eller `Service` |
| `PUT` | `/api/trainingplans/{id}/trainer` | Tildel personlig træner til planen | Kun `Trainer` (`sub == request.TrainerId`) |
| `POST` | `/api/trainingplans/{id}/pause` | Sæt aktiv træningsplan på pause | `Member` (selv) eller tilknyttet `Trainer` |
| `POST` | `/api/trainingplans/{id}/resume` | Genoptag pauset træningsplan | `Member` (selv) eller tilknyttet `Trainer` |

## Tests, Code Coverage og Postman

```bash
dotnet test
dotnet test --collect:"XPlat Code Coverage"
```

Postman-collections til API- og integrationstest ligger i `postman/`:
- `postman/TrainingPlanService_API_Tests.postman_collection.json` – 18 succes- og fejlscenarier (`200`, `201`, `400`, `401`, `403`, `404`, `409`)
- `postman/Identity_TrainingPlanService_Integration.postman_collection.json` – integrationstest på tværs af `IdentityService` og `TrainingPlanService`
