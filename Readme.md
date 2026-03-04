# My Microservices Solution

mkdir MyMicroservices
cd MyMicroservices

dotnet new sln -n MyWHSDomain

dotnet new webapi -n OrderService
dotnet new webapi -n InventoryService

dotnet sln add OrderService/OrderService.csproj
dotnet sln add InventoryService/InventoryService.csproj

dotnet new web -n ApiGateway

dotnet add ApiGateway package Yarp.ReverseProxy

C:\Users\<you>\AppData\Roaming\NuGet\
<Package pattern="Yarp.ReverseProxy" />
error: NU1100: Unable to resolve 'Yarp.ReverseProxy (>= 2.3.0)' for 'net10.0'. PackageSourceMapping is enabled, 
the following source(s) were not considered: Microsoft Visual Studio Offline Packages, nuget.org. error: Package 'Yarp.ReverseProxy' is 
incompatible with 'all' frameworks in project 'MyPracticeMicroservices\ApiGateway\ApiGateway.csproj'.

dotnet sln add ApiGateway/ApiGateway.csproj



MyPracticeMicroservices>curl -X POST http://localhost:5000/orders  -H "Content-Type: application/json" -d "{\"customerId\":\"00000000-0000-0000-0000-000000000001\",\"lines\":[{\"sku\":\"SKU-1\",\"quantity\":2}]}"

MyPracticeMicroservices>curl -X POST http://localhost:5000/inventory/reserve -H "Content-Type: application/json"  -d "{\"sku\":\"SKU-1\",\"quantity\":2}"

MyPracticeMicroservices>docker compose down
[+] Running 4/4
 ✔ Container mypracticemicroservices-gateway-1    Removed                                                          0.4s
 ✔ Container mypracticemicroservices-inventory-1  Removed                                                          0.6s
 ✔ Container mypracticemicroservices-orders-1     Removed                                                          0.7s
 ✔ Network mypracticemicroservices_default        Removed                                                          0.4s

MyPracticeMicroservices>


# MyPracticeMicroservices2 : 


dotnet new webapi -n HaddophouseOrderService

# add folders

/Domain
/Application
/Infrastructure
/Api

# clean structure:

HaddophouseOrderService
 ├── Api
 ├── Domain
 │   ├── Aggregates
 │   ├── ValueObjects
 │   ├── Events
 ├── Application
 │   ├── Commands
 │   ├── Queries
 │   ├── Handlers
 │   ├── Saga
 ├── Infrastructure
 │   ├── Persistence
 │   ├── Repositories
 │   ├── Messaging


# Clean structure with clear separation of concerns: MyPracticeMicroservices2/HaddophouseOrderService

Haddophouse.OrderService
 ├─ Api
 │   └─ Program.cs
 ├─ Domain
 │   ├─ Common (ValueObject base, DomainException)
 │   ├─ Orders (Order aggregate, OrderLine)
 │   └─ ValueObjects (OrderId, CustomerId, Sku, Quantity)
 ├─ Application
 │   ├─ CQRS
 │   │   ├─ Commands (CreateOrder)
 │   │   ├─ Queries (GetOrderById)
 │   │   └─ Handlers
 │   ├─ Saga (OrderCreationSaga)
 │   └─ Contracts (DTOs)
 ├─ Infrastructure
 │   └─ Repositories (InMemoryOrderRepository)
 └─ Haddophouse.OrderService.csproj

# Step 1 — Value Object Pattern (OrderLine basics)

Implement these Value Objects first:

OrderId
Sku
Quantity
HaddophouseId
CustomerId

Deliverable: Value objects validate themselves (no invalid object can exist).

Example rules:
SKU non-empty, max length
Qty > 0
HaddophouseId not empty

✅ “Create orderline value objects”

# Step 2 — Aggregate Pattern (HaddophouseOrder)

Create aggregate root:

HaddophouseOrder (Aggregate Root)
Contains:
HaddophouseOrderId
CustomerId
HaddophouseId
OrderStatus
List<OrderLine>

domain behaviors:
Create()
AddLine()
RemoveLine()
Submit()
Cancel()

Aggregate validation (Jira)
Rules inside Create():
must have at least one orderline
no duplicate SKUs (or merge)
cannot change lines if status != Draft

✅ “Create order domain models"

# Step 3 — Repository Pattern

Define repository interface in Domain/Application:

public interface IHaddophouseOrderRepository
{
    Task AddAsync(HaddophouseOrder order, CancellationToken ct);
    Task<HaddophouseOrder?> GetAsync(OrderId id, CancellationToken ct);
    Task SaveAsync(HaddophouseOrder order, CancellationToken ct);
}

Then implement in Infrastructure:

Start with in-memory repo (learning)

Later EF Core repo (real)

✅ Purpose:
Aggregate must not know database, repository abstracts persistence.

# Step 4 — CQRS Pattern

Separate writes and reads.

Commands (Write side)

CreateHaddophouseOrderCommand

AddOrderLineCommand

SubmitOrderCommand

Each has a handler:

validates input

calls aggregate methods

uses repository to save

Queries (Read side)

GetOrderByIdQuery

SearchOrdersQuery

These query read models (DTOs) not domain objects.

✅ Implementation approach:

Use MediatR (optional but common)

Or write your own handler interfaces


# Step 5 — Iterator Pattern (for OrderLines)

Where iterator fits best:

Use iterator to iterate through lines consistently

Example scenarios:

allocation

validation

pricing

inventory reservation request building

Implement:

public IEnumerator<OrderLine> GetEnumerator()

Or provide controlled iteration:

public IEnumerable<OrderLine> Lines()
{
    foreach (var line in _lines)
        yield return line;
}

✅ Purpose:

Aggregate controls how clients iterate over internal list

Prevent exposing raw list (encapsulation)

Step 6 — Saga Pattern (Order → Inventory → Shipping)

In Haddophouse domain, order creation usually triggers other services:

Inventory reservation

Picking tasks

Shipping label generation

Since these are distributed operations, use a Saga.

Example Saga flow: Create Order

Order created (status: Draft)

Submit order

Saga starts:

Reserve inventory (InventoryService)

If success → Order status = Confirmed

If fail → Order status = Rejected / Backorder

Compensation:

If shipping started then failed → cancel shipment

If inventory reserved then packing failed → release inventory

Where Saga lives?

In Application layer:

/Application/Saga/OrderFulfillmentSaga.cs

✅ Implementation options:

Simple orchestrator saga (in your service)

Event-driven saga (RabbitMQ + state machine)

Later: MassTransit saga (advanced)


# Patterns covered:

# Pattern#1: ValueObject pattern (Domain/Common)

# Pattern#2: Aggregate pattern (Domain/Orders)

# Pattern #3: Iterator pattern (Domain/Orders/Order.cs)

# Pattern 4# Repository pattern (Infrastructure)

# Pattern #5: CQRS pattern (Application/CQRS)

# Pattern #6: Saga pattern (Application/Saga)

What you learned & achieved (mapped to your patterns)

✅ ValueObject: Sku, Quantity, CustomerId, OrderId
✅ Aggregate: Order enforces invariants and owns lines
✅ Iterator: IterateLines() yields lines safely
✅ Repository: IOrderRepository + InMemoryOrderRepository
✅ CQRS: CreateOrderCommand + GetOrderByIdQuery with handlers
✅ Saga: OrderCreationSaga orchestrates “Create + Reserve”


