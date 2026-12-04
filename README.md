# Threads Scraping Console

.NET console client for [omkarcloud/threads-scraper](https://github.com/omkarcloud/threads-scraper) with automatic local API management, multi-page pagination, structured output directories (`results/<username>/`), optional `.txt` file formatting, smart continuation, and selective page-range combination (`combine`).

## Run

The console automatically starts and manages the local Python Threads Scraper API if it is not already running.

### 1. Fetch or Continue Scraping (`all`)
```bash
dotnet run --project ThreadsScraping -- all aznahabas results 5 txt
```

### 2. Combine Specific Page Ranges (`combine`)
```bash
dotnet run --project ThreadsScraping -- combine aznahabas threads 1 10 results txt
dotnet run --project ThreadsScraping -- combine aznahabas replies 11 20 results json
```
Arguments: `combine` `<username>` `<threads|replies>` `<startPage>` `<endPage>` `[resultDir]` `[json|txt]`

## Commands & Arguments

- **`all`**: `<username>` `[resultDir]` `[additionalPages]` `[txt]`
- **`combine`**: `<username>` `<threads|replies>` `<startPage>` `<endPage>` `[resultDir]` `[json|txt]`
- **`user-threads`**: `<username>` `[resultDir]` `[additionalPages]` `[txt]`
- **`user-replies`**: `<username>` `[resultDir]` `[additionalPages]` `[txt]`

## Test

```bash
dotnet run --project ThreadsScraping.Tests
```
