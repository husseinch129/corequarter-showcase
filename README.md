# CoreQuarter | Full-stack engineering showcase

CoreQuarter is a fitness marketplace where customers discover gyms and professionals, request sessions, and manage bookings. This collection follows two small pieces of that product in enough detail to review the engineering: how a location lookup reaches the database, and how a gym listing handles membership details and directions.

The C# and TypeScript samples come from the private application. A local host, synthetic fixtures, and a small browser preview make the samples independently runnable. The [source map](documentation/source-map.md) identifies the origin and adaptations of each sample.

## Start the code review

| Start here | What to look for |
| --- | --- |
| [Reference data controller](backend/Api/Controllers/ReferenceDataController.cs) | Three anonymous GET routes bind parent IDs and forward request cancellation. |
| [Service](backend/Application/ReferenceDataService.cs) and [repository contract](backend/Application/IReferenceDataRepository.cs) | The HTTP layer depends on an application contract. This read-only service delegates directly to the repository. |
| [EF Core repository](backend/Infrastructure/ReferenceDataRepository.cs) and [response records](backend/Application/LocationResponses.cs) | Queries filter active records, scope child rows to their parent, order by name, and project into DTOs before materialization. |
| [Relational mapping](backend/Infrastructure/Configurations/LocationConfigurations.cs) and [shared conventions](backend/Infrastructure/Configurations/CommonConfigurationExtensions.cs) | Country → city → area relationships, restricted deletes, filtered unique indexes, and a soft-delete query filter. |
| [API startup](backend/Api/Program.cs) and [exception handler](backend/Api/Infrastructure/GlobalExceptionHandler.cs) | Scoped dependency injection and a single place to log unexpected exceptions and return a generic HTTP problem response. |
| [Gym membership component](frontend/components/GymMembershipSummary.tsx) | A typed React component formats a monthly price, handles incomplete listings, and distinguishes preview directions from listing directions. |
| [Frontend link validation](frontend/lib/googleMapsUrl.ts) and [backend form rule](backend/Application/WorkLocationLinkValidator.cs) | Browser and server independently check map-link syntax. The server also enforces a maximum length. |
| [C# tests](tests/backend) and [UI tests](tests/frontend) | Adapted product tests exercise form rules and rendered behavior. Additional SQLite tests verify DTO results and a real foreign key constraint. |

## Run locally

Use the .NET 10 SDK, Node.js 24.19 or later in the 24.x line, and pnpm 11. Run these commands from the directory containing this README.

**API**

```sh
dotnet restore CoreQuarter.Showcase.slnx --locked-mode
dotnet build CoreQuarter.Showcase.slnx -c Release --no-restore
dotnet test tests/backend/Showcase.Tests.csproj -c Release --no-build
dotnet run --project backend/Api -c Release --no-build -- --urls http://127.0.0.1:5072
```

Open [the countries endpoint](http://127.0.0.1:5072/api/reference/countries). Copy the returned `id` into `/api/reference/countries/{id}/cities`. Use the city's `id` in `/api/reference/cities/{id}/areas`. Each response contains one fictional example. Restarting the API resets the in-memory database and generates new IDs.

**Browser preview**

```sh
pnpm install --frozen-lockfile
pnpm test
pnpm run build
pnpm dev
```

Open the local address printed by Vite. Enter a Google Maps link to update the directions button. Try `https://example.org/` to see the validation message. The preview runs independently of the read-only location API.

## Architecture and scope

The commercial backend uses ASP.NET Core, EF Core and SQL Server. The location slice shows the separation between HTTP, application contracts, domain entities, and infrastructure in four buildable projects. The runnable adaptation uses SQLite and a fresh dataset in memory. The frontend samples use React, TypeScript and Vite. Testing uses xUnit, Vitest and React Testing Library.

The wider product also implements provider profiles and verification, gym discovery, trial requests, booking management, and professional subscriptions. This collection focuses on location reads, map-link validation, and membership presentation. Product pricing rules, identity flows, deployment settings, and operational records are outside its scope.

[Architecture and database diagrams](documentation/architecture.md) · [Source provenance and adaptations](documentation/source-map.md) · [Verification notes](documentation/verification.md)
