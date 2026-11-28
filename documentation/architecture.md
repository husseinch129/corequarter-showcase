# Following a location request

A customer choosing a city needs a short, ordered list for one country. In this slice the controller forwards the route parameter and cancellation token, the service supplies an application boundary, and the repository owns query composition. The projection selects the response fields before EF Core executes the query.

```mermaid
flowchart LR
    Client[HTTP client] --> API[ReferenceDataController]
    API --> Service[IReferenceDataService]
    Service -. implemented by .-> S[ReferenceDataService]
    S --> Contract[IReferenceDataRepository]
    Contract -. implemented by .-> Repo[ReferenceDataRepository]
    Repo --> Context[ApplicationDbContext]
    Context --> DB[(SQLite demo database)]
```

The API startup registers the two application contracts with scoped lifetimes. A request scope owns its EF Core context. One open connection keeps the shared in-memory database alive between requests. The dependency direction is visible in the project references: Domain has no project references, Application references Domain, Infrastructure references the inner layers, and the API composes their implementations.

## Relational model

```mermaid
erDiagram
    COUNTRY ||--o{ CITY : contains
    CITY ||--o{ AREA : contains
    COUNTRY {
        guid Id PK
        string Name
        string Iso2Code
    }
    CITY {
        guid Id PK
        guid CountryId FK
        string Name
        string Slug
    }
    AREA {
        guid Id PK
        guid CityId FK
        string Name
        string Slug
    }
```

City slugs are unique within a country and area slugs within a city, among rows that have not been soft-deleted. Query filters exclude soft-deleted rows. Each lookup also checks the queried row's active flag. An unknown parent produces an empty collection. The read endpoints expose DTOs and avoid returning navigation properties.

**Portability decision.** The original mappings use SQL Server length checks, UTC timestamp defaults, and database-generated row versions. The demonstration translates the length and timestamp expressions for SQLite. Row versions are represented as ordinary concurrency tokens in the demo. SQL Server's automatic row-version updates are outside the behavior tested here.

## Two boundaries for directions input

The React membership component receives a map URL as a prop. In the private app the provider workspace calls a TypeScript validator on form submission. The backend's work-location validator independently checks the URL when a provider submits an update. Both parse the URL, check the scheme and host, and restrict paths on selected hosts. Regional hostnames are matched by suffix shape. Passing that check does not verify domain ownership. See the [exact-host proposal](map-link-allowlist.md). The standalone preview exercises the client check. The C# tests exercise the server rule separately.

## Error handling

The extracted ASP.NET Core exception handler logs an unexpected exception with its request method and path and asks the problem-details service to write an HTTP 500 response. Ordinary empty results follow the collection endpoint's normal success path.
