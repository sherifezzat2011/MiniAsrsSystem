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

1. Dashboard or another client calls `POST /api/storage/store-request`.
2. Backend validates the QR code, checks for duplicates, reserves the first empty slot, and creates a pending robot command.
3. ESP32 polls `GET /api/robot/next-command`.
4. Backend returns the pending store command with the assigned `slotNumber`.
5. ESP32 moves to that slot and places the product.
6. ESP32 calls `POST /api/robot/complete-command`.
7. Backend confirms storage and marks the slot as occupied.

### Retrieve flow

1. Dashboard or another client calls `POST /api/storage/retrieve-request`.
2. Backend finds the occupied slot, marks it reserved for retrieval, and creates a pending robot command.
3. ESP32 polls `GET /api/robot/next-command`.
4. Backend returns the pending retrieve command with the assigned `slotNumber`.
5. ESP32 moves to that slot and removes the product.
6. ESP32 calls `POST /api/robot/complete-command`.
7. Backend confirms retrieval and clears the slot.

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

### Robot endpoints

- `GET /api/robot/next-command?deviceId=esp32-1`
- `POST /api/robot/complete-command`

### Other endpoints

- `GET /api/products`
- `GET /api/history`
- `GET /api/dashboard`

## ESP32 Integration

The recommended flow is API-first:

1. Dashboard creates the business request by calling `/api/storage/store-request` or `/api/storage/retrieve-request`.
2. ESP32 polls `/api/robot/next-command?deviceId=esp32-1`.
3. ESP32 executes the returned command using `slotNumber`.
4. ESP32 calls `/api/robot/complete-command` with the `commandId` and result.

Example poll response:

```json
{
  "success": true,
  "message": "Robot command ready.",
  "command": {
    "id": "8d2cc931-0fb6-4b2c-b1d1-5fc093534ca2",
    "deviceId": "esp32-1",
    "operationType": "Store",
    "status": "InProgress",
    "slotNumber": 2,
    "productQrCode": "QR-1001",
    "productName": "Motor",
    "createdAtUtc": "2026-05-23T20:00:00Z",
    "updatedAtUtc": "2026-05-23T20:00:05Z",
    "message": "Move product to slot 2 and confirm storage."
  }
}
```

Example completion request:

```json
{
  "commandId": "8d2cc931-0fb6-4b2c-b1d1-5fc093534ca2",
  "deviceId": "esp32-1",
  "success": true,
  "failureMessage": null
}
```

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
