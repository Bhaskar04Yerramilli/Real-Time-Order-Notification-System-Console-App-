# Real-Time Order Notification System

## Project Overview
A console-based Order Processing System built in C# that demonstrates
event-driven programming using delegates, multicast delegates, and 
the publisher-subscriber pattern.

---

## Tech Stack
- Language: C#
- Framework: .NET 6.0+
- Type: Console Application
- IDE: Visual Studio 2026

---

## Project Structure

Real-Time Order Notification System (Console App)
├── Services/
│   ├── EmailService.cs       → Sends email notification
│   ├── SMSService.cs         → Sends SMS notification
│   └── LoggerService.cs      → Logs order details
├── Order.cs                  → Order model class
├── OrderProcessor.cs         → Publisher (delegate + event)
└── Program.cs                → Entry point, wires everything

---

## Key Concepts Used

### 1. Delegate
Defines the method signature that all subscribers must follow.
public delegate void OrderPlacedHandler(Order order);

### 2. Multicast Delegate
Multiple methods attached to a single delegate using += operator.
processor.OnOrderPlaced += emailService.SendEmail;
processor.OnOrderPlaced += smsService.SendSMS;
processor.OnOrderPlaced += loggerService.LogOrder;

### 3. Event
Restricts delegate access — only the publisher can fire it.
public event OrderPlacedHandler OnOrderPlaced;

### 4. Null-Safe Invocation (Bonus)
Prevents crash if no subscribers are attached.
OnOrderPlaced?.Invoke(order);

### 5. Unsubscribe (Bonus)
Dynamically remove a subscriber using -= operator.
processor.OnOrderPlaced -= smsService.SendSMS;

---

## Sample Output

Order Placed: 101
Email sent to customer: Alice for Order #101
SMS sent to customer: Alice for Order #101
Order logged successfully: #101 | Customer: Alice | Amount: $249.99

--- SMS service unsubscribed ---
Order Placed: 102
Email sent to customer: Bob for Order #102
Order logged successfully: #102 | Customer: Bob | Amount: $89.5

---

## Class Diagram

OrderProcessor (Publisher)
    │
    ├── delegate OrderPlacedHandler
    ├── event OnOrderPlaced
    └── PlaceOrder(Order order)
            │
            ▼ fires event
    ┌─────────────────────────────────┐
    │               │                 │
EmailService    SMSService      LoggerService
SendEmail()     SendSMS()       LogOrder()
(Subscriber)    (Subscriber)    (Subscriber)

---

## Learning Objectives Covered

| Concept                   | Status      |
|---------------------------|-------------|
| Delegate Implementation   | Done        |
| Multicast Delegate        | Done        |
| Event Implementation      | Done        |
| Publisher-Subscriber Model| Done        |
| Loose Coupling            | Done        |
| Unsubscribe Functionality | Done (Bonus)|
| Null-Safe Invocation      | Done (Bonus)|

---

## Self Evaluation

| Criteria                      | Marks    |
|-------------------------------|----------|
| Delegate Implementation       | 15/15    |
| Multicast Delegate Usage      | 15/15    |
| Event Implementation          | 20/20    |
| Subscriber Model              | 20/20    |
| Code Structure & Readability  | 10/10    |
| Real-world Mapping            | 10/10    |
| Output Correctness            | 10/10    |
| Total                         | 100/100  |

---

