# MyFirstWpfApp – Introduktion till WPF och XAML

Detta projekt är ett enkelt exempel på hur man bygger en Windows-applikation med **WPF (Windows Presentation Foundation)**, **XAML** och **C#**.

Projektet används som facit till den första praktiska övningen i kursen **Windows applikationsutveckling**.

## Funktioner

Applikationen låter användaren:

- Skriva in sitt namn i en textruta.
- Klicka på **Hälsa** för att få ett personligt hälsningsmeddelande.
- Få en varning om inget namn har skrivits in.
- Klicka på **Rensa** för att tömma textrutan och sätta fokus på den igen.

## Tekniker

- **C#** – hanterar applikationens logik.
- **WPF** – ramverk för Windows-applikationer.
- **XAML** – deklarativt märkspråk för att bygga användargränssnitt.
- **Code-behind** – C#-kod som hanterar händelser från gränssnittet.

## Projektstruktur

**MainWindow.xaml**

Innehåller applikationens användargränssnitt med en `StackPanel`, `TextBlock`, `TextBox` och två `Button`-kontroller.

**MainWindow.xaml.cs**

Innehåller C#-koden som hanterar knapptryckningar, validerar användarens inmatning och visar meddelanden.

## Viktiga begrepp

| Begrepp | Förklaring |
|---|---|
| `StackPanel` | Placerar kontroller under varandra som standard. |
| `x:Name` | Ger en kontroll ett namn så att vi kan komma åt den från C#. |
| `Click` | Kopplar en knapptryckning till en metod i C#. |
| `MessageBox.Show()` | Visar ett meddelandefönster. |
| `string.IsNullOrWhiteSpace()` | Kontrollerar om en sträng är tom eller innehåller enbart blanksteg. |
| `Trim()` | Tar bort blanksteg i början och slutet av en sträng. |
| `Focus()` | Sätter fokus på en kontroll. |
| `InitializeComponent()` | Initierar det XAML-definierade gränssnittet. |

## Kom igång

1. Klona eller ladda ner projektet från GitHub.
2. Öppna projektets `.sln`-fil i Visual Studio.
3. Kontrollera att du har rätt version av .NET SDK installerad.
4. Starta applikationen med **F5**.
5. Testa att skriva ett namn, klicka på knapparna och lämna textrutan tom.

**Observera:** WPF fungerar endast på Windows.

## Syfte med övningen

Efter övningen ska du ha fått en grundläggande förståelse för hur man:

- Bygger ett gränssnitt med XAML.
- Använder vanliga WPF-kontroller.
- Kopplar händelser från XAML till metoder i C#.
- Läser och ändrar kontrollernas egenskaper från code-behind.
- Hanterar enkel användarinmatning och validering.

I senare lektioner bygger vi vidare på dessa kunskaper med bland annat databindning och **MVVM (Model–View–ViewModel)**.

---

**Utbildningsmaterial – Systementor AB**  
Kurs: Windows applikationsutveckling
