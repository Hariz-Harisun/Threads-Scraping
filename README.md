# Threads Scraping Console

.NET console client for [omkarcloud/threads-scraper](https://github.com/omkarcloud/threads-scraper) with automatic local API management, multi-page pagination, and structured output directories (`results/<username>/...`).

## Run

The console automatically starts and manages the local Python Threads Scraper API if it is not already running.

### 1. Fetch Both Threads & Replies (`all`) into Structured Folders
```bash
dotnet run --project ThreadsScraping -- all selenagomez results 3
```
Saves into:
- `results/selenagomez/threads_page1.json`
- `results/selenagomez/threads_page2.json`
- `results/selenagomez/replies_page1.json`
- etc.

### 2. User Threads Only
```bash
dotnet run --project ThreadsScraping -- user-threads selenagomez results 3
```

### 3. User Replies Only
```bash
dotnet run --project ThreadsScraping -- user-replies nasa results 2
```

## Commands & Arguments

- **`all`**: `<username>` `[resultDir]` `[maxPages]`
- **`user-threads`**: `<username>` `[resultDir]` `[maxPages]`
- **`user-replies`**: `<username>` `[resultDir]` `[maxPages]`

## Test

```bash
dotnet run --project ThreadsScraping.Tests
```
