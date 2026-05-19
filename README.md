# TodoApp - WinForms (MVP + Clean Architecture)

This solution follows the WinForms MVP Clean Architecture template:
https://github.com/OussamaSpring/WinForms-MVP-Clean-Architecture.git

## Overview

- WinForms UI targeting `.NET Framework 4.8`
- MVP pattern with clear separation of concerns
- Feature-based organization for scalability

## Solution Structure

```plaintext
/MyApp.sln
 ├─ MyApp.Core
 ├─ MyApp.UseCases
 ├─ MyApp.Data
 └─ MyApp.Presentation
```

## Responsibilities (Short)

- `MyApp.Core`: entities, contracts, and enums
- `MyApp.UseCases`: application workflows, DTOs, and validation
- `MyApp.Data`: persistence implementations
- `MyApp.Presentation`: WinForms UI, views, and presenters

## MVP Flow

1. View raises UI events
2. Presenter orchestrates UI behavior
3. UseCases execute business logic
4. Data layer persists through Core contracts

## Screenshot

![Todo App](screenshots/TodoApp.png)
