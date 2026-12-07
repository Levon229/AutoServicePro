# AutoServicePro

A small REST API for an auto repair shop. It keeps track of the cars that come in, the spare parts on the shelf, and the work orders that tie them together.

When a mechanic opens a work order, the parts are taken from stock right away and the total is calculated from the labor cost plus the parts used. If there isn't enough of a part, the order is rejected and nothing changes.

## Tech stack

- .NET 10, ASP.NET Core Web API
- Entity Framework Core + SQLite
- Swagger UI for trying the API in the browser
- xUnit, Moq and FluentAssertions for tests

## Project structure

```
AutoServicePro.API             controllers, error handling middleware, Program.cs
AutoServicePro.Application     services, DTOs, interfaces
AutoServicePro.Domain          entities and enums, no dependencies
AutoServicePro.Infrastructure  EF Core DbContext and repositories
AutoServicePro.UnitTests       service tests
```

Dependencies point inward: API → Application → Domain. Infrastructure implements the interfaces from Application, so the services don't know anything about EF Core.

## Getting started

You only need the [.NET 10 SDK](https://dotnet.microsoft.com/download). SQLite is a file, so there's no database server to install.

```bash
git clone https://github.com/Levon229/AutoServicePro.git
cd AutoServicePro
dotnet run --project AutoServicePro.API --launch-profile http
```

Then open **http://localhost:5271/swagger**.

The database file `autoservice.db` is created on first run next to the API project. To start fresh, stop the app and delete it.

## Endpoints

| Method | Route | What it does |
| --- | --- | --- |
| POST | `/api/Vehicles` | Add a vehicle |
| GET | `/api/Vehicles` | List vehicles |
| GET | `/api/Vehicles/{id}` | Get one vehicle |
| POST | `/api/SpareParts` | Add a spare part |
| GET | `/api/SpareParts` | List spare parts |
| GET | `/api/SpareParts/{id}` | Get one spare part |
| POST | `/api/WorkOrders` | Open a work order and take its parts from stock |
| GET | `/api/WorkOrders` | List work orders, newest first |
| GET | `/api/WorkOrders/{id}` | Get one work order |
| PATCH | `/api/WorkOrders/{id}/complete` | Mark a work order as completed |

## Example

Add a car and a part:

```bash
curl -X POST http://localhost:5271/api/Vehicles \
  -H "Content-Type: application/json" \
  -d '{"make":"Toyota","model":"Corolla","year":2020,"licensePlate":"AB123","vin":"JT2BF22K1W0123456","ownerName":"Ani","ownerPhone":"+374 91 000000"}'

curl -X POST http://localhost:5271/api/SpareParts \
  -H "Content-Type: application/json" \
  -d '{"name":"Oil filter","partNumber":"OF-1","unitPrice":12.5,"stockQuantity":8}'
```

Open a work order that uses 5 oil filters:

```bash
curl -X POST http://localhost:5271/api/WorkOrders \
  -H "Content-Type: application/json" \
  -d '{"vehicleId":1,"issueDescription":"Oil service","laborCost":50,"partsToUse":[{"sparePartId":1,"quantity":5}]}'
```

```json
{
  "id": 1,
  "vehicleId": 1,
  "vehicleInfo": "2020 Toyota Corolla (AB123)",
  "issueDescription": "Oil service",
  "laborCost": 50,
  "totalCost": 112.5,
  "status": "InProgress",
  "createdAt": "2026-12-07T06:56:03Z",
  "completedAt": null,
  "parts": [{ "sparePartId": 1, "quantity": 5, "unitPrice": 12.5 }]
}
```

The oil filter stock goes from 8 to 3.

## Business rules

- License plate, VIN and part number are stored in upper case and must be unique.
- If the same part is listed twice in one order, the quantities are added together.
- Stock is reduced with a single conditional `UPDATE`, so two orders can't both take the last item.
- The whole work order is created in one transaction. If any part fails, nothing is saved.
- The price of a part is saved on the order, so later price changes don't affect old orders.
- Completing an order twice is fine, the second call just returns it as is.

## Errors

Errors come back as [Problem Details](https://www.rfc-editor.org/rfc/rfc9457) (`application/problem+json`):

| Status | When |
| --- | --- |
| 400 | Invalid input, for example a negative price or an empty field |
| 404 | Vehicle, part or work order not found |
| 409 | Duplicate plate, VIN or part number, or not enough stock |

```json
{
  "title": "The request conflicts with the current state",
  "status": 409,
  "detail": "Not enough stock for 'Oil filter'. Available: 3, requested: 9."
}
```

## Tests

```bash
dotnet test
```

The tests cover the services: totals and stock, duplicate checks, validation, and the work order status rules.

## What's next

This is a learning project and isn't ready to hold real customer data yet. Things I'd add before that:

- EF Core migrations instead of `EnsureCreated`
- Authentication and roles (admin, mechanic)
- Cancelling a work order and returning its parts to stock
- Paging and search for the list endpoints
