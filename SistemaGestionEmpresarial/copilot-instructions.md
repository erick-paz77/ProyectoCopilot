# Project Conventions and Policies - [AdventureWorks2014]

1. Naming Conventions
• C#:
  • PascalCase for classes, methods, and properties.
  • camelCase for variables and parameters.
  • Prefix _ for private fields if 'this' is not used.
• SQL:
  • Tables in plural (Users, Orders).
  • Columns in singular (UserId, OrderDate).
  • Prefixes: sp_ for stored procedures, fn_ for functions.

2. File Structure
• Modular structure by domain (UserManagement, Inventory, etc.).
• Separate layers: Controllers, Services, Repositories, Models, DTOs.
• Use Partial Classes if a class grows too large.
• Files should be less than 300 lines, methods less than 50 lines.

3. Comments and Documentation
• XML comments in public classes and methods.
• Inline comments only if logic is not evident.
• Use tools like Swagger for APIs.

4. Error Handling
• Use try-catch in critical points (data access, external services).
• Use ILogger to log errors.
• Do not catch generic exceptions without rethrowing or handling them.
• Show user-friendly messages, without technical details.

5. Development Best Practices
• Avoid logic in controllers, delegate to services.
• Write unit tests with xUnit or NUnit.
• Refactor duplicated code.
• Keep dependencies up to date.
