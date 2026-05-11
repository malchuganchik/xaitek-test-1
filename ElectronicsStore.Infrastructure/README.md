# ElectronicsStore Infrastructure Layer

This project is part of the ElectronicsStore application, which is structured in a layered architecture. The Infrastructure layer is responsible for data access and interactions with the database.

## Overview

The Infrastructure layer includes:

- **Data**: Contains the `ElectronicsStoreDbContext` class for Entity Framework, which manages the database connection and entity sets.
- **Repositories**: Implements repository patterns for accessing data related to catalogs, products, categories, and inventory.

## Structure

- **Data**
  - `ElectronicsStoreDbContext.cs`: Defines the database context and DbSet properties for the application's entities.
  - **Migrations**: Contains migration files for managing database schema changes.
  
- **Repositories**
  - `CatalogRepository.cs`: Implements `ICatalogRepository` for catalog data access.
  - `ProductRepository.cs`: Implements `IProductRepository` for product data access.
  - `CategoryRepository.cs`: Implements `ICategoryRepository` for category data access.
  - `InventoryRepository.cs`: Implements `IInventoryRepository` for inventory data access.

## Usage

This layer is utilized by the Application layer to perform CRUD operations and manage data persistence. It abstracts the data access logic, allowing for easier testing and maintenance.

## Dependencies

Ensure that the necessary Entity Framework packages are installed to facilitate database operations.