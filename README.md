# CoreQuarter

CoreQuarter helps customers find fitness professionals and gyms and book sessions. This repository contains two runnable samples from the private application.

**Location lookup.** The ASP.NET Core API lists countries, cities in a country, and areas in a city. Follow the [city query](backend/Infrastructure/ReferenceDataRepository.cs) alongside its [SQLite test](tests/backend/LocationRepositoryTests.cs). The test inserts cities from two countries, including inactive and soft-deleted rows, then checks which DTOs come back and in what order.

**Gym membership preview.** The [React component](frontend/components/GymMembershipSummary.tsx) shows the monthly price, opening hours, and what the gym includes. It also handles listings with no description. The preview lets you edit the directions link. It runs independently of the location API. The [TypeScript helper](frontend/lib/googleMapsUrl.ts) checks the link in the browser. The [C# validator](backend/Application/WorkLocationLinkValidator.cs) is exercised separately by the backend tests.

## Run the API

From the repository root, with the .NET 10 SDK installed:

```sh
dotnet restore CoreQuarter.Showcase.slnx --locked-mode
dotnet build CoreQuarter.Showcase.slnx -c Release --no-restore
dotnet test tests/backend/Showcase.Tests.csproj -c Release --no-build
dotnet run --project backend/Api -c Release --no-build -- --urls http://127.0.0.1:5072
```

Open [the country list](http://127.0.0.1:5072/api/reference/countries). Use the returned country ID in `/api/reference/countries/{countryId}/cities`, then the city ID in `/api/reference/cities/{cityId}/areas`. EF Core uses SQL Server in the product. Here it uses an in-memory SQLite database with one fictional country, city, and area. Their IDs change when the API restarts.

## Run the browser preview

From the same directory, with Node.js 24.19 or newer in the 24.x line and pnpm 11:

```sh
pnpm install --frozen-lockfile
pnpm test
pnpm run build
pnpm dev
```

Open the local address printed by Vite. Try `https://www.google.com/maps/` in the directions field, then try `https://example.org/` to see the validation message.

[Architecture and database diagrams](documentation/architecture.md) · [Original files and adaptations](documentation/source-map.md) · [Test coverage](documentation/verification.md) · [Proposed map-link allowlist](documentation/map-link-allowlist.md)
