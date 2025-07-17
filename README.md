# Bank Account Event Sourcing API

A simple C# API demonstrating event sourcing with a bank account domain. Built with .NET 9, Marten, and PostgreSQL.

## Functional Programming Approach

The code follows functional programming principles using LaYumba library:

- **Immutable data structures** - All models use C# `record` types with `init`-only properties and `ImmutableList` collections
- **Pure functions** - Validation and business logic are side-effect free, deterministic functions
- **Monad stacking** - Combines `Task<Validation<T>>` for elegant async operations with built-in validation
- **LINQ comprehensions** - Chain operations expressively (e.g., validate → execute → handle errors)
- **Function composition over DI** - Static methods and composed functions instead of dependency injection
- **Railway-oriented programming** - Operations flow through success/failure tracks with proper error handling

This approach results in concise, robust code where async operations and validation are seamlessly integrated, making the happy path clear while ensuring all error cases are handled.

## Prerequisites

### Install .NET 9 SDK

**Windows/Mac/Linux:**
Visit https://dotnet.microsoft.com/download/dotnet/9.0 and download the installer for your OS.

### PostgreSQL Database

You need a PostgreSQL database. Either:
- Install PostgreSQL locally: https://www.postgresql.org/download/
- Or use Neon (free cloud PostgreSQL): https://neon.tech

## Setup

### 1. Configure Database

Edit `appsettings.json` with your PostgreSQL connection details:

```json
{
  "PostgreSQL": {
    "Host": "localhost",      // or your Neon host
    "Port": "5432",
    "Database": "bankaccount",
    "Username": "postgres",
    "Password": "yourpassword"
  }
}
```

### 2. Run

```bash
dotnet run
```

The API will start at `http://localhost:5000`
