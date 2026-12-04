# Projektijuhtimine – kaks ülesannet

## Tehtud
- SQL Serveri esialgne EF Core migratsioon (`Migrations/20261114080000_InitialCreate.cs`).
- `SeedData` genereerib 40 kasutajat, 40 projekti, 80 projektiosalist, 80 ülesannet, 80 töölogi ja 80 manust.
- Arenduskeskkonnas käivitamisel tehakse `Database.Migrate()` ja lisatakse algandmed tühja andmebaasi.
- Kõigi kuue üksuse Get/List päringud kasutavad DTO-sid ja `OperationResult<T>` klassi.
- List päringud on lehekülgedeks jaotatud `PagedResult<T>` abil.
- Kõik kuus kontrollerit kasutavad `Result()` meetodit.

## Visual Studios
1. Ava `Projektijuhtimine.sln`.
2. Määra `Projektijuhtimine.WebAPI` startup-projektiks.
3. Kontrolli `appsettings.json` LocalDB ühendust (andmebaas `ProjektijuhtimineDb`).
4. Tee **Build Solution**. Käivita WebAPI Development keskkonnas.
5. Vaata SQL Server Object Exploreris `ProjektijuhtimineDb` tabeleid ja kirjeid.
6. Swaggeris proovi `/api/projects/list?page=1&pageSize=10` ja `/api/projects/get/1`; proovi ka teisi kontrollereid.
7. Kustuta testimiseks andmebaas ja käivita API uuesti.
8. Kopeeri ZIP-i sees oleva `Programmeerimine2-main` kausta sisu oma GitHubi hoidla juurkausta; tee commit ja push.

## Tähtis
Siin keskkonnas ei olnud .NET SDK-d ega SQL Serverit, seega build, migratsiooni käivitamine ja päringute toimimine on **kontrollimata**. SQL migratsioon on käsitsi koostatud ja EF Core'i model snapshot ei ole genereeritud. Kui tahad hiljem uusi migratsioone teha, tuleb enne Visual Studios luua ajakohane model snapshot (vajadusel baas-migratsioon uuesti genereerida).
Ära lisa päris paroole näidisandmetesse; näidiskasutajad ei ole sisselogimiseks.
