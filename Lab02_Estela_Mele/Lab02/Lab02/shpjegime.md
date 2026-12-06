# Lab02_Estela_Mele – Komponentët e Windows Forms dhe ngjarjet
 
## Përshkrimi
Aplikacion Windows Forms (C#, .NET 9) për regjistrimin e studentëve. Forma përmban fushat Emri, Mbiemri, Email, Mosha, nivelin e studimeve (RadioButton), interesat (CheckBox), pranimin e kushteve, një ProgressBar me përqindjen e plotësimit dhe një ListBox me studentët e regjistruar.

## Struktura e projektit

- `Program.cs` – pika e nisjes së aplikacionit.
- `Form1.cs` – logjika e formës dhe trajtimi i ngjarjeve.
- `Form1.Designer.cs` – krijimi dhe konfigurimi i komponentëve të formës.
- `Form1.resx` – burimet e përdorura nga forma.
- `Studenti.cs` – klasa që përfaqëson një student dhe të dhënat e tij.

## Klasa Studenti

Klasa `Studenti` përdoret për të ruajtur të dhënat e një studenti të regjistruar, si emri, mbiemri, email-i, mosha, niveli i studimeve dhe interesat.

Çdo regjistrim krijon një objekt të ri të kësaj klase, i cili ruhet në listën `List<Studenti>`.
 
Çfarë realizon:
- **KeyPress**: Emri/Mbiemri pranojnë vetëm shkronja, hapësirë dhe vizë; Mosha vetëm numra.
- **Validating + ErrorProvider**: fusha e detyrueshme, email me Regex, moshë 16–100 (`int.TryParse`).
- **Progresi**: `PerditesoProgresin()` numëron 7 kritere (`perqind = plotesuar * 100 / 7`); ngjyra e Label-it është e kuqe nën 50%, portokalli nën 100%, jeshile në 100%.
- **Regjistro**: `ValidateChildren()`, shton `Studenti` në `List<Studenti>` dhe në `lstStudentet`, pastaj pastron formën.
- **Pastro**: konfirmim Yes/No, pastaj `RistartoFormen()`.
- **FormClosing**: konfirmim kur ka të dhëna të paruajtura (`e.Cancel = true` te No).
- Butoni Regjistro aktivizohet vetëm kur `chkPranoj` është i shënuar.

## Kontrolli i të dhënave

Kontrolli i të dhënave realizohet në dy nivele:
- `KeyPress` kufizon karakteret që përdoruesi mund të shkruajë në fusha të caktuara.
- `Validating` kontrollon nëse vlerat e vendosura janë të vlefshme përpara vazhdimit të procesit.

`ErrorProvider` shfaq mesazhe pranë fushave ku ka gabime.
 
## Hapat për ekzekutim
1. Hapni `Lab02.sln` në Visual Studio (nevojitet .NET 9 SDK ose më i ri, me workload-in *.NET desktop development*).
2. Shtypni **F5**, ose nga terminali:
```
dotnet build
dotnet run
```
3. Projekti nuk përdor databazë, prandaj nuk ka skript SQL.
 
## Pamje ekrani
![Forma boshe](img/forma_bosh.png)
![Kufizimi i interesave](img/kufizim.png)
![Regjistrimi me sukses](img/sukses.png)
 
## Çfarë nuk funksionon
Nuk ka probleme të njohura.
 