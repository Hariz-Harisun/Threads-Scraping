import os

# Update ApiClient.cs to include FetchAllAsync
api_client_path = 'ThreadsScraping/ApiClient.cs'
# Let's inspect or append helper to ApiClient.cs
with open(api_client_path, 'r', encoding='utf-8') as f:
    code = f.read()

# We can add a helper FetchAllAsync method if needed, or Program.cs can orchestrate them.
print("ApiClient.cs already has individual fetch methods.")
