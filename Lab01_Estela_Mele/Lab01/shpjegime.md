# Lab01_Estela_Mele – Instalimi i ambientit të zhvillimit
 
## Përshkrimi
Ky laborator përgatit ambientin për të gjitha laboratorët e tjerë: Visual Studio, .NET 10 SDK, SQL Server Express dhe SSMS. Aplikacioni konsol `Lab01` shfaq versionin e runtime-it (`Environment.Version`) dhe numrin e rreshtave në tabelën `Studentet` të databazës `StudentDB` (me `ExecuteScalar`).
 
## Hapat për ekzekutim
 
1. Ekzekutoni skriptin SQL në SSMS:
```sql
CREATE DATABASE StudentDB;
GO

USE StudentDB;
GO

CREATE TABLE Studentet
(
	Id INT IDENTITY(1,1) PRIMARY KEY,
	Emri NVARCHAR(50) NOT NULL,
	Mbiemri NVARCHAR(50) NOT NULL
);
GO

INSERT INTO Studentet (Emri, Mbiemri)
VALUES
	(N'Estela', N'Mele'),
	(N'Megi', N'Kola'),
	(N'Henri', N'Guri');
GO

SELECT * FROM Studentet;
GO
```
 
2. Connection string-u është në `Program.cs` dhe përdor Windows Authentication
   (Integrated Security=True), pra nuk përmban fjalëkalim:
```C#
Server=.\SQLEXPRESS;Database=StudentDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;
```
 
   Nëse përdorni LocalDB, ndryshoni serverin në `(localdb)\\MSSQLLocalDB`.
 
3. Nga dosja e projektit ekzekutoni:
```
dotnet restore
dotnet build
dotnet run
```
 
Rezultati i pritur:
 
```
Versioni i runtime-it: 10.x.x
Numri i rreshtave tek Studentet: 3
```
 
## Pamje ekrani
- `dotnet --list-sdks`: ![sdks](img/dotnet.png)
- SSMS me tabelën `Studentet`: ![ssms](img/ssms.png)
- Rezultati i programit konsol: ![konsol](img/konsol.png)

## Çfarë nuk funksionon
Asgjë – të gjitha kërkesat funksionojnë.