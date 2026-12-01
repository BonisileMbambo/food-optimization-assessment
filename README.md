\# Food Optimizer



A full-stack application that calculates the maximum number of people that can be fed using a given inventory of ingredients.



\## Technologies



\- \*\*Backend:\*\* C#, ASP.NET Core Web API, .NET 10

\- \*\*Frontend:\*\* Angular 20, TypeScript, SCSS

\- \*\*Testing:\*\* xUnit

\- \*\*Communication:\*\* REST API using JSON



\## Project Structure



```text

FoodOptimizationAssessment/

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



\## Features



\- View and adjust ingredient quantities.

\- Retrieve available recipes from the backend.

\- Calculate the maximum number of people that can be fed.

\- Display recommended recipe quantities.

\- Display ingredients used and remaining inventory.

\- Validate invalid ingredient quantities and duplicate ingredient names.

\- Automated unit tests for optimization logic.



\## Prerequisites



\- .NET 10 SDK

\- Node.js and npm

\- Angular CLI



\## Running the Backend



From the project root:



```powershell

dotnet restore backend/FoodOptimizer.Api/FoodOptimizer.Api.csproj



dotnet run --project backend/FoodOptimizer.Api/FoodOptimizer.Api.csproj

```



The API runs locally at:



`http://localhost:5046`



\### API Endpoints



| Method | Endpoint | Description |

|---|---|---|

| GET | `/api/optimization/recipes` | Retrieve available recipes |

| POST | `/api/optimization/solve` | Calculate the optimal recipe combination |



\## Running the Frontend



Open another terminal:



```powershell

cd frontend/food-optimizer-ui



npm install



ng serve

```



Open the localhost URL displayed by Angular in your browser.



\## Running Automated Tests



From the project root:



```powershell

dotnet test tests/FoodOptimizer.Tests/FoodOptimizer.Tests.csproj --no-restore

```



The current test suite contains 9 passing tests.



\## Optimization Result



Using the assessment's sample inventory, the application calculates a solution that feeds \*\*12 people\*\*:



| Recipe | Quantity |

|---|---:|

| Burger | 2 |

| Sandwich | 2 |

| Pizza | 2 |

| Pie | 0 |

| Pasta | 0 |

| Salad | 0 |



The application also calculates ingredient consumption and remaining stock.



\## Notes



The backend currently uses a development CORS policy that permits localhost origins. This should be restricted to approved frontend origins before production deployment.



\## Author



Food Optimizer Assessment Project
