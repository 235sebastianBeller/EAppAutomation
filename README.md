# EaAppAutomationTesting

End-to-end automated test suite for the **EA Employee App** demo site (`http://eaapp.somee.com`), built with **SpecFlow (BDD)**, **Playwright** and **NUnit** on .NET 8.

## Stack

- **.NET 8** (`net8.0`)
- **SpecFlow 3.9** + **SpecFlow.NUnit** — Gherkin scenarios
- **Microsoft.Playwright** — browser automation (Chromium)
- **NUnit** — test execution engine
- **CsvHelper** — loads reference data from CSV
- **SpecFlow.Assist / SpecFlow.Assist.Dynamic** — maps Gherkin tables to objects

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Playwright browsers installed (see below)

## Getting started

```bash
dotnet build
pwsh bin/Debug/net8.0/playwright.ps1 install
```

## Running the tests

Run the full suite:

```bash
dotnet test
```

Run a single feature or scenario:

```bash
dotnet test --filter "FullyQualifiedName~ShowEmployees"
```

By default the browser runs headed (`Headless = false`) with a 2s delay between actions (`SlowMo`), configured in `Drivers/PlaywrightDriver.cs`, so the run can be watched visually.

## Project structure

```
Features/           Gherkin scenarios (one file per capability)
StepDefinitions/    SpecFlow bindings translating each Gherkin step into code
Pages/              Page Object Model: one class per page, with its locators and actions
Drivers/             Playwright browser lifecycle (singleton per scenario)
Hooks/              SpecFlow hooks (BeforeScenario/AfterScenario) and test data loading
Models/             Data models (e.g. Employee)
Data/               Data fixtures (CSV) used as reference in assertions
```

### Available features

| Feature | Covers |
|---|---|
| `Login.feature` | Successful login and invalid-credentials handling |
| `LogOut.feature` | Logging out |
| `Register.feature` | Registering a new account and mismatched-password validation |
| `ShowEmployees.feature` | Listing and searching employees (read-only) |
| `ManageEmployees.feature` | Creating and deleting employees |
| `DisplayHomePageInfo.feature` | About page and Dashboard content |

Each feature has its own single-responsibility `StepDefinitions` class, following the **Page Object Model** pattern: DOM interaction logic lives in `Pages/`, while step definitions only orchestrate calls to those pages.

### Test data

`Data/employees.csv` mirrors the employees currently present on the public EA App instance and is used as the comparison fixture in `ShowEmployees.feature`. Since this is a shared public app, that file can drift out of sync if other users modify the data; the `ManageEmployees.feature` scenario creates and deletes its own test employee so it doesn't depend on external data or leave anything behind.

## CI

The GitHub Actions workflow (`.github/workflows/ci.yml`) triggers on `deployment_status` events and runs `dotnet build` + `dotnet test` against the deployment URL.
