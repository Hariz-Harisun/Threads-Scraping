# Threads Scraping Console

.NET console client for [omkarcloud/threads-scraper](https://github.com/omkarcloud/threads-scraper) with automatic local API management, multi-page pagination, structured output directories (`results/<username>/`), and optional `.txt` file formatting.

## Run

The console automatically starts and manages the local Python Threads Scraper API if it is not already running.

### 1. Fetch Both Threads & Replies (`all`) as `.txt` files
```bash
dotnet run --project ThreadsScraping -- all selenagomez results 3 txt
```
Saves into:
- `results/selenagomez/threads_page1.txt`
- `results/selenagomez/threads_page2.txt`
- `results/selenagomez/replies_page1.txt`
- etc. (Content remains formatted JSON)

### 2. User Threads Only
```bash
dotnet run --project ThreadsScraping -- user-threads selenagomez results 3 txt
```

### 3. User Replies Only
```bash
dotnet run --project ThreadsScraping -- user-replies nasa results 2 txt
```

## Commands & Arguments

- **`all`**: `<username>` `[resultDir]` `[maxPages]` `[txt]`
- **`user-threads`**: `<username>` `[resultDir]` `[maxPages]` `[txt]`
- **`user-replies`**: `<username>` `[resultDir]` `[maxPages]` `[txt]`

## Test

```bash
dotnet run --project ThreadsScraping.Tests
```
