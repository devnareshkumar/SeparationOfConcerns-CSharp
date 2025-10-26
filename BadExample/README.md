# Bad Example - Violating Separation of Concerns

This folder contains code that **violates** the Separation of Concerns principle.

## Problems Demonstrated

❌ **Mixed Responsibilities**: Single classes handling multiple concerns  
❌ **Tight Coupling**: Business logic mixed with data access and UI logic  
❌ **Hard to Test**: Cannot test components in isolation  
❌ **Difficult to Maintain**: Changes in one area affect multiple unrelated areas  
❌ **Poor Reusability**: Logic cannot be reused easily  

## What's Wrong?

### OrderController.cs
- Validates input
- Processes business logic
- Accesses database directly
- Sends emails
- Handles all concerns in one place

### UserManager.cs
- Mixes validation with data access
- Contains UI messages
- Handles email sending
- Everything in one monolithic class

### ProductService.cs
- UI formatting mixed with business logic
- Direct database access
- Business rules scattered throughout

## Run This Example

```bash
cd SoC.BadExample
dotnet run
```

Watch how difficult it is to:
- Test individual components
- Change one feature without affecting others
- Understand what each class is responsible for
