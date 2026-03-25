# ToDo Web App (C# / ASP.NET MVC)

A simple web-based ToDo application built with ASP.NET Core MVC.

This project demonstrates:
- MVC architecture
- CRUD operations
- Data persistence (JSON)
- Task lifecycle tracking (created, edited, completed)

## Features
- Add, edit, complete, and delete tasks
- Prevent editing completed tasks
- Track timestamps:
  - Created
  - Last edited
  - Completed
- Data saved locally in JSON

## Technologies
- C#
- ASP.NET Core MVC
- Razor Views
- Bootstrap
- System.Text.Json

## Project structure
- `Controllers/ToDoController.cs` - application logic and task actions
- `Models/TaskItem.cs` - task model
- `Views/ToDo/Index.cshtml` - main user interface

## How to run
1. Open the project in Visual Studio
2. Run the application
3. The app starts in the browser

## Notes
This project stores tasks in a local JSON file for simplicity.