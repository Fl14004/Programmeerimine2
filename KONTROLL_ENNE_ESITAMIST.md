# Kontroll enne esitamist

## Projektis olemas / lähtekoodis teostatud

- [x] Solution ja eraldi WebAPI/Application projektid.
- [x] Andmeklassid ja EF Core `ApplicationDbContext`.
- [x] EF Core migratsioonid, sh `IsAdmin` veeru migratsioon.
- [x] `SeedData`: tühja andmebaasi korral 42 kasutajat ning vähemalt 40 kirjet igas ülejäänud tabelis (projektid, liikmed, ülesanded, töölogid, manused).
- [x] Käivitamisel `Database.Migrate()` ja idempotentne algandmete lisamine.
- [x] `PagedResult<T>.Empty()` ja lehekülgede kaupa pärimine.
- [x] Kõigi kuue loendi päringuklassi filtrid; handlerid rakendavad filtreid.
- [x] `IsCompleted` ja `IsEmpty` erijuhtude filtrid ülesannetele.
- [x] List-kontrollerid võtavad vastu vastava query klassi `[FromQuery]` kaudu.
- [x] Repository liidesed/klassid ja UnitOfWork; handlerid kasutavad neid, mitte DbContexti otse.
- [x] Administraatori rolliga kaitstud halduskontrollerid.
- [x] JWT autentimine, `IsAdmin`, rolli claim ning kaks sisselogimiseks mõeldud demo kasutajat.
- [x] Public API päringud ja toimingud piiravad kasutaja ülesanded/failid tokeni kasutaja ID järgi.
- [x] Failide salvestamise abstraktsioon ja kasutaja enda ülesannete failide lisamine, loetlemine, allalaadimine ja kustutamine.
- [x] Salvestuskäskude valideerimisklassid.
- [x] Klassiskeem (draw.io ja PNG) ning klasside dokumentatsioon (Markdown ja DOCX).

## Enne õpetajale saatmist tuleb sinu arvutis kindlasti teha

- [ ] Ava `Projektijuhtimine.sln` Visual Studio 2022/2026 või uuemas sobivas versioonis, kus .NET 8 SDK on paigaldatud.
- [ ] Käivita `dotnet restore` ja `dotnet build`. Selles töötluskeskkonnas .NET SDK puudus, seega kompileerimist ei saanud kinnitada.
- [ ] Kontrolli `appsettings.json` SQL Serveri ühendusstringi. Muuda JWT võti enda arenduskeskkonna saladuseks; ära kasuta näidisvõtit päris keskkonnas.
- [ ] Käivita WebAPI ning kontrolli, et migratsioonid rakenduvad ja andmebaasi tekib igasse tabelisse vähemalt 35 rida.
- [ ] Kustuta testandmebaas, käivita rakendus uuesti ja kontrolli, et andmebaas ning algandmed luuakse uuesti.
- [ ] Testi Swaggeris autentimist mõlema kontoga, administraatori ja tavakasutaja õigusi ning kasutajate andmete eraldatust.
- [ ] Testi filtrid, failide lisamine/vaatamine/kustutamine ja vigaste andmete valideerimine.
- [ ] Tee muudatustest commit ja push GitHubi vastavatesse `main` ja `repository` harudesse. Vaata `GITHUBI_HARUD.md`.

## Testkontod (ainult näidisandmebaasis)

- Administraator: `admin@example.com` / `Admin123!`
- Tavakasutaja: `user@example.com` / `User123!`
- Lisakasutajad: `tootaja1@example.com` kuni `tootaja40@example.com`, parool `Demo123!`

**Aus märkus:** lähtekood ja paketistruktuur on ette valmistatud, kuid ilma .NET SDK ja SQL Serverita ei saa väita, et build, migratsioonid, andmebaasi uuesti loomine ja kõik HTTP-testid on siin edukalt läbi tehtud. Esita töö alles pärast ülaltoodud kontrollide läbimist.
