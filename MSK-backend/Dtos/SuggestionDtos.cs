namespace MSK_backend.DTOs;



public record SuggestionCreateDto(
    string EmployeeId,
    string Type,        // exercise|equipment|behavioural|lifestyle
    string Priority,    // low|medium|high
    string Description,
    string? Notes
);

public record SuggestionUpdateDto(
    string? Status,     // pending|in_progress|completed|dismissed|overdue
    string? Priority,   // low|medium|high
    string? Description,
    string? Notes
);
