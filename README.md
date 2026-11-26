Overview

This project is part of my Programming 3A POE, built with ASP.NET Core MVC and Entity Framework Core. It includes controllers, models, services, and unit tests to demonstrate business logic and workflow validation.

Features

Client and Contract management with CRUD operations

Razor views with consistent styling

Workflow enforcement and validation

Unit tests for currency conversion, file validation, and contract workflows

Unit Testing

A separate test project (PROG7311Tests) was created using xUnit. Tests include:

Currency Calculation: Verifies USD to ZAR conversion math.

File Validation: Ensures only .pdf files are accepted and .exe files are rejected.

Workflow Logic: Confirms expired contracts cannot create service requests.

Evidence of passing tests is provided via screenshots from Test Explorer.

Notes on Development

I used AI assistance to generate comments in code for clarity and maintainability.

I also reused and adapted my layout view across multiple Razor views to maintain consistency and reduce duplication.

How to Run

Clone the repository.

Run dotnet restore to install dependencies.

Apply migrations with dotnet ef database update (baseline migration with --ignore-changes if schema already exists).

Run the application with dotnet run.

Execute tests with dotnet test.

Acknowledgements

AI tools were used to assist with comment creation and repeating layout view integration.

Entity Framework Core InMemory provider was used for unit testing.

This README provides context for the project, highlights the testing strategy, and acknowledges the use of AI in development.
