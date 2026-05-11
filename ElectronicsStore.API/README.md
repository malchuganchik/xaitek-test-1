# Electronics Store API Documentation

## Overview
The Electronics Store API provides a comprehensive interface for managing an electronics store's catalog, product categories, inventory, and pricing. This API is designed to support a recursive catalog structure, allowing for nested categories and efficient product management.

## Features
- **Catalog Management**: Retrieve and manage product catalogs with support for pagination.
- **Product Management**: Perform CRUD operations on products, including linking products to categories.
- **Category Management**: Create, update, and retrieve product categories, supporting hierarchical relationships.
- **Inventory Management**: Manage inventory levels across multiple branches, including stock checks and updates.
- **Price List Management**: Handle pricing information with effective dates for products.

## Project Structure
The project is organized into four main layers:
1. **API Layer**: Contains controllers that handle HTTP requests and responses.
2. **Application Layer**: Contains services that implement business logic and interact with the domain layer.
3. **Domain Layer**: Contains entities and interfaces that define the core business models and data access contracts.
4. **Infrastructure Layer**: Contains data access implementations and database context.

## Getting Started
To run the Electronics Store API, follow these steps:
1. Clone the repository.
2. Navigate to the `ElectronicsStore.API` directory.
3. Restore the NuGet packages.
4. Run the application using your preferred method (e.g., through a command line or IDE).

## API Endpoints
- **Catalog**: `/api/catalog`
- **Products**: `/api/products`
- **Categories**: `/api/categories`
- **Inventory**: `/api/inventory`

## Contributing
Contributions are welcome! Please submit a pull request or open an issue for any enhancements or bug fixes.

## License
This project is licensed under the MIT License. See the LICENSE file for more details.