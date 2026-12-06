# Lab03_Estela_Mele – Lëvizja e një Label në VB.NET dhe C#

## Përshkrimi
Aplikacion Windows Forms (.NET 9) që lëviz një Label (`lblFTI`) brenda formës. Programi është realizuar dy herë, me të njëjtën logjikë: një version në C# (`Lab03_CS`) dhe një në VB.NET (`Lab03_VB`, me `Option Strict On`).

## Struktura e projektit
- `Lab03_CS/` – versioni C#: `Program.cs`, `Form1.cs`, `Form1.Designer.cs`, `Form1.resx`.
- `Lab03_VB/` – versioni VB.NET: `Form1.vb`, `Form1.Designer.vb`, `Form1.resx`.

## Kontrollet kryesore
| Kontrolli | Roli |
|---|---|
| `lblFTI` | Label-i që lëviz |
| `btnLevizX`, `btnLevizY` | Lëvizin Label-in horizontalisht / vertikalisht |
| `nudHapi` | NumericUpDown për hapin në piksel |
| `btnRivendos` | Rikthen Label-in në qendër |
| `btnStart`, `btnStop`, `timerLevizje` | Animimi automatik (bonus) |
| `lblStatusi` | Shfaq X, Y dhe ngjyrën në hex (p.sh. `#2F5597`) |

## Çfarë realizon
- **Lëvizja me hap**: `BtnLevizX_Click` / `BtnLevizY_Click` thërrasin `LlogaritPozicionin(...)` me hapin nga `nudHapi`.
- **Bounce**: kur pozicioni del jashtë kufijve, drejtimi (`_drejtimX` / `_drejtimY`) shumëzohet me -1 dhe pozicioni kufizohet me `Math.Clamp`. Kufijtë llogariten me `ClientSize`, jo me madhësinë e formës.
- **Ngjyrë e rastësishme**: `NdryshoNgjyren()` përdor `Color.FromArgb(r, g, b)`; objekti `Random` krijohet një herë si fushë.
- **Statusi**: `PerditesoStatusin()` shfaq pozicionin dhe ngjyrën në format hex.
- **Rivendos dhe Resize**: `VendosNeQender()` e vendos Label-in në qendër të `ClientSize`.
- **Bonus – tastiera**: shigjetat lëvizin Label-in (`KeyPreview` = true, `Form1_KeyDown`).
- **Bonus – animimi**: `Start` / `Stop` ndezin dhe ndalojnë `timerLevizje`.

## Tabela krahasuese VB.NET kundrejt C#
Dallimet e sintaksës që hasa gjatë realizimit të të dy versioneve:

| Koncepti | VB.NET | C# |
|---|---|---|
| Lidhja e ngjarjes | `Private Sub BtnLevizX_Click(...) Handles btnLevizX.Click` | `btnLevizX.Click += BtnLevizX_Click;` (Designer) |
| Deklarimi i variablës | `Dim newX As Integer = pozicioniAktual.X + dx` | `int newX = pozicioniAktual.X + dx;` |
| Operatori logjik "ose" | `newX < 0 OrElse newX > maxX` | `newX < 0 \|\| newX > maxX` |
| Pjesëtimi i plotë | `(Me.ClientSize.Width - lblFTI.Width) \ 2` | `(ClientSize.Width - lblFTI.Width) / 2` (int me int) |
| Instanca aktuale | `Me.ClientSize` | `this.ClientSize` ose vetëm `ClientSize` |
| Procedurë dhe funksion | `Sub ... End Sub`; `Function ... As Point ... End Function` | `void Metoda() { }`; `Point Metoda() { }` |
| Fundi i bllokut | `End If`, `End Sub`, `End Class` | kllapat `{ }` |
| Kushti `if` | `If kushti Then ... End If` | `if (kushti) { ... }` |
| Zgjedhja me shumë raste | `Select Case e.KeyCode` / `Case Keys.Right` / `Case Else` | `switch (e.KeyCode) { case Keys.Right: ... break; default: ... }` |
| Konvertimi i `NumericUpDown` | `Decimal.ToInt32(nudHapi.Value)` | `(int)nudHapi.Value` |
| Krijimi i objektit | `Private ReadOnly _random As New Random()` | `private readonly Random _random = new();` |
| Vlera logjike | `e.Handled = True` | `e.Handled = true;` |
| Dalja nga metoda | `Return` (pa vlerë) / `Return New Point(newX, newY)` | `return;` / `return new Point(newX, newY);` |
| Konstruktori | `Public Sub New()` | `public Form1()` |
| Kontrolli i tipeve | `Option Strict On` | `<Nullable>enable</Nullable>` |

## Dallimet mes dy versioneve
- Lidhja e ngjarjeve: në VB me `Handles btnLevizX.Click`, në C# me `+=` (Designer).
- Konvertimi i `NumericUpDown`: `Decimal.ToInt32(nudHapi.Value)` në VB, `(int)nudHapi.Value` në C#.
- Në `Form1_KeyDown`, versioni C# thërret `LlogaritPozicionin` (me bounce), ndërsa VB e kufizon pozicionin drejtpërdrejt me `Math.Clamp`.
- Në `Resize`, versioni C# ndalon edhe timer-in; VB vetëm e rivendos Label-in në qendër.

## Hapat për ekzekutim
1. Hapni projektin në Visual Studio (nevojitet .NET 9 SDK ose më i ri, me workload-in *.NET desktop development*): `Lab03_CS/Lab03_CS.sln` ose `Lab03_VB/Lab03_VB.sln`.
2. Shtypni **F5**, ose nga dosja e projektit në terminal:
   ```
   dotnet build
   dotnet run
   ```
3. Projektet nuk përdorin databazë, prandaj nuk ka skript SQL.

## Pamje ekrani
**C# (Lab03_CS)**
![Forma C#](img/cs_form.png)

**VB.NET (Lab03_VB)**
![Forma VB](img/vb_form.png)

## Çfarë nuk funksionon
Nuk ka probleme të njohura.