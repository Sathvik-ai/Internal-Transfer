# Team SyncPoint – Outbound Flow
### Warehouse Management System · Internal Transfer Module

> **Base URL (Development):** `https://localhost:{port}`  
> **API Version:** `v1`  
> **Data Format:** JSON  
> **Database:** SQL Server · Dapper (no ORM migrations)  
> **Auth:** None configured (add Bearer token header when auth is introduced)

---

## Table of Contents

1. [Architecture Overview](#architecture-overview)
2. [UI Flow & Endpoint Mapping](#ui-flow--endpoint-mapping)
3. [Master APIs](#master-apis)
   - [Facilities](#1-facilities)
   - [Products](#2-products)
4. [Transfer Order APIs](#transfer-order-apis)
   - [List All Transfers](#3-list-all-transfers)
   - [Get Transfer by ID](#4-get-transfer-by-id)
   - [Create Transfer Order](#5-create-transfer-order)
   - [Generate Pick Task](#6-generate-pick-task)
5. [Pick Task APIs](#pick-task-apis)
   - [Scan Barcode](#7-scan-barcode)
   - [Complete Pick Task](#8-complete-pick-task)
6. [Dispatch APIs](#dispatch-apis)
   - [Dispatch Transfer Order](#9-dispatch-transfer-order)
7. [Status Reference](#status-reference)
8. [Frontend Integration Guide](#frontend-integration-guide)
9. [Error Handling](#error-handling)
10. [Business Rules Summary](#business-rules-summary)

---

## Architecture Overview

```
Frontend (React / Angular / Vue)
        ?
        ?  HTTP/JSON
        ?
Nalashaa.WarehouseManagement.InternalTransfer.Api   ? Controllers
        ?
        ?
Nalashaa.WarehouseManagement.Service                ? Business Logic
        ?
        ?
Nalashaa.WarehouseManagement.Infrastructure         ? Dapper Repositories
        ?
        ?
SQL Server (Database: Final)
```

**Key Design Rules:**
- UI uses human-readable values: product codes, facility names, order numbers
- Backend always uses GUIDs internally
- GUIDs are never typed by the user — they are resolved server-side from codes/names

---

## UI Flow & Endpoint Mapping

```
????????????????????????????????????????????????????????????????????
?  STEP 1 — Load Dropdowns (on page load)                          ?
?  GET /api/v1/facilities?type=Manufacturing  ?  Source dropdown   ?
?  GET /api/v1/facilities?type=Warehouse      ?  Destination drop  ?
????????????????????????????????????????????????????????????????????
                        ?
????????????????????????????????????????????????????????????????????
?  STEP 2 — Search Products (on keypress in product search field)  ?
?  GET /api/v1/products?search=OX             ?  Product results   ?
????????????????????????????????????????????????????????????????????
                        ?
????????????????????????????????????????????????????????????????????
?  STEP 3 — Create Transfer Order (on form submit)                 ?
?  POST /api/v1/transfers                     ?  Returns order ID  ?
????????????????????????????????????????????????????????????????????
                        ?
????????????????????????????????????????????????????????????????????
?  STEP 4 — View Transfer List (on Transfers page load)            ?
?  GET /api/v1/transfers                      ?  Summary list      ?
????????????????????????????????????????????????????????????????????
                        ?
????????????????????????????????????????????????????????????????????
?  STEP 5 — Generate Pick (warehouse operator clicks button)       ?
?  POST /api/v1/transfers/{id}/generate-pick  ?  Pick task created ?
????????????????????????????????????????????????????????????????????
                        ?
????????????????????????????????????????????????????????????????????
?  STEP 6 — Scan Items (operator scans barcode per item)           ?
?  POST /api/v1/picks/{pickTaskId}/scan       ?  Item marked done  ?
?    body: { productCode, lotNumber, scannedQuantity }             ?
????????????????????????????????????????????????????????????????????
                        ?
????????????????????????????????????????????????????????????????????
?  STEP 7 — Complete Pick Task (all items scanned)                 ?
?  POST /api/v1/picks/{pickTaskId}/complete   ?  Task completed    ?
????????????????????????????????????????????????????????????????????
                        ?
????????????????????????????????????????????????????????????????????
?  STEP 8 — Dispatch (supervisor authorises shipment)              ?
?  POST /api/v1/transfers/{id}/dispatch       ?  Dispatched        ?
????????????????????????????????????????????????????????????????????
```

---

## Master APIs

### 1. Facilities

Used to populate **Source Facility** and **Destination Facility** dropdowns.

#### `GET /api/v1/facilities`

Returns all facilities.

**Response**
```json
[
  { "id": "a1b2c3d4-...", "name": "Texas Manufacturing Plant" },
  { "id": "e5f6a7b8-...", "name": "Austin Warehouse" }
]
```

---

#### `GET /api/v1/facilities?type={facilityTypeName}`

Filters facilities by their type code (e.g. `Manufacturing`, `Warehouse`).

| Query Param | Type   | Required | Description                                  |
|-------------|--------|----------|----------------------------------------------|
| `type`      | string | No       | Matches `FacilityTypes.Code` in the database |

**Examples**
```
GET /api/v1/facilities?type=Manufacturing
GET /api/v1/facilities?type=Warehouse
```

**Response**
```json
[
  {
    "id": "a1b2c3d4-0000-0000-0000-000000000001",
    "name": "Texas Manufacturing Plant",
    "type": "Manufacturing"
  },
  {
    "id": "a1b2c3d4-0000-0000-0000-000000000002",
    "name": "Houston Manufacturing Hub",
    "type": "Manufacturing"
  }
]
```

**Frontend Usage**
```js
// Populate source facility dropdown
async function loadSourceFacilities() {
  const res = await fetch('/api/v1/facilities?type=Manufacturing');
  const facilities = await res.json();
  // facilities = [{ id, name, type }, ...]
  // Bind id as the option value, name as the display label
}

// Populate destination facility dropdown
async function loadDestinationFacilities() {
  const res = await fetch('/api/v1/facilities?type=Warehouse');
  const facilities = await res.json();
}
```

---

### 2. Products

Used to power the **product search field** when adding items to a transfer order.

#### `GET /api/v1/products`

Returns all products.

#### `GET /api/v1/products?search={term}`

Searches products by SKU (partial match, case-insensitive `LIKE`).

| Query Param | Type   | Required | Description                         |
|-------------|--------|----------|-------------------------------------|
| `search`    | string | No       | Searches against the product's SKU  |

**Examples**
```
GET /api/v1/products?search=OX
GET /api/v1/products?search=OX-PRIME
```

**Response**
```json
[
  {
    "id": "b2c3d4e5-0000-0000-0000-000000000010",
    "code": "OX-PRIME-5L",
    "name": "OX-PRIME-5L",
    "uom": "Nos"
  },
  {
    "id": "b2c3d4e5-0000-0000-0000-000000000011",
    "code": "OX-COMPACT-2L",
    "name": "OX-COMPACT-2L",
    "uom": "Nos"
  }
]
```

**Frontend Usage**
```js
// Triggered on every keypress in the product search input
async function searchProducts(term) {
  if (term.length < 2) return;
  const res = await fetch(`/api/v1/products?search=${encodeURIComponent(term)}`);
  const products = await res.json();
  // Display as autocomplete/dropdown list
  // Store product.id in hidden field for use in CreateTransfer request
}
```

---

## Transfer Order APIs

### 3. List All Transfers

Used to populate the **Transfer Orders listing page**.

#### `GET /api/v1/transfers`

**Response**
```json
[
  {
    "id": "c3d4e5f6-0000-0000-0000-000000000020",
    "orderNumber": "ITO-20260115120000-A1B2",
    "status": "Draft",
    "totalProducts": 3
  },
  {
    "id": "c3d4e5f6-0000-0000-0000-000000000021",
    "orderNumber": "ITO-20260115130000-C3D4",
    "status": "Dispatched",
    "totalProducts": 1
  }
]
```

| Field           | Type   | Description                             |
|-----------------|--------|-----------------------------------------|
| `id`            | GUID   | Internal ID — store for further calls  |
| `orderNumber`   | string | Human-readable order number            |
| `status`        | string | Current lifecycle status               |
| `totalProducts` | int    | Number of distinct product lines       |

**Frontend Usage**
```js
async function loadTransfers() {
  const res = await fetch('/api/v1/transfers');
  const transfers = await res.json();
  // Render as table rows
  // Each row has an action button using transfer.id
}
```

---

### 4. Get Transfer by ID

Used to show the **Transfer Order detail view**.

#### `GET /api/v1/transfers/{id}`

| Route Param | Type | Description          |
|-------------|------|----------------------|
| `id`        | GUID | Transfer order ID    |

**Response**
```json
{
  "id": "c3d4e5f6-0000-0000-0000-000000000020",
  "orderNumber": "ITO-20260115120000-A1B2",
  "sourceFacilityId": "a1b2c3d4-0000-0000-0000-000000000001",
  "destinationFacilityId": "e5f6a7b8-0000-0000-0000-000000000005",
  "status": "Draft",
  "partialDispatchAllowed": true,
  "createdDate": "2026-01-15T12:00:00Z",
  "updatedDate": null
}
```

**Response Codes**

| Code | Meaning          |
|------|------------------|
| 200  | Found            |
| 404  | Order not found  |

---

### 5. Create Transfer Order

Called when the user submits the **New Transfer Order form**.

#### `POST /api/v1/transfers`

**Request Body**
```json
{
  "sourceFacilityId": "a1b2c3d4-0000-0000-0000-000000000001",
  "destinationFacilityId": "e5f6a7b8-0000-0000-0000-000000000005",
  "partialDispatchAllowed": true,
  "items": [
    {
      "productId": "b2c3d4e5-0000-0000-0000-000000000010",
      "requestedQty": 50
    },
    {
      "productId": "b2c3d4e5-0000-0000-0000-000000000011",
      "requestedQty": 20
    }
  ]
}
```

| Field                    | Type    | Required | Description                                                     |
|--------------------------|---------|----------|-----------------------------------------------------------------|
| `sourceFacilityId`       | GUID    | ?       | Selected from facilities dropdown — store the `id` field       |
| `destinationFacilityId`  | GUID    | ?       | Selected from facilities dropdown — store the `id` field       |
| `partialDispatchAllowed` | boolean | ?       | If `true`, order proceeds even with insufficient stock          |
| `items`                  | array   | ?       | List of products to transfer                                    |
| `items[].productId`      | GUID    | ?       | Selected from product search — store the `id` field            |
| `items[].requestedQty`   | decimal | ?       | Quantity requested                                              |

**Response** `201 Created`
```json
{
  "id": "c3d4e5f6-0000-0000-0000-000000000020"
}
```

**Frontend Usage**
```js
async function createTransferOrder(formData) {
  const payload = {
    sourceFacilityId: formData.sourceFacilityId,       // from dropdown selection
    destinationFacilityId: formData.destFacilityId,    // from dropdown selection
    partialDispatchAllowed: formData.allowPartial,
    items: formData.products.map(p => ({
      productId: p.id,                                 // from product search selection
      requestedQty: p.qty
    }))
  };

  const res = await fetch('/api/v1/transfers', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  });

  const { id } = await res.json();
  // Navigate to transfer detail page or refresh list
}
```

---

### 6. Generate Pick Task

Triggers stock allocation and creates the pick task. Called when the warehouse operator clicks **"Generate Pick"** on a transfer order.

#### `POST /api/v1/transfers/{id}/generate-pick`

| Route Param | Type | Description       |
|-------------|------|-------------------|
| `id`        | GUID | Transfer order ID |

**Request Body:** None

**What happens internally:**
1. BOM is exploded for each product line
2. Eligible stock slots are found (excluding Expired / Recalled / Damaged / Fully Reserved)
3. Slots are allocated smallest-quantity-first (balanced allocation)
4. `StockReservations` are created (soft lock)
5. A `PickTask` header is created
6. `PickTaskItems` are created (one per bin/lot slot)
7. Order status advances to `PickGenerated`

**Response** `200 OK`
```json
{
  "message": "Pick task generated successfully."
}
```

**Response Codes**

| Code | Meaning                                              |
|------|------------------------------------------------------|
| 200  | Pick task generated                                  |
| 400  | Order not in `Draft`/`Confirmed` status              |
| 400  | Insufficient stock and `partialDispatchAllowed=false`|

**Frontend Usage**
```js
async function generatePick(transferOrderId) {
  const res = await fetch(`/api/v1/transfers/${transferOrderId}/generate-pick`, {
    method: 'POST'
  });

  if (res.ok) {
    // Show success, refresh order status
    // Fetch the pick task ID via GET /api/v1/transfers/{id} to navigate to scan page
  }
}
```

---

## Pick Task APIs

> **Note:** The pick task `id` (GUID) is obtained from `GET /api/v1/transfers/{id}` after Generate Pick. Store this on the frontend to make scan and complete calls.

### 7. Scan Barcode

Called each time the operator **scans a product barcode** during picking.  
No GUIDs required — only the product code and lot number from the barcode.

#### `POST /api/v1/picks/{id}/scan`

| Route Param | Type | Description   |
|-------------|------|---------------|
| `id`        | GUID | Pick task ID  |

**Request Body**
```json
{
  "productCode": "OX-PRIME-5L",
  "lotNumber": "LOT-2026-001",
  "scannedQuantity": 10
}
```

| Field             | Type    | Required | Description                                          |
|-------------------|---------|----------|------------------------------------------------------|
| `productCode`     | string  | ?       | The SKU/code printed on the product barcode         |
| `lotNumber`       | string  | ?       | The lot number printed on the product barcode       |
| `scannedQuantity` | decimal | ?       | The quantity scanned (must be ? allocated quantity) |

**What happens internally:**
1. Product is resolved from `productCode` ? `Products.Sku` ? `Product.Id`
2. `PickTaskItem` is matched by `pickTaskId + productId + lotNumber`
3. Scanned quantity is validated against `AllocatedQty`
4. Item status updated to `Completed`

**Response** `200 OK`
```json
{
  "message": "Item scanned successfully."
}
```

**Response Codes**

| Code | Meaning                                              |
|------|------------------------------------------------------|
| 200  | Item scanned and marked complete                     |
| 400  | Invalid product code                                 |
| 400  | No matching pick task item found                     |
| 400  | Item already scanned                                 |
| 400  | Scanned quantity exceeds allocated quantity          |
| 400  | Pick task already completed                          |

**Frontend Usage**
```js
// Called after barcode scanner input is decoded
async function submitScan(pickTaskId, barcodeData) {
  // barcodeData parsed from barcode: { productCode, lotNumber }
  const payload = {
    productCode: barcodeData.productCode,
    lotNumber: barcodeData.lotNumber,
    scannedQuantity: barcodeData.quantity ?? 1
  };

  const res = await fetch(`/api/v1/picks/${pickTaskId}/scan`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload)
  });

  if (res.ok) {
    // Mark item as scanned in UI, move to next item
  } else {
    const err = await res.json();
    // Display err.message to operator
  }
}
```

---

### 8. Complete Pick Task

Called after **all items have been scanned**. Marks the entire pick task as completed.

#### `POST /api/v1/picks/{id}/complete`

| Route Param | Type | Description   |
|-------------|------|---------------|
| `id`        | GUID | Pick task ID  |

**Request Body:** None

**Validation:** All `PickTaskItems` must have status `Completed` before this succeeds.

**Response** `200 OK`
```json
{
  "message": "Pick task completed."
}
```

**Response Codes**

| Code | Meaning                                           |
|------|---------------------------------------------------|
| 200  | Pick task completed                               |
| 400  | Not all items scanned yet                         |
| 400  | Pick task already completed                       |

**Frontend Usage**
```js
async function completePickTask(pickTaskId) {
  const res = await fetch(`/api/v1/picks/${pickTaskId}/complete`, {
    method: 'POST'
  });

  if (res.ok) {
    // Navigate to Dispatch page
  }
}
```

---

## Dispatch APIs

### 9. Dispatch Transfer Order

Called when the supervisor clicks **"Dispatch"**. This is the final step.

#### `POST /api/v1/transfers/{id}/dispatch`

| Route Param | Type | Description       |
|-------------|------|-------------------|
| `id`        | GUID | Transfer order ID |

**Request Body:** None

**What happens internally:**
1. Transfer order status is validated (`PickGenerated` or `PickCompleted`)
2. Pick task status is validated (`Completed`)
3. For each `PickTaskItem`:
   - `StockLedger.AvailableQty` is reduced
   - A `StockTransaction` record is created with `TransactionType = TRANSFER_OUT`
4. All `StockReservations` for this order are released
5. Order status is set to `Dispatched`
6. A `DispatchDetail` record is created with a dispatch number

**Response** `200 OK`
```json
{
  "dispatchId": "f7a8b9c0-0000-0000-0000-000000000030",
  "message": "Transfer dispatched successfully."
}
```

**Response Codes**

| Code | Meaning                                         |
|------|-------------------------------------------------|
| 200  | Dispatched successfully                         |
| 400  | Order already dispatched                        |
| 400  | Order not in correct status                     |
| 400  | Pick task not completed yet                     |

**Frontend Usage**
```js
async function dispatchOrder(transferOrderId) {
  const res = await fetch(`/api/v1/transfers/${transferOrderId}/dispatch`, {
    method: 'POST'
  });

  if (res.ok) {
    const { dispatchId } = await res.json();
    // Show dispatch confirmation with dispatchId
    // Refresh transfer list
  }
}
```

---

## Status Reference

### Transfer Order Status Flow

```
Draft  ?  Confirmed  ?  PickGenerated  ?  PickCompleted  ?  Dispatched
                                                          ?  Cancelled
```

| Status          | Meaning                                             |
|-----------------|-----------------------------------------------------|
| `Draft`         | Created, not yet confirmed                         |
| `Confirmed`     | Confirmed, ready to generate pick                  |
| `PickGenerated` | Stock allocated, pick task created                 |
| `PickCompleted` | All items scanned                                  |
| `Dispatched`    | Goods shipped, stock reduced                       |
| `Cancelled`     | Cancelled                                          |

### Pick Task Status

| Status       | Meaning                          |
|--------------|----------------------------------|
| `Pending`    | Created, operator not started    |
| `InProgress` | Scanning in progress             |
| `Completed`  | All items scanned                |

### Pick Task Item Status

| Status      | Meaning                    |
|-------------|----------------------------|
| `Pending`   | Not yet scanned            |
| `Allocated` | Stock reserved, ready      |
| `Completed` | Scanned by operator        |

---

## Frontend Integration Guide

### Complete Screen-by-Screen Fetch Map

#### Screen 1 — Create Transfer Order

```
Page Load:
  GET /api/v1/facilities?type=Manufacturing   ? populate "Source Facility" <select>
  GET /api/v1/facilities?type=Warehouse       ? populate "Destination Facility" <select>

Product Search (debounced, min 2 chars):
  GET /api/v1/products?search={term}          ? populate product autocomplete

On Submit:
  POST /api/v1/transfers                      ? create order, get back id
```

#### Screen 2 — Transfer Order List

```
Page Load:
  GET /api/v1/transfers                       ? render table of all orders
```

#### Screen 3 — Transfer Order Detail

```
Page Load:
  GET /api/v1/transfers/{id}                  ? show order details

Generate Pick Button:
  POST /api/v1/transfers/{id}/generate-pick   ? trigger allocation
```

#### Screen 4 — Pick / Scan Screen

```
Page Load:
  GET /api/v1/transfers/{id}                  ? confirm order is in PickGenerated status
  (Store the pick task id returned or fetched separately)

Per Barcode Scan:
  POST /api/v1/picks/{pickTaskId}/scan        ? validate and mark item

All Items Done:
  POST /api/v1/picks/{pickTaskId}/complete    ? complete the task
```

#### Screen 5 — Dispatch Screen

```
Dispatch Button:
  POST /api/v1/transfers/{id}/dispatch        ? final dispatch
```

---

### Recommended State to Store in Frontend

```js
// After loading facilities
state.sourceFacilities      = [{ id, name, type }]
state.destinationFacilities = [{ id, name, type }]

// After product search selection
state.selectedProducts      = [{ id, code, name, uom, qty }]

// After creating transfer
state.currentTransferId     = "guid-string"

// After generate-pick (fetch pick task via detail endpoint)
state.currentPickTaskId     = "guid-string"
```

---

## Error Handling

All error responses follow this shape:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Bad Request",
  "status": 400,
  "detail": "Invalid product code: 'OX-INVALID'."
}
```

### Common Errors

| Scenario                              | HTTP Status | Message                                              |
|---------------------------------------|-------------|------------------------------------------------------|
| Product code not found                | 400         | `Invalid product code: '{code}'.`                    |
| Scan qty exceeds allocated qty        | 400         | `Scanned quantity {x} exceeds allocated quantity {y}` |
| Item already scanned                  | 400         | `Pick task item ... is already completed.`           |
| Not all items scanned before complete | 400         | `Not all pick task items have been scanned.`         |
| Dispatch before pick is complete      | 400         | `Pick task must be completed before dispatching.`    |
| Insufficient stock, no partial        | 400         | `Insufficient stock for product {id}. Shortfall: {n}` |
| Transfer order not found              | 404         | (404 response)                                       |

### Frontend Error Display Pattern

```js
async function apiCall(url, options = {}) {
  const res = await fetch(url, {
    ...options,
    headers: { 'Content-Type': 'application/json', ...options.headers }
  });

  if (!res.ok) {
    const body = await res.json().catch(() => ({}));
    const message = body.detail ?? body.message ?? 'An unexpected error occurred.';
    throw new Error(message);
  }

  return res.json();
}
```

---

## Business Rules Summary

| Rule                        | Behaviour                                                              |
|-----------------------------|------------------------------------------------------------------------|
| **Lot Filtering**           | Expired, Recalled, Damaged lots are excluded from allocation           |
| **Full Reservation Check**  | Fully reserved lots (AvailableQty ? ReservedQty ? LockedQty ? 0) are skipped |
| **Balanced Allocation**     | Bin slots with the smallest available quantity are preferred first     |
| **Partial Dispatch**        | If `partialDispatchAllowed = true`, order proceeds with available stock|
| **Partial Dispatch Blocked**| If `false`, a shortfall throws an error — order is not created         |
| **BOM Explosion**           | If a product has a BOM, its child components are allocated instead     |
| **Order Number Format**     | `ITO-{yyyyMMddHHmmss}-{first4charsOfGuid}`                            |
| **Dispatch Number Format**  | `DSP-{yyyyMMddHHmmss}-{first4charsOfGuid}`                            |
| **Stock Reduction**         | Only happens at Dispatch — not at Generate Pick                        |
| **Soft Reservation**        | Stock is soft-locked at Generate Pick, released on Dispatch            |
| **TRANSFER_OUT Transaction**| One `StockTransaction` record per `PickTaskItem` on Dispatch           |
