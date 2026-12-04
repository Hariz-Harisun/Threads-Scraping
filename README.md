# Threads Scraping Console

.NET console client for [omkarcloud/threads-scraper](https://github.com/omkarcloud/threads-scraper) with automatic local API management, multi-page pagination, user replies, post replies, and batch execution (`all`).

## Run

The console automatically starts and manages the local Python Threads Scraper API if it is not already running.

### 1. Run All 3 Types at Once (`all`)
```bash
dotnet run --project ThreadsScraping -- all selenagomez DHcqKN_ufwv 2
```
Arguments: `<username>` `<postId> [maxPages]`
Saves:
- `<username>_threads_pageX.json`
- `<username>_replies_pageX.json`
- `<postId>_post_replies.json`

### 2. User Threads (with Pagination)
```bash
dotnet run --project ThreadsScraping -- user-threads selenagomez threads.json 3
```

### 3. User Replies
```bash
dotnet run --project ThreadsScraping -- user-replies nasa replies.json 2
```

### 4. Post Replies & Conversation Chains
```bash
dotnet run --project ThreadsScraping -- post-replies DHcqKN_ufwv post_replies.json
```

## Commands & Arguments

- **`all`**: `<username>` `<postId>` `[maxPages]`
- **`user-threads`**: `<username>` `[outputPath]` `[maxPages]`
- **`user-replies`**: `<username>` `[outputPath]` `[maxPages]`
- **`post-replies`**: `<postIdOrCode>` `[outputPath]`

## Test

```bash
dotnet run --project ThreadsScraping.Tests
```
