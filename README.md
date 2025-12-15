# RabbitMQ Messaging Patterns Demo (.NET)

This project demonstrates how to use **RabbitMQ** with **.NET** by implementing a **Producer** and **two Consumers** using different routing strategies:

- Pub/Sub Pattern
- Direct Exchange
- Topic Exchange
- Headers Exchange

The goal of this project is to provide a **simple and practical example** of message-based communication using RabbitMQ.

---

## 📌 Project Overview

The solution contains:

- **Producer App**
  - Publishes messages to different exchanges.
- **Consumer One**
  - Listens to specific queues based on routing rules.
- **Consumer Two**
  - Listens to different queues with different routing criteria.

Each exchange type demonstrates a different message routing mechanism.

---

## 🔄 Exchange Types Used

### 1️⃣ Direct Exchange
Routes messages based on an **exact match** between:
- `RoutingKey` (Producer)
- `BindingKey` (Queue)

**Use case:**  
Send messages to a specific consumer.

---

### 2️⃣ Topic Exchange
Routes messages using **pattern matching** with:
- `*` (one word)
- `#` (zero or more words)

**Example Routing Keys:
*order.created
order.updated
user.created*

**Use case:**  
Flexible routing for event-based systems.

---

### 3️⃣ Headers Exchange
Routes messages based on **message headers** instead of routing keys.

**Example Headers:**
```json
{
  "type": "log",
  "level": "error"
}
```
**Use case:**  
Routing messages based on metadata.

### 4️⃣ Fanout Exchange (Pub/Sub)
Broadcasts messages to all bound queues.
- No routing keys are required
- Every consumer receives a copy of the message
**Use case:**  
Publish/Subscribe scenarios such as notifications and logging.




