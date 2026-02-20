# Fury: Load Testing Framework

## [Перейти в русское Readme](README.RU.md)

## Overview

**Fury** is a load testing framework that evaluates system performance in terms 
of **operations per second (OPS)** rather than requests per second (RPS).

**Key advantages:**
- Analyzes system behavior from the user’s perspective.
- Measures end‑to‑end business actions (rather than technical requests).
- Offers flexibility in choosing the level of abstraction for operations.

**Target audience:** backend developers, SDETs, SREs, AQA engineers.

## Key Concept: operations instead of requests

The traditional RPS approach fails to reflect real user activity. 
For example, “placing an order” may involve **10 requests**, but for the user it is **a single operation**.

Fury is built around the core abstraction of an **operation**, 
with all measurements centered on it.

Operations can be represented at different levels:

**Low level (transport):**
- HTTP request.
- gRPC call.
- AMQP message.
- SQL query.
- UDP packet.
- File system operations.

**High level (business logic):**
- Report generation.
- Page loading.
- File upload/download.
- User authentication.
- Order placement.

**Advantage:** flexibility in selecting the abstraction level for measurements tailored to specific scenarios.  
**Disadvantage:** higher entry barrier (requires careful implementation of operations).

## Main Features

**Phased Load Profile:**
- **WarmUp** — preparing the system for load testing (warming up caches, initializing pools).
- **RampUp** — linearly increasing the load.
- **Flat** — maintaining a specified load level for a defined period.
- **RampDown** — linearly decreasing the load.

**Detailed Statistics:**
- Collects statistics for each phase.
- Real‑time statistics collection.
- OPS (current / average value per phase / for the entire test).
- Success rate / errors / timeouts / cancellations (%).
- Latencies: average, P50, P95, P99, P999.

## Examples

See the demo projects in the repository.

## License

MIT License. See the LICENSE file for details.
