# SyncPoint – Validation Rules & Calculation Logic
### Team SyncPoint · Internal Transfer Module · .NET 8

> This document is a complete reference of every validation rule, business rule,
> calculation formula, and stock computation implemented in the codebase.
> Each entry is traced back to the exact file and layer where it lives.

---

## Table of Contents

1. [Validation Layers Overview](#1-validation-layers-overview)
2. [Layer 1 — FluentValidation (API Input)](#2-layer-1--fluentvalidation-api-input)
3. [Layer 2 — Service Business Rules (CreateTransfer)](#3-layer-2--service-business-rules-createtransfer)
4. [Layer 3 — Service Business Rules (GeneratePick)](#4-layer-3--service-business-rules-generatepick)
5. [Layer 4 — Service Business Rules (ScanBarcode)](#5-layer-4--service-business-rules-scanbarcode)
6. [Layer 5 — Service Business Rules (CompletePick)](#6-layer-5--service-business-rules-completepick)
7. [Layer 6 — Service Business Rules (Dispatch)](#7-layer-6--service-business-rules-dispatch)
8. [Stock Calculations](#8-stock-calculations)
9. [Allocation Engine Calculations](#9-allocation-engine-calculations)
10. [BOM Explosion Calculation](#10-bom-explosion-calculation)
11. [Partial Dispatch Split Calculation](#11-partial-dispatch-split-calculation)
12. [Number Format Calculations](#12-number-format-calculations)
13. [Stock Lifecycle Calculations](#13-stock-lifecycle-calculations)
14. [Exception & HTTP Status Mapping](#14-exception--http-status-mapping)
15. [Complete Validation Flow Diagram](#15-complete-validation-flow-diagram)

---

## 1. Validation Layers Overview

```
HTTP Request
     ?
     ?
???????????????????????????????????????????????????????
? LAYER 1 — FluentValidation  (API)                   ?
? File: Validators/CreateTransferRequestValidator.cs  ?
? Runs before controller method executes              ?
? Returns HTTP 400 automatically on failure           ?
???????????????????????????????????????????????????????
                        ? passes
                        ?
???????????????????????????????????????????????????????
? LAYER 2 — Service Domain Guards  (Service)          ?
? Files: TransferService / PickService / Dispatch     ?
? Checks business logic, stock levels, status         ?
? Throws TransferBusinessException ? HTTP 409         ?
? Throws InvalidOperationException  ? HTTP 400        ?
???????????????????????????????????????????????????????
                        ? passes
                        ?
???????????????????????????????????????????????????????
? LAYER 3 — SQL Constraints  (Database)               ?
? File: SyncPoint_CreateTables.sql                    ?
? Status CHECK constraints, FK constraints            ?
? Last line of defence                                ?
???????????????????????????????????????????????????????
```

---

## 2. Layer 1 — FluentValidation (API Input)

**File:** `Nalashaa.WarehouseManagement.InternalTransfer.Api/Validators/CreateTransferRequestValidator.cs`  
**Triggered by:** `POST /api/v1/transfers`  
**On failure:** Returns `HTTP 400 Bad Request` automatically — controller never executes.

### Rules Table

| # | Field | Rule | Error Message |
|---|---|---|---|
| 1 | `SourceFacilityId` | Must not be empty GUID | `Source facility is required.` |
| 2 | `DestinationFacilityId` | Must not be empty GUID | `Destination facility is required.` |
| 3 | `DestinationFacilityId` | Must NOT equal `SourceFacilityId` | `Source and destination facilities must be different.` |
| 4 | `Items` | Collection must not be empty | `At least one product item is required.` |
| 5 | `Items[].ProductId` | Each item's ProductId must not be empty | `Product ID is required.` |
| 6 | `Items[].RequestedQty` | Each item's quantity must be > 0 | `Requested quantity must be greater than zero.` |
| 7 | `Items` | No two items may share the same `ProductId` | `Duplicate products are not allowed in a single transfer order.` |

### Rule 7 — Duplicate Detection Logic

```csharp
// How duplicates are detected:
items.Select(i => i.ProductId).Distinct().Count() == items.Count
// If Distinct count < total count ? duplicates exist ? validation fails
```

### Example: Valid Request

```json
{
  "sourceFacilityId": "a1b2c3d4-0000-0000-0000-000000000001",
  "destinationFacilityId": "e5f6a7b8-0000-0000-0000-000000000005",
  "partialDispatchAllowed": true,
  "items": [
    { "productId": "b2c3d4e5-0000-0000-0000-000000000010", "requestedQty": 50 },
    { "productId": "b2c3d4e5-0000-0000-0000-000000000011", "requestedQty": 20 }
  ]
}
```

### Example: Invalid Request — Multiple Failures

```json
{
  "sourceFacilityId": "00000000-0000-0000-0000-000000000000",  // ? empty GUID
  "destinationFacilityId": "00000000-0000-0000-0000-000000000000", // ? empty GUID
  "items": [
    { "productId": "b2c3d4e5-...", "requestedQty": -5 },  // ? qty ? 0
    { "productId": "b2c3d4e5-...", "requestedQty": 10 }   // ? duplicate productId
  ]
}
```

```json
// Response HTTP 400:
{
  "errors": {
    "SourceFacilityId": ["Source facility is required."],
    "DestinationFacilityId": ["Destination facility is required."],
    "Items[0].RequestedQty": ["Requested quantity must be greater than zero."],
    "Items": ["Duplicate products are not allowed in a single transfer order."]
  }
}
```

---

## 3. Layer 2 — Service Business Rules (CreateTransfer)

**File:** `Nalashaa.WarehouseManagement.Service/Services/InternalTransfer/TransferService.cs`  
**Method:** `CreateTransferAsync()`  
**On failure:** Throws `TransferBusinessException` ? `HTTP 409 Conflict`

### Rules Table

| # | Check | Condition That Fails | Exception Type | HTTP |
|---|---|---|---|---|
| 1 | Items not empty | `items.Count == 0` | `TransferBusinessException` | 409 |
| 2 | No duplicate products | `GroupBy(ProductId).Any(g => g.Count > 1)` | `TransferBusinessException` | 409 |
| 3 | All quantities > 0 | `Any(i => i.RequestedQty <= 0)` | `TransferBusinessException` | 409 |
| 4 | Sufficient stock (when partial NOT allowed) | `availableQty < requestedQty` | `TransferBusinessException` | 409 |

> **Note:** Rules 1–3 are duplicate guards from FluentValidation intentionally kept
> in the service layer — the service can be called from other services, not just HTTP.

### Rule 4 — Stock Sufficiency Check

```
For each product in the request:
  FreeQty = SUM over all eligible stock slots of (AvailableQty - ReservedQty - LockedQty)

If FreeQty < RequestedQty AND PartialDispatchAllowed = false
  ? THROW: "Quantity not sufficient for placing the single dispatch order."
```

**Error message format:**
```
Quantity not sufficient for placing the single dispatch order.
Product {ProductId}: requested {RequestedQty}, available {FreeQty}.
```

---

## 4. Layer 3 — Service Business Rules (GeneratePick)

**File:** `TransferService.cs`  
**Method:** `GeneratePickAsync()`

### Rules Table

| # | Check | Condition That Fails | Exception Type | HTTP |
|---|---|---|---|---|
| 1 | Transfer order exists | Order not found in DB | `InvalidOperationException` | 400 |
| 2 | Order in valid status | Status NOT in `[Draft, Confirmed]` | `TransferBusinessException` | 409 |
| 3 | Order has items | No `InternalTransferOrderItems` rows | `TransferBusinessException` | 409 |
| 4 | Stock available per product | After FEFO allocation, `remaining > 0` AND `PartialDispatchAllowed = false` | `TransferBusinessException` | 409 |

### Rule 2 — Allowed Statuses for Generate Pick

```
? Allowed:   Draft, Confirmed
? Blocked:   PickGenerated, PickCompleted, Dispatched, Cancelled
```

### Rule 4 — Per-product shortfall check during allocation

```
For each effective product line (after BOM explosion):
  remaining = requiredQty
  For each eligible stock slot (FEFO ordered):
    toAllocate = MIN(slot.FreeQty, remaining)
    remaining -= toAllocate

  If remaining > 0 AND NOT PartialDispatchAllowed:
    THROW: "Insufficient stock for product {id}. Shortfall: {remaining}."
```

---

## 5. Layer 4 — Service Business Rules (ScanBarcode)

**File:** `Nalashaa.WarehouseManagement.Service/Services/InternalTransfer/PickService.cs`  
**Method:** `ScanItemAsync()`

### Rules Table

| # | Check | Condition That Fails | Exception Type | HTTP |
|---|---|---|---|---|
| 1 | Pick task exists | Task not found by ID | `InvalidOperationException` | 400 |
| 2 | Pick task not already completed | `task.Status == "Completed"` | `InvalidOperationException` | 400 |
| 3 | Product code valid | `Products.Sku` not found for given code | `InvalidOperationException` | 400 |
| 4 | Matching pick task item exists | No row matching `(pickTaskId, productId, lotNumber)` | `InvalidOperationException` | 400 |
| 5 | Item not already scanned | `item.Status == "Completed"` | `InvalidOperationException` | 400 |
| 6 | Scanned quantity > 0 | `scannedQuantity <= 0` | `InvalidOperationException` | 400 |
| 7 | Scanned quantity ? allocated | `scannedQuantity > item.AllocatedQty` | `InvalidOperationException` | 400 |

### Rule 7 — Quantity Over-scan Check

```
ScannedQuantity must be ? PickTaskItem.AllocatedQty

Example:
  AllocatedQty = 10
  ScannedQuantity = 15  ?  ? BLOCKED
  ScannedQuantity = 10  ?  ? ALLOWED
  ScannedQuantity = 7   ?  ? ALLOWED (partial scan accepted)
```

**Error message format:**
```
Scanned quantity {scannedQuantity} exceeds allocated quantity {item.AllocatedQty}.
```

---

## 6. Layer 5 — Service Business Rules (CompletePick)

**File:** `PickService.cs`  
**Method:** `CompletePickTaskAsync()`

### Rules Table

| # | Check | Condition That Fails | Exception Type | HTTP |
|---|---|---|---|---|
| 1 | Pick task exists | Task not found by ID | `InvalidOperationException` | 400 |
| 2 | Task not already completed | `task.Status == "Completed"` | `InvalidOperationException` | 400 |
| 3 | All items scanned | ANY `PickTaskItem.Status != "Completed"` | `InvalidOperationException` | 400 |

### Rule 3 — All Items Must Be Scanned

```csharp
bool allScanned = items.All(i => i.Status == "Completed");
if (!allScanned) ? THROW
```

```
Example:
  PickTaskItem 1 ? Completed  ?
  PickTaskItem 2 ? Completed  ?
  PickTaskItem 3 ? Allocated  ?  ?  CompletePick BLOCKED
```

**Error message:**
```
Not all pick task items have been scanned. Complete all scans before closing the task.
```

---

## 7. Layer 6 — Service Business Rules (Dispatch)

**File:** `Nalashaa.WarehouseManagement.Service/Services/InternalTransfer/DispatchService.cs`  
**Method:** `DispatchAsync()`

### Rules Table

| # | Check | Condition That Fails | Exception Type | HTTP |
|---|---|---|---|---|
| 1 | Transfer order exists | Order not found by ID | `InvalidOperationException` | 400 |
| 2 | Not already dispatched | `order.Status == "Dispatched"` | `TransferBusinessException` | 409 |
| 3 | Order in dispatchable status | Status NOT in `[PickGenerated, PickCompleted]` | `TransferBusinessException` | 409 |
| 4 | Pick task exists | No `PickTask` linked to this transfer order | `TransferBusinessException` | 409 |
| 5 | Pick task completed | `pickTask.Status != "Completed"` | `TransferBusinessException` | 409 |
| 6 | Dispatch note exists (for PDF) | No `DispatchDetails` row exists | `InvalidOperationException` | 400 |

### Rule 3 — Allowed Statuses for Dispatch

```
? Allowed:  PickGenerated, PickCompleted
? Blocked:  Draft, Confirmed, Dispatched, Cancelled
```

**Error message format:**
```
Transfer order must be in 'PickGenerated' or 'PickCompleted' status to dispatch.
Current: '{currentStatus}'.
```

---

## 8. Stock Calculations

**File:** `SqlConstants.cs` + `TransferService.cs`

### Core Formula — Free (Allocatable) Quantity

```
FreeQty = AvailableQty - ReservedQty - LockedQty
```

| Field | Meaning |
|---|---|
| `AvailableQty` | Physical stock in the bin/lot |
| `ReservedQty` | Soft-reserved for confirmed pick tasks |
| `LockedQty` | Soft-locked at order creation (before pick is generated) |
| `FreeQty` | What can actually be allocated right now |

### Example

```
Bin A / Lot LOT-001:
  AvailableQty = 100
  ReservedQty  =  20   ? reserved by another pick task
  LockedQty    =  10   ? locked by a new transfer order

  FreeQty = 100 - 20 - 10 = 70   ? allocatable
```

### Eligible Stock Filter (SQL)

```sql
-- A slot is ELIGIBLE only when ALL of these are true:
IsExpired  = 0   -- lot has not expired
IsRecalled = 0   -- lot has not been recalled
IsDamaged  = 0   -- inventory is not damaged
FreeQty    > 0   -- there is something actually available
```

### FEFO Ordering (SQL)

```sql
ORDER BY sl.LotNumber ASC,                                    -- oldest lot first (FEFO proxy)
         (sl.AvailableQty - sl.ReservedQty - sl.LockedQty) ASC  -- smallest bin within lot
```

> **FEFO = First Expired, First Out.**
> The current DB has no `ExpiryDate` column in `StockLedger`.
> `LotNumber ASC` is used as a proxy — lots are named such that
> earlier lot codes correspond to earlier production dates.
> When an `ExpiryDate` column is added, replace the ORDER BY.

---

## 9. Allocation Engine Calculations

**File:** `TransferService.GeneratePickAsync()`

### Algorithm — Step by Step

```
Input:  RequiredQty for a product
Output: List of (Slot, AllocatedQty) pairs

Step 1:  Fetch all eligible slots (FEFO ordered)
Step 2:  remaining = RequiredQty
Step 3:  For each slot:
           available = slot.FreeQty
           toAllocate = MIN(available, remaining)
           allocations.Add(slot, toAllocate)
           remaining -= toAllocate
           IF remaining == 0 ? STOP
Step 4:  IF remaining > 0 AND NOT PartialDispatchAllowed ? THROW
```

### Worked Example

```
Product: OX-PRIME-5L  |  RequiredQty = 25

Eligible slots (FEFO ordered):
  Slot 1: Bin-A / LOT-001 / FreeQty = 8
  Slot 2: Bin-B / LOT-001 / FreeQty = 7
  Slot 3: Bin-C / LOT-002 / FreeQty = 15

Allocation:
  Slot 1: MIN(8, 25)  = 8   ? remaining = 17
  Slot 2: MIN(7, 17)  = 7   ? remaining = 10
  Slot 3: MIN(15, 10) = 10  ? remaining = 0  ? DONE

PickTaskItems created:
  Row 1: Bin-A, LOT-001, AllocatedQty = 8
  Row 2: Bin-B, LOT-001, AllocatedQty = 7
  Row 3: Bin-C, LOT-002, AllocatedQty = 10
```

---

## 10. BOM Explosion Calculation

**File:** `SqlConstants.Bom_ExplodeByProduct` (recursive CTE) + `TransferService.cs`

### What it does

If a product has a Bill of Materials, the system allocates the **child components**
instead of the parent product. The required quantity for each child is scaled by
the BOM ratio.

### Formula

```
ChildRequiredQty = OrderItem.RequestedQty × BomComponent.QuantityRequired
```

### Worked Example

```
Transfer order:
  Product A  ?  RequestedQty = 10

BOM for Product A:
  Child B  ?  QuantityRequired = 2   per unit of A
  Child C  ?  QuantityRequired = 3   per unit of A

Effective allocation targets:
  Child B  ?  10 × 2 = 20  units
  Child C  ?  10 × 3 = 30  units

PickTaskItems will be created for B and C, NOT for A.
```

### Multi-Level BOM (Recursive)

```
Product A
  ??? Child B  (qty 2)
        ??? Child D  (qty 1.5)   ? level 2

Effective qty for D = 10 × 2 × 1.5 = 30
```

> Max recursion depth is capped at `MAXRECURSION 20` in SQL.

---

## 11. Partial Dispatch Split Calculation

**File:** `TransferService.CreateTransferAsync()`

When `PartialDispatchAllowed = true` and stock is insufficient for any product,
the system automatically splits into **two orders** in a single transaction.

### Formula

```
For each product:
  FreeQty     = SUM(AvailableQty - ReservedQty - LockedQty) across all slots
  PrimaryQty  = MIN(FreeQty, RequestedQty)
  BackOrderQty = RequestedQty - PrimaryQty
```

### Worked Example

```
Requested:
  OX-PRIME-5L ? 100 units
  OX-COMPACT  ?  50 units

Available stock:
  OX-PRIME-5L ? 60 units
  OX-COMPACT  ? 50 units

Calculation:
  OX-PRIME-5L:  PrimaryQty = MIN(60, 100) = 60  |  BackOrderQty = 40
  OX-COMPACT:   PrimaryQty = MIN(50, 50)  = 50  |  BackOrderQty = 0

Orders created:
  Primary Order  (ITO-20260115120000-A1B2)
    OX-PRIME-5L  ?  60
    OX-COMPACT   ?  50

  Back-Order     (ITO-20260115120000-B2C3-BO)
    OX-PRIME-5L  ?  40   ? shortfall only
```

### API Response When Back-Order Created

```json
{
  "id": "primary-order-guid",
  "backOrderId": "back-order-guid",
  "message": "Transfer order created. A back-order was also created for the shortfall quantity."
}
```

### API Response When No Shortfall

```json
{
  "id": "primary-order-guid",
  "backOrderId": null,
  "message": "Transfer order created successfully."
}
```

---

## 12. Number Format Calculations

### Transfer Order Number

```
Format:  ITO-{yyyyMMddHHmmss}-{XXXX}
Example: ITO-20260115143022-A1B2

Where:
  yyyyMMddHHmmss = UTC timestamp at creation
  XXXX           = First 4 characters of the order GUID (uppercase)
```

### Back-Order Number

```
Format:  ITO-{yyyyMMddHHmmss}-{XXXX}-BO
Example: ITO-20260115143022-C3D4-BO

Suffix -BO identifies it as a back-order
```

### Dispatch Number

```
Format:  DN-{YYYY}-{XXXXX}
Example: DN-2026-F7A8B

Where:
  YYYY  = UTC year at dispatch time
  XXXXX = First 5 characters of the dispatch GUID (uppercase, hex)
```

---

## 13. Stock Lifecycle Calculations

Each stock event updates `StockLedger` fields as follows:

### Event 1 — CreateTransfer (Soft Lock)

```
LockedQty = LockedQty + toLockQty

FreeQty BEFORE = AvailableQty - ReservedQty - LockedQty
FreeQty AFTER  = AvailableQty - ReservedQty - (LockedQty + toLockQty)
```

### Event 2 — GeneratePick (Convert Lock ? Reserve)

```
Step 1: INSERT StockReservation row  (ReservedQty increases logically)
Step 2: LockedQty = LockedQty - allocQty  (unlock)

Net effect: stock moves from Locked to Reserved
FreeQty is unchanged (both reduce allocatable qty equally)
```

### Event 3 — Dispatch (Reduce Physical Stock)

```sql
UPDATE StockLedger
SET    AvailableQty = AvailableQty - @Qty,
       ReservedQty  = CASE WHEN ReservedQty >= @Qty
                          THEN ReservedQty - @Qty
                          ELSE 0 END
```

```
AvailableQty reduced by dispatched qty
ReservedQty  reduced by same qty (reservation fulfilled)
```

### Event 4 — Dispatch (Release Reservations)

```
DELETE FROM StockReservations WHERE ReferenceId = @transferOrderId
```

### Full Stock Lifecycle Table

```
                 AvailableQty  ReservedQty  LockedQty  FreeQty
?????????????????????????????????????????????????????????????????
Initial               100            0           0        100
After CreateTransfer  100            0          30         70
After GeneratePick    100           30           0         70  ? same FreeQty
After Dispatch         70            0           0         70
```

### TRANSFER_OUT Stock Transaction (Audit Trail)

```
For each PickTaskItem dispatched:
  INSERT StockTransactions:
    TransactionType = "TRANSFER_OUT"
    Quantity        = PickTaskItem.AllocatedQty
    ProductId       = PickTaskItem.ProductId
    BinId           = PickTaskItem.BinId
    LotNumber       = PickTaskItem.LotNumber
    ReferenceId     = TransferOrderId
    TransactionDate = UTC now
```

---

## 14. Exception & HTTP Status Mapping

**File:** `Nalashaa.WarehouseManagement.InternalTransfer.Api/Middleware/GlobalExceptionMiddleware.cs`

| Exception Class | HTTP Status | Title | When Thrown |
|---|---|---|---|
| `TransferBusinessException` | **409 Conflict** | Business Rule Violation | Business rules violated (stock, status, dispatch rules) |
| `InvalidOperationException` | **400 Bad Request** | Invalid Operation | Entity not found, scan errors, already completed |
| Any other `Exception` | **500 Internal Server Error** | Internal Server Error | Unexpected system errors |

### Response Shape

```json
{
  "status": 409,
  "title": "Business Rule Violation",
  "detail": "Transfer order has already been dispatched.",
  "traceId": "0HN4G1QLDHKTT:00000001"
}
```

### Production vs Development

| Environment | `detail` field |
|---|---|
| **Development** | Full exception message shown |
| **Production** | For 500 errors: `"An unexpected error occurred. Please contact support."` |
| **Production** | For 400/409: actual message shown (safe to display) |

### DB-Level Constraints (Layer 3)

```sql
-- InternalTransferOrders
CONSTRAINT CK_ITO_Status CHECK (Status IN ('Draft','Confirmed','PickGenerated','PickCompleted','Dispatched','Cancelled'))

-- InternalTransferOrderItems
CONSTRAINT CK_ITOI_Status CHECK (Status IN ('Pending','Allocated','PartiallyAllocated','Completed'))

-- PickTasks
CONSTRAINT CK_PT_Status CHECK (Status IN ('Pending','InProgress','Completed'))

-- PickTaskItems
CONSTRAINT CK_PTI_Status CHECK (Status IN ('Pending','Allocated','Completed'))

-- StockTransactions
CONSTRAINT CK_ST_TransactionType CHECK (TransactionType IN ('TRANSFER_OUT','TRANSFER_IN','ADJUSTMENT','GRN'))
```

---

## 15. Complete Validation Flow Diagram

```
POST /api/v1/transfers
         ?
         ?
???????????????????????
?  FluentValidation   ????? FAIL ??? HTTP 400  { errors: {...} }
?  (7 rules)          ?
???????????????????????
         ? PASS
         ?
???????????????????????
?  TransferService    ?
?  .CreateTransfer()  ?
?                     ?
?  • Empty items?     ????? FAIL ??? HTTP 409
?  • Duplicates?      ????? FAIL ??? HTTP 409
?  • Qty > 0?         ????? FAIL ??? HTTP 409
?  • Stock check      ????? FAIL ??? HTTP 409  (if partial=false)
?    FreeQty calc     ?
???????????????????????
         ? PASS
         ?
    ORDER CREATED
    (+ back-order if partial)
         ?
         ?
POST /api/v1/transfers/{id}/generate-pick
         ?
         ?
???????????????????????
?  TransferService    ?
?  .GeneratePick()    ?
?                     ?
?  • Order exists?    ????? FAIL ??? HTTP 400
?  • Status valid?    ????? FAIL ??? HTTP 409
?  • Has items?       ????? FAIL ??? HTTP 409
?  • FEFO allocation  ?
?  • Stock shortfall? ????? FAIL ??? HTTP 409  (if partial=false)
???????????????????????
         ? PASS
         ?
    PICK TASK CREATED
    (PickTaskItems per bin/lot)
         ?
         ?
POST /api/v1/picks/{id}/scan   (repeat per item)
         ?
         ?
???????????????????????
?  PickService        ?
?  .ScanItemAsync()   ?
?                     ?
?  • Task exists?     ????? FAIL ??? HTTP 400
?  • Task complete?   ????? FAIL ??? HTTP 400
?  • Product code OK? ????? FAIL ??? HTTP 400
?  • Item found?      ????? FAIL ??? HTTP 400
?  • Item complete?   ????? FAIL ??? HTTP 400
?  • Qty > 0?         ????? FAIL ??? HTTP 400
?  • Qty ? allocated? ????? FAIL ??? HTTP 400
???????????????????????
         ? PASS
         ?
    ITEM MARKED COMPLETED
         ?
         ?
POST /api/v1/picks/{id}/complete
         ?
         ?
???????????????????????
?  PickService        ?
?  .CompletePick()    ?
?                     ?
?  • Task exists?     ????? FAIL ??? HTTP 400
?  • Task complete?   ????? FAIL ??? HTTP 400
?  • All scanned?     ????? FAIL ??? HTTP 400
???????????????????????
         ? PASS
         ?
    PICK TASK COMPLETED
         ?
         ?
POST /api/v1/transfers/{id}/dispatch
         ?
         ?
???????????????????????
?  DispatchService    ?
?  .DispatchAsync()   ?
?                     ?
?  • Order exists?    ????? FAIL ??? HTTP 400
?  • Not dispatched?  ????? FAIL ??? HTTP 409
?  • Status valid?    ????? FAIL ??? HTTP 409
?  • Pick task found? ????? FAIL ??? HTTP 409
?  • Pick completed?  ????? FAIL ??? HTTP 409
???????????????????????
         ? PASS
         ?
    STOCK REDUCED
    TRANSFER_OUT LOGGED
    RESERVATIONS RELEASED
    STATUS = Dispatched
    DISPATCH NOTE CREATED (DN-YYYY-XXXXX)
```
