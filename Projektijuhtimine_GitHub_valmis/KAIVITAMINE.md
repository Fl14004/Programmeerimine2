# Andmebaas ja API – kontrollimine

1. Ava Projektijuhtimine.sln Visual Studios. Vajalik .NET 8 SDK ja SQL Server LocalDB.
2. Sea Projektijuhtimine.WebAPI startup projektiks. Build Solution.
3. Olemasolev InitialCreate migratsioon on juba kaasas; ära lisa sama migratsiooni uuesti. Package Manager Console: `Update-Database -Project Projektijuhtimine.Application -StartupProject Projektijuhtimine.WebAPI`.
4. Käivita F5 (Development). Program.cs rakendab migratsioonid ja SeedData täidab tühja andmebaasi.
5. SQL Server Object Explorer: (localdb)\MSSQLLocalDB → Databases → ProjektijuhtimineDb. Kontrolli tabelite ridade arvu: Users 40, Projects 40, ProjectMembers 80, Tasks 80, WorkLogs 80, Attachments 80.
6. Peata rakendus. Ainult juhul, kui tegemist on kustutatava testandmebaasiga, kustuta ProjektijuhtimineDb ja käivita uuesti. Kontrolli samu arve.
7. Swagger: https://localhost:7190/swagger. Kõigi kuue kontrolleri (Users, Projects, ProjectMembers, Tasks, WorkLogs, Attachments) puhul testi GET /api/{controller}/list?page=1&pageSize=10 (200), get/1 (200), get/999999 (404), get/0 (404), list?pageSize=101 (400). Testi ka teist lehte ja tühja lehte.
8. Pärast kontrolli commit ja push GitHubi.

Märkus: failiviited on näidisandmed, mitte päris üleslaaditud failid. Kasutajatel pole veel autentimist. Õpetaja näidis-ZIP ei olnud kaasas. Buildi ja SQL Serveri käivitust ei ole siin keskkonnas tehtud.
