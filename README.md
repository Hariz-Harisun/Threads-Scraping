# Threads Scraping Console

.NET console client for [omkarcloud/threads-scraper](https://github.com/omkarcloud/threads-scraper) with automatic local API management, multi-page pagination, and user replies/threads batching.

## Run

The console automatically starts and manages the local Python Threads Scraper API if it is not already running.

### 1. Fetch Both User Threads & User Replies (`all`)
```bash
dotnet run --project ThreadsScraping -- all selenagomez 3
```
Arguments: `<username>` `[maxPages]`

### 2. User Threads (with Pagination)
```bash
dotnet run --project ThreadsScraping -- user-threads selenagomez threads.json 3
```

### 3. User Replies (with Pagination)
```bash
dotnet run --project ThreadsScraping -- user-replies nasa replies.json 2
```

## Commands & Arguments

- **`all`**: `<username>` `[maxPages]`
- **`user-threads`**: `<username>` `[outputPath]` `[maxPages]`
- **`user-replies`**: `<username>` `[outputPath]` `[maxPages]`

## Test

```bash
dotnet run --project ThreadsScraping.Tests
```
