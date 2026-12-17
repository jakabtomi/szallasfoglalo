\# Szallasfoglalo – panzió foglalási rendszer (REST API)
# Szállásfoglalási rendszer

ASP.NET Core Web API + EF Core + SQLite alapú panzió foglalási rendszer.

## Indítás

Iskolai csapatprojekt: egy kisebb panzió foglalási rendszerének háttérszolgáltatása.

Technológia: .NET 10, ASP.NET Core Web API (vezérlőkkel), Entity Framework Core (Code First), SQLite.



\## Az alkalmazás indítása



1\. Telepítse a \[.NET 10 SDK-t](https://dotnet.microsoft.com/download).

2\. Klónozza a tárhelyet, majd lépjen a projekt mappájába (ahol a `szallasfoglalo.csproj` található).

3\. Indítsa el az alkalmazást:



```

```bash
dotnet run

```

Az alkalmazás automatikusan futtatja a migrációkat, feltölti az adatbázist és hallgatózik: `http://localhost:5000`

---

4\. Az API a `http://localhost:5080` címen érhető el.
## Adatmodell



Induláskor az alkalmazás magától lefuttatja a migrációkat: létrehozza a `pension.db` SQLite adatbázist,

és feltölti a kezdeti adatokkal (4 szobatípus, 8 szoba, 5 vendég, 10 foglalás, 4 értékelés).

Az adatbázis újrakezdéséhez törölje a `pension.db` fájlt, és indítsa újra az alkalmazást.



Új migráció létrehozása (csak fejlesztéshez): `dotnet ef migrations add <Név>`

(ehhez kell a `dotnet-ef` eszköz: `dotnet tool install --global dotnet-ef`).



\## Tesztelés



A kipróbálható kérések a `.http` fájlokban vannak (Visual Studio, vagy Visual Studio Code + REST Client bővítmény):



\- `api-tesztek-alap.http` – szobatípusok, szobák, vendégek (sikeres és hibás esetek is)

\- `api-tesztek-ertekelesek.http` – értékelések (sikeres és hibás esetek is)



\## Adatmodell



```mermaid

erDiagram

&#x20;   RoomType ||--o{ Room : "szobái"

&#x20;   Room ||--o{ Booking : "foglalásai"

&#x20;   Guest ||--o{ Booking : "foglalásai"

&#x20;   Booking ||--o| Review : "értékelése"



&#x20;   RoomType {

&#x20;       int Id PK

&#x20;       string Name "egyedi, max 50"

&#x20;       int Capacity "1-10"

&#x20;       int PricePerNight "pozitív, Ft"

&#x20;       string Description "nem kötelező"

&#x20;   }

&#x20;   Room {

&#x20;       int Id PK

&#x20;       string Number "egyedi"

&#x20;       int Floor

&#x20;       int RoomTypeId FK

&#x20;       bool IsActive

&#x20;   }

&#x20;   Guest {

&#x20;       int Id PK

&#x20;       string Name "max 100"

&#x20;       string Email "egyedi"

&#x20;       string Phone "nem kötelező"

&#x20;       datetime RegisteredAt

&#x20;   }

&#x20;   Booking {

&#x20;       int Id PK

&#x20;       int GuestId FK

&#x20;       int RoomId FK

&#x20;       date CheckIn

&#x20;       date CheckOut "később, mint CheckIn"

&#x20;       int NumberOfGuests "min 1"

&#x20;       string Status

&#x20;       int TotalPrice "nem negatív, Ft"

&#x20;       datetime CreatedAt

&#x20;   }

&#x20;   Review {

&#x20;       int Id PK

&#x20;       int BookingId FK "egyedi"

&#x20;       int Rating "1-5"

&#x20;       string Comment "nem kötelező"

&#x20;       datetime CreatedAt

&#x20;   }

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



\### Adatbázis-megszorítások



A kötelező mezők, az egyediség (szobatípus neve, szobaszám, vendég e-mail címe, értékelés foglalásonként),

valamint az értéktartományok (férőhely 1–10, pozitív ár, `CheckOut > CheckIn`, értékelés 1–5, stb.)

az adatbázisban is érvényesülnek (egyedi indexek és CHECK megszorítások).



\### Döntések



\- Az árakat egész számként (forintban) tároljuk, mert az SQLite nem kezeli jól a `decimal` típust

&#x20; (összegzésnél és rendezésnél gondot okozna), a forintnak pedig nincs szüksége tizedesekre.

\- Az e-mail címeket kisbetűsen tároljuk, így nem lehet ugyanazt a címet kis- és nagybetűs változatban is regisztrálni.



\### Törlési viselkedés



| Kapcsolat | Viselkedés | Indoklás |

|---|---|---|

| RoomType → Room | Restrict (nem törölhető) | Szoba nélkül nem maradhat „árva" szoba. |

| Room → Booking | Restrict (nem törölhető) | A foglalási előzmények és a bevételi kimutatások nem veszhetnek el. A szobát helyette inaktiválni lehet (`IsActive = false`). |

| Guest → Booking | Restrict (nem törölhető) | A foglalás elszámolási adat, ezért megmarad. |

| Booking → Review | Cascade | Az értékelés a foglaláshoz tartozik, foglalás nélkül nincs értelme. |



Ha törlés nem lehetséges, az API `409 Conflict` választ ad érthető hibaüzenettel.



\## Végpontok



A listák rendezhetők és lapozhatók (`page`, `pageSize`, `sortBy`, `desc`), a válasz tartalmazza az összes találat számát (`totalCount`).



| Módszer | Útvonal | Leírás |

|---|---|---|

| GET | `/api/roomtypes` | Szobatípusok listája (szűrés: `minCapacity`) |

| GET | `/api/roomtypes/{id}` | Egy szobatípus |

| POST | `/api/roomtypes` | Új szobatípus |

| PUT | `/api/roomtypes/{id}` | Szobatípus módosítása |

| DELETE | `/api/roomtypes/{id}` | Szobatípus törlése |

| GET | `/api/rooms` | Szobák listája (szűrés: `roomTypeId`, `floor`, `isActive`) |

| GET | `/api/rooms/{id}` | Egy szoba |

| POST | `/api/rooms` | Új szoba |

| PUT | `/api/rooms/{id}` | Szoba módosítása |

| DELETE | `/api/rooms/{id}` | Szoba törlése |

| GET | `/api/guests` | Vendégek listája (keresés névre: `search`) |

| GET | `/api/guests/{id}` | Egy vendég |

| POST | `/api/guests` | Új vendég |

| PUT | `/api/guests/{id}` | Vendég módosítása |

| DELETE | `/api/guests/{id}` | Vendég törlése |

| GET | `/api/reviews` | Értékelések listája (szűrés: `roomId`, `minRating`) |

| GET | `/api/reviews/{id}` | Egy értékelés |

| POST | `/api/reviews` | Új értékelés |



Státuszkódok: `200` siker, `201` létrehozva, `204` módosítva/törölve, `400` hibás adat, `404` nem létező erőforrás, `409` ütközés, `422` üzleti szabály megsértése.



\## Üzleti szabályok



\### Értékelések



\- Értékelést csak lezárult (kijelentkezett) foglalásra lehet adni (különben `422`).

\- Egy foglaláshoz legfeljebb egy értékelés tartozik (különben `409`).

\- A pontszám 1 és 5 között lehet (különben `400`).



\### Foglalások, szabad szobák keresése, kimutatások



\*Szabi része



\## Felhasznált források



* &#x20;Microsoft dokumentáció: ASP.NET Core, Entity Framework Core
* w3schools
* &#x20;A kód elkészítéséhez ai claude és gemini segítségét használtam; a kódot átnéztem és megértettem.



Önértékelés
---

## Üzleti szabályok (Foglalások)

1. Egy szobára ugyanarra az időszakra nem lehet két érvényes (nem lemondott) foglalás. → **409 Conflict**
2. Csak aktív szoba foglalható. → **422**
3. A vendégek száma ≤ szoba kapacitás. → **422**
4. Ár: `TotalPrice = (CheckOut - CheckIn).Days × RoomType.PricePerNight` (Forintban, rögzítéskor)
5. Állapotátmenet: Pending → Confirmed → CheckedIn → CheckedOut (vagy bármelyik → Cancelled). → **422**
6. Lemondás csak érkezés előtt. → **422**
7. Értékelés csak lezárult (CheckedOut) foglalásra, legfeljebb egy per foglalás. → **422**

A projektet ketten csináltuk. Az én részem az adatbázis (entitások, megszorítások, migrációk, kezdeti adatok), a szobatípusok, szobák és vendégek kezelése, az értékelések, a README és a hozzájuk tartozó .http tesztek volt. A foglalásokat és a kimutatásokat a csapattársam csinálta.
---

## API végpontok

**Foglalások (Bookings)**
- `GET /api/bookings` – Foglalások listázása (szűrés: checkInFrom/To, status, guestId; lapozás: pageNumber, pageSize)
- `GET /api/bookings/{id}` – Foglalás részletei
- `POST /api/bookings` – Foglalás létrehozása
- `PATCH /api/bookings/{id}` – Foglalás státusza módosítása
- `DELETE /api/bookings/{id}` – Foglalás törlése (csak Pending/Cancelled)

Mi sikerült: Az adatbázis migrációkkal jön létre, és a megszorítások az adatbázisban is működnek. A listák szűrhetők, rendezhetők és lapozhatók. Az API DTO-kat ad vissza, és külön státuszkódot ad a hibákra (404, 409, 422). A törlésnél úgy döntöttem, hogy kapcsolódó adat mellett nem lehet törölni, hogy a foglalási előzmények megmaradjanak.
**Szobák (Rooms)**
- `GET /api/rooms/available` – Szabad szobák keresése (checkIn, checkOut, requiredCapacity)

**Kimutatások (Reports)**
- `GET /api/reports/occupancy-by-roomtype` – Szobatípusonkénti foglaltság
- `GET /api/reports/revenue-by-period` – Napi bevételek
- `GET /api/reports/average-rating-by-room` – Szobánkénti átlagos értékelés
- `GET /api/reports/top-guests` – Legtöbbet foglaló vendégek

---

Mi okozott nehézséget: A .http fájlt először nem értettem majd többszöri ai segitségel sikerült csak. A Gitnél egy ágváltás után egy fájl eltűnt, és a commitjaimat sem láttam a profilomon, mert rossz név volt beállítva. A migrációkat csak lassan értettem meg.
## Tesztelés

A `api-tesztek-foglalasok.http` fájl tartalmazza az összes végpont tesztelésére szolgáló HTTP kéréseket (sikeres és hibás esetek).

---

AI-segítség: A kód elkészítéséhez és a hibák megértéséhez ai gemini meg claude segítségét használtam. A kódot átolvastam és kipróbáltam.
## Technikai megvalósítás

- **Rétegzett architektura**: Controllers → DTOs → Services → DbContext → SQLite
- **BookingService**: Összes üzleti szabály centralizálva
- **IQueryable szűrés**: Adatbázis szintjén (nem memóriában)
- **Cascade törlés**: RoomType → Room → Booking → Review; Guest → Booking

---

Mit csinálnék másképp: Az .http fájlt már az elején elkezdeném használni, és írnék automatizált teszteket is.
## Szerzők

- **Partner**: adatmodell, migrációk, szobák/vendégek/értékelések
- **Szabi**: foglalások, keresés, kimutatások
