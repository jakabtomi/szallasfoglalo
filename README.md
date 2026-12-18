# Szallasfoglalo
# Jakab Tamás Readme es onertekeles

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
    RoomType ||--o{ Room : "van"
    Room ||--o{ Booking : "van"
    Guest ||--o{ Booking : "foglal"
    Booking ||--o| Review : "van"

    RoomType {
        int Id PK
        string Name
        int Capacity
        int PricePerNight
        string Description
    }
    Room {
        int Id PK
        string Number
        int Floor
        int RoomTypeId FK
        bool IsActive
    }
    Guest {
        int Id PK
        string Name
        string Email
        string Phone
        datetime RegisteredAt
    }
    Booking {
        int Id PK
        int GuestId FK
        int RoomId FK
        date CheckIn
        date CheckOut
        int NumberOfGuests
        string Status
        int TotalPrice
        datetime CreatedAt
    }
    Review {
        int Id PK
        int BookingId FK
        int Rating
        string Comment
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

---

# Oláh Szabolcs Readme és önértékelés

# Szállásfoglalási rendszer

ASP.NET Core Web API + EF Core + SQLite alapú panzió foglalási rendszer.

## Indítás

```bash
dotnet run
```

Az alkalmazás automatikusan futtatja a migrációkat, feltölti az adatbázist és hallgatózik: `http://localhost:5000`

---

## Adatmodell

```
┌─────────────┐         ┌──────────┐         ┌─────────────────┐
│  RoomType   │         │   Room   │         │    Booking      │
├─────────────┤         ├──────────┤         ├─────────────────┤
│ Id (PK)     │◄───1:N──│ Id (PK)  │◄───1:N──│ Id (PK)         │
│ Name        │         │ Number   │         │ GuestId (FK)    │
│ Capacity    │         │ Floor    │         │ RoomId (FK)     │
│ PricePerNi. │         │ TypeId   │         │ CheckIn (Date)  │
│ Description │         │ IsActive │         │ CheckOut (Date) │
└─────────────┘         └──────────┘         │ NumberOfGuests  │
                                             │ Status (Enum)   │
                                             │ TotalPrice      │
                                             │ CreatedAt       │
                                             └────────┬────────┘
                                                      │1
                        ┌───────────────────────1:1───┤
                        │                             │
                    ┌───┴─────────┐          ┌────────┴──────┐
                    │   Guest     │          │    Review     │
                    ├─────────────┤          ├───────────────┤
                    │ Id (PK)     │          │ Id (PK)       │
                    │ Name        │1:N       │ BookingId (FK)│
                    │ Email       │◄─────────│ Rating (1-5)  │
                    │ Phone       │          │ Comment       │
                    │ RegisteredAt│          │ CreatedAt     │
                    └─────────────┘          └───────────────┘
```

---

## Üzleti szabályok (Foglalások)

1. Egy szobára ugyanarra az időszakra nem lehet két érvényes (nem lemondott) foglalás. → **409 Conflict**
2. Csak aktív szoba foglalható. → **422**
3. A vendégek száma ≤ szoba kapacitás. → **422**
4. Ár: `TotalPrice = (CheckOut - CheckIn).Days × RoomType.PricePerNight` (Forintban, rögzítéskor)
5. Állapotátmenet: Pending → Confirmed → CheckedIn → CheckedOut (vagy bármelyik → Cancelled). → **422**
6. Lemondás csak érkezés előtt. → **422**
7. Értékelés csak lezárult (CheckedOut) foglalásra, legfeljebb egy per foglalás. → **422**

---

## API végpontok

**Foglalások (Bookings)**
- `GET /api/bookings` – Foglalások listázása (szűrés: checkInFrom/To, status, guestId; lapozás: pageNumber, pageSize)
- `GET /api/bookings/{id}` – Foglalás részletei
- `POST /api/bookings` – Foglalás létrehozása
- `PATCH /api/bookings/{id}` – Foglalás státusza módosítása
- `DELETE /api/bookings/{id}` – Foglalás törlése (csak Pending/Cancelled)

**Szobák (Rooms)**
- `GET /api/rooms/available` – Szabad szobák keresése (checkIn, checkOut, requiredCapacity)

**Kimutatások (Reports)**
- `GET /api/reports/occupancy-by-roomtype` – Szobatípusonkénti foglaltság
- `GET /api/reports/revenue-by-period` – Napi bevételek
- `GET /api/reports/average-rating-by-room` – Szobánkénti átlagos értékelés
- `GET /api/reports/top-guests` – Legtöbbet foglaló vendégek

---

## Tesztelés

A `api-tesztek-foglalasok.http` fájl tartalmazza az összes végpont tesztelésére szolgáló HTTP kéréseket (sikeres és hibás esetek).

---

## Technikai megvalósítás

- **Rétegzett architektura**: Controllers → DTOs → Services → DbContext → SQLite
- **BookingService**: Összes üzleti szabály centralizálva
- **IQueryable szűrés**: Adatbázis szintjén (nem memóriában)
- **Cascade törlés**: RoomType → Room → Booking → Review; Guest → Booking

---

## Szerzők

- **Jakab Tamás**: adatmodell, migrációk, szobák/vendégek/értékelések
- **Szabi**: foglalások, keresés, kimutatások

---

## Oláh Szabolcs – önértékelés

ÖNÉRTÉKELÉS – Foglalások kezelése

A projektben a szállásfoglalási rendszer foglalásokhoz kapcsolódó
funkcióinak megvalósítása volt a feladatom. A munkám során arra
törekedtem, hogy ne csak az alapvető adatkezelési műveletek működjenek,
hanem a foglalások kezelése a szálláshely valós működéséhez igazodó
üzleti szabályokat is betartsa.

Elkészítettem a foglalások létrehozásához, lekérdezéséhez, módosításához
és törléséhez szükséges API-funkciókat, valamint a hozzájuk tartozó
DTO-kat. Külön figyelmet fordítottam arra, hogy a listázás több szempont
szerint szűrhető és rendezhető legyen, továbbá lapozást és találatszámot
is biztosítson. Fontos szempont volt, hogy a szűrés és a lapozás ne az
alkalmazás memóriájában, hanem az adatbázisban történjen az EF Core
lekérdezéseivel.

A foglalások üzleti szabályait egy külön szolgáltatásba szerveztem, így
ezek nem a kontrollerben, szétszórtan szerepelnek. Ennek részeként
kezeltem többek között az időszakok ütközését, az aktív szobák
foglalhatóságát, a szobakapacitás ellenőrzését, a teljes ár kiszámítását
és a foglalási állapotok szabályos változtatását. Megvalósítottam a
szabad szobák keresését, valamint az adatbázisban végrehajtott összesítő
lekérdezéseket is, például a szobatípusonkénti foglaltságra, az
időszakos bevételre, az átlagos értékelésekre és a legtöbbet foglaló
vendégekre vonatkozóan.

A feladat során az egyik fontos kihívást az jelentette, hogy a különböző
üzleti szabályokat egymással összhangban kellett érvényesíteni, és a
hibás kérésekre megfelelő HTTP-státuszkódokkal, érthető hibaüzenetekkel
kellett válaszolni. Emellett oda kellett figyelnem arra is, hogy az EF
Core-lekérdezések valóban adatbázisoldalon fussanak, ne pedig előbb
minden adatot betöltsenek, és csak utána történjen a szűrés vagy a
lapozás.

A működés ellenőrzéséhez külön HTTP-tesztfájlt készítettem sikeres és
hibás példákkal, a README-ben pedig dokumentáltam a foglalások üzleti
szabályait és a kapcsolódó végpontokat. A munkából sokat tanultam a
rétegek közötti felelősségmegosztásról, a függőséginjektálásról, a DTO-k
használatáról, valamint az adatbázisoldali lekérdezések és az
API-hibakezelés kialakításáról.

Utólag a fejlesztést még tovább javítanám több automatizált teszttel,
különösen a foglalási időszakok ütközésének, az állapotváltozásoknak és
a határeseteknek az ellenőrzésére. Összességében úgy gondolom, hogy a
feladatommal a rendszer fontos részét sikerült megvalósítanom, és közben
jobban megértettem, hogyan épül fel egy összetettebb ASP.NET Core Web
API üzleti logikája.
