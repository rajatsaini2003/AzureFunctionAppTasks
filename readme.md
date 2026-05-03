# FunctionAppTasksAndScenarios

An Azure Function App demonstrating various C# features and scenarios including HTTP triggers, timer triggers, and calculator functions.

## Project Structure

- **CalculatorFunction.cs** - Calculator function implementation
- **Task2.cs** through **Task7.cs** - Individual task implementations
- **User.cs** - User model/entity
- **AzureSettings.cs** - Azure configuration settings
- **Program.cs** - Application entry point and dependency injection setup
- **host.json** - Function app configuration
- **FunctionAppTasksAndScenarios.csproj** - Project file (.NET 10.0)

## Prerequisites

- .NET 10.0 SDK
- Azure Functions Core Tools
- Visual Studio Code or Visual Studio

## Getting Started

1. Clone the repository:
   ```bash
   git clone https://github.com/rajatsaini2003/AzureFunctionAppTasks.git
   ```

2. Navigate to the project directory:
   ```bash
   cd FunctionAppTasksAndScenarios
   ```

3. Restore dependencies:
   ```bash
   dotnet restore
   ```

4. Build the project:
   ```bash
   dotnet build
   ```

5. Run locally:
   ```bash
   func start
   ```

## Features

- Multiple Azure Function implementations
- Calculator functionality
- Task-based scenarios
- Azure integration with storage dependencies

## Configuration

Configuration settings are managed through:
- `AzureSettings.cs` - Azure-specific settings
- `host.json` - Function app configuration
- Service dependencies in `Properties/` folder



