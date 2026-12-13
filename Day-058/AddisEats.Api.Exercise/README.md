# AddisEats.Api

ASP.NET Core Web API for Addis Eats following a unified REST design: lowercase plural hyphenated noun routes, identifiers in the path, filters in the query, capped pagination (`limit <= 50`), and RFC 7807 `ProblemDetails` for error responses.

## Design Rules

- **Paths:** Lowercase, plural, hyphenated nouns; nesting capped at two levels. No verb appears in any path.
- **Status Codes:** `200 OK` for reads and updates, `201 Created` for successful creation with a `Location` header, and `204 No Content` for successful deletion.
- **Empty Collections:** Return `200 OK` with `items: []`, never `404 Not Found`.
- **Pagination Cap:** `limit` defaults to `10` and is capped at `50` on collection endpoints.
- **Unknown Query Parameters:** Rejected with `400 Bad Request` (`UNKNOWN_QUERY_PARAMETER`).
- **Error Shape:** API errors use RFC 7807 `ProblemDetails` with a machine-readable `code` extension.

## Route Table

| Verb | Path | Constraints | Query / Body | Success | Failure |
|---|---|---|---|---|---|
| `GET` | `/api/v1/restaurants` | None | Query: `area`, `areas`, `maxFeeEtb`, `page` (default `1`), `limit` (default `10`, max `50`) | `200 OK` (`PagedResponse<RestaurantDto>`) | `400 Bad Request` (`UNKNOWN_QUERY_PARAMETER`, `INVALID_MAX_FEE`), `500 Internal Server Error` |
| `GET` | `/api/v1/restaurants/{id}` | `id:int` | None | `200 OK` (`RestaurantDto`) | `404 Not Found` (`RESTAURANT_NOT_FOUND`), `500 Internal Server Error` |
| `GET` | `/api/v1/restaurants/{id}/menu-items` | `id:int` | Query: `page` (default `1`), `limit` (default `10`, max `50`) | `200 OK` (`PagedResponse<MenuItemDto>`) | `400 Bad Request` (`UNKNOWN_QUERY_PARAMETER`), `404 Not Found` (`RESTAURANT_NOT_FOUND`), `500 Internal Server Error` |
| `GET` | `/api/v1/orders/{id}` | `id:int` | None | `200 OK` (`OrderDto`) | `404 Not Found` (`ORDER_NOT_FOUND`), `500 Internal Server Error` |
| `POST` | `/api/v1/orders` | None | Body: `{ restaurantId, customerName, customerPhone, items, paymentMethod, teleBirrPhone?, tipEtb?, deliveryNotes? }` | `201 Created` (`OrderDto` + `Location` header) | `400 Bad Request` (validation errors, `UNKNOWN_RESTAURANT_REFERENCE`), `404 Not Found` (`MENU_ITEM_NOT_FOUND`), `409 Conflict` (`RESTAURANT_MENU_EMPTY`), `500 Internal Server Error` |
| `PATCH` | `/api/v1/orders/{id}/status` | `id:int` | Body: `{ status }` | `200 OK` (`OrderDto`) | `400 Bad Request` (invalid enum), `404 Not Found` (`ORDER_NOT_FOUND`), `409 Conflict` (`INVALID_ORDER_STATUS_TRANSITION`), `500 Internal Server Error` |
| `DELETE` | `/api/v1/orders/{id}` | `id:int` | None | `204 No Content` | `404 Not Found` (`ORDER_NOT_FOUND`), `500 Internal Server Error` |

## Example Order Request

`POST /api/v1/orders`

```json
{
  "restaurantId": 1,
  "customerName": "Daniel",
  "customerPhone": "0912345678",
  "items": [
    {
      "menuItemId": 1,
      "quantity": 2
    }
  ],
  "paymentMethod": "Cash",
  "tipEtb": 10,
  "deliveryNotes": "Please call when arriving"
}
```

### Server-Side Total Calculation

The client does not submit `totalEtb`. The server calculates the order total using the menu item prices, quantities, restaurant delivery fee, and optional tip.

## Error Catalogue

