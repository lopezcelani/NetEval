# NetEval — .NET Developer Candidate Evaluation

## Objective
Fix 4 bugs and add functionality in 20 minutes.

## Project Setup

### Requirements
- .NET SDK 8.0 or newer (any version: 8, 9, 10, 11...)
- SQLite (no additional installation required)

### Run the Project
```bash
cd src/NetEval.Api
dotnet restore
dotnet run
```

### Verify the Application
- **Frontend (HTML/JS):** http://localhost:5000
- **Frontend (Razor):** http://localhost:5000/Products
- **API:** http://localhost:5000/api/products
- **Swagger:** http://localhost:5000/swagger

---

## Your Task (20 minutes)

### Part 1: Fix Bugs

#### Bug 1: Memory optimization issue (Easy)
- **Symptom:** `GET /api/products` works but uses more memory than necessary
- **File:** `Services/ProductService.cs`

#### Bug 2: Product duplication after creation (Easy-Medium)
- **Symptom:** After creating a product, listing all products shows duplicates
- **File:** `Program.cs` and `Services/ProductService.cs`

#### Bug 3: Potential deadlock in product lookup (Medium-High)
- **Symptom:** `GET /api/products/{id}` may cause timeout or unresponsive behavior under load
- **Files:** `Services/ProductService.cs` and `Program.cs`

#### Bug 4: Search performance degrades with data growth (High)
- **Symptom:** `GET /api/products/search` becomes slower as more products are added
- **File:** `Services/ProductService.cs`

---

### Part 2: Add Functionality 

#### Task A: Input validation
- **Requirements:**
  - `Name`: required, max 200 characters
  - `Price`: required, between 0.01 and 999999.99
  - Return `400 Bad Request` with Problem Details for invalid data
- **File:** `Program.cs`

---

## Additional Information

### Project Structure
```
src/NetEval.Api/
├── Program.cs              ← Configuration and endpoints
├── Models/                 ← Entities
├── Data/                   ← DbContext and SeedData
├── Services/               ← Business logic
├── DTOs/                   ← Requests/Responses
├── wwwroot/                ← Frontend HTML/JS
└── Pages/                  ← Frontend Razor (optional)
```

### Available Endpoints
| Method | Route | Description |
|--------|------|-------------|
| GET | `/api/products` | List all products |
| GET | `/api/products/{id}` | Get product by ID |
| POST | `/api/products` | Create new product |
| PUT | `/api/products/{id}` | Update product |
| DELETE | `/api/products/{id}` | Delete product |
| GET | `/api/products/search` | Search products |

### Available Categories
- Kitchen
- LivingRoom
- Bedroom
- Bathroom
- Laundry

---

