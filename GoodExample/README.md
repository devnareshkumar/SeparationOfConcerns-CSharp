# Good Example - Proper Separation of Concerns

This folder demonstrates **correct** application of the Separation of Concerns principle.

## Benefits Demonstrated

✅ **Clear Responsibilities**: Each class has one clear purpose  
✅ **Loose Coupling**: Changes in one layer don't affect others  
✅ **Easy to Test**: Components can be tested in isolation  
✅ **Easy to Maintain**: Finding and fixing issues is straightforward  
✅ **Reusable**: Business logic can be reused across different contexts  

## Architecture Layers

### 1. Presentation Layer (Controllers)
- Handles HTTP requests/routing
- Delegates to business logic
- Returns responses
- **No business logic or data access**

### 2. Business Logic Layer (Services)
- Contains all business rules
- Coordinates between different components
- **No data access or UI concerns**

### 3. Data Access Layer (Repositories)
- Handles database operations
- Implements data persistence
- **No business logic**

### 4. Validation Layer (Validators)
- Validates input data
- Enforces data rules
- **Separate from business logic**

### 5. Infrastructure Layer
- Cross-cutting concerns (logging, email, etc.)
- Reusable utilities
- **No business logic**

## How It Works

```
User Request → Controller → Service → Repository → Database
                    ↓          ↓
                Validator   EmailService
```

Each layer only knows about its immediate dependencies and communicates through interfaces.

## Run This Example

```bash
cd SoC.GoodExample
dotnet run
```

Notice how easy it is to:
- Test each component separately
- Change one feature without touching others
- Understand what each class does
- Reuse logic in different contexts