| Error Code | HTTP Status | Title | When It Occurs |
|---|---|---|---|
| `RESTAURANT_NOT_FOUND` | `404 Not Found` | Restaurant not found | The requested restaurant ID does not exist. |
| `ORDER_NOT_FOUND` | `404 Not Found` | Order not found | The requested order ID does not exist. |
| `INVALID_MAX_FEE` | `400 Bad Request` | Invalid maxFeeEtb value | The `maxFeeEtb` query parameter is negative or invalid. |
| `UNKNOWN_QUERY_PARAMETER` | `400 Bad Request` | Unknown query parameter | An unrecognized query parameter is sent to a collection endpoint. |
| `UNKNOWN_RESTAURANT_REFERENCE` | `400 Bad Request` | Unknown restaurant | An order references a restaurant that does not exist. |
| `RESTAURANT_MENU_EMPTY` | `409 Conflict` | Restaurant menu is empty | An order is attempted for a restaurant with no available menu items. |
| `MENU_ITEM_NOT_FOUND` | `404 Not Found` | Menu item not found | An order references a menu item that does not exist at the selected restaurant. |
| `INVALID_ORDER_STATUS_TRANSITION` | `409 Conflict` | Invalid order status transition | An attempt is made to cancel an order that has already been delivered. |

## Exception Handling

Unhandled exceptions are handled by the exception-handling middleware. The middleware returns a `500 Internal Server Error` response containing a trace ID without exposing the stack trace to the client.

`INTERNAL_SERVER_ERROR` is a general exception response, not one of the eight order and catalogue error codes listed above.

## Validation Rules

- `CreateOrderRequest` uses data annotations such as `Required`, `Range`, `StringLength`, and `MinLength`.
- `EthiopianMobileAttribute` validates Ethiopian mobile number formats.
- `EtbAmountAttribute` validates ETB amounts and rejects invalid values.
- `IValidatableObject` enforces validation rules involving multiple request properties, such as requiring `TeleBirrPhone` when the payment method is `TeleBirr`.

## Exercise 8: Real API Response Evidence

Record the actual HTTP status and complete response body for each of the eight catalogue error codes below. These entries must come from real API requests.

### 1. RESTAURANT_NOT_FOUND

- Request:
- HTTP Status:
- Response Body:

### 2. ORDER_NOT_FOUND

- Request:
- HTTP Status:
- Response Body:

### 3. INVALID_MAX_FEE

- Request:
- HTTP Status:
- Response Body:

### 4. UNKNOWN_QUERY_PARAMETER

- Request:
- HTTP Status:
- Response Body:

### 5. UNKNOWN_RESTAURANT_REFERENCE

- Request:
- HTTP Status:
- Response Body:

### 6. RESTAURANT_MENU_EMPTY

- Request:
- HTTP Status:
- Response Body:

### 7. MENU_ITEM_NOT_FOUND

- Request:
- HTTP Status:
- Response Body:

### 8. INVALID_ORDER_STATUS_TRANSITION

- Request:
- HTTP Status:
- Response Body:
## Exercise Results

### Exercise 2: Ethiopian Mobile Validation

Eight test cases were included in the automated test suite:

| Phone Number | Expected Result |
|---|---|
| `0912345678` | Valid |
| `0712345678` | Valid |
| `+251912345678` | Valid |
| `+251712345678` | Valid |
| `0812345678` | Invalid |
| `091234567` | Invalid |
| `+251812345678` | Invalid |
| `1234567890` | Invalid |

### Exercise 3: ETB Amount Validation

- `480.50` — Accepted.
- `480.505` — Rejected.
- `0` — Rejected.
- `-10` — Rejected.
- `1.999` — Rejected.

### Exercise 4: Cross-Property Validation

`IValidatableObject` requires `TeleBirrPhone` when `PaymentMethod` is `TeleBirr`.

This rule depends on two properties, so a property-level validation attribute alone is not sufficient.

### Exercise 5: Result Pattern

`IOrderService.Place` returns `Result<Order>`, using structured errors for unsuccessful operations.

### Exercise 6: Server-Side Price Verification

A normal order returned `370.00 ETB`.

A second request deliberately included `totalEtb: 1`. The API still returned `370.00 ETB`, confirming that the server calculates the total instead of trusting the client.

### Exercise 7: Exception Middleware

The exception middleware is registered before the other application middleware. It returns a generic internal-server-error response with a trace ID and does not expose stack traces.

A deliberate exception response still needs to be verified.

### Automated Test Results

Command:

`dotnet test .\AddisEats.Api.Tests\AddisEats.Api.Tests.csproj`

Result: 13 passed, 0 failed, 0 skipped.