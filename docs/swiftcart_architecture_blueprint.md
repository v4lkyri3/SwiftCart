# SwiftCart — Production Microservices Blueprint (.NET + SQL Server + Azure)

## 1. Objective & 4-Year Interview Readiness Scope

SwiftCart is an e-commerce checkout and fulfillment system built to practice production microservices engineering at a **3–5 year experience level**:

* Bounded contexts and **Database-per-Service** (isolated SQL Server databases per service—no cross-service SQL joins or distributed 2PC locks).

* **Transactional Outbox** pattern to eliminate dual-write inconsistencies between SQL Server commits and message broker publishes.

* **Saga pattern** with explicit **compensating transactions** when downstream steps fail.

* **Idempotency** across write APIs and event consumers (`Idempotency-Key` and processed `EventId` tracking).

* **Caching & Distributed Rate Limiting** via **Redis** to protect downstream services and reduce read latency.

* **Resilience pipelines** (timeouts, retries with exponential backoff + jitter, circuit breakers) and **Backend for Frontend (BFF)** graceful degradation.

* **Cloud-Native Azure Readiness** (Key Vault + Managed Identity, Application Insights, Azure Container Apps, and pluggable Service Bus / Entra ID support) alongside a fast, free local Docker Compose setup.

* **Observability** (structured JSON logs, correlation/trace IDs, OpenTelemetry tracing/metrics) and **Docker Compose** orchestration.

## 2. System Architecture & Design Diagrams

### 2.1 System Design Architecture

![SwiftCart System Architecture](swiftcart-system-architecture.png)

### 2.2 UML Sequence Diagram (Checkout Saga & Compensation)

![SwiftCart Checkout Saga Sequence](swiftcart-saga-sequence.png)

### 2.3 Low-Level Design (Order Write Path & Inventory Cache-Aside)

![SwiftCart Low-Level Design](swiftcart-lld-order-inventory.png)

## 3. Locked Technology Stack

