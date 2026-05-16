namespace FitTrackAPI.DTOs;

// Auth
public record RegisterDto(string Username, string Email, string Password);
public record LoginDto(string Email, string Password);
public record AuthResponseDto(string Token, string Username, string Email);

// Workout
public record CreateWorkoutDto(
    string Name,
    DateTime Date,
    int DurationMinutes,
    string? Notes,
    List<CreateExerciseDto> Exercises
);

public record CreateExerciseDto(
    string ExerciseName,
    int Sets,
    int Reps,
    double? WeightKg
);

public record WorkoutSummaryDto(
    int Id,
    string Name,
    DateTime Date,
    int DurationMinutes,
    int ExerciseCount
);

public record WorkoutDetailDto(
    int Id,
    string Name,
    DateTime Date,
    int DurationMinutes,
    string? Notes,
    List<ExerciseDto> Exercises
);

public record ExerciseDto(
    int Id,
    string ExerciseName,
    int Sets,
    int Reps,
    double? WeightKg
);

// Stats
public record WorkoutStatsDto(
    int TotalWorkouts,
    int TotalMinutes,
    double AverageDurationMinutes,
    string MostFrequentExercise,
    int WorkoutsThisMonth
);
