# Jakab Tamás Readme és önértékelés

# Szállásfoglaló rendszer REST API

Kis panzió foglalási rendszerének REST API-ja, iskolai csapatprojekt. .NET 10, ASP.NET Core Web API, Entity Framework Core, SQLite.

## Indítás

- Kell hozzá a .NET 10 SDK.
- Abba a mappába kell menni, ahol a `szallasfoglalo.csproj` van.
- Indítás: `dotnet run`
- Az API itt fut: [http://localhost:5080](http://localhost:5080).

Induláskor a program létrehozza a `pension.db` adatbázist, és feltölti kezdő adatokkal (4 szobatípus, 8 szoba, 5 vendég, 10 foglalás, 4 értékelés). Újrakezdéshez töröljük a `pension.db` fájlt, és indítsuk újra a programot.

Kipróbálni a `.http` fájlokkal lehet (`api-tesztek-alap.http`, `api-tesztek-ertekelesek.http`), amelyekben sikeres és hibás kérések is vannak.

## Adatmodell

```mermaid
erDiagram
    RoomType ||--o{ Room : "szobái"
    Room ||--o{ Booking : "foglalásai"
    Guest ||--o{ Booking : "foglalásai"
    Booking ||--o| Review : "értékelése"

    RoomType {
        int Id PK
        string Name "egyedi, max 50"
        int Capacity "1-10"
        int PricePerNight "pozitív, Ft"
        string Description "nem kötelező"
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
        string Phone "nem kötelező"
        datetime RegisteredAt
    }
    Booking {
        int Id PK
        int GuestId FK
        int RoomId FK
        date CheckIn
        date CheckOut "később, mint CheckIn"
        int NumberOfGuests "min 1"
        string Status
        int TotalPrice "nem negatív, Ft"
        datetime CreatedAt
    }
    Review {
        int Id PK
        int BookingId FK "egyedi"
        int Rating "1-5"
        string Comment "nem kötelező"
        datetime CreatedAt
    }
```

A megszorítások (kötelező mezők, egyedi értékek, értéktartományok) az adatbázisban is be vannak állítva. Az árakat egész számként, forintban tárolom, mert az SQLite nem szereti a `decimal` típust.

## Törlés

Szobatípust, szobát és vendéget nem lehet törölni, ha tartozik hozzájuk adat. Ilyenkor 409-es hiba jön, így nem vesznek el a foglalási előzmények. Szobánál törlés helyett inaktiválni lehet (`IsActive = false`). Az értékelés a foglaláshoz tartozik, ezért azzal együtt törlődik.

## Üzleti szabályok

### Értékelések (Jakab Tamás része)

- Értékelést csak lezárult (kijelentkezett) foglalásra lehet adni, különben 422.
- Egy foglaláshoz csak egy értékelés adható, különben 409.
- A pontszám 1 és 5 között lehet, különben 400.

### Foglalások, szabad szobák keresése, kimutatások

- Oláh Szabolcs része.

## Végpontok

A listák rendezhetők és lapozhatók (`page`, `pageSize`, `sortBy`, `desc`), a válaszban benne van az összes találat száma (`totalCount`).

- `GET /api/roomtypes` – lista (szűrés: `minCapacity`)
- `GET /api/roomtypes/{id}` – egy szobatípus
- `POST /api/roomtypes` – új szobatípus
- `PUT /api/roomtypes/{id}` – módosítás
- `DELETE /api/roomtypes/{id}` – törlés
- `GET /api/rooms` – lista (szűrés: `roomTypeId`, `floor`, `isActive`)
- `GET /api/rooms/{id}` – egy szoba
- `POST /api/rooms` – új szoba
- `PUT /api/rooms/{id}` – módosítás
- `DELETE /api/rooms/{id}` – törlés
- `GET /api/guests` – lista (keresés névre: `search`)
- `GET /api/guests/{id}` – egy vendég
- `POST /api/guests` – új vendég
- `PUT /api/guests/{id}` – módosítás
- `DELETE /api/guests/{id}` – törlés
- `GET /api/reviews` – lista (szűrés: `roomId`, `minRating`)
- `GET /api/reviews/{id}` – egy értékelés
- `POST /api/reviews` – új értékelés
- Foglalások, szabad szobák, kimutatások: Oláh Szabolcs része.

### Státuszkódok

`200` siker, `201` létrehozva, `204` módosítva/törölve, `400` hibás adat, `404` nincs ilyen, `409` ütközés, `422` üzleti szabály miatt nem lehet.

## Felhasznált források

- Microsoft dokumentáció: ASP.NET Core, Entity Framework Core
- W3Schools
- A kód elkészítésében és magyarázatában Claude és Gemini AI segített.

## Önértékelés

A projektet ketten csináltuk. Az én részem az adatbázis (entitások, megszorítások, migrációk, kezdeti adatok), a szobatípusok, szobák és vendégek kezelése, az értékelések, a README és a hozzájuk tartozó `.http` tesztek volt. A foglalásokat és a kimutatásokat a csapattársam, Oláh Szabolcs készítette.

### Mi sikerült?

Az adatbázis migrációkkal jön létre, és a megszorítások az adatbázisban is működnek. A listák szűrhetők, rendezhetők és lapozhatók. Az API DTO-kat ad vissza, és külön státuszkódot ad a hibákra (404, 409, 422). A törlésnél úgy döntöttem, hogy kapcsolódó adat mellett nem lehet törölni, hogy a foglalási előzmények megmaradjanak.

### Mi okozott nehézséget?

A `.http` fájlt először nem értettem, majd többszöri AI-segítséggel sikerült csak. A Gitnél egy ág váltása után egy fájl eltűnt, és a commitjaimat sem láttam a profilomon, mert rossz név volt beállítva. A migrációkat is csak lassan értettem meg.

### AI-segítség

A kód elkészítéséhez főleg a `.http` fájloknál kellett segítség, mert nem értettem őket, illetve a hibák megértéséhez Gemini és Claude segítségét használtam.

### Mit csinálnék másképp?

A `.http` fájlt már az elején elkezdeném használni, és írnék automatizált teszteket is.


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