| Layer | Local / Portable Choice | Azure Cloud-Native Equivalent | Purpose | 
| ----- | ----- | ----- | ----- | 
| **Runtime & APIs** | .NET (ASP.NET Core, C#) | .NET on **Azure Container Apps (ACA)** | Microservices, background workers (`BackgroundService`), gRPC, and REST APIs | 
| **Gateway / BFF** | YARP + ASP.NET Core BFF | YARP BFF (+ optional **Azure API Management**) | Edge routing, JWT/Entra ID validation, rate limiting, UI aggregation, partial fallbacks | 
| **Identity & Secrets** | Local JWT + `.env` / User Secrets | **Microsoft Entra ID** + **Azure Key Vault** (Managed Identity) | Token validation, RBAC claims, and zero-secret configuration retrieval | 
| **Databases** | **Microsoft SQL Server** (1 isolated DB per service) | **Azure SQL Database** (1 DB per service) | ACID transactions, locking / optimistic concurrency (`rowversion`), outbox & idempotency tables | 
| **Caching & Rate Limiting** | **Redis** | **Azure Cache for Redis** | Distributed rate limiting at the edge and read-path caching with TTL/invalidation | 
| **Resilience** | `Microsoft.Extensions.Http.Resilience` (Polly v8) | Same (.NET native) | Timeouts, retry + jitter, circuit breakers | 
| **Message Broker** | Apache Kafka (`Confluent.Kafka`) | **Azure Service Bus** (or Event Hubs) | Async domain events, consumer groups/subscriptions, retries, Dead Letter Queues/Topics (DLQ/DLT) | 
| **Internal RPC** | gRPC (`Grpc.AspNetCore`) | gRPC over ACA internal ingress | Strongly typed synchronous internal queries/commands | 
| **Frontend** | React + TypeScript + TanStack Query | Azure Static Web Apps / Container Apps | Auth state, async order status updates (polling/SSE), degraded-mode UI | 
| **Observability** | OpenTelemetry + Serilog + Jaeger | **Azure Monitor / Application Insights** (OpenTelemetry) | Distributed tracing, dependency maps, structured logs with trace/correlation IDs, metrics | 
| **Containers & CI/CD** | Docker & Docker Compose | **Azure Container Registry (ACR)** + ACA + GitHub Actions | Local multi-service infrastructure and cloud deployment parity | 

## 4. Service Boundaries & Data Ownership

1. **Gateway / BFF (`gateway-bff`)**

   * Single entry point for frontend and external clients.

   * Enforces JWT / Entra ID token validation, **distributed rate limiting** (via Redis), and correlation IDs; aggregates views and handles non-critical service failures gracefully.

2. **User Service (`user-service`) — `SwiftCart_Users` (SQL Server)**

   * Owns user accounts, profiles/addresses, and JWT issuance/validation (with optional Microsoft Entra ID external claim mapping).

3. **Inventory Service (`inventory-service`) — `SwiftCart_Inventory` (SQL Server)**

   * Owns product catalog stock and stock reservations.

   * Prevents overselling via SQL Server transactions/concurrency control (`UPDLOCK` / `rowversion`), uses **Redis caching** for catalog/stock reads (with cache invalidation on stock changes), and supports compensating stock releases.

4. **Order Service (`order-service`) — `SwiftCart_Orders` (SQL Server)**

   * Owns order states (`PENDING` -> `INVENTORY_RESERVED` -> `PAID` -> `CONFIRMED` / `CANCELLED` / `FAILED`).

   * Enforces idempotent `POST /api/orders` and writes domain events via the **Transactional Outbox** (`Orders` + `OutboxMessages` in one SQL Server transaction), including batch/row-lock safety and retry/poison-message handling on the relay worker.

5. **Payment Service (`payment-service`) — `SwiftCart_Payments` (SQL Server)**

   * Processes charges idempotently per order/idempotency key.

   * Loads sensitive gateway secrets via **Azure Key Vault / Managed Identity** abstraction and supports configurable latency/failure simulation to test retries, circuit breakers, and Saga compensation.

6. **Notification Service (`notification-service`) — `SwiftCart_Notifications` (SQL Server)**

   * Consumes events idempotently (deduplicating by `EventId` in SQL Server), routes unrecoverable bad messages to a **Dead Letter Topic/Queue (DLT/DLQ)**, and records/dispatches notifications.

## 5. Targeted Production & Azure Patterns (Where & How They Are Practiced)

Rather than applying every advanced pattern to all six services, we implement each one in a focused place so you see how it works in practice without unnecessary complexity or cloud cost:

* **Distributed Rate Limiting:** Enforced at `gateway-bff` using Redis (per client/user/IP) to protect auth, catalog, and checkout endpoints from bursts.

* **Read Caching & Invalidation:** Implemented in `inventory-service` with Redis for catalog/product lookups, invalidated/updated when stock changes so you can observe cache-aside TTLs and stale-read trade-offs.

* **Outbox Concurrency & Poison-Message Guard:** Implemented on `order-service`'s outbox worker (safe batch claiming/locking, attempt count, and error/poison status) so a single malformed event does not stall the queue.

* **Event Versioning & Broker Abstraction:** Included as a `SchemaVersion` / `EventType` envelope behind an `IEventPublisher` interface—running locally against **Kafka** while supporting an **Azure Service Bus** adapter (highlighting Kafka partitioned logs vs. Service Bus sessions & native DLQs).

* **Azure Key Vault & Managed Identity:** Wired into `order-service` and `payment-service` configuration via `DefaultAzureCredential` (falling back seamlessly to local Docker secrets during local development).

* **Azure Application Insights & OpenTelemetry:** Configured via OpenTelemetry exporters so the exact same `ActivitySource` traces and structured Serilog logs export to **Jaeger** locally and **Azure Application Insights** when an `APPLICATIONINSIGHTS_CONNECTION_STRING` is supplied.

* **Health Checks, Graceful Shutdown, Containers & CI/CD:** Standard `/health/live` and `/health/ready` endpoints + `SIGTERM` graceful drain on services, an **Azure Container Apps (ACA)** deployment manifest/Bicep example, a focused **integration test** (against SQL Server/Kafka), and a minimal **GitHub Actions** workflow.

## 6. End-to-End Checkout Saga Flow

1. Client calls `POST /api/orders` with an `Idempotency-Key` through `gateway-bff` (subject to Redis rate limiting, JWT/Entra validation, and correlation ID propagation) to `order-service`.

2. `order-service` inserts the `PENDING` order and an `OrderCreated` outbox record inside **one SQL Server transaction**.

3. Outbox worker claims unpublished rows safely, publishes `OrderCreated` via `IEventPublisher` (Kafka locally / Azure Service Bus in cloud), and marks rows published (recording retries/failures on bad rows).

4. `inventory-service` consumes `OrderCreated`, reserves stock in `SwiftCart_Inventory`, invalidates/updates relevant Redis cache entries, and emits `InventoryReserved` or `InventoryReservationFailed`.

5. `payment-service` consumes `InventoryReserved`, executes an idempotent charge in `SwiftCart_Payments`, and emits `PaymentSucceeded` or `PaymentFailed`.

6. On `PaymentFailed` (or downstream failure), compensating events release reserved stock in `inventory-service` and transition the order to `FAILED` / `CANCELLED` in `order-service`.

7. Frontend reflects the final order status via polling or Server-Sent Events (SSE).

## 7. Step-by-Step Build Workflow

* **Step 0 (Completed):** Lock architecture, stack (.NET + SQL Server + Redis + Kafka + Azure cloud-native integrations), and design document with visual diagrams.

* **Step 1 (Next):** Solution structure, `docker-compose.yml` (SQL Server, Redis, Kafka, Jaeger), and shared versioned event/API contracts (`IEventPublisher` abstraction).

* **Step 2:** `user-service` & JWT/Entra-compatible auth + `gateway-bff` routing, Redis rate limiting, and correlation IDs.

* **Step 3:** `order-service` + SQL Server Transactional Outbox (with safe batch claiming & poison handling) + idempotency keys + Key Vault config provider.

* **Step 4:** `inventory-service` (with Redis catalog caching + invalidation & Saga stock reservation/compensation) & `payment-service` idempotent Saga consumer.

* **Step 5:** `notification-service` idempotent consumer + Dead Letter Topic/Queue (DLT/DLQ) handling.

* **Step 6:** Resilience policies (Polly v8 retries, circuit breakers, timeouts) + fault injection + health/shutdown checks.

* **Step 7:** OpenTelemetry + Application Insights/Jaeger tracing, structured Serilog logs, React + TypeScript UI, integration test, and Azure Container Apps / CI example.