# Bruktbørsen - API og Blazor-klient
Krever .NET 10 og et klarert utviklersertifikat
```
dotnet dev-certs https --trust
```

## Starte opp
```
1. API-et
cd "Mappeinnlevering 1"
dotnet run --launch-profile https

2. Blazor i en ny terminal
cd Frontend_bruktbors/Frontend_bruktbors
dotnet run --launch-profile https

3. Åpne https://localhost:7116

Eller

I Rider: Kjør Mappeinnlevering 1: https og deretter Frontend_bruktbors: https
```

## Porter
| Program      | Adresse |
|--------------|--|
| Blazor-appen | https://localhost:7116|
| API          | https://localhost:7285|
| Scalar       |https://localhost:7285/scalar|

## Testbrukere

| E-post         | Passord   | Rolle |
|----------------|-----------|--|
| admin@brukt.no | Admin123! | Admin|
| ola@brukt.no   | User123!  | User|
| kari@brukt.no  | User123!  | User|
| per@brukt.no   | User123!  | User|

Restart databasen ved å stoppe API-et og slett "Mappeinnlevering 1/bruktborsen.db" og 
start API-et igjen.

Endringer siden del 1 ligger i "Mappeinnlevering 1/API-endringer.md"