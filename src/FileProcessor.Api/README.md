# FileProcessor.Api

A simple ASP.NET Core Web API that accepts CSV file uploads, processes the data, calculates an average value, and tracks processed files in memory.

## Features

- ASP.NET Core 8 Web API
- API Key authentication middleware
- CSV file upload and processing
- Average calculation from uploaded data
- In-memory tracking of processed files
- Report endpoint for processed files
- Global exception handling
- Swagger/OpenAPI documentation
- Unit tests with xUnit
- Docker support

## Technologies

- .NET 8
- ASP.NET Core Web API
- xUnit
- Moq
- Swagger (Swashbuckle)

## Getting Started

### Prerequisites

- .NET 8 SDK

### Run the application

```bash
dotnet restore
dotnet run
```

Open Swagger in your browser:

```
https://localhost:<port>/swagger
```

## Authentication

Requests must include the following header:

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

---

### Get Processing Report

**GET** `/api/files/report`

Returns all processed files stored in memory.

## Running Tests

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

## Project Structure

```
FileProcessor.Api
│
├── Controllers
├── Middleware
├── Models
├── Services
├── Tracking
├── Program.cs
├── Dockerfile
└── appsettings.json
```

## Notes

- File tracking is implemented using an in-memory collection.
- The application calculates the average of the numeric values found in the last column of the uploaded CSV file.
- This project was developed as a coding assessment and focuses on clean architecture, readability, and maintainability.
