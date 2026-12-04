# Threads Scraping Console

.NET console client for [omkarcloud/threads-scraper](https://github.com/omkarcloud/threads-scraper).

## Prerequisites

1. Clone and install the Python API:

```bash
git clone https://github.com/omkarcloud/threads-scraper
cd threads-scraper
python -m pip install -r requirements.txt
python run.py
```

The API must listen on `http://localhost:8000`.

## Run

From this directory:

```bash
dotnet run --project ThreadsScraping -- selenagomez threads.json 5
```

Arguments:

1. Threads username. Default: `selenagomez`.
2. Output JSON path. Default: `threads.json`. (With pagination, saves as `threads_page1.json`, `threads_page2.json`, etc.)
3. Number of pages to fetch using pagination cursors (`next_cursor`). Default: `1`.

The client automatically spins up the local Python API at `http://localhost:8000` if not already running, traverses pages via cursors, and shuts down cleanly.

## Test

```bash
dotnet run --project ThreadsScraping.Tests
```
