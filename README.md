# Threads Scraping Console

.NET console client for [omkarcloud/threads-scraper](https://github.com/omkarcloud/threads-scraper) with automatic local API management, multi-page pagination, structured output directories (`results/<username>/`), optional `.txt` file formatting, and smart continuation (`next_cursor` resume).

## Run

The console automatically starts and manages the local Python Threads Scraper API if it is not already running.

### 1. Fetch or Continue Scraping (`all`)
```bash
dotnet run --project ThreadsScraping -- all aznahabas results 5 txt
```
- If pages 1–10 already exist, running this automatically detects them, reads the `next_cursor` from page 10, and continues fetching the next 5 pages as `threads_page11.txt`, `threads_page12.txt`, etc.

### 2. User Threads Only (with Continuation)
```bash
dotnet run --project ThreadsScraping -- user-threads aznahabas results 5 txt
```

### 3. User Replies Only (with Continuation)
```bash
dotnet run --project ThreadsScraping -- user-replies aznahabas results 5 txt
```

## Commands & Arguments

- **`all`**: `<username>` `[resultDir]` `[additionalPages]` `[txt]`
- **`user-threads`**: `<username>` `[resultDir]` `[additionalPages]` `[txt]`
- **`user-replies`**: `<username>` `[resultDir]` `[additionalPages]` `[txt]`

## Test

```bash
dotnet run --project ThreadsScraping.Tests
```
