# Summary: CQRS Documents by Greg Young

> A comprehensive reference guide to Greg Young's *CQRS Documents* (2010), covering the progression from a stereotypical N-tier CRUD architecture to Task-Based UIs, CQRS, Event Sourcing, and Event Storage.

**Source:** *CQRS Documents by Greg Young* (`https://cqrs.wordpress.com/wp-content/uploads/2010/11/cqrs_documents.pdf`)

---

## Table of Contents

1. [A Stereotypical Architecture](#1-a-stereotypical-architecture)
   - [Application Server & Client Interaction](#application-server--client-interaction)
   - [Analysis: Strengths & Weaknesses](#analysis-strengths--weaknesses)
2. [Task-Based User Interface](#2-task-based-user-interface)
   - [Commands & Capturing Intent](#commands--capturing-intent)
   - [Task-Based (Inductive) vs. Deductive UI](#task-based-inductive-vs-deductive-ui)
3. [Command and Query Responsibility Segregation (CQRS)](#3-command-and-query-responsibility-segregation-cqrs)
   - [Origins (CQS to CQRS)](#origins-cqs-to-cqrs)
   - [The Query Side & Thin Read Layer](#the-query-side--thin-read-layer)
   - [The Command Side](#the-command-side)
4. [Events as a Storage Mechanism](#4-events-as-a-storage-mechanism)
   - [What is a Domain Event?](#what-is-a-domain-event)
   - [Events as Storage & There Is No Delete](#events-as-storage--there-is-no-delete)
   - [Performance, Scalability & Rolling Snapshots](#performance-scalability--rolling-snapshots)
   - [Impedance Mismatch & Business Value](#impedance-mismatch--business-value)
5. [Building an Event Storage](#5-building-an-event-storage)
   - [Schema & Operations](#schema--operations)
   - [Rolling Snapshots Architecture](#rolling-snapshots-architecture)
   - [Event Storage as a Queue](#event-storage-as-a-queue)
6. [CQRS and Event Sourcing](#6-cqrs-and-event-sourcing)
   - [Symbiotic Relationship](#symbiotic-relationship)
   - [Cost Analysis](#cost-analysis)
   - [Integration](#integration)

---

## 1. A Stereotypical Architecture

Young starts by analyzing the default N-tier architecture used across most projects: a backing data store (usually an RDBMS storing current state), an Application Server containing a domain layer and Application Services facade, and a Remote Facade (SOAP, HTTP/XML, etc.).

### Application Server & Client Interaction
* **DTO Up/Down Lifecycle:** Clients request a Data Transfer Object (DTO) representing current state (e.g., `Customer #1234`), display it on screen for editing, and send the modified DTO back up on "Save."
* The server starts a transaction, maps the DTO back onto domain objects, validates changes, and relies on an ORM to diff and persist state changes.

### Analysis: Strengths & Weaknesses
* **Strengths:** Simple, generic, and easy to teach to junior developers. Strong tooling support (ORMs, automappers) removes plumbing code.
* **Weaknesses for DDD:**
  * **No Ubiquitous Language verbs:** The API only exposes CRUD verbs (`Create`, `Read`, `Update`, `Delete`).
  * **Worse than an Anemic Domain Model:** Domain objects become bags of getters and setters, and services just map DTOs—leaving real business workflows in user manuals or users' heads.
  * **Scaling bottleneck:** A single centralized RDBMS is difficult to scale horizontally (though many systems do not require extreme scaling).

---
[Back to Top](#table-of-contents)

## 2. Task-Based User Interface

In a DTO up/down system, **user intent is lost**. Knowing *that* a customer's address changed does not tell the system *whether* they fixed a typo or relocated.

### Commands & Capturing Intent
* Instead of sending an updated DTO back to the server, the client sends a **Command**—a simple, serializable message representing an operation and only the data required to perform it.
* **Imperative tense:** Commands tell the system to do something (e.g., `DeactivateInventoryItemCommand`, `CompleteSale`, `ApprovePurchaseOrder`), signaling that the domain is allowed to reject them.
* **Use-case aligned naming:** Prefer business-meaningful names (`RelocateCustomer`, `RegisterUser`) over generic CRUD names (`ChangeAddress`, `CreateUser`).

### Task-Based (Inductive) vs. Deductive UI
* **Deductive (CRUD) UI:** Presents a grid or edit form of raw fields and leaves users to deduce how to complete tasks (e.g., selecting "Deactivated" from a dropdown and remembering to fill a comment field).
* **Task-Based (Inductive) UI:** Guides users through explicit workflows (e.g., a "Deactivate" action link that opens a focused screen requesting the deactivation comment). This maps cleanly to building Commands and improves UX.

---
[Back to Top](#table-of-contents)

## 3. Command and Query Responsibility Segregation (CQRS)

### Origins (CQS to CQRS)
Derived from Bertrand Meyer's **Command-Query Separation (CQS)** principle: a method should either mutate state (return `void`) or return data without side effects, never both. **CQRS** lifts this principle to the architectural level by splitting services into two separate objects/paths:
* **Write / Command Side:** Handles mutations and transactional consistency (typically normalized near 3NF).
* **Read / Query Side:** Handles queries and DTO projection (can be denormalized near 1NF, eventually consistent, and scaled independently—often handling orders of magnitude more traffic).

### The Query Side & Thin Read Layer
* Projecting DTOs from domain objects causes friction: bloated repository read methods, exposed internal state via getters, ORM prefetch paths, confused aggregate boundaries, and hard-to-optimize queries due to impedance mismatch.
* In cases with **many clients**, building a shared **canonical model** (standardized read contract) can be preferable to bespoke DTOs for every screen.
* **Thin Read Layer:** Bypasses the domain model entirely and projects DTOs directly from the database (using ADO.NET, lightweight mappers, SQL, or stored procedures), eliminating impedance mismatch for reads.

### The Command Side
* Remains focused exclusively on processing behavioral Commands.
* Once reads move out, domain objects no longer need to expose internal state for DTO mapping, repositories usually only need `GetById`, and Aggregate boundaries can reflect pure transactional consistency.
* Separating the read and write data models allows each side to be optimized independently and synchronized via **events**.

---
[Back to Top](#table-of-contents)

## 4. Events as a Storage Mechanism

### What is a Domain Event?
* An event is a fact representing **something that has happened in the past**.
* **Past-tense verbs:** Events must always be named in the past tense as part of the Ubiquitous Language (e.g., `CustomerRelocated`, `CargoShipped`, `InventoryItemDeactivatedEvent`).
* **Explicit vs. implicit changes:** Rather than letting an ORM (Entity Framework, Hibernate) implicitly discover property diffs, Domain Events make business transitions explicit.
* Unlike Commands (which can be rejected), **Events cannot be rejected** because they already occurred.

### Events as Storage & There Is No Delete
* Instead of storing only the **current state** (structural view), **Event Sourcing** stores the sequence of **deltas/events** (transactional view, like an accounting ledger).
* Current state is derived by replaying events from the beginning (or from a snapshot).
* **There is no delete:** You cannot erase history. Deletions are modeled explicitly as **reversal transactions** (e.g., adding a `Removed2Socks` event after `Added2Socks`), creating an append-only, auditable log.

### Performance, Scalability & Rolling Snapshots
* **Horizontal Partitioning (Sharding):** Trivial because the **Aggregate ID** is the single partition key across the entire event store.
* **Saving & Loading:** Aggregates track their own uncommitted events (no ORM graph-diffing). Loading requires a single ordered query per Aggregate ID (no lazy loading proxies).
* **Rolling Snapshots:** A denormalized point-in-time serialization of an aggregate's state used as a heuristic to bound replay time when event streams grow very large.

### Impedance Mismatch & Business Value
* **Zero Write-Side Impedance Mismatch:** Events are domain concepts, eliminating the conceptual friction between OO domain models and relational tables on the write side.
* **Retroactive Business Intelligence:** Storing *how* state evolved rather than just *what* it is today lets teams answer future analytical questions retroactively by replaying historical events (e.g., analyzing how often users remove items from carts before later buying them).

---
[Back to Top](#table-of-contents)

## 5. Building an Event Storage

### Schema & Operations
A basic relational Event Store needs only two tables:
1. **`Events` Table:** `AggregateId` (Guid, indexed), `Data` (Blob/serialized event), `Version` (Int, sequential per aggregate).
2. **`Aggregates` Table:** `AggregateId` (Guid), `Type` (Varchar), `Version` (Int, used for optimistic concurrency checks).

Only two core operations are required:
* `GetEventsFor(AggregateId)` — `SELECT * FROM EVENTS WHERE AGGREGATEID = @id ORDER BY VERSION`
* `SaveChanges(AggregateId, OriginatingVersion, Events)` — Checks expected version inside a transaction, appends events with incremented versions, and updates the aggregate version.

### Rolling Snapshots Architecture
* Stored in a separate **`Snapshots` table** (`AggregateId`, `SerializedData`, `Version`) rather than inline in the event log to avoid optimistic concurrency collisions on busy aggregates.
* Created asynchronously by a background **Snapshotter** process. Using the Memento pattern or custom serialization helps insulate snapshots from domain refactoring.

### Event Storage as a Queue
* Publishing events to a message queue directly from the write transaction requires a costly **two-phase commit** (dual disk writes).
* Instead, add an auto-incrementing **`SequenceNumber`** (`Long`) column to the `Events` table. A separate **Publisher** process chases the event table asynchronously, forwarding new events to the queue while keeping the initial write to a single low-latency append.

---
[Back to Top](#table-of-contents)

## 6. CQRS and Event Sourcing

### Symbiotic Relationship
* **CQRS enables Event Sourcing:** Event sourcing cannot efficiently answer ad-hoc queries like *"find all users named Greg"*—with CQRS, the write domain only needs `GetById`.
* **Event Sourcing simplifies CQRS:** Instead of maintaining three models (write RDBMS, read RDBMS, and synchronization events), the write side *is* the event stream.

### Cost Analysis
* **Client:** Identical effort (receives DTOs, sends Commands).
* **Queries:** Equal or lower effort via the Thin Read Layer.
* **Domain & Persistence:** Often **less expensive overall** in complex domains because the write-side ORM impedance mismatch is removed, leaving only a smaller impedance mismatch between events and the relational read model.

### Integration
* In stereotypical architectures, integration is an afterthought (often resorting to the anti-pattern of integrating through the database) or requires custom hooks for every customer.
* With CQRS + Event Sourcing, the event stream provides a natural integration boundary for external systems and consumers.

[Back to Top](#table-of-contents)
