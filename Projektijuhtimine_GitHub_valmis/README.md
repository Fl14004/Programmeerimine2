# Projektijuhtimine

Projektijuhtimise rakendus ASP.NET Core WebAPI ja Entity Framework Core abil.

## Lahenduse struktuur

```text
Projektijuhtimine/
├── Projektijuhtimine.sln
├── Projektijuhtimine.WebAPI/          # API, kontrollerid ja käivitamine
├── Projektijuhtimine.Application/     # Andmemudelid, EF Core, CQRS ja DTO-d
└── docs/                              # Klassiskeem ja projekti dokumentatsioon
```

## Kasutatud tehnoloogiad

- C# ja .NET
- ASP.NET Core WebAPI
- Entity Framework Core
- SQL Server / LocalDB
- MediatR (CQRS päringud)
- Swagger

## Käivitamine Visual Studios

1. Ava `Projektijuhtimine.sln`.
2. Sea `Projektijuhtimine.WebAPI` käivitusprojektiks.
3. Kontrolli `Projektijuhtimine.WebAPI/appsettings.json` failis `DefaultConnection` ühendust.
4. Tee **Build → Build Solution**.
5. Käivita projekt ning ava Swaggeri kasutajaliides aadressil `/swagger`.

Arenduskeskkonnas käivitab rakendus migratsioonid ja lisab algandmed automaatselt (`Program.cs`). Veendu, et SQL Server LocalDB on arvutis saadaval.

## Andmebaasi migratsioonid

Visual Studio Package Manager Console'is:

```powershell
Add-Migration InitialCreate -Project Projektijuhtimine.Application -StartupProject Projektijuhtimine.WebAPI
Update-Database -Project Projektijuhtimine.Application -StartupProject Projektijuhtimine.WebAPI
```

Kui migratsioon on juba olemas, ära loo sama migratsiooni uuesti; vajadusel kasuta ainult `Update-Database`.

## Funktsioonid

Application projekt sisaldab andmemudeleid, `ApplicationDbContext`-i, algandmete loomist, DTO-sid, lehekülgede kaupa päringute tuge ning Get/List päringuid ja nende handlereid. WebAPI projektis on vastavad kontrollerid.

## Dokumentatsioon

Projekti klassiskeem, klasside dokumentatsioon, CQRS-i selgitus ja käivitamisjuhendid asuvad `docs/` kaustas.

## Enne GitHubi üleslaadimist

- Ära lisa `bin/`, `obj/`, `.vs/` ega kasutaja/spetsiifilisi IDE-faile.
- Ära lisa paroole ega päris saladusi `appsettings.json` faili.
- Tee Visual Studios Build Solution ja testi API päringud Swaggeris.
