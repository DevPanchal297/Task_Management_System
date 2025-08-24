# Task Management System

A simple console-based Task Management System built with C# and .NET 8. This project demonstrates core software engineering concepts such as the Repository Pattern, asynchronous programming with async/await, and custom exception handling.

## Features

- **Add Task**: Create a new task with a unique ID, title, and due date.
- **View Pending Tasks**: List all tasks that are not yet completed.
- **View Completed Tasks**: List all tasks that have been marked as completed.
- **Mark Task as Complete**: Mark a specific task as completed by its ID.
- **Input Validation**: Ensures valid task IDs, unique IDs, valid titles, and future due dates.
- **Custom Exceptions**: Handles duplicate task IDs and task-not-found scenarios gracefully.

## Concepts Used

- **Repository Pattern**: Abstracts data access logic using a generic repository interface and implementation.
- **Asynchronous Programming**: Uses async/await for non-blocking operations.
- **Custom Exceptions**: Defines and uses custom exception classes for domain-specific error handling.
- **LINQ**: Utilizes LINQ for filtering and querying task lists.
- **C# 12 / .NET 8**: Leverages modern C# features and targets the latest .NET runtime.

## Getting Started

1. **Clone the repository**
2. **Build the project** using Visual Studio or `dotnet build`.
3. **Run the application** with `dotnet run` or from your IDE.
4. **Follow the on-screen menu** to add, view, and manage tasks.

## Example Usage

```
=== Task Manager ===
1. Add Task
2. View Pending Tasks
3. View Completed Tasks
4. Mark Task as Complete
5. Exit
```

## Project Structure

- `Models/TaskItem.cs`: Defines the TaskItem entity.
- `Core/Repository.cs`: Implements the generic repository.
- `Core/CustomExceptions.cs`: Contains custom exception classes.
- `Services/TaskService.cs`: Business logic for managing tasks.
- `Program.cs`: Entry point and user interface.

## License

This project is licensed under the MIT License.
