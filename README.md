# Asset Tracking System

A C# console application for tracking company assets (computers and mobile phones) in offices in different countries. You can add assets, see them in a table sorted by office or by type, search by brand or model, remove assets by id, and keep the assets between runs in a JSON file. Every price is shown in US dollars and in the office's local currency using live exchange rates, and assets that are close to the end of their life are highlighted in yellow or red.

## Description

The app is built for a company that needs to know what equipment each office has and when it has to be replaced. It was written as a course assignment (Mini Project: Asset Tracking) to practise object-oriented programming (abstract classes, inheritance, polymorphism), LINQ sorting, `DateTime` calculations, input validation, custom exceptions, working with files (JSON serialization), calling a web API and unit testing with xUnit.

The code is split into layers, so that each class has one job:

- **Models** – `Asset` is an abstract class with the data that every asset has (id, brand, model, purchase date, price in USD, office) and validates it in its constructor. `Computer` and `MobilePhone` inherit from it. `Office` holds an office name and its currency. `AssetData` is what is saved to the file: the assets and the next free id. `CurrencyRate` is one exchange rate from the bank.
- **Services** – `AssetService` stores the asset list and does the work on it: adding (with a new id), finding by id, removing, sorting, searching and calculating the local price. `AssetFileStorage` saves the list to a JSON file and loads it back. `CurrencyConverter` converts prices with the exchange rates it is given. None of them writes to the console.
- **Data** – `EcbRateLoader` downloads today's exchange rates from the European Central Bank.
- **UI** – `ConsoleUI` shows the main menu and loads and saves the file; `AssetMenu` runs the asset menu items (add, list, search, remove); `AssetTablePrinter` prints assets as a table with colored rows; `InputHelper` reads and validates user input; `ConsoleMessages` prints colored messages and headers.
- **Program.cs** – creates all objects and passes each class what it needs through its constructor.

How the project follows Microsoft's architectural principles is described in [Architecture principles](#architecture-principles).
- **Exceptions** – custom exceptions (`ValidationException`, `AssetNotFoundException`, `UserCancelledException`, `InputClosedException`, `DataFileException`, `CurrencyRateNotFoundException`) carry error messages from the logic to the UI.

### Features

