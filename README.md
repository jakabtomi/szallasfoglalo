# Szallasfoglalo

kis panzio foglalasi rendszerenek REST API-ja, iskolai csapatprojekt.
.NET 10, ASP.NET Core Web API, Entity Framework Core, SQLite.

## Inditas

  kell hozza a .NET 10 SDK
 abba a mappaba kell menni, ahol a szallasfoglalo.csproj van
 inditas: dotnet run
 az API itt fut: http://localhost:5080

induláskor a program letrehozza a pension.db adatbazist es feltolti kezdo adatokkal
(4 szobatipus, 8 szoba, 5 vendeg, 10 foglalas, 4 ertekeles). szoval megvan a minimum
ujrakezdeshez toroljuk a pension.db fajlt es inditsuk ujra a programot.

kiprobalni a .http fajlokkal lehet (api-tesztek-alap.http, api-tesztek-ertekelesek.http),
van bennuk sikeres es hibas keres is.

## Adatmodell

```mermaid
erDiagram
    RoomType ||--o{ Room : "szobai"
    Room ||--o{ Booking : "foglalasai"
    Guest ||--o{ Booking : "foglalasai"
    Booking ||--o| Review : "ertekelese"

    RoomType {
        int Id PK
        string Name "egyedi, max 50"
        int Capacity "1-10"
        int PricePerNight "pozitiv, Ft"
        string Description "nem kotelezo"
    }
    Room {
        int Id PK
        string Number "egyedi"
        int Floor
        int RoomTypeId FK
        bool IsActive
    }
    Guest {
        int Id PK
        string Name "max 100"
        string Email "egyedi"
        string Phone "nem kotelezo"
        datetime RegisteredAt
    }
    Booking {
        int Id PK
        int GuestId FK
        int RoomId FK
        date CheckIn
        date CheckOut "kesobb, mint CheckIn"
        int NumberOfGuests "min 1"
        string Status
        int TotalPrice "nem negativ, Ft"
        datetime CreatedAt
    }
    Review {
        int Id PK
        int BookingId FK "egyedi"
        int Rating "1-5"
        string Comment "nem kotelezo"
        datetime CreatedAt
    }
```

a megszoritasok (kotelezo mezok, egyedi ertekek, ertektartomanyok) az adatbazisban is be vannak allitva.
az arakat egesz szamkent, forintban tarolom, mert az SQLite nem szereti a decimal tipust. :(

## Torles

szobatipust, szobat es vendeget nem lehet torolni, ha tartozik hozzajuk adat. ilyenkor 409 hiba jon.
igy nem vesznek el a foglalasi elozmenyek. szobanal torles helyett inaktivalni lehet (IsActive = false).
az ertekeles a foglalashoz tartozik, ezert azzal egyutt torlodik.

## Uzleti szabalyok

ertekelesek (az en reszem):
- ertekelest csak lezarult (kijelentkezett) foglalasra lehet adni, kulonben 422
- egy foglalashoz csak egy ertekeles adhato, kulonben 409
- a pontszam 1 es 5 kozott lehet, kulonben 400

foglalasok, szabad szobak keresese, kimutatasok:
- Szabi resze

## Vegpontok

a listak rendezhetok es lapozhatok (page, pageSiz`, sortBy, desc), a valaszban benne van az osszes talalat szama (totalCount).

- GET /api/roomtypes – lista (szures: minCapacity)
- GET /api/roomtypes/{id} – egy szobatipus
- POST /api/roomtypes – uj szobatipus
- PUT /api/roomtypes/{id} – modositas
- DELETE /api/roomtypes/{id} – torles
- GET /api/rooms – lista (szures: roomTypeId`, floor, isActive)
- GET /api/rooms/{id} – egy szoba
- POST /api/rooms – uj szoba
- PUT /api/rooms/{id} – modositas
- DELETE /api/rooms/{id} – torles
- GET /api/guests – lista (kereses nevre: search)
- GET /api/guests/{id} – egy vendeg
- POST /api/guests – uj vendeg
- PUT /api/guests/{id} – modositas
- DELETE /api/guests/{id} – torles
- GET /api/reviews – lista (szures: roomId, minRating)
- GET /api/reviews/{id} – egy ertekeles
- POST /api/reviews – uj ertekeles
- foglalasok, szabad szobak, kimutatasok: Szabi resze

statuszkodok: `200 siker, 201 letrehozva, 204 modositva/torolve, 400 hibas adat, 404 nincs ilyen, 409 utkozes, 422 uzleti szabaly miatt nem lehet.

## Felhasznalt forrasok

- Microsoft dokumentacio: ASP.NET Core, Entity Framework Core
- w3schools
- a kodban segitett a magyarazasban a Claude es a Gemini AI ,

## Onertekeles

A projektet ketten csinaltuk. Az en reszem az adatbazis (entitasok, megszoritasok, migraciok, kezdeti adatok), a szobatipusok, szobak es vendegek kezelese, az ertekelesek, a README es a hozzajuk tartozo .http tesztek volt. A foglalasokat es a kimutatasokat a csapattarsam csinalta.

Mi sikerult: Az adatbazis migraciokkal jon letre, es a megszoritasok az adatbazisban is mukodnek. A listak szurhetok, rendezhetok es lapozhatok. Az API DTO-kat ad vissza, es kulon statuszkodot ad a hibakra (404, 409, 422). A torlesnel ugy dontottem, hogy kapcsolodo adat mellett nem lehet torolni, hogy a foglalasi elozmenyek megmaradjanak.

Mi okozott nehezseget: A .http fajlt eloszor nem ertettem majd tobbszori ai segitseggel sikerult csak. A Gitnel egy agvaltas utan egy fajl eltunt, es a commitjaimat sem lattam a profilomon, mert rossz nev volt beallitva. A migraciokat csak lassan ertettem meg.

AI-segitseg: A kod elkeszitesehez foleg inkabb ott a http fájloknál kellett a segitseg mert nem ertettem es a hibak megertesehez ai gemini meg claude segitseget hasznaltam. 

Mit csinalnek maskepp: Az .http fajlt mar az elejen elkezdenem hasznalni, es irnek automatizalt teszteket is.
