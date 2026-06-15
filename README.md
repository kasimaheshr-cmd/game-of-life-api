# \# Conway's Game of Life API

# 

# \## How to Run

# ```bash

# dotnet run --project GameOfLife.API

# ```

# Open http://localhost:5090/swagger

# 

# \## Endpoints

# \- POST /api/Boards - upload board, get id back

# \- GET /api/Boards/{id}/next - next generation

# \- GET /api/Boards/{id}/states/{x} - x generations ahead  

# \- GET /api/Boards/{id}/final - runs until stable or errors

# 

# \## Tech Decisions

# \- SQLite for persistence - zero setup, survives restarts

# \- JSON for board state storage - simple, full board reads only

# \- SHA256 hashing for cycle detection - catches both stable states and oscillators

# \- Engine completely separate from DB layer - easy to test

# 

# \## Tests

# ```bash

# dotnet test

# ```

# 11 tests, all passing. Covers blinker, extinction, cycle detection.

# 

# \## What I'd change at scale

# \- PostgreSQL instead of SQLite

# \- Kafka for async computation

# \- Redis for caching computed states

