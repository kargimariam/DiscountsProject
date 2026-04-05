# Discount & Coupon Management System 
**A Full-Stack .NET Solution with Clean Architecture & Background Services**

This project is a comprehensive platform for managing discount coupons, featuring a Three-Role System (Admin, Merchant, Customer), automated background tasks, and a decoupled API/MVC structure. 


---

## Architectural Highlights

To ensure the system is scalable and testable, I implemented the following:

*   **Clean Architecture:** Separated the solution into Domain, Application, Infrastructure, and Presentation layers to keep business logic independent of external frameworks.
*   **CQRS with MediatR:** Decoupled the "Read" and "Write" operations, making the Application layer cleaner and easier to maintain.
*   **Repository Pattern:** Abstracted data access to keep the handlers focused on business rules rather than database-specific logic.
*   **Worker Services:** Implemented Background Tasks for automated reservation cleanup and offer expiration management.

---

## Tech Stack & Features

### **Backend Core**
- **Framework:** .NET 8 / ASP.NET Core
- **ORM:** Entity Framework Core (Code First)
- **Database:** SQL Server
- **Security:** Identity Framework with Role-based Authorization (Admin, Merchant, Customer)

### **Key Technical Implementations**
- **Validation:** FluentValidation (Client-side & Server-side)
- **Mapping:** Mapster for high-performance DTO/ViewModel transformation.
- **Reliability:** Global Exception Handling Middleware & Health Checks.
- **Documentation:** Swagger UI with API Versioning.
- **Testing:** Unit Testing for the Application Layer.
- **Logging:** Structured logging with Serilog.

---

##  System Functionality

### 1. **Merchant Module**
- **Dashboard:** Real-time statistics for active vs. expired offers.
- **Offer Management:** Full CRUD for discounts (Original Price, Discount Price).
- **Control:** Offers remain "Pending" until Admin approval.
- **Sales Tracking:** Detailed logs of who purchased which coupon.

### 2. **Admin Module**
- **Moderation:** Review, Approve, or Reject pending offers with feedback.
- **Dynamic Settings:** Configure system-wide variables (Reservation duration, Merchant edit-windows).
- **User Management:** Full control over Merchant and Customer accounts.

### 3. **Customer Module**
- **Advanced Search:** Filter by category, price range.
- **Booking Logic:** Temporary 30-minute reservation system(handled by Background Worker). the time can be changed by the admin.
- **Purchase:** Simulation of balance-based coupon acquisition.

---

## Background Tasks (Worker Service)
The system runs two critical background processes:
1. **Reservation Watchdog:** Automatically releases "Expired" reservations back to the stock if not purchased within the time limit.
2. **Offer Expiration:** Automatically hides offers from the public feed once their end date is reached.

---

## Developer’s Note (Why I built it this way)
During development, my main focus was **Data Integrity**. 
- I used **CancellationTokens** in all async methods to ensure resources are freed if a user cancels a request.
- I implemented the **Repository Pattern** specifically to make the Application Layer unit-testable without needing a real database.
- I chose **Mapster** over AutoMapper for its superior performance and clean API.

---
