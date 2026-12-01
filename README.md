# Food Optimizer

A full-stack application that calculates the maximum number of people that can be fed using a given inventory of ingredients.

## Technologies

- **Backend:** C#, ASP.NET Core Web API, .NET 10
- **Frontend:** Angular 20, TypeScript, SCSS
- **Orchestration:** .NET Aspire 17
- **Testing:** xUnit
- **Communication:** REST API using JSON

## Project Structure

```text
FoodOptimizationAssessment/
├── AppHost/
│   └── FoodOptimizer.AppHost.csproj
├── backend/
│   └── FoodOptimizer.Api/
│       ├── Controllers/
│       ├── Data/
│       ├── Models/
│       ├── Services/
│       └── Program.cs
├── frontend/
│   └── food-optimizer-ui/
│       └── src/
├── tests/
│   └── FoodOptimizer.Tests/
└── README.md
```

## Features

- View and adjust ingredient quantities.
- Retrieve available recipes from the backend.
- Calculate the maximum number of people that can be fed.
- Display recommended recipe quantities.
- Display ingredients used and remaining inventory.
- Validate invalid ingredient quantities and duplicate ingredient names.
- Automated unit tests for optimization logic.
- Start the backend and frontend together using .NET Aspire.

## Prerequisites

- .NET 10 SDK
- Node.js and npm
- .NET Aspire CLI 17.0.0

Install the Aspire CLI if it is not already installed:

```powershell
dotnet tool install --global Aspire.Cli --version 17.0.0 --add-source https://api.nuget.org/v3/index.json
```

Make sure the global .NET tools directory is available in your PATH. On Windows, restart PowerShell after installing the tool if necessary.

## Running the Entire Application (Recommended)

From the project root, run:

```powershell
dotnet run --project AppHost/FoodOptimizer.AppHost.csproj
```

.NET Aspire starts:

- The ASP.NET Core backend API.
- The Angular frontend.

Open the Aspire dashboard using the URL displayed in the terminal.

Use the frontend URL displayed in the dashboard to access the Food Optimizer application.

The API is available at:

`http://localhost:5046`

## Running the Backend Separately

From the project root:

```powershell
dotnet restore backend/FoodOptimizer.Api/FoodOptimizer.Api.csproj

dotnet run --project backend/FoodOptimizer.Api/FoodOptimizer.Api.csproj
```

## Running the Frontend Separately

Open another terminal:

```powershell
cd frontend/food-optimizer-ui

npm install

npm start
```

Open the localhost URL displayed by Angular in your browser.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/optimization/recipes` | Retrieve available recipes |
| POST | `/api/optimization/solve` | Calculate the optimal recipe combination |

## Running Automated Tests

From the project root:

```powershell
dotnet test tests/FoodOptimizer.Tests/FoodOptimizer.Tests.csproj
```

The current test suite contains 9 tests.

## Optimization Result

Using the assessment's sample inventory, the application calculates a solution that feeds **12 people**.

| Recipe | Quantity |
|---|---:|
| Burger | 2 |
| Sandwich | 2 |
| Pizza | 2 |
| Pie | 0 |
| Pasta | 0 |
| Salad | 0 |

The application also calculates ingredient consumption and remaining stock.

## Notes

- The backend currently uses a development CORS policy that permits localhost origins. This should be restricted to approved frontend origins before production deployment.
- The optimization service evaluates feasible integer recipe combinations to determine the maximum number of people fed.

## Author

Food Optimizer Assessment Project
