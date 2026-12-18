# Projektijuhtimine

C# / .NET 8 Web API projekt projektide, ülesannete, liikmete, töötundide ja failide haldamiseks.

## Käivitamine

1. Paigalda .NET 8 SDK ja SQL Server (või LocalDB).
2. Ava `Projektijuhtimine.sln` Visual Studios.
3. Kontrolli `Projektijuhtimine.WebAPI/appsettings.json` faili `ConnectionStrings:DefaultConnection` väärtust.
4. Muuda arenduskeskkonna JWT võti enda salajaseks vähemalt 32 baidi pikkuseks väärtuseks. Ära kasuta päris saladust GitHubi üles laaditavas failis.
5. Käivita `Projektijuhtimine.WebAPI` projekt. Rakendus rakendab migratsioonid ja lisab arenduse näidisandmed automaatselt.
6. Swagger asub aadressil `/swagger`.

## Arenduse testkasutajad

- Administraator: `admin@example.com` / `Admin123!`
- Tavakasutaja: `user@example.com` / `User123!`
- Muud näidiskasutajad: `tootaja1@example.com` kuni `tootaja40@example.com`, parool `Demo123!`

Testkasutajate paroolid salvestatakse andmebaasi PBKDF2 räsina. Vaheta need enne päris kasutust.

## API põhimõtted

- `api/Authentication/authenticate` väljastab JWT tokeni.
- Administraatori halduscontrollerid nõuavad `Admin` rolli.
- `api/public` marsruudid nõuavad sisselogimist ning kasutaja andmed filtreeritakse tokenis oleva kasutaja ID järgi.
- Failid salvestatakse `FilesRoot` kausta; andmebaasi salvestatakse faili metaandmed ja salvestatud failinimi.
- List-päringud toetavad lehekülgede kaupa pärimist ja päringupõhiseid filtreid.
- List-päringute käsitlejad kasutavad Repository/UnitOfWork abstraktsioone.

## Andmemudel

- User
- Project
- ProjectMember
- ProjectTask
- WorkLog
- Attachment

Näidisandmestikus on vähemalt 35 kirjet igas tabelis.

## Märkus kontrollimise kohta

Projekt on koostatud õpetaja näidisprojektide struktuuri järgi. Enne esitamist tuleb see kohalikus .NET 8 ja SQL Serveri keskkonnas läbi ehitada ning Swaggeris kontrollida. Selles keskkonnas ei olnud .NET SDK-d, seega ei saanud siin `dotnet build` ega andmebaasi käivitust kinnitada.