- **Add assets** – choose the type (Computer or Mobile phone), enter brand, model, purchase date and price in USD, and choose the office (Sweden, USA or Turkey). Keep adding until you type `Q` (works at any step).
- **Asset IDs** – every new asset automatically gets the next number: 1, 2, 3… An id is never given out again, even after the asset is removed or the app is restarted.
- **Input validation** – empty brand or model is rejected; the purchase date must be in the format `yyyy-MM-dd` and can't be in the future; the price must be a number greater than 0 with at most 2 decimals, and both a dot and a comma work as the decimal separator (`12.50` or `12,50`). On invalid input the app asks again instead of crashing.
- **List assets by office** – sorted by office, then by purchase date.
- **List assets by type** – sorted by type, then by purchase date.
- **Local price** – the USD price converted to the currency of the asset's office (SEK, USD or TRY) with today's exchange rates from the European Central Bank. If there is no internet connection, the app shows a warning on start, the Local Price column shows `N/A`, and everything else still works.
- **End-of-life colors** – rows in every table are red or yellow when the asset has to be replaced soon (see [End-of-life colors](#end-of-life-colors) below).
- **Search** – by part of the brand or model, case-insensitive (`oo` finds `Google Pixel` and `Lenovo Yoga`). Search again or type `Q` to go back to the menu.
- **Remove assets** – enter an asset id, check the asset shown in a table and confirm with `y` or cancel with `n`. Type `Q` to go back to the menu.
- **Save & load** – the list is saved to `assets.json` after every change (add or remove), and it is loaded automatically when the app starts. If the file is missing (first run), the app starts with an empty list; if the file is corrupted or contains invalid data, the app shows a message and starts with an empty list instead of crashing.
- **Colored messages** – green for success, red for errors, yellow for warnings, magenta for information.

## End-of-life colors

Every asset has a lifespan of **3 years** from its purchase date:

```
End of life = Purchase date + 3 years
```

Each time a table is printed, the app compares today's date with the end of life of every asset and colors the row:

| Color | Rule | Meaning |
|---|---|---|
| **Red** | 3 months or less left until the end of life, or the end of life has already passed | Replace now |
| **Yellow** | 6 months or less left (but more than 3 months) | Plan the replacement |
| Default | More than 6 months left | Nothing to do |

The checks are done from the most urgent to the least urgent: first "is it red?", then "is it yellow?", otherwise the default color.

Example for an asset bought on **2024-04-20** (end of life **2027-04-20**):

| Today is… | Time left | Row color |
|---|---|---|
| before 2026-10-20 | more than 6 months | default |
| 2026-10-20 – 2027-01-19 | 6 months or less | yellow |
| from 2027-01-20 | 3 months or less, or already expired | red |

The status is always calculated from today's date and is never stored, so the same asset becomes yellow and then red by itself as time goes by.

## Getting started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- An internet connection for the exchange rates (optional: without it, local prices show `N/A`)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (the Developer edition is free) – needed for the database (see [Preparing the database connection](#preparing-the-database-connection))

### Installation

```bash
git clone https://github.com/alakhmakova/AssetTrackingSystem.git
cd AssetTrackingSystem/AssetTrackingSystem
dotnet run
```

### Preparing the database connection

The app is being moved from the JSON file to a SQL Server database with Entity Framework Core (EF Core). The first step was to add the packages and the EF Core command-line tool. The database itself is not connected yet.

All packages use version **10.0.16**, because the project targets **.NET 10**. Without `--version`, `dotnet add package` installs the newest version (11.x), which is made for .NET 11.

Run these commands one by one in the project folder `AssetTrackingSystem/AssetTrackingSystem` (where `AssetTrackingSystem.csproj` is):

1. EF Core with the SQL Server provider (turns C# queries into SQL for SQL Server):
   ```bash
   dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 10.0.16
   ```
2. EF Core design-time tools (needed to create migrations):
   ```bash
   dotnet add package Microsoft.EntityFrameworkCore.Design --version 10.0.16
   ```
3. Reading settings (the connection string) from `appsettings.json`:
   ```bash
   dotnet add package Microsoft.Extensions.Configuration.Json --version 10.0.16
   ```
4. The `dotnet ef` command-line tool for migrations, installed once per computer. If a newer version is already installed, remove it first with `dotnet tool uninstall --global dotnet-ef`:
   ```bash
   dotnet tool install --global dotnet-ef --version 10.0.16
   ```
5. Check the tool version and that the project builds:
   ```bash
   dotnet ef --version
   dotnet build
   ```

After step 3, `AssetTrackingSystem.csproj` contains the three `PackageReference` lines, so after cloning the repository a simple `dotnet build` restores them. Only the `dotnet-ef` tool (step 4) has to be installed by hand.

### Where the data file is

The assets are saved in `assets.json` in the **folder the app is started from** (the current working directory). Which folder that is depends on how you start the app:

| How you start the app | Where `assets.json` is |
|---|---|
| `dotnet run` inside `AssetTrackingSystem/AssetTrackingSystem` (as above) | `AssetTrackingSystem/AssetTrackingSystem/assets.json`, the file with test assets that comes with the repository |
| `dotnet run --project AssetTrackingSystem` from the repository root | `AssetTrackingSystem/assets.json` in the repository root (a new, empty file) |
| Visual Studio (F5) | `AssetTrackingSystem/AssetTrackingSystem/bin/Debug/net10.0/assets.json`, a copy of the test file that is placed there on build |

If the app says *"No saved assets found. Starting with an empty list."*, it was started from a folder without `assets.json`. The file is created there after the first asset is added. To see the test assets, start the app from the project folder as shown above or from Visual Studio.

### Running the tests

From the repository root:

```bash
dotnet test
```

## How to use

After start, the app downloads the exchange rates, loads the saved assets and shows the main menu. Type the number of an option and press Enter.

```
-----------------------------
COMPANY ASSET TRACKING SYSTEM
-----------------------------
3 assets loaded from file

1-Add an Asset
2-List Assets by Office
3-List Assets by Type
4-Search Assets
5-Remove an Asset
0-Quit
Select Option 0-5:
```

### 1 – Add an asset

```
Select Option 0-5: 1
-----------------------------------------------------------
To add a new asset - follow the steps | To quit - enter 'Q'
-----------------------------------------------------------
Type (1-Computer, 2-Mobile phone): 1
Enter Brand: Lenovo
Enter Model: ThinkPad X1
Enter Purchase Date (yyyy-MM-dd): 2030-01-01
Date must be in the format yyyy-MM-dd and can't be in the future
Enter Purchase Date (yyyy-MM-dd): 2024-04-20
Enter Price in USD: -5
Price must be greater than 0 with at most 2 decimals
Enter Price in USD: 1300
1-Sweden (SEK)
2-USA (USD)
3-Turkey (TRY)
Select Office 1-3: 1
The asset "Lenovo ThinkPad X1" was successfully added to the Sweden office!

Type (1-Computer, 2-Mobile phone): q
User cancelled the operation.
```

### 2 – List assets by office

Sorted by office, then by purchase date. Local prices depend on the exchange rates of the day.

```
Select Option 0-5: 2
------------------------------------------------------------------------------------------------
Id   Type           Brand    Model         Office   Purchase Date     Price (USD)    Local Price
------------------------------------------------------------------------------------------------
1    Computer       Apple    MacBook Pro   Sweden   2023-03-15            1500.00   14607.00 SEK
3    Computer       Lenovo   ThinkPad X1   Sweden   2024-04-20            1300.00   12659.40 SEK
2    Mobile phone   Apple    iPhone 14     USA      2025-09-10             999.00     999.00 USD
------------------------------------------------------------------------------------------------
```

In the console, row 1 is red (its end of life, 2026-03-15, has passed) and row 3 is yellow (less than 6 months left). Colors are not visible in this README.

### 3 – List assets by type

The same table, sorted by type (`Computer`, then `Mobile phone`), then by purchase date.

### 4 – Search assets

Type part of a brand or a model. The matching assets are shown in a table. Type `Q` to go back to the menu.

```
Select Option 0-5: 4
-----------------------------------------------
Search by brand or model | To quit - enter 'Q'
-----------------------------------------------
Search: think
--------------------------------------------------------------------------------------------
Id   Type       Brand    Model         Office   Purchase Date     Price (USD)    Local Price
--------------------------------------------------------------------------------------------
3    Computer   Lenovo   ThinkPad X1   Sweden   2024-04-20            1300.00   12659.40 SEK
--------------------------------------------------------------------------------------------
Search: xyz
No assets found for "xyz".
Search: q
User cancelled the operation.
```

### 5 – Remove an asset

Type the id of the asset. The asset is shown in a table, and you confirm with `y` or keep it with `n`. Type `Q` to go back to the menu.

```
Select Option 0-5: 5
----------------------------------------------------------
Enter the id of the asset to remove | To quit - enter 'Q'
----------------------------------------------------------
Enter asset id to remove: 7
Asset with id 7 not found.
Enter asset id to remove: 2
--------------------------------------------------------------------------------------------
Id   Type           Brand   Model       Office   Purchase Date     Price (USD)   Local Price
--------------------------------------------------------------------------------------------
2    Mobile phone   Apple   iPhone 14   USA      2025-09-10             999.00    999.00 USD
--------------------------------------------------------------------------------------------
Remove this asset? (y/n): y
The asset "Apple iPhone 14" was successfully removed!

Enter asset id to remove: q
User cancelled the operation.
```

### 0 – Quit

Closes the application.

## Why Local Price is not stored

`Asset` has no `LocalPrice` property, and the local price is not saved in `assets.json`. It is calculated only when a table is printed.

- `PriceUsd` and `Office` (with its currency) are facts about the asset. They never change, so they are stored.
- The exchange rate changes every day. A local price saved yesterday would already be wrong today.

So the app stores the facts and calculates the local price from them when it is needed: `AssetService.GetLocalPrice(asset)` converts `asset.PriceUsd` from USD to the currency of `asset.Office`, and `AssetTablePrinter` only formats the result. This also keeps `Asset` independent from the internet: if the rates can't be downloaded, assets still load, save and display, and only the Local Price column shows `N/A`.

The same idea is used for the end of life: `EndOfLife` and the row color are calculated from the purchase date and today's date, and are not stored (`[JsonIgnore]`).

The exchange rates come from the [European Central Bank](https://www.ecb.europa.eu/stats/eurofxref/eurofxref-daily.xml). The bank gives every rate against the euro, so a price is converted through EUR: `amount / rate(from) * rate(to)`.

## Architecture principles

### Why this section

After the first version of the project, my teacher's feedback was that it needed better **separation of concerns**. To understand what exactly to improve, I read Microsoft's article [Architectural principles](https://learn.microsoft.com/en-us/dotnet/architecture/modern-web-apps-azure/architectural-principles) and checked the project against every principle in it. This section describes what I changed and how each principle is applied now, or how it will be applied when the JSON file is replaced by a database (Entity Framework Core) in the next part of the assignment.

### What was changed

Before the refactoring, `ConsoleUI` did almost everything: the main menu, every asset scenario, drawing the table, calculating the local price and loading and saving the file. It also created its own `AssetService` and `AssetFileStorage` and downloaded the exchange rates in its constructor. `CurrencyConverter` both downloaded the rates and converted prices, and `InputHelper` both read input and printed colored messages.

To increase separation of concerns and apply the single responsibility principle, the work was split like this:

| Class | Its one job |
|---|---|
| `Program.cs` | Creates all objects and connects them |
| `UI/ConsoleUI` | Main menu; loads and saves the file |
| `UI/AssetMenu` | Asset menu items: add, list, search, remove |
| `UI/AssetTablePrinter` | Prints assets as a table with colored rows |
| `UI/InputHelper` | Reads and validates user input |
| `UI/ConsoleMessages` | Prints colored messages and headers |
| `Services/AssetService` | Works with the assets, including the local price |
| `Services/CurrencyConverter` | Converts prices with the given rates |
| `Data/EcbRateLoader` | Downloads exchange rates from the European Central Bank |

The app works exactly as before; only the responsibilities of the classes changed.

### The principles one by one

**Separation of concerns** – *applied.* The code is split by the kind of work: `Models` (data and rules), `Services` (work with the assets), `Data` (getting data from outside) and `UI` (console). Services never write to the console, and the UI talks only to services. *With the database:* the `Data` layer will get the `DbContext` and an `AssetRepository` that does only database work (queries, add, remove, save). `AssetService` will keep the rules and call the repository, and the UI will still call only the service: UI → Service → Repository → DbContext. The layers are folders inside one project, which is enough for an application of this size.

**Encapsulation** – *applied.* Fields such as `_assets`, `_nextId` and `_converter` are private. Models have read-only properties and check their data in the constructor (`Asset`, `Office`, `CurrencyRate`), so an object is never in an invalid state. `AssetService` returns copies of its list (`ToList()`), so nobody can add an asset without going through `AddAsset`. The `Asset` constructor is `protected`, so only subclasses can call it. *With the database:* `Id` will change from `internal set` to `private set`, because the database will assign it. Asset data will be changed only through an `Update(...)` method that validates the new values, not through public setters. The UI and the services will never see the `DbContext`, only repository methods.

**Dependency inversion** – *not applied yet.* There are no interfaces in the project yet, so every class depends on a concrete class. *With the database:* an `IAssetRepository` interface will be declared next to `AssetService`, and `Data/AssetRepository` will implement it with EF Core. `AssetService` will depend only on the interface and will know nothing about EF Core. `Program.cs` will pass the real repository, and the service tests will use a simple fake repository, so they will not need a database. Interfaces are not planned for the UI classes, because they will never have a second implementation.

**Explicit dependencies** – *applied.* Every class asks for what it needs in its constructor, and `Program.cs` creates and passes everything: for example `new ConsoleUI(service, storage, assetMenu)`. Before the refactoring, `new ConsoleUI()` looked as if it needed nothing, but secretly downloaded the exchange rates and created the file storage. `Asset.GetStatus(DateTime today)` asks for today's date as a parameter, which is why the tests can use any date. `AssetService(CurrencyConverter? converter = null)` shows that the converter is optional. *With the database:* `AssetRepository` will receive the database options (with the connection string from `appsettings.json`) from `Program.cs` instead of reading them itself, and `EcbRateLoader` will receive the address of the rates from the configuration file.

**Single responsibility** – *applied, with three exceptions that the database step will remove.* Each class in the table above has one reason to change. Still mixed today: `ConsoleUI` runs the menu and also loads and saves the file; `AssetService` holds the rules and also keeps the assets in memory; `Asset` holds the data and rules and also the JSON attributes of the file format. *With the database:* storage moves to the repository, the table setup moves to separate configuration classes, and `ConsoleUI` no longer loads and saves, because every change is written to the database at once. New features such as reports and export will be added as new classes (for example a report service and one exporter per file format) instead of growing the existing ones.

**Don't repeat yourself (DRY)** – *applied.* Each rule has one place: the price and date rules live in `Asset.IsValidPrice` and `Asset.IsValidDate` and are used both by `InputHelper` and by the `Asset` constructor; the 3-year lifespan and the 3- and 6-month color limits are written once, in `EndOfLife` and `GetStatus`; cancelling with `Q` is checked only in `InputHelper.ReadTextOrCancel`; the date format is one constant, `InputHelper.DateFormat`, used for input, prompts and the table. Code that only looks similar was left as it is on purpose (the "repeat until `Q`" loops in the asset menu, identical message texts), because it is not the same rule.

**Persistence ignorance** – *partly applied.* The models do not inherit from a storage class and do not save themselves: saving is done by `AssetFileStorage`. The exception is the JSON attributes on `Asset` (`[JsonPolymorphic]`, `[JsonDerivedType]`, `[JsonInclude]`, `[JsonIgnore]`), which exist only for the file. *With the database:* the JSON attributes are removed together with the file storage. The database mapping (string lengths, decimal precision, the unique serial number, the link to the office) will be written in separate configuration classes in `Data/` with the EF Core Fluent API, not as attributes on the models. The only compromise is a `protected` parameterless constructor on `Asset`, which EF Core needs to load assets with their office.

**Bounded contexts** – *applied.* The whole application is one bounded context, asset tracking, with its own data store that no other application uses. *With the database:* the app will have its own database, not shared with other applications. Employees and maintenance from Level 5 belong to the same context, because they are about the same task.

## Project structure

```
AssetTrackingSystem/                       ← repository root, AssetTrackingSystem.slnx
├── AssetTrackingSystem/                   ← console application
│   ├── Program.cs                         ← entry point: creates all objects and starts ConsoleUI
│   ├── assets.json                        ← saved assets
│   ├── Models/
│   │   ├── Asset.cs                       ← abstract base class: common data, validation, end-of-life status
│   │   ├── Computer.cs                    ← Type = "Computer"
│   │   ├── MobilePhone.cs                 ← Type = "Mobile phone"
│   │   ├── Office.cs                      ← office name + currency
│   │   ├── AssetData.cs                   ← what is saved: assets + next id
│   │   ├── CurrencyRate.cs                ← one exchange rate (currency code + rate from EUR)
│   │   ├── Currency.cs                    ← enum: SEK, USD, TRY, EUR
│   │   └── LifeStatus.cs                  ← enum: Normal, Yellow, Red
│   ├── Exceptions/
│   │   ├── ValidationException.cs         ← invalid asset data
│   │   ├── AssetNotFoundException.cs      ← no asset found (search or id)
│   │   ├── UserCancelledException.cs      ← user typed Q
│   │   ├── InputClosedException.cs        ← input stream was closed (Ctrl+Z)
│   │   ├── DataFileException.cs           ← data file can't be read or written
│   │   └── CurrencyRateNotFoundException.cs ← no exchange rate for a currency
│   ├── Services/
│   │   ├── AssetService.cs                ← holds the asset list and works with it, local price
│   │   ├── AssetFileStorage.cs            ← saves and loads assets (JSON)
│   │   └── CurrencyConverter.cs           ← converts prices with the given rates
│   ├── Data/
│   │   └── EcbRateLoader.cs               ← downloads today's exchange rates from the ECB
│   └── UI/
│       ├── ConsoleUI.cs                   ← main menu, loads and saves the file
│       ├── AssetMenu.cs                   ← asset menu items: add, list, search, remove
│       ├── AssetTablePrinter.cs           ← table with colored rows
│       ├── InputHelper.cs                 ← reads and validates input
│       └── ConsoleMessages.cs             ← colored messages and headers
└── AssetTrackingSystem.Tests/             ← xUnit tests
    ├── AssetTests.cs
    ├── OfficeTests.cs
    ├── CurrencyRateTests.cs
    ├── InputHelperTests.cs
    ├── AssetServiceTests.cs
    └── CurrencyConverterTests.cs
```

## Tests

71 xUnit tests, all passing.

| Test class | What is tested |
|---|---|
| `AssetTests` | Constructor sets all properties; empty brand/model, a future date, an invalid price (0, negative, more than 2 decimals) and a missing office throw `ValidationException`; spaces around brand and model are trimmed; `IsValidPrice` and `IsValidDate` |
| `OfficeTests` | Constructor sets name and currency; empty name throws `ValidationException`; spaces around the name are trimmed |
| `InputHelperTests` | `TryParsePrice` reads a price with a dot or a comma (`12.50` and `12,50`) and rejects text, thousands separators, two separators and a minus sign |
| `CurrencyRateTests` | Constructor sets code and rate; a rate of 0 or below and an empty currency code throw `ValidationException` |
| `AssetServiceTests` | Ids grow and are never reused; both sorts (including an empty list); `HasAssets`; `GetData` / `LoadData` (including a hand-edited `NextId` that is too small); get and remove by id (found / not found); search by brand, by model, case-insensitive, with spaces around the text, empty text throws `ValidationException`, nothing found; `null` passed to `AddAsset` or `LoadData` throws `ArgumentNullException` |
| `CurrencyConverterTests` | USD→SEK, USD→EUR, EUR→SEK, same currency, missing rate throws `CurrencyRateNotFoundException`. Uses fixed fake rates, so no internet is needed |

### Out of test scope (on purpose)

- **`ConsoleUI`, `AssetMenu`, `AssetTablePrinter`, `ConsoleMessages` and the console part of `InputHelper`** – they only read from and write to the console. They were tested by hand. The price parsing (`TryParsePrice`) is a separate method and is tested.
- **`EcbRateLoader.LoadRates`** – it downloads live data from the bank, so the result depends on the internet and changes every day. The conversion logic is tested with fake rates instead.

### Not written yet

- Tests for `AssetFileStorage` (save and load round trip, missing file, corrupted file → `DataFileException`).
- Tests for `Asset.GetStatus` (Normal / Yellow / Red at the boundary dates).

## Levels completed

- [x] Level 1 – Basic classes & objects (`Computer`, `MobilePhone`, `List<Asset>`)
- [x] Level 2 – Sorting by type and purchase date, end-of-life warning colors
- [x] Level 3 – Offices in Sweden, USA and Turkey, currency conversion with a live API, sorting by office and purchase date
- [x] Level 4 – Abstract base class, inheritance, polymorphism, unique asset id, menu system
- [x] Level 5 (partly) – save & load assets from a JSON file, auto-save on add and remove, ids are never reused
- Bonus: search by brand/model, remove asset, colorful console UI, exception handling, API-based currency conversion, unit tests

## Credits

Created by Anastasiya Lakhmakova – GitHub: [@alakhmakova](https://github.com/alakhmakova)

The exchange-rate download is based on the course example `LiveCurrency.cs`.
