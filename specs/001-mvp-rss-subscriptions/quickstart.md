# Quickstart: MVP RSS Subscriptions

## Prerequisites

- A supported .NET SDK
- A browser
- PowerShell

## Setup

From the repository root, create the solution and projects:

```powershell
dotnet new sln -n RSSFeedReader
dotnet new webapi -n RSSFeedReader.Api -o backend/RSSFeedReader.Api
dotnet new blazorwasm -n RSSFeedReader.UI -o frontend/RSSFeedReader.UI
dotnet sln RSSFeedReader.sln add backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj
dotnet sln RSSFeedReader.sln add frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
```

Configure the backend to listen on `http://localhost:5151` and the frontend to use
`http://localhost:5213`. Set the frontend API base URL to
`http://localhost:5151/api/` and allow the frontend origin in backend CORS configuration.

## Run

Start the backend and frontend in separate terminals:

```powershell
dotnet run --project backend/RSSFeedReader.Api/RSSFeedReader.Api.csproj
dotnet run --project frontend/RSSFeedReader.UI/RSSFeedReader.UI.csproj
```

Open the frontend URL reported by its launch settings.

## Validate

1. Open the subscription page with no subscriptions.
2. Verify that the page shows an empty-state message.
3. Enter `https://example.com/feed.xml` and submit.
4. Verify that the URL appears in the list.
5. Submit the same URL again.
6. Verify that no duplicate entry appears and a duplicate message is shown.
7. Submit a blank value.
8. Verify that the list does not change and a URL-required message appears.
9. Restart the backend.
10. Verify that the list starts empty.

## API Validation

Use [openapi.yaml](./contracts/openapi.yaml) to verify:

- `GET /api/subscriptions` returns the current list.
- `POST /api/subscriptions` adds a unique nonblank URL.
- `POST /api/subscriptions` rejects blank input.
- `POST /api/subscriptions` rejects duplicate input.

## Related Design

- [Data model](./data-model.md)
- [Research decisions](./research.md)
