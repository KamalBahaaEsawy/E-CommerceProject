E-Commerce Web API 
A robust, scalable, and highly decoupled E-Commerce Backend built with ASP.NET Core following Clean Architecture principles. This project showcases advanced implementation of design patterns and performance optimization techniques.

 Features & Technical Implementation
Architecture
Clean Architecture: Separated into Core, Repository (Infrastructure), and API layers to ensure maintainability and testability.

Generic Repository & Unit of Work: Implemented to centralize data access logic and manage transactions effectively.

Specifications Pattern: Decoupled query logic from the repository, allowing for dynamic and complex data filtering/sorting.

Security & Identity
ASP.NET Core Identity: Managed user authentication and role-based authorization.

JWT Authentication: Secure token-based access with custom middleware.

 Performance & Caching
Redis Caching: Utilized Redis for high-performance Basket management and distributed caching of frequently accessed data.

EF Core Optimization: Optimized SQL queries using Fluent API configurations and efficient tracking strategies.

🛠 Tools & Integration
AutoMapper: Used for seamless object-to-object mapping between Entities and DTOs.

Global Error Handling: Implemented a unified Result Wrapper for consistent API responses and standardized error handling.
