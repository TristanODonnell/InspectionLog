# Inspection Log

A small ASP.NET Core Razor Pages app for logging infrastructure assets (bridges, pumps, substations) and their inspection notes. A Summarize button sends the notes to an LLM and stores a validated status (OK, MONITOR, URGENT) with a one-line reason.

Built as a learning project to get familiar with the .NET stack.

## Stack
ASP.NET Core 10, Razor Pages, EF Core with SQLite, minimal APIs, typed HttpClient, Claude Messages API

## Run it
Requires the .NET 10 SDK and the EF tool (`dotnet tool install --global dotnet-ef`).

```
dotnet ef database update
dotnet user-secrets set "Llm:ApiKey" "your-key"
dotnet run
```

Then open `/Assets`. JSON is at `/api/assets`.

## Design notes
- API key in user-secrets locally, environment variables in production
- LLM output is validated before it is saved
- 429s, timeouts and non-200s show a friendly message and are logged
- Failure paths tested by triggering them: invalid API key (401), bad model name, timeout, malformed model output

## Next
- Retries with backoff (Microsoft.Extensions.Http.Resilience)
- Input model instead of binding the entity (overposting)
- Edit and delete pages, xUnit tests for LlmClient with a fake HttpMessageHandler
- SQL Server provider