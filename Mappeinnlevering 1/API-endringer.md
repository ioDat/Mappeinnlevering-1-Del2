# Endringer i API-et (del 2)

Jeg har tatt en egen kopi av gruppens API fra del 1 og rettet det etter tilbakemeldingen. 
Målet var at API-et skal følge kravspesifikasjonen.

## 1. Endepunkt endringer
| Endepunkt | Før | Nå |
|---|---|---|
| `GET /api/listings` | Ingen filtre | Støtter `search`, `categoryId`, `condition`, `minPrice`, `maxPrice` og `sort` (`newest`, `price_asc`, `price_desc`). Ugyldig `sort` gir 400. |
| `GET /api/listings/{id}` | Bare annonsefeltene | Inkluderer også `SellerName`, `OfferCount` og `PriceEvaluation` |
| `POST /api/listings/{id}/offers` | Lå på `POST /api/offers/{listingId}` og ga 200 | Riktig rute, gir 201 |
| `GET /api/listings/{id}/offers` | Manglet | Lagt til. Bare selgeren har tilgang, andre får 403. |
| `GET /api/offers/my` | Manglet | Lagt til |
| `GET /api/offers`, `GET /api/offers/{id}` | Åpne for alle | Fjernet. De sto ikke i spesifikasjonen, og alle kunne se alle bud. |

## 2. Forretningsregler
- Bare selgeren kan akseptere eller avslå et bud. Andre får 403.
- Bare budgiveren kan trekke sitt eget bud. Andre får 403.
- Aksept av et bud på en annonse som ikke lenger er aktiv gir 409.
- Bud på en annonse som ikke finnes gir 404. Før ga det 500.

## 3. Prisvurdering (krav B)
`EvaluateListingPriceAsync` fantes, men ble ikke brukt noe sted. Nå kaller `ListingService` den, og resultatet kommer med i `GET /api/listings/{id}` som `PriceEvaluation`.

## 4. DTO-er
- `ListingDtos`, `OfferDtos` og `CategoryDtos` er nå `ListingDto`, `OfferDto` og `CategoryDto`.
- Den tomme klassen `AnalyticsDtos` er fjerna.
- Nye DTO-er: `ListingQueryDto` for søkeparameterne og `ListingDetailsDto` for detaljene til én annonse.

## 5. CORS
Før tillot API-et kall fra alle nettsider (`AllowAnyOrigin`). Nå er bare Blazor-klienten tillatt. Adressene står i `appsettings.json` under `Cors:AllowedOrigins`.

## 6. Tester og test.http
- Testene er oppdatert til de nye signaturene.
- Nye tester:
  - Bare selgeren kan akseptere et bud.
  - Bare budgiveren kan trekke budet.
  - Controller-tester for 201 (gyldig bud) og 403 (kjøper prøver å akseptere).
- `test.http` bruker de nye rutene.
