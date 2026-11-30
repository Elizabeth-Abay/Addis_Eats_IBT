## Logging Policy
- **Structured templates only:** Every `ILogger` call uses message templates with `{Placeholders}`—never `$` string interpolation or `+` concatenation.
- **Correlation IDs:** Middleware assigns or reads the incoming correlation header, sets `HttpContext.TraceIdentifier`, stores it in `HttpContext.Items`, and opens a `BeginScope` with `CorrelationId` so logs across controllers and services carry it.
- **Log levels per category (`appsettings.json`):** `Default` is `Information`, application namespace (`AddisEats`) is `Debug`, and `Microsoft` / `Microsoft.EntityFrameworkCore` are `Warning`.
- **No personal data (PII) or secrets:** Logs record IDs, counts, statuses, and non-sensitive operational context—never user emails, phone numbers, personal addresses, passwords, or auth tokens.

## Route Table
| Method | Route | Controller Action | Summary | Status Codes |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/cart` | `CartController.GetAll` | Gets all stored carts | `200`, `404` |
| `POST` | `/cart` | `CartController.CreateOrder` | Creates a new cart/order | `200`, `400` |
| `GET` | `/cart/{id}` | `CartController.GetOne` | Gets a single cart by ID | `200`, `404` |