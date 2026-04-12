# Net_Netwise

A .NET Web API application that fetches cat facts from an external source and serves them through a REST endpoint. Facts are periodically written to local text files via a background service and served to clients from a queue.

---

## Architecture

The project follows Clean Architecture principles and is divided into the following layers:

**Api** - entry point of the application. Contains controllers and DTOs responsible for handling HTTP requests and returning responses.

**Application** - contains the application logic. Built around the CQRS pattern using MediatR, with handlers, requests, and response models.

**Domain** - defines core interfaces (`ICatFactRepository`, `IFactQueue`, `IFileStoragePathProvider`) that decouple the application logic from infrastructure concerns.

**Infrastructure** - implements domain interfaces. Contains the queue (`FactQueue`), repository (`CatFactRepository`), configuration (`FileStorageSettings`), and file path provider (`FileStoragePathProvider`).

**Services** - contains background services. `FactWriterBackgroundService` runs continuously, fetching cat facts and writing them to disk. `FileStoragePathProvider` resolves the path to the storage directory.

**App_Data/Facts** - local storage directory for persisted fact files (`facts_1.txt`) and a file tracking the current storage file name (`CurrentFileNameStorage.txt`).

---

## Project Structure

```
Net_Netwise/
├── Api/
│   ├── Controllers/
│   │   └── CatFactController.cs
│   └── Dto/
│       └── CatFactResponse.cs
├── App_Data/
│   └── Facts/
│       ├── CurrentFileNameStorage.txt
│       └── facts_1.txt
├── Application/
│   ├── Handlers/
│   │   └── FetchCatFactRequestHandler.cs
│   ├── Requests/
│   │   └── FetchCatFactRequest.cs
│   └── Responses/
│       └── FetchCatFactResponse.cs
├── Domain/
│   └── Interfaces/
│       ├── ICatFactRepository.cs
│       ├── IFactQueue.cs
│       └── IFileStoragePathProvider.cs
├── Infrastructure/
│   ├── Configuration/
│   │   └── FileStorageSettings.cs
│   ├── Queues/
│   │   └── FactQueue.cs
│   └── Repositories/
│       └── CatFactRepository.cs
├── Services/
│   ├── FactWriterBackgroundService.cs
│   └── FileStoragePathProvider.cs
├── appsettings.json
└── Dockerfile
```

---

## Tests

The solution includes two test projects:

**Net_Netwise.Tests** - unit tests covering all layers of the application:
- `CatFactControllerTests.cs`
- `FetchCatFactRequestHandlerTests.cs`
- `FileStoragePathProviderTests.cs`
- `FileStorageSettingsTests.cs`
- `FactQueueTests.cs`
- `CatFactRepositoryTests.cs`
- `FactWriterBackgroundServiceTests.cs`

**Net_Netwise.IntegrationTests** - integration tests that verify the full application stack including Docker:
- `CatFactDockerTests.cs`

---

## Requirements

- .NET 10 SDK or later
- Docker (required for integration tests and containerized deployment)

---

## Getting Started

**Clone the repository**

```bash
git clone https://github.com/MichuZabba/Netwise.git
cd Netwise
```

**Run the application locally**

```bash
dotnet run --project Net_Netwise
```

**Run unit tests**

```bash
dotnet test Net_Netwise.Tests
```

**Run integration tests**

```bash
dotnet test Net_Netwise.IntegrationTests
```

Integration tests in `Net_Netwise.IntegrationTests` manage the Docker container programmatically at test runtime. Running them does not require manually building or starting the image beforehand - Docker must simply be available and running on the host machine.

---

## Configuration

Application settings are defined in `appsettings.json` under the `FileSettings` section:

```json
"FileSettings": {
  "DirectoryPath": "App_Data/Facts",
  "CurrentFileNameStorage": "CurrentFileNameStorage.txt",
  "MaxFileSizeInBytes": 5242880
}
```

`DirectoryPath` - relative path to the directory where fact files are stored. Resolved at runtime against `ContentRootPath`.

`CurrentFileNameStorage` - name of the pointer file that tracks which fact file is currently being written to.

`MaxFileSizeInBytes` - maximum size of a single fact file before a new one is created (default: 5 MB).

---

## Endpoint

```
POST /api/catfact/fetch
```

Returns a single cat fact dequeued from the internal queue. The queue is continuously populated by `FactWriterBackgroundService` running in the background.

On success returns HTTP 200 with:

```json
{
  "fact": "..."
}
```

If the queue is empty or an error occurs, returns HTTP 400 with an error message.
