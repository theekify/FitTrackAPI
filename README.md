# FitTrack API 💪

A mobile-ready fitness tracking REST API built with **ASP.NET Core 8**, featuring **JWT authentication**, **BCrypt** password hashing, and **EF Core** with SQLite. Designed to back a mobile app where users log workouts privately.

## Features

- 🔐 **JWT Authentication** — register, login, get a token, all endpoints protected
- 🏋️ **Workout Logging** — create workouts with multiple exercises per session
- 📊 **Stats Endpoint** — total workouts, avg duration, most frequent exercise
- 🔒 **Data Isolation** — users only see their own data (enforced server-side)
- 📖 **Swagger UI** with Bearer token support

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 8 |
| Auth | JWT Bearer + BCrypt.Net |
| ORM | Entity Framework Core 8 |
| Database | SQLite |
| Docs | Swashbuckle / Swagger |

## Getting Started

```bash
git clone https://github.com/theekify/FitTrackAPI.git
cd FitTrackAPI
dotnet restore
dotnet run
```

Navigate to `https://localhost:5001/swagger`

> ⚠️ Change the JWT key in `appsettings.json` before any deployment.

## Authentication Flow

```
POST /api/auth/register  →  returns JWT token
POST /api/auth/login     →  returns JWT token

# Use token in all subsequent requests:
Authorization: Bearer <token>
```

## API Endpoints

### Auth (public)
| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/auth/register` | Register a new user |
| POST | `/api/auth/login` | Login and receive JWT |

### Workouts (requires JWT)
| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/workouts` | Get all your workouts |
| GET | `/api/workouts/{id}` | Get a workout with exercises |
| POST | `/api/workouts` | Log a new workout |
| DELETE | `/api/workouts/{id}` | Delete a workout |
| GET | `/api/workouts/stats` | Get personal stats |

## Sample Requests

**Register:**
```json
POST /api/auth/register
{
  "username": "theekshana",
  "email": "t@example.com",
  "password": "SecurePass123"
}
```

**Log a Workout:**
```json
POST /api/workouts
{
  "name": "Push Day",
  "date": "2025-05-16T07:00:00Z",
  "durationMinutes": 60,
  "notes": "Felt strong today",
  "exercises": [
    { "exerciseName": "Bench Press", "sets": 4, "reps": 8, "weightKg": 80 },
    { "exerciseName": "Shoulder Press", "sets": 3, "reps": 10, "weightKg": 50 }
  ]
}
```

## Project Structure

```
FitTrackAPI/
├── Controllers/
│   ├── AuthController.cs
│   └── WorkoutsController.cs
├── Data/
│   └── AppDbContext.cs
├── DTOs/
│   └── Dtos.cs
├── Models/
│   ├── User.cs
│   └── WorkoutLog.cs
├── Services/
│   └── TokenService.cs
└── Program.cs
```

## Future Improvements

- [ ] Refresh token support
- [ ] Workout templates / exercise library
- [ ] Progress charts data endpoint
- [ ] Push notifications via Firebase

## License

MIT
