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
dotnet run --project ThreadsScraping -- selenagomez threads.json
```

Arguments:

1. Threads username. Default: `selenagomez`.
2. Output JSON path. Default: `threads.json`.

The client calls:

```text
http://localhost:8000/users/threads?user=<username>
```

It validates the response as JSON, formats it with indentation, and saves it to the requested path.

## Test

```bash
dotnet run --project ThreadsScraping.Tests
```
