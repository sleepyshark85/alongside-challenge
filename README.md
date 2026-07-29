# Vehicle location tracking 

## Prerequisite
[.NET 10 framework](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)

## How to run

1. From the root folder run the following command

```
dotnet run --project AlongSide.VehiclePositionTrackingApi
```

2. In the browser, access http://localhost:5298/scalar/v1

3. There are 2 endpoints:

```
POST /api/positions
GET /api/positions/{id}
```

## Key technical decisions
### Event Bus
- **MVP:** EventPublisher (synchronous, in-process)
- **Prod:** Azure Service Bus (durable, async, multi-subscriber)

### Latest position store
- **MVP:** LatestPositionStore (single-node, in-memory)
- **Prod:** Redis (shared across all nodes, consistent state)

### Handler discovery
- **MVP:** DI auto-discovery of `IEventHandler<T>`
- **Prod:** Same + Orleans grain factory, scales to many handlers

### Scaling
- **MVP:** Single-node, event-driven pattern
- **Prod:** Orleans silos with shared Redis, stateless grains