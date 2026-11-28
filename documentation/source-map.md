# Source map

CoreQuarter's commercial solution uses the internal project prefix `FitPlatform`. Retaining its namespaces makes the relationships between excerpts easier to follow. The original paths below are provenance labels for the private checkout.

| Sample in this collection | Original source | Treatment |
| --- | --- | --- |
| `backend/Api/Controllers/ReferenceDataController.cs` | `backend/FitPlatform.API/Controllers/ReferenceDataController.cs` | Retains the country, city and area endpoints with their original routes and bodies. Category and specialization endpoints were omitted. |
| `backend/Application/IReferenceDataService.cs`, `IReferenceDataRepository.cs`, `ReferenceDataService.cs` | Same filenames in `backend/FitPlatform.Application/Providers/` | Retains the matching three signatures and delegations. |
| `backend/Application/LocationResponses.cs` | `backend/FitPlatform.Application/Providers/ProviderProfileModels.cs` | Extracts the original positional CountryResponse, CityResponse and AreaResponse records. |
| `backend/Infrastructure/ReferenceDataRepository.cs` | `backend/FitPlatform.Infrastructure/Persistence/ReferenceDataRepository.cs` | Retains the three complete location queries. |
| `backend/Domain/Common/` and `backend/Domain/Locations/` | `backend/FitPlatform.Domain/Common/` and `backend/FitPlatform.Domain/Entities/Locations/` | Seven original types copied unchanged. |
| `backend/Infrastructure/Configurations/` | Same filenames in `backend/FitPlatform.Infrastructure/Persistence/Configurations/` | Preserves the relationships, indexes, soft-delete filter and required fields. Omits product seed data and adapts provider-specific expressions and row versions for SQLite. |
| `backend/Infrastructure/ApplicationDbContext.cs` | `backend/FitPlatform.Infrastructure/Persistence/ApplicationDbContext.cs` | Keeps the location sets and assembly-based mapping registration. Uses a plain, three-entity DbContext for this demo. |
| `backend/Api/Program.cs` | Scoped registrations in `backend/FitPlatform.Application/DependencyInjection.cs` and `backend/FitPlatform.Infrastructure/DependencyInjection.cs`; API wiring in `backend/FitPlatform.API/Program.cs` | Standalone composition root reuses the contract/implementation pairs and middleware. Connection lifetime and fixture startup are showcase code. |
| `backend/Api/Infrastructure/GlobalExceptionHandler.cs` | `backend/FitPlatform.API/Infrastructure/GlobalExceptionHandler.cs` | Copied unchanged. |
| `backend/Application/WorkLocationLinkValidator.cs` | `CreateProviderWorkLocationRequestValidator` in `backend/FitPlatform.Application/Providers/ProviderValidators.cs` | Original maximum length, message, URL checking and ASCII helper. Adapts the field selector to a single-field record so the broader work-location workflow stays private. |
| `frontend/components/GymMembershipSummary.tsx` and `PortalUi.tsx` | Same filenames in `frontend/fitplatform-client/src/components/` | The showcase uses an optional `preview` flag and omits the unused `phone` prop. The membership markup and directions behavior come from the original component. PortalUi contains its two original class constants. |
| `frontend/lib/googleMapsUrl.ts` | `frontend/fitplatform-client/src/lib/googleMapsUrl.ts` | Copied unchanged. The product uses it in `src/pages/ProviderWorkspacePage.tsx`. |
| `tests/backend/WorkLocationLinkTests.cs` | Two theory methods in `tests/FitPlatform.Application.Tests/ProviderValidatorsTests.cs` | Preserves assertions and nine cases with a narrowed request and neutral example URLs. |
| `tests/frontend/` | `frontend/fitplatform-client/tests/googleMapsUrl.test.ts` and `gym-membership-summary.test.tsx` | Updates imports and examples. Removes sample phone numbers and the assertion tied to their digits. Setup is local to this suite. |

## Material written for the showcase

The project manifests and lockfiles, startup fixture in `DemoData.cs`, SQLite integration tests in `LocationRepositoryTests.cs`, and browser entry point, stylesheet and form in `frontend/main.tsx` are demo scaffolding. The preview uses a small local stylesheet for the adapted component. Its input is required to update the preview. The shared product validation helper also accepts an empty optional value. All demo data is synthetic.
