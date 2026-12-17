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

- **Partner**: adatmodell, migrációk, szobák/vendégek/értékelések
- **Szabi**: foglalások, keresés, kimutatások
