using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FitTrackAPI.Data;
using FitTrackAPI.DTOs;
using FitTrackAPI.Models;

namespace FitTrackAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WorkoutsController : ControllerBase
{
    private readonly AppDbContext _db;

    public WorkoutsController(AppDbContext db) => _db = db;

    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetUserId();
        var workouts = await _db.WorkoutLogs
            .Where(w => w.UserId == userId)
            .Include(w => w.Exercises)
            .OrderByDescending(w => w.Date)
            .Select(w => new WorkoutSummaryDto(
                w.Id, w.Name, w.Date, w.DurationMinutes, w.Exercises.Count))
            .ToListAsync();

        return Ok(workouts);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var userId = GetUserId();
        var workout = await _db.WorkoutLogs
            .Where(w => w.Id == id && w.UserId == userId)
            .Include(w => w.Exercises)
            .FirstOrDefaultAsync();

        if (workout is null) return NotFound();

        var dto = new WorkoutDetailDto(
            workout.Id, workout.Name, workout.Date,
            workout.DurationMinutes, workout.Notes,
            workout.Exercises.Select(e => new ExerciseDto(
                e.Id, e.ExerciseName, e.Sets, e.Reps, e.WeightKg)).ToList());

        return Ok(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateWorkoutDto dto)
    {
        var userId = GetUserId();

        var workout = new WorkoutLog
        {
            Name = dto.Name,
            Date = dto.Date,
            DurationMinutes = dto.DurationMinutes,
            Notes = dto.Notes,
            UserId = userId,
            Exercises = dto.Exercises.Select(e => new ExerciseEntry
            {
                ExerciseName = e.ExerciseName,
                Sets = e.Sets,
                Reps = e.Reps,
                WeightKg = e.WeightKg
            }).ToList()
        };

        _db.WorkoutLogs.Add(workout);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = workout.Id }, workout);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var userId = GetUserId();
        var workout = await _db.WorkoutLogs
            .FirstOrDefaultAsync(w => w.Id == id && w.UserId == userId);

        if (workout is null) return NotFound();

        _db.WorkoutLogs.Remove(workout);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var userId = GetUserId();
        var workouts = await _db.WorkoutLogs
            .Where(w => w.UserId == userId)
            .Include(w => w.Exercises)
            .ToListAsync();

        if (!workouts.Any())
            return Ok(new { message = "No workouts logged yet." });

        var allExercises = workouts.SelectMany(w => w.Exercises).ToList();
        var mostFrequent = allExercises
            .GroupBy(e => e.ExerciseName)
            .OrderByDescending(g => g.Count())
            .FirstOrDefault()?.Key ?? "N/A";

        var now = DateTime.UtcNow;
        var thisMonthCount = workouts.Count(w =>
            w.Date.Year == now.Year && w.Date.Month == now.Month);

        var stats = new WorkoutStatsDto(
            workouts.Count,
            workouts.Sum(w => w.DurationMinutes),
            Math.Round(workouts.Average(w => w.DurationMinutes), 1),
            mostFrequent,
            thisMonthCount
        );

        return Ok(stats);
    }
}
