# FileProcessor.Api

A simple ASP.NET Core 8 Web API that accepts CSV file uploads, processes the data, calculates an average value, and tracks processed files in memory.

## Features

- Upload CSV files through a REST API
- Calculate the average of numeric values in the last column
- Track processed files in memory
- Retrieve processing history through a reporting endpoint
- API Key authentication using custom middleware
- Global exception handling
- Swagger/OpenAPI support
- Unit tests using xUnit
- Docker support

## Technologies

- .NET 8
- ASP.NET Core Web API
- xUnit
- Moq
- Swagger (Swashbuckle)

## Project Structure

```
FileProcessorStarter
│
├── src
│   └── FileProcessor.Api
│
├── tests
│   └── FileProcessor.Api.Tests
│
├── FileProcessor.sln
├── README.md
└── Dockerfile
```

## Getting Started

### Prerequisites

- .NET 8 SDK

### Restore packages

```bash
dotnet restore
```

### Run the application

```bash
dotnet run --project src/FileProcessor.Api
```

The API will be available at:

```
https://localhost:<port>/swagger
```

## Authentication

All requests require the following header:

```
X-API-KEY: super-secret-api-key
```

The API key can be configured in `appsettings.json`.

## API Endpoints

### Upload CSV

**POST** `/api/files/upload`

Uploads a CSV file, processes the numeric values in the last column, and returns the calculated average.

Example response:

```json
{
  "fileName": "sample.csv",
  "rowsProcessed": 4,
  "average": 85,
  "processedAt": "2026-07-31T12:00:00Z"
}
```

### Get Report

**GET** `/api/files/report`

Returns all processed files currently stored in memory.

## Running Unit Tests

```bash
dotnet test
```

## Docker

Build the Docker image:

```bash
docker build -t fileprocessor .
```

Run the container:

```bash
docker run -p 8080:8080 fileprocessor
```

> Note: The Dockerfile is included for containerization. Docker was not available in my local development environment for validation.

## Design Decisions

- The application uses a service layer to separate business logic from controllers.
- API key validation is implemented as custom middleware to keep authentication concerns separate from controller logic.
- Processed file information is stored in memory for simplicity and to meet the assessment requirements.
- Global exception handling provides consistent error responses.
- Unit tests focus on the CSV processing service, where the primary business logic resides.

## Future Improvements

- Persist processed file history in a database.
- Add integration tests.
- Support additional file formats such as JSON.
- Implement configurable API key storage using environment variables or a secrets manager.
