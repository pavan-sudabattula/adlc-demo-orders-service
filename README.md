# orders-service

The **orders-service** is one of five sibling repositories in the **ShopFlow**
multi-repo demo app. It **owns orders**: it creates them, stores them, and drives
their lifecycle (Pending → Confirmed → …).

## Responsibilities

- Owns the order domain and the `OrderDto` lifecycle.
- References the shared **`ShopFlow.Contracts`** package for all DTOs, enums, and
  API route constants (locally via a `ProjectReference` to
  `../shared-contracts/dotnet/ShopFlow.Contracts.csproj`; in production a NuGet
  `PackageReference` from the internal Azure DevOps Artifacts feed).
- Calls **catalog-service** (`http://localhost:5001`) over HTTP to enrich each
  order line with the product's name and price at the time of purchase.

This service runs on **`http://localhost:5002`**.

## Endpoints

| Method | Route                       | Description                                   |
|--------|-----------------------------|-----------------------------------------------|
| GET    | `/api/orders`               | List all orders.                              |
| GET    | `/api/orders/{id}`          | Get a single order (404 if not found).        |
| POST   | `/api/orders`               | Create an order from a `CreateOrderRequest`.  |
| POST   | `/api/orders/{id}/confirm`  | Transition an order from Pending to Confirmed.|

On startup the in-memory store is seeded with one sample **confirmed** order so
`GET /api/orders` returns data immediately.

## Configuration

The catalog-service base URL is read from `Services:Catalog:BaseUrl`
(default `http://localhost:5001`).

## Running

```bash
dotnet run
```

Then browse to `http://localhost:5002/swagger` (Development only). Creating an
order requires catalog-service to be running on `:5001`.

## Demo note

> This service is **central to the `estimatedDeliveryDate` demo change** — adding
> an estimated delivery date to orders ripples from `ShopFlow.Contracts` through
> this service (and the gateway and frontend). The baseline here intentionally
> does **not** include that field yet.
