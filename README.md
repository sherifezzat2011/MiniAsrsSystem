# Mini ASRS System with QR + Dashboard

This is a simple graduation project demo for a mini Automated Storage and Retrieval System with only 4 storage slots. An ESP32 scans a product QR code, asks the backend where to store it, moves to the assigned slot, and then confirms the operation. Retrieval works the same way through the dashboard or the ESP32.

## Tools Used

- ASP.NET Core Web API
- Blazor Web App
- SQLite
- Entity Framework Core
- Swagger

## Solution Structure

- `MiniAsrsSystem.Api`: API, SQLite, EF Core, seeding, Swagger, business logic
- `MiniAsrsSystem.Dashboard`: Blazor dashboard for the demo
- `MiniAsrsSystem.Shared`: shared DTOs and enum models

## How The Flow Works

### Store flow

1. ESP32 scans a QR code.
2. ESP32 calls `POST /api/storage/store-request`.
3. Backend validates the QR code, checks for duplicates, and reserves the first empty slot.
4. Backend returns the `slotNumber`.
5. ESP32 moves to that slot and places the product.
6. ESP32 calls `POST /api/storage/confirm-store`.
7. Backend marks the slot as occupied and saves product data.

### Retrieve flow

1. User requests a product from the dashboard, or ESP32 requests by QR code.
2. Client calls `POST /api/storage/retrieve-request`.
3. Backend finds the occupied slot and marks it reserved for retrieval.
4. Backend returns the `slotNumber`.
5. ESP32 moves to that slot and removes the product.
6. ESP32 calls `POST /api/storage/confirm-retrieve`.
7. Backend clears the slot and marks it empty.

## Database

SQLite database file name: `asrs.db`

Tables/entities:

- `StorageSlot`
- `Product`
- `OperationHistory`

On first run, the API seeds exactly 4 slots automatically.

## API Endpoints

### Storage endpoints

- `POST /api/storage/store-request`
- `POST /api/storage/confirm-store`
- `POST /api/storage/retrieve-request`
- `POST /api/storage/confirm-retrieve`
- `GET /api/storage/slots`

### Other endpoints

- `GET /api/products`
- `GET /api/history`
- `GET /api/dashboard`

## ESP32 Integration

The ESP32 should call the API in this order:

1. Call `/api/storage/store-request` after scanning the product QR.
2. Read the returned `slotNumber`.
3. Move the robot to that slot.
4. Call `/api/storage/confirm-store` after placing the product.
5. When a product is requested, call `/api/storage/retrieve-request`.
6. Read the returned `slotNumber`.
7. Move the robot to that slot.
8. Call `/api/storage/confirm-retrieve` after removing the product.

## How To Run

1. Restore packages:

```powershell
dotnet restore MiniAsrsSystem.sln
```

2. Run the API:

```powershell
dotnet run --project .\MiniAsrsSystem.Api
```

3. Run the dashboard in another terminal:

```powershell
dotnet run --project .\MiniAsrsSystem.Dashboard
```

4. Open the apps:

- Swagger: `http://localhost:5030/swagger`
- Dashboard: `http://localhost:5144`

## Notes

- Business logic is inside `StorageService`.
- Controllers are thin.
- Empty QR codes are validated.
- Successful and failed operations are written to history.
- The design stays simple on purpose for a graduation project demo.
