# VedicSoftware_KT_Backend

> A backend service that powers Vedic astrology, numerology, Vastu, matchmaking, and mobile-number analysis for the [Numeriisoft](https://numeriisoft.com/#/login) platform.

This project was originally part of a larger system. It exposes a set of REST APIs that the Numeriisoft front-end uses to compute birth-chart facts, name numbers, lucky dates, property dimensions, and more. Think of it as the **calculation engine** behind an online Vedic-astrology / numerology product.

---

## What does it actually do?

Numeriisoft is a cloud-based software for astrologers, numerologists, and their clients. The product bundles several calculation tools into one place. This repo implements the server-side logic for the most computation-heavy of them:

| Feature | What the user gets | Endpoint |
|---|---|---|
| **Panchang (Hindu Almanac)** | Sunrise / sunset, tithi, vara, nakshatra, yoga, karana, rahu-kaal, abhijeet muhurat, chaugadhiya, hora, planets positions, planetary aspects… for any date, time, and place on earth. | `POST /api/AddGeographic` |
| **Additional Panchang** | Chandrabala, ghatak, tarabala and tara-chakra (lunar mansion lifecycle). | `POST /api/AdditionalPanchang` |
| **Single Panchang lookup** | Read-only lookup of stored planet positions for a given date. | `GET /api/GetPanchangById/{date}` |
| **Muhurat (Auspicious Timing)** | For a given day, find which of 11 life-events (vehicle purchase, griha-pravesh, marriage, business start, …) are auspicious, with comments. | Computed inside `AddGeographic` |
| **Name + Health Analysis** | Birth-date numerology, Pythagorean / Chaldean compound numbers, health number, personal year/month/day, alphabet content, daily report. | `POST /api/Name_HealthAnalysis` |
| **Match Making (Compatibility)** | Numerology-based compatibility between two people. | `POST /api/MatchMaking` |
| **Mobile Number Analysis** | Analyzes a 10-digit number in 2-digit groups; checks impact and result for each pair. Supports up to 5 numbers at once. | `POST /api/PhoneNumber`, `POST /api/FivePhoneNumber` |
| **Vastu (Property) Analysis** | Direction-wise area average / upper / lower limits, interior impact, and property dimensions (width / length / height) analysis. | `POST /api/Vastu`, `POST /api/InteriorVastu`, `POST /api/VastuArea` |
| **Panch Pakshi (Five-Bird) Yama** | Tamil/South-Indian system of bird-based activity timing, split into 5 day + 5 night “yamas” with friends/enemy impact. | Computed inside `AddGeographic` |

Each calculation is rooted in either **standardised lookup tables** (Avakhada Chakra, Chandrabala, Tarabala, Ghatak, Muhurat, Panch Pakshi, Mobile 2-digits, Number Descriptions…) or in **formula-based astronomy** (Sunrise/Sunset, planet positions, nakshatra, yoga, karana, tithi, etc.) using the [`Innovative.SolarCalculator`](https://github.com/kevinswiber/solarcalculator) package.

---

## Tech stack

- **.NET 8** (ASP.NET Core Web API)
- **Entity Framework Core 8** + **SQL Server** (tables seeded with Vedic reference data)
- **AutoMapper 12**
- **Newtonsoft.Json 13**
- **Innovative.SolarCalculator 3.3** (sunrise / sunset)
- **xUnit + FakeItEasy + FluentAssertions** (test project)

```
VedicSoftware_KT_Backend.sln
├── VedicSoftware_KT_Backend/         ← ASP.NET Core Web API
│   ├── Controllers/                  ← GeographicController (single hub for all endpoints)
│   ├── Services/                     ← 8 calculation / data-access "repos"
│   ├── Data/Context/                 ← EF Core DbContext
│   ├── Data/Models/                  ← DTOs + DB models
│   ├── Migrations/                   ← 6 EF migrations (initial → PANCHPAKSHI)
│   └── Program.cs
└── VedicSoftware_KT_XUnitTest/       ← xUnit test project
```

---

## API quick reference

All endpoints are under the prefix `api/`:

```http
GET  /api/GetPanchangById/{date}        # Lookup stored planet positions for a date
POST /api/AddGeographic                  # Full panchang + muhurat + yama + aspects
POST /api/AdditionalPanchang             # Chandrabala, tarabala, ghatak, tara-chakra
POST /api/PhoneNumber                    # Single mobile-number analysis
POST /api/FivePhoneNumber                # Up to 5 numbers at once
POST /api/Vastu                          # Direction-wise area analysis
POST /api/InteriorVastu                  # Interior item impact lookup
POST /api/VastuArea                      # Property dimensions analysis
POST /api/Name_HealthAnalysis            # Birth + name numerology
POST /api/MatchMaking                    # Boy/Girl numerology compatibility
```

A live Swagger UI is available in Development: `http://localhost:5128/swagger` (or `https://localhost:7012/swagger`).

---

## Running it locally

1. **Prerequisites**
   - .NET 8 SDK
   - SQL Server (LocalDB works) with a database called `VedicSoftwareKT_DB`

2. **Update the connection string** in `VedicSoftware_KT_Backend/appsettings.json` if needed:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=ABO;Database=VedicSoftwareKT_DB;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
   }
   ```

3. **Apply migrations**

   ```bash
   dotnet ef database update --project VedicSoftware_KT_Backend
   ```

4. **Seed reference data** (Avakhada Chakra, Chandrabala, Tarabala, Hindu Months, Hindu Seasons, Vastu Interiors, Muhurat, MobileTwoDigits, DailyReport, NumberDescriptions, PANCHPAKSHI) — these tables are required for the API to work.

5. **Run**

   ```bash
   dotnet run --project VedicSoftware_KT_Backend
   ```

6. **Open** `http://localhost:5128/swagger` to test.

---

## A simple request/response walk-through

The flagship endpoint is `POST /api/AddGeographic`. Given a date, time, and place, it returns **the complete almanac for that moment** in a single response:

```json
POST /api/AddGeographic
{
  "dateTime":      "2024-12-30T10:15:00",
  "latitude":      28.6139,
  "longitude":     77.2090,
  "timezone":      330,
  "place":         "New Delhi",
  "dateLightSaving": "N",
  "sunSignAndDegree":  "08s-15:30:20",
  "moonSignAndDegree": "03s-22:10:45",
  "panchPakshi":   ""
}
```

The response includes sunrise, sunset, tithi, nakshatra, yoga, karana, rahu-kaal, abhijeet muhurat, chaugadhiya, hora, planet aspects (Sun–Moon, Sun–Mars, …), Chandrabala, Tarabala, Ghatak, Tara-chakra, Muhurat suitability for 11 events, Panch Pakshi yamas (1–5 day, 6–10 night) with friends/enemy/impact, and more.

In short: **one call replaces what would normally be many tables of Vedic almanac data.**

---

## Project context

- Part of the larger **Numeriisoft** product: <https://numeriisoft.com/>
- Sister product: see also [numerologysoftware.in](https://numerologysoftware.in/) which markets the same family of Vedic + numerology tools.
- Built with **Rider / Visual Studio** on macOS / Windows.
- The original front-end (Angular, based on the `#` routing) is not in this repo — only the backend calculation engine.

---

## Notes for anyone picking this up

- The repository is a **calculation-heavy legacy service**. Most of the value is in the domain logic (Vedic tables, formula code in `PanchangRepo` and `GeographicRepo`), not in plumbing.
- The `Services/*` folders are named `…Repo` but they are really **calculation + lookup services**, not pure data-access. The `PlantsAspects` service, for example, mixes long-running planet-degree math with database reads.
- A few endpoints (e.g. `AdditionalPanchang`) are designed to be called **after** a panchang has already been produced, since they only re-derive a small subset of the data.
- See `Properties/launchSettings.json` for the local ports (default `5128` for HTTP, `7012` for HTTPS).
