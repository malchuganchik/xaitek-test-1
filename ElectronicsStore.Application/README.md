# Electronics Store Application

## Overview
The Electronics Store Application is a layered architecture project designed to manage an electronics store's catalog, product categories, pricing, and inventory across multiple branches. The application is structured into four main projects: API, Application, Domain, and Infrastructure.

## Project Structure
- **ElectronicsStore.API**: Contains the web API controllers that handle HTTP requests and responses.
- **ElectronicsStore.Application**: Contains the service layer that implements business logic and data transfer objects (DTOs).
- **ElectronicsStore.Domain**: Contains the core entities and interfaces that define the business model and data access contracts.
- **ElectronicsStore.Infrastructure**: Contains the data access layer, including the Entity Framework DbContext and repository implementations.

## Features
- **Recursive Catalog**: Supports hierarchical categories for products, allowing for a structured catalog.
- **Product Management**: CRUD operations for managing products, including linking products to categories.
- **Category Management**: Create, update, and retrieve product categories.
- **Price List Management**: Maintain pricing information with effective dates.
- **Inventory Management**: Track stock levels across different branches.
- **Pagination**: Efficiently retrieve catalog items with pagination support.

## Getting Started
1. Clone the repository.
2. Restore the NuGet packages for each project.
3. Update the connection string in the `ElectronicsStore.Infrastructure` project to point to your database.
4. Run the migrations to set up the database schema.
5. Start the API project to access the application.

## Technologies Used
- ASP.NET Core
- Entity Framework Core
- Dependency Injection
- RESTful API Design

## Contributing
Contributions are welcome! Please submit a pull request or open an issue for any enhancements or bug fixes.

## License
This project is licensed under the MIT License. See the LICENSE file for more details.