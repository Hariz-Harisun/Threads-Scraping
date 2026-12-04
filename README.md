# Threads Scraping Console

.NET console client for [omkarcloud/threads-scraper](https://github.com/omkarcloud/threads-scraper) with automatic local API management, multi-page pagination, structured output directories (`results/<username>/`), optional `.txt` file formatting, smart continuation, and page combination (`combine`).

## Run

The console automatically starts and manages the local Python Threads Scraper API if it is not already running.

### 1. Fetch or Continue Scraping (`all`)
```bash
dotnet run --project ThreadsScraping -- all aznahabas results 5 txt
```

### 2. Combine Scraped Pages into One File (`combine`)
```bash
dotnet run --project ThreadsScraping -- combine aznahabas results txt
```
- Combines all `threads_page*.txt` into `threads_combined.txt` and all `replies_page*.txt` into `replies_combined.txt`.
- If you specify `json`, it combines `threads_page*.json` into `threads_combined.json`.
- The format matches the exact schema of individual pages (user object, total thread_count, combined threads array, next_cursor, has_more).

## Commands & Arguments

- **`all`**: `<username>` `[resultDir]` `[additionalPages]` `[txt]`
- **`combine`**: `<username>` `[resultDir]` `[json|txt]`
- **`user-threads`**: `<username>` `[resultDir]` `[additionalPages]` `[txt]`
- **`user-replies`**: `<username>` `[resultDir]` `[additionalPages]` `[txt]`

## Test

```bash
dotnet run --project ThreadsScraping.Tests
```
