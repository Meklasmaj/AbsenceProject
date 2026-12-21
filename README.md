# AbsenceProject

Prototype til et dansk gymnasium, der giver et bedre overblik over elevernes fravær end Lectio og Excel.
Eksamensprojekt på 2. semester, datamatikeruddannelsen.

Alle navne og al fraværsdata i databasen er opdigtede testdata.

## Krav

- Windows
- [.NET 10 SDK](https://dotnet.microsoft.com/download) og Visual Studio med understøttelse af .NET 10
- SQL Server 2016 eller nyere, fx Developer eller Express
- SQL Server Management Studio (SSMS) eller `sqlcmd` til at køre scripts

## Opsætning

### 1. Tillad SQL-logins på SQL Serveren

Demo-brugerne logger ind med brugernavn og password (SQL Server Authentication). En ny SQL Server
tillader ofte kun Windows-logins, så det skal måske slås til:

1. Åbn SSMS, og forbind til serveren.
2. Højreklik på serveren i Object Explorer, og vælg **Properties**.
3. Vælg **Security**, og vælg **SQL Server and Windows Authentication mode**.
4. Klik **OK**, højreklik på serveren igen, og vælg **Restart**.

### 2. Opret databasen

Kør de fire scripts i `AbsenceProject.Core/Database` i denne rækkefølge, logget ind som administrator
(fx med din egen Windows-bruger):

| Nr. | Script | Gør |
|---|---|---|
| 1 | `01 CreateDatabase.sql` | Opretter databasen `AbsenceDB`, alle tabeller og testdata |
| 2 | `02 ViewsAndProcedures.sql` | Opretter views og stored procedures |
| 3 | `03 Roles.sql` | Opretter studievejleder-rollen `role_advisor` og giver den rettigheder |
| 4 | `04 DemoLogins.sql` | Opretter demo-login til studievejlederen i testdata |

**I SSMS:** Åbn scriptet med **File → Open → File**, og klik **Execute** (F5).

**Med sqlcmd:** Kør fra mappen `AbsenceProject.Core/Database`:

```powershell
sqlcmd -S localhost -E -C -b -f 65001 -i "01 CreateDatabase.sql"
sqlcmd -S localhost -E -C -b -f 65001 -i "02 ViewsAndProcedures.sql"
sqlcmd -S localhost -E -C -b -f 65001 -i "03 Roles.sql"
sqlcmd -S localhost -E -C -b -f 65001 -i "04 DemoLogins.sql"
```

`-f 65001` sørger for, at æ, ø og å bliver læst rigtigt. Bruger du SQL Server Express, hedder serveren
typisk `localhost\SQLEXPRESS` i stedet for `localhost`.

> **Bemærk:** `01 CreateDatabase.sql` sletter og genopretter alle tabeller. Alle data i `AbsenceDB` går tabt.
> Alle scripts kan køres flere gange.

### 3. Opret appsettings.json

Programmet henter forbindelsen til databasen fra `AbsenceProject.UI/appsettings.json`. Filen er ikke
med i Git, fordi den kan indeholde passwords. Kopiér eksemplet i samme mappe:

```powershell
Copy-Item AbsenceProject.UI\appsettings.example.json AbsenceProject.UI\appsettings.json
```

Programmet logger ind som den bruger, der står i forbindelsen. Her er det studievejlederen Line, som er den
eneste [demo-bruger](#demo-bruger).

```json
{
  "ConnectionStrings": {
    "AbsenceDB": "Server=localhost;Database=AbsenceDB;User Id=login_line;Password=Demo-Line-2026!;Encrypt=True;TrustServerCertificate=True;"
  }
}
```

### 4. Kør programmet

Åbn `AbsenceProject.sln` i Visual Studio, vælg `AbsenceProject.UI` som startprojekt, og tryk F5.

Eller kør fra mappen med `AbsenceProject.sln`:

```powershell
dotnet run --project AbsenceProject.UI
```

## Demo-bruger

`04 DemoLogins.sql` opretter login til én medarbejder, studievejlederen Line Christensen. Loginet må kun køre studievejleder-rollens stored
procedures og ser kun eleverne i de klasser, Line er studievejleder for. Det har ingen rettigheder til tabellerne.

| Navn | Rolle | Login | Password | Ser |
|---|---|---|---|---|
| Line Christensen | Studievejleder (`role_advisor`) | `login_line` | `Demo-Line-2026!` | Eleverne i 1.a og 1.b og deres fremmøde |

> Dette login og password er kun til demo og må aldrig bruges på en rigtig server.

## Tests

Kør unit tests fra mappen med `AbsenceProject.sln`:

```powershell
dotnet test AbsenceProject.Test
```

## Projekter

| Projekt | Indhold |
|---|---|
| `AbsenceProject.Core` | Modeller, repositories og databasescripts |
| `AbsenceProject.UI` | WPF-programmet (MVVM) |
| `AbsenceProject.Test` | Unit tests (MSTest) |
