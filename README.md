# FixIt – Module 9: Logging Using Serilog

## Project Name

FixIt – Service Hub

## Use Case

Service API Audit and Error Logging

## Objective

Implement structured logging in an ASP.NET Core Web API using Serilog to monitor service retrieval operations, identify missing service records and capture unexpected application exceptions.

## Technologies Used

- C#
- .NET 8
- ASP.NET Core Web API
- Serilog
- Serilog.Sinks.Console
- Serilog.Sinks.File
- Swagger
- Git and GitHub

## Business Requirements

- Record successful service retrieval operations.
- Generate warning logs for missing service records.
- Capture unexpected exceptions using error logging.
- Display application logs in the console.
- Store persistent logs in daily rolling text files.
- Implement structured logging using named placeholders.
- Inject ILogger into the API controller.
- Return appropriate HTTP status codes.

## Concepts Implemented

- Structured Logging
- Dependency Injection
- ILogger Interface
- Serilog Configuration
- Console Logging
- File Logging
- Daily Rolling Log Files
- Information Logging
- Warning Logging
- Error Logging
- Exception Handling
- REST API Development
- Swagger API Testing

## Project Structure

- Controllers/
  - ServicesController.cs
- Models/
  - Service.cs
- Properties/
  - launchSettings.json
- logs/ (generated at runtime)
- Program.cs
- appsettings.json
- appsettings.Development.json
- FixIt.Module9.csproj
- README.md
- .gitignore

## API Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | /api/services | Retrieve all services |
| GET | /api/services/1 | Retrieve an existing service |
| GET | /api/services/999 | Demonstrate missing service warning |
| GET | /api/services/-1 | Demonstrate exception logging |
| GET | /api/services/available | Retrieve available services |

## Logging Configuration

Serilog is configured to record application events in both the console and daily rolling log files.

Log file location: `logs/fixit-api-.txt`

Minimum logging level: Information

Rolling interval: Day

Retained file count limit: 30

## Test Scenarios

| Test Scenario | HTTP Status | Log Level |
|---|---|---|
| Retrieve all services | 200 OK | Information |
| Retrieve existing service | 200 OK | Information |
| Retrieve nonexistent service | 404 Not Found | Warning |
| Simulated server exception | 500 Internal Server Error | Error |
| Retrieve available services | 200 OK | Information |

## Execution Steps

1. Install the .NET 8 SDK.
2. Clone the GitHub repository.
3. Open the project directory.
4. Execute `dotnet restore`.
5. Execute `dotnet build`.
6. Execute `dotnet run --urls "http://localhost:5090"`.
7. Open `http://localhost:5090/swagger`.
8. Test the API endpoints.
9. Verify console logs.
10. Verify the generated daily log file.

## Advantages

- Improves application monitoring.
- Simplifies debugging and troubleshooting.
- Records important application events.
- Supports persistent diagnostic records.
- Helps identify missing records and unexpected errors.
- Improves backend application maintainability.

## Implementation Notes

This module uses in-memory service data for independent execution without a database. The simulated exception endpoint is included for educational testing only and should not be used in a production application.

Runtime log files are excluded from Git to avoid publishing potentially sensitive application information.

## Conclusion

This module demonstrates structured application logging using Serilog in the FixIt Service Hub backend. It implements information, warning and error logging with console output and persistent daily log files.
