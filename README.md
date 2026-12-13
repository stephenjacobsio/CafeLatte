# Coffee Shop Management API

## Overview

CafeLatte is a RESTful API service built in C# and using .NET 9 Minimal API for managing coffee shops, implementing object-oriented principles and SOLID design patterns. The service provides endpoints for creating, updating, deleting and retrieving coffee shops, with dynamic calculation of shop status based on operating hours.

## Key Engineering Decisions

### Architecture

The solution follows clean architecture principles, with clear separation of concerns:

- Domain layer containing core business logic and entities
- Application layer handling use cases and orchestration
- Infrastructure layer managing external concerns like persistence
- API layer exposing REST endpoints and handling HTTP concerns

### Object-Oriented Design

The domain model leverages inheritance and abstraction:

- Abstract `CoffeeShopBase` class encapsulates common properties (name, operating hours)
- Concrete `CoffeeShop` class inherits from base, adding specialized features
- Design allows for future expansion to different shop types without modifying existing code

### SOLID Implementation

- **Single Responsibility:** Each class has a focused purpose (e.g., validation, persistence)
- **Open/Closed:** Base class design enables extension without modification
- **Interface Segregation:** Granular interfaces for different repository operations
- **Dependency Inversion:** High-level modules depend on abstractions
- **Liskov Substitution:** Derived classes maintain base class contracts

### Documentation

- XML and Swagger Docs for enterprise-level documentation at the source code level
- Use of Swagger and Swagger UI for an interactive WebUI to test the API endpoints

## Running the Application

### Prerequisites

- .NET 9 SDK
- Entity Framework Core Tools
- SQLite (included in project)

### Setup and Execution

1. Install prerequisites:
   - Download and install the [.NET 9 SDK](https://dotnet.microsoft.com/)
   - Install Entity Framework Core Tools by running:
   ```bash
   dotnet tool install --global dotnet-ef
   ```
2. Extract and Navigate
   - Extract the provided ZIP file
   - Navigate to the solution folder in your terminal


3. Run the following commands:
   ```bash
   # Restore dependencies
   dotnet restore

   # Build the project
   dotnet build

   #Create initial migration with seed data JSON file
   dotnet ef migrations add InitialCreate --project CafeLatte.Infrastructure --startup-project CafeLatte.API

   # Apply migrations and initialize the database
   dotnet ef database update --project CafeLatte.Infrastructure --startup-project CafeLatte.API

   # Run the API
   dotnet run --project CafeLatte.API
   ```
4. Open your browser and navigate to `http://localhost:5297/swagger` to access the Swagger UI

The API will be available at `https://localhost:5297`

### Making API Requests

#### 1. Create a Coffee Shop

```bash
curl -X POST https://localhost:5297/api/v1/coffeeshops \
-H "Content-Type: application/json" \
-d '{
    "name": "Morning Brew",
    "address": "123 Sunshine Ln."
    "openingTime": "07:00",
    "closingTime": "17:00",
    "location": "Downtown",
    "rating": 4.5
}'
```

#### 2. Get All Coffee Shops

```bash
curl https://localhost:5297/api/v1/coffeeshops
```

#### 3. Get Coffee Shop by ID

```bash
curl https://localhost:5297/api/v1/coffeeshops/2e6dd7a5-e1f9-48ed-bb4e-7ea2910c72df
```

#### 4. Filter Coffee Shops by Status

```bash
curl https://localhost:5297/api/v1/coffeeshops?isOpen=true
```

#### 5. Filter by Minimum Rating

```bash
curl https://localhost:5297/api/v1/coffeeshops?minRating=4.0
```

## Testing

Run the test suite:

```bash
dotnet test
```

The test suite includes:

- Unit tests for domain logic and validation using xUnit
- Repository tests with in-memory database using xUnit
- Mocked external dependencies using Moq

## Proposed Next Steps for Production Readiness

### 1. Authentication & Authorization

- Implement JWT-based authentication
- API key validation for external consumers
- Rate limiting for public endpoints
- API versioning
- HTTPS redirection and SSL certificate termination

### 2. Enhanced Validation

- Business hours validation with timezone support
- Location format standardization
- Duplicate detection for shop names within a specified proximity

### 3. Performance Optimization

- Response caching with Redis to improve response time
- Database query optimization through indexing
- Bulk operations support for adding more than one coffee shop at a time

### 4. Monitoring & Logging

- Structured logging with Serilog or other logging framework compatible with .NET
- Health check endpoints to monitor the health of the application

### 5. Production Database and Containerization

- Use a production-ready database such as Microsoft SQL Server, PostgreSQL, or MySQL instead of SQLite
- Containerization using Docker for deployments to production environments (AKS, ECS, Fargate, etc.)

## Technical Background

With 11+ years of experience in the Microsoft technology stack, I've worked extensively across different generations of the .NET platform.

### Platform Expertise

- Deep understanding of .NET Framework (4.0 through 4.8)
- Migrated multiple enterprise applications from .NET Framework to .NET Core
- Extensive experience with .NET Standard library development for cross-platform compatibility
- Built and maintained microservices using ASP.NET Core since its 1.0 release
- Built scalable microservices based applications using .NET 8 with Minimal API (newer version of Web API with less boilerplate overhead)

### Core Competencies

- Architected large-scale distributed systems using domain-driven design
- Developed custom middleware components for ASP.NET Core pipelines
- Created and maintained reusable NuGet packages for internal framework components
- Extensive experience with ORM frameworks (Entity Framework 6, EF Core, Dapper)

### Development Practices

- Strong advocate for clean architecture and SOLID principles
- Implemented CI/CD pipelines using Azure DevOps and GitHub Actions
- Proficient in performance optimization and memory leak detection
- Experience with legacy system modernization and refactoring