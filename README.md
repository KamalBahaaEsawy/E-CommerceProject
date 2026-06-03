E-Commerce System Backend (.NET 8)
A scalable and secure E-Commerce backend built using Onion Architecture and following clean code principles. The system completely separates the Business Logic from the Data Access Layer to ensure high maintainability, decoupling, and testability.

Architecture Overview
The project is structured around the Onion Architecture pattern, divided into distinct layers:

Core Layer: Contains the Domain Entities, Business Services, and Interfaces (Repository, Unit of Work, Specifications). It is completely independent of external infrastructures.

Infrastructure Layer: Holds the implementation details, split into Persistence (EF Core DbContext, Generic Repository, Unit of Work) and Presentation (Web API Controllers).

Shared Layer: Contains shared Data Transfer Objects (DTOs) and mapping profiles.

Key Features & Design Patterns
Domain-Driven Core: Complete separation of Business Logic from the Data Access Layer.

Data Access Patterns: Implemented Generic Repository and Unit of Work patterns to manage database transactions atomically.

Advanced Querying: Utilized the Specification Pattern to encapsulate complex filtering, sorting, and pagination logic, keeping repositories clean and reusable.

Dual-Layer Caching: Distributed Cache (Redis) for the Basket Module to handle real-time data, and In-Memory Caching for static lookups (Brands and Categories) to reduce database hits.

Order Management Module: Comprehensive business logic covering product booking, shipping cost calculation, and flexible Order Status workflows.

Graceful Error Handling: Implemented the Result Pattern with custom Middlewares instead of heavy throw exceptions to ensure clean, predictable API responses.

Robust Security: Built-in authentication and authorization using ASP.NET Core Identity and protected endpoints via JWT.

Payment Gateway: Seamless integration with Stripe API to handle and secure checkout workflows.

Tech Stack
Framework: .NET 8 Web API

Database: SQL Server / Entity Framework Core

Caching: Redis & In-Memory Cache

Security: ASP.NET Core Identity & JWT Authentication

Payment: Stripe API

Mapping: AutoMapper / Mapster

Installation & Run
Clone the repository to your local machine.

Update the connection string in appsettings.json for your SQL Server and Redis instance.

Run migrations and update the database using the package manager console or CLI.

Run the Presentation.API project.

Open your browser and navigate to the swagger endpoint to explore the APIs.

API Testing (Postman)
Import the JSON collection file located in the root folder into your Postman app.

The collection includes pre-defined environments for testing Identity, Basket, Orders, and Payments.
