namespace MSK_backend.Endpoints;
using MSK_backend.Data;
using MSK_backend.Domain;
using MSK_backend.Dtos;
using MSK_backend.DTOs;


public static class ApiEndpoints
{
    public static RouteGroupBuilder MapApiEndpoints(this IEndpointRouteBuilder app)
    {
        var api = app.MapGroup("/api");

        // ---- Employees
        api.MapGet("/employees", (DataStore db) =>
        {
            var list = db.GetEmployees();
            return Results.Ok(list);
        });

        // ---- Suggestions
        api.MapGet("/suggestions", (DataStore db) =>
        {
            var list = db.GetSuggestions();
            return Results.Ok(list);
        });

        api.MapPost("/suggestions", (SuggestionCreateDto dto, DataStore db) =>
        {
            if (string.IsNullOrWhiteSpace(dto.EmployeeId) ||
                string.IsNullOrWhiteSpace(dto.Description) ||
                string.IsNullOrWhiteSpace(dto.Type) ||
                string.IsNullOrWhiteSpace(dto.Priority))
                return Results.BadRequest("Missing required fields.");

            var entity = new Suggestion
            {
                EmployeeId = dto.EmployeeId,
                Type = dto.Type,
                Priority = dto.Priority,
                Description = dto.Description,
                Notes = dto.Notes,
                Status = "pending",
                Source = "admin"
            };

            var saved = db.AddSuggestion(entity);
            return Results.Ok(saved);
        });

        api.MapPatch("/suggestions/{id}", (string id, SuggestionUpdateDto dto, DataStore db) =>
        {
            var updated = db.PatchSuggestion(id, s =>
            {
                if (!string.IsNullOrWhiteSpace(dto.Status))
                {
                    s.Status = dto.Status!;
                    if (s.Status == "completed")
                        s.DateCompleted = DateTime.UtcNow;
                }
                if (!string.IsNullOrWhiteSpace(dto.Priority)) s.Priority = dto.Priority!;
                if (dto.Description is not null) s.Description = dto.Description!;
                if (dto.Notes is not null) s.Notes = dto.Notes!;
            });

            return updated is null ? Results.NotFound() : Results.Ok(updated);
        });

        api.MapDelete("/suggestions/{id}", (string id, DataStore db) =>
        {
            var ok = db.DeleteSuggestion(id);
            return ok ? Results.NoContent() : Results.NotFound();
        });

        // ---- Comments
        api.MapGet("/suggestions/{id}/comments", (string id, DataStore db) =>
        {
            var list = db.GetComments(id);
            return Results.Ok(list);
        });

        api.MapPost("/suggestions/{id}/comments", (string id, CommentCreateDto dto, DataStore db) =>
        {
            if (string.IsNullOrWhiteSpace(dto.Text))
                return Results.BadRequest("Text is required.");

            var saved = db.AddComment(new Comment
            {
                SuggestionId = id,
                Text = dto.Text,
                Author = string.IsNullOrWhiteSpace(dto.Author) ? "admin@company.com" : dto.Author!
            });

            return Results.Ok(saved);
        });

        return api;
    }
}
