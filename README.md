# Threads Scraping Console

.NET console client for [omkarcloud/threads-scraper](https://github.com/omkarcloud/threads-scraper) with automatic local API management, multi-page pagination, user replies, and post replies support.

## Run

The console automatically starts and manages the local Python Threads Scraper API if it is not already running.

### 1. User Threads (with Pagination)
```bash
dotnet run --project ThreadsScraping -- user-threads selenagomez threads.json 3
```
*(Backward compatible: `dotnet run --project ThreadsScraping -- selenagomez threads.json 3` also works)*

### 2. User Replies
```bash
dotnet run --project ThreadsScraping -- user-replies nasa replies.json 2
```

### 3. Post Replies & Conversation Chains
```bash
dotnet run --project ThreadsScraping -- post-replies DHcqKN_ufwv post_replies.json
```

## Commands & Arguments

- **`user-threads`**: `<username>` `[outputPath]` `[maxPages]`
- **`user-replies`**: `<username>` `[outputPath]` `[maxPages]`
- **`post-replies`**: `<postIdOrCode>` `[outputPath]`

## Test

```bash
dotnet run --project ThreadsScraping.Tests
```
