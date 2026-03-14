# Mission 10 – Bowling League

React + ASP.NET app that displays bowler contact info for the **Marlins** and **Sharks** teams from the Bowling League SQLite database.

## Setup

- **Backend:** .NET 10, ASP.NET, Entity Framework Core, SQLite  
- **Frontend:** React (Vite)  
- **Database:** `backend/BowlingLeague.sqlite`

## Run locally

1. **Start the API** (Terminal 1):

   ```bash
   cd backend/WebApplication2/WebApplication2
   dotnet run
   ```

   Wait for: `Now listening on: http://localhost:5106`

2. **Start the React app** (Terminal 2):

   ```bash
   cd frontend
   npm install
   npm run dev
   ```

3. Open **http://localhost:5173** in your browser.

## Repo layout

- `backend/` – ASP.NET API and `BowlingLeague.sqlite`
- `frontend/` – React app (Vite)
