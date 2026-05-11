# Electronics Store Domain Layer

This project represents the domain layer of the Electronics Store application. It contains the core business logic and entities that define the structure of the application.

## Entities

- **Catalog**: Represents the catalog structure, including recursive relationships for categories.
- **Product**: Represents product details, including properties for price and category association.
- **Category**: Represents product categories, including properties for hierarchical relationships.
- **PriceList**: Represents pricing information with effective dates.
- **Inventory**: Represents stock levels linked to branches.
- **Branch**: Represents store branches with properties for branch details.

## Interfaces

- **ICatalogRepository**: Defines methods for accessing catalog data.
- **IProductRepository**: Defines methods for accessing product data.
- **ICategoryRepository**: Defines methods for accessing category data.
- **IInventoryRepository**: Defines methods for accessing inventory data.

This layer is crucial for maintaining the integrity and business rules of the application, ensuring that all operations related to the core entities are handled appropriately.