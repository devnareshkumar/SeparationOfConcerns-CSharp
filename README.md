# Separation of Concerns (SoC) in C#

This repository demonstrates the **Separation of Concerns** design principle through practical C# examples.

## What is Separation of Concerns?

Separation of Concerns (SoC) is a design principle that divides a program into distinct sections, where each section addresses a separate concern. This makes code more maintainable, testable, and scalable.

## Repository Structure

- **BadExample/**: Code that violates SoC by mixing multiple concerns in single classes
- **GoodExample/**: Refactored code that properly separates concerns into distinct layers

## Examples Included

1. **E-commerce Order Processing System**
   - Demonstrates separation of order validation, business logic, data access, and notifications

2. **User Management System**
   - Shows clean separation of authentication, validation, data persistence, and email services

3. **Inventory Management**
   - Illustrates layered architecture for product catalog management

## How to Run

### Prerequisites
- .NET 6.0 SDK or later
- Visual Studio 2022 or VS Code

### Running Bad Example
```bash
cd BadExample/SoC.BadExample
dotnet run
```

### Running Good Example
```bash
cd GoodExample/SoC.GoodExample
dotnet run
```

## Key Takeaways

✅ Separate UI logic from business logic  
✅ Keep data access in dedicated repositories  
✅ Extract validation into validators  
✅ Use services for business logic  
✅ Apply layered architecture  

## Related Articles

- [KISS Principle in C#](https://www.c-sharpcorner.com/article/keep-it-simple-stupid-kiss-write-less-achieve-more-in-c-sharp/)
- [DRY Principle in C#](https://www.c-sharpcorner.com/article/dont-repeat-yourself-dry-write-code-once-use-it-everywhere/)
- [SOLID Principles in C#](https://www.c-sharpcorner.com/article/solid-principles-in-c-sharp-building-software-that-lasts/)
- [YAGNI Principle](https://www.c-sharpcorner.com/article/the-yagni-principle-you-arent-gonna-need-it/)

## Author

Created for C# Corner article on Separation of Concerns principle.

## License

MIT License - Feel free to use this code for learning purposes.
