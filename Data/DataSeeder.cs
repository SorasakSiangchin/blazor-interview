using BlazorInterview.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorInterview.Data;

public static class DataSeeder
{
    public static async Task SeedDataAsync(ApplicationDbContext context)
    {
        // Seed Levels (always seed if not exists)
        if (!await context.Levels.AnyAsync())
        {
            var levels = new[]
            {
                new Level { Code = "BEG", Name = "Beginner" },
                new Level { Code = "INT", Name = "Intermediate" },
                new Level { Code = "ADV", Name = "Advanced" },
                new Level { Code = "EXP", Name = "Expert" },
                new Level { Code = "ALL", Name = "All Levels" }
            };

            context.Levels.AddRange(levels);
            await context.SaveChangesAsync();
        }

        // Seed Languages (always seed if not exists)
        if (!await context.Languages.AnyAsync())
        {
            var languages = new[]
            {
                new Language { Code = "EN", Name = "English" },
                new Language { Code = "TH", Name = "ไทย (Thai)" },
                new Language { Code = "ZH", Name = "中文 (Chinese)" },
                new Language { Code = "JA", Name = "日本語 (Japanese)" },
                new Language { Code = "KO", Name = "한국어 (Korean)" },
                new Language { Code = "ES", Name = "Español (Spanish)" },
                new Language { Code = "FR", Name = "Français (French)" },
                new Language { Code = "DE", Name = "Deutsch (German)" },
                new Language { Code = "IT", Name = "Italiano (Italian)" },
                new Language { Code = "PT", Name = "Português (Portuguese)" },
                new Language { Code = "RU", Name = "Русский (Russian)" },
                new Language { Code = "AR", Name = "العربية (Arabic)" },
                new Language { Code = "HI", Name = "हिन्दी (Hindi)" },
                new Language { Code = "VI", Name = "Tiếng Việt (Vietnamese)" }
            };

            context.Languages.AddRange(languages);
            await context.SaveChangesAsync();
        }

        // Check if data already exists
        if (await context.Users.AnyAsync() || await context.Interviews.AnyAsync())
        {
            return; // Data already seeded
        }

        // Create sample users
        var user1 = new User
        {
            Id = Guid.NewGuid().ToString(),
            Email = "john.doe@example.com",
            FirstName = "John",
            LastName = "Doe",
            PhoneNumber = "123-456-7890",
            Role = "Candidate",
            PasswordHash = "hashed_password_here"
        };

        var user2 = new User
        {
            Id = Guid.NewGuid().ToString(),
            Email = "jane.smith@example.com",
            FirstName = "Jane",
            LastName = "Smith",
            PhoneNumber = "098-765-4321",
            Role = "Candidate",
            PasswordHash = "hashed_password_here"
        };

        context.Users.AddRange(user1, user2);
        await context.SaveChangesAsync();

        // Create sample interviews
        var interviews = new[]
        {
            new Interview
            {
                Id = Guid.NewGuid().ToString(),
                Title = "Senior Software Engineer Interview",
                Position = "Senior Software Engineer",
                Company = "Tech Corp",
                Description = "Technical interview focusing on system design and coding challenges. Expecting questions on microservices architecture and cloud technologies.",
                InterviewDate = DateTime.UtcNow.AddDays(5),
                Status = "Scheduled",
                UserId = user1.Id,
                CreatedDate = DateTime.UtcNow
            },
            new Interview
            {
                Id = Guid.NewGuid().ToString(),
                Title = "Frontend Developer Position",
                Position = "Frontend Developer",
                Company = "Design Studio",
                Description = "Interview for a frontend role focusing on React and modern web technologies.",
                InterviewDate = DateTime.UtcNow.AddDays(3),
                Status = "Scheduled",
                UserId = user1.Id,
                CreatedDate = DateTime.UtcNow
            },
            new Interview
            {
                Id = Guid.NewGuid().ToString(),
                Title = "DevOps Engineer Interview",
                Position = "DevOps Engineer",
                Company = "Cloud Solutions Inc",
                Description = "Discussion about CI/CD pipelines, Kubernetes, and infrastructure automation.",
                InterviewDate = DateTime.UtcNow.AddDays(-2),
                Status = "Completed",
                Notes = "Great interview! They are interested in my experience with Docker and AWS.",
                UserId = user1.Id,
                CreatedDate = DateTime.UtcNow
            },
            new Interview
            {
                Id = Guid.NewGuid().ToString(),
                Title = "Full Stack Developer Role",
                Position = "Full Stack Developer",
                Company = "StartUp Innovations",
                Description = "Interview for a full-stack position working with .NET and Angular.",
                InterviewDate = DateTime.UtcNow.AddDays(-5),
                Status = "Cancelled",
                Notes = "Company decided to put the position on hold.",
                UserId = user2.Id,
                CreatedDate = DateTime.UtcNow
            },
            new Interview
            {
                Id = Guid.NewGuid().ToString(),
                Title = "Backend Developer Interview",
                Position = "Backend Developer",
                Company = "Data Systems Ltd",
                Description = "Focus on database design, API development, and performance optimization.",
                InterviewDate = DateTime.UtcNow.AddDays(7),
                Status = "Scheduled",
                UserId = user2.Id,
                CreatedDate = DateTime.UtcNow
            },
            new Interview
            {
                Id = Guid.NewGuid().ToString(),
                Title = "Lead Software Architect",
                Position = "Lead Software Architect",
                Company = "Enterprise Solutions",
                Description = "High-level discussion about software architecture, team leadership, and technical strategy.",
                InterviewDate = DateTime.UtcNow.AddDays(10),
                Status = "Scheduled",
                UserId = user2.Id,
                CreatedDate = DateTime.UtcNow
            }
        };

        context.Interviews.AddRange(interviews);
        await context.SaveChangesAsync();
    }
}
