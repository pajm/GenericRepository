## Generic Repository

A simple .NET Core application demonstrating repository pattern with Entity Framework Core.

### Technologies Used
- .NET 10.0
- C# 10
- Entity Framework Core
- Repository Pattern

### Project Structure
```
GenericRepository.slnx
├── GenericRepository.App  # Console Application
│   └── Program.cs          # Entry point
├── GenericRepository.Core  # Library
│   ├── Interfaces/        # Repository interfaces
│   ├── Models/            # Entities
│   │   ├── Customer.cs
│   │   └── Product.cs
│   └── Repositories/      # Implementations
```

### Key Features
- Basic CRUD operations
- Dependency injection
- Asynchronous data access
- Entity Framework Core 8

### Getting Started
1. Open in VS 2022 or Rider
2. Restore NuGet packages
3. Build the solution (`dotnet build`)
4. Run the application (`dotnet run`)

### Usage
- Instantiate repository: `var repo = new InMemoryRepository()`
- Get all customers: `await repo.GetCustomersAsync()`
- Add new product: `await repo.AddProductAsync(new Product { Name = "Test" })`

### Contribution
Fork and submit PRs for improvements!

### License
MIT License