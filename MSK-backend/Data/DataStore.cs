// File: MSK_backend/Data/DataStore.cs
namespace MSK_backend.Data;
using MSK_backend.Domain;
using System;
using System.Collections.Generic;
using System.Linq;

public class DataStore
{
    private readonly object _lock = new();
    private readonly List<Employee> _employees = new();
    private readonly List<Suggestion> _suggestions = new();
    private readonly List<Comment> _comments = new();

    public void Seed()
    {
        if (_employees.Count > 0) return;

        var e1 = new Employee { Name = "Alex Carter", Email = "alex@company.com", Department = "Engineering", RiskLevel = "medium" };
        var e2 = new Employee { Name = "Priya N", Email = "priya@company.com", Department = "Design", RiskLevel = "low" };
        var e3 = new Employee { Name = "Sam Lee", Email = "sam@company.com", Department = "Support", RiskLevel = "high" };

        lock (_lock)
        {
            _employees.AddRange(new[] { e1, e2, e3 });

            _suggestions.Add(new Suggestion
            {
                EmployeeId = e1.Id,
                Type = "exercise",
                Priority = "high",
                Description = "10-minute wrist & forearm routine each morning",
                Status = "in_progress",
                Source = "admin",
                Notes = "Track pain weekly"
            });
            _suggestions.Add(new Suggestion
            {
                EmployeeId = e2.Id,
                Type = "equipment",
                Priority = "medium",
                Description = "Adjustable standing desk",
                Status = "pending",
                Source = "vida"
            });

            // =========================
            // Add 100 more seed records
            // =========================
            var departments = new[] { "Engineering", "Design", "Support", "HR", "Finance", "Operations", "Sales", "IT" };
            var risks = new[] { "low", "medium", "high" };
            var types = new[] { "equipment", "exercise", "behavioural", "lifestyle" };
            var priorities = new[] { "low", "medium", "high" };
            var statuses = new[] { "pending", "in_progress", "completed", "overdue" };
            var sources = new[] { "vida", "admin" };

            // Simple deterministic name lists (no randomness needed)
            var firstNames = new[]
            {
                "Ava","Noah","Olivia","Liam","Emma","Mason","Sophia","Ethan","Isabella","Logan",
                "Mia","Lucas","Amelia","Jackson","Harper","Aiden","Evelyn","Caden","Abigail","Grayson",
                "Emily","Elijah","Aria","James","Scarlett","Benjamin","Zoe","Henry","Luna","Jacob",
                "Ella","Michael","Avery","William","Sofia","Daniel","Camila","Matthew","Mila","Joseph",
                "Layla","Samuel","Chloe","David","Nora","Carter","Riley","Wyatt","Grace","Jayden"
            };
            var lastNames = new[]
            {
                "Smith","Johnson","Williams","Brown","Jones","Garcia","Miller","Davis","Rodriguez","Martinez",
                "Hernandez","Lopez","Gonzalez","Wilson","Anderson","Thomas","Taylor","Moore","Jackson","Martin",
                "Lee","Perez","Thompson","White","Harris","Sanchez","Clark","Ramirez","Lewis","Robinson",
                "Walker","Young","Allen","King","Wright","Scott","Torres","Nguyen","Hill","Flores",
                "Green","Adams","Nelson","Baker","Hall","Rivera","Campbell","Mitchell","Carter","Roberts"
            };

            int countToAdd = 100;
            for (int i = 0; i < countToAdd; i++)
            {
                var fn = firstNames[i % firstNames.Length];
                var ln = lastNames[i % lastNames.Length];
                var name = $"{fn} {ln}";
                var dept = departments[i % departments.Length];
                var risk = risks[i % risks.Length];
                var email = $"{fn}.{ln}@company.com".ToLower();

                var emp = new Employee
                {
                    Name = name,
                    Email = email,
                    Department = dept,
                    RiskLevel = risk
                };

                _employees.Add(emp);

                // One suggestion per new employee (same style as your originals: no dates/ids explicitly set)
                _suggestions.Add(new Suggestion
                {
                    EmployeeId = emp.Id,
                    Type = types[i % types.Length],
                    Priority = priorities[i % priorities.Length],
                    Description = (i % 4) switch
                    {
                        0 => "Ergonomic keyboard and mouse",
                        1 => "Core strengthening routine 3x weekly",
                        2 => "2-minute microbreak every 30 minutes",
                        _ => "Aim for 2L water per day"
                    },
                    Status = statuses[i % statuses.Length],
                    Source = sources[i % sources.Length],
                    Notes = (i % 3) == 0 ? "Awaiting approval" : ""
                });
            }
        }
    }

    // --- Employees ---
    public List<Employee> GetEmployees() { lock (_lock) return _employees.ToList(); }

    // --- Suggestions ---
    public List<Suggestion> GetSuggestions()
    {
        lock (_lock)
            return _suggestions.OrderByDescending(s => s.DateCreated).ToList();
    }

    public Suggestion AddSuggestion(Suggestion s)
    {
        lock (_lock)
        {
            s.Id = Guid.NewGuid().ToString("N");
            var now = DateTime.UtcNow;
            s.DateCreated = now;
            s.DateUpdated = now;
            _suggestions.Insert(0, s);
            return s;
        }
    }

    public Suggestion? PatchSuggestion(string id, Action<Suggestion> patch)
    {
        lock (_lock)
        {
            var s = _suggestions.FirstOrDefault(x => x.Id == id);
            if (s is null) return null;
            patch(s);
            s.DateUpdated = DateTime.UtcNow;
            return s;
        }
    }

    public bool DeleteSuggestion(string id)
    {
        lock (_lock)
        {
            var idx = _suggestions.FindIndex(x => x.Id == id);
            if (idx < 0) return false;
            _suggestions.RemoveAt(idx);
            _comments.RemoveAll(c => c.SuggestionId == id);
            return true;
        }
    }

    // --- Comments ---
    public List<Comment> GetComments(string suggestionId)
    {
        lock (_lock)
            return _comments.Where(c => c.SuggestionId == suggestionId)
                            .OrderByDescending(c => c.Date)
                            .ToList();
    }

    public Comment AddComment(Comment c)
    {
        lock (_lock)
        {
            c.Id = Guid.NewGuid().ToString("N");
            c.Date = DateTime.UtcNow;
            _comments.Add(c);
            return c;
        }
    }
}
