# Electronics Store Project

Welcome to the Electronics Store project! This project is designed to manage an electronics store with features such as a recursive catalog, product categories, a price list with effective dates, pagination in the catalog, and inventory management linked to branches. The project is structured in a layered architecture with four main projects.

## Project Structure

The project consists of the following main components:

1. **ElectronicsStore.API**: This project contains the API controllers that handle HTTP requests and responses. It serves as the entry point for client applications to interact with the store's functionalities.

2. **ElectronicsStore.Application**: This project contains the application services that implement the business logic. It includes services for managing catalogs, products, categories, and inventory.

3. **ElectronicsStore.Domain**: This project defines the core domain entities and interfaces. It includes the models for catalogs, products, categories, price lists, inventories, and branches, as well as the repository interfaces for data access.

4. **ElectronicsStore.Infrastructure**: This project contains the data access layer, including the Entity Framework DbContext and repository implementations. It handles the interaction with the database and manages data persistence.

## Features

- **Recursive Catalog**: The catalog supports hierarchical categories, allowing for nested product categories.
- **Product Management**: CRUD operations for products, including linking products to categories.
- **Category Management**: Create, update, and retrieve product categories.
- **Inventory Management**: Manage stock levels across different branches, including checking and updating inventory.
- **Price List Management**: Maintain a list of prices with effective dates for products.
- **Pagination**: Efficiently retrieve products and categories with pagination support.

## Getting Started

To get started with the project, clone the repository and restore the dependencies. You can then run the API project to test the endpoints.

## Contributing

Contributions are welcome! Please feel free to submit issues or pull requests to improve the project.

## License

This project is licensed under the MIT License. See the LICENSE file for more details.