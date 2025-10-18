using BlazorInterview.Data;
using BlazorInterview.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorInterview.Services;


/// Service for managing course operations including CRUD and image handling
public class CourseService
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<CourseService> _logger;
    private const string CourseImagesFolder = "images/courses";
    private const long MaxImageSize = 2 * 1024 * 1024; // 2MB
    private readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png" };

    public CourseService(
        ApplicationDbContext context,
        IWebHostEnvironment environment,
        ILogger<CourseService> logger)
    {
        _context = context;
        _environment = environment;
        _logger = logger;
        EnsureCourseImagesFolderExists();
    }


    /// Ensures the course images folder exists in wwwroot
    private void EnsureCourseImagesFolderExists()
    {
        var folderPath = Path.Combine(_environment.WebRootPath, CourseImagesFolder);
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
            _logger.LogInformation("Created course images folder at: {FolderPath}", folderPath);
        }
    }


    /// Retrieves all courses from the database with related entities
    public async Task<List<Courses>> GetAllCoursesAsync()
    {
        try
        {
            return await _context.Courses
                .Include(c => c.Level)
                .Include(c => c.Language)
                .Include(c => c.User)
                .OrderBy(c => c.CourseTitle)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all courses");
            throw;
        }
    }

    /// Retrieves a course by its ID with related entities
    public async Task<Courses?> GetCourseByIdAsync(string id)
    {
        try
        {
            return await _context.Courses
                .Include(c => c.Level)
                .Include(c => c.Language)
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving course with ID: {CourseId}", id);
            throw;
        }
    }

    /// Creates a new course with optional image
    public async Task<Courses> CreateCourseAsync(Courses course, Stream? imageFile = null, string? imageFileName = null)
    {
        try
        {
            // Generate a new ID if not provided
            if (string.IsNullOrEmpty(course.Id))
            {
                course.Id = Guid.NewGuid().ToString();
            }

            // Handle image upload if provided
            if (imageFile != null && !string.IsNullOrEmpty(imageFileName))
            {
                var imagePath = await SaveCourseImageAsync(course.Id, imageFile, imageFileName);
                course.ImageUrl = imagePath;
            }

            course.UserId = "76bfcc48-8cf3-4441-9922-5575475afab0";
            
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created course with ID: {CourseId}", course.Id);
            return course;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating course");
            throw;
        }
    }

    /// Updates an existing course with optional new image
    public async Task<Courses> UpdateCourseAsync(Courses course, Stream? imageFile = null, string? imageFileName = null)
    {
        try
        {
            var existingCourse = await _context.Courses.FindAsync(course.Id);
            if (existingCourse == null)
            {
                throw new InvalidOperationException($"Course with ID {course.Id} not found");
            }

            // Update course properties
            existingCourse.CourseTitle = course.CourseTitle;
            existingCourse.CourseCode = course.CourseCode;
            existingCourse.Description = course.Description;
            existingCourse.LevelId = course.LevelId;
            existingCourse.LanguageId = course.LanguageId;
            existingCourse.Price = course.Price;
            existingCourse.CategoryId = course.CategoryId;

            // Handle image upload if provided
            if (imageFile != null && !string.IsNullOrEmpty(imageFileName))
            {
                // Delete old image if exists
                if (!string.IsNullOrEmpty(existingCourse.ImageUrl))
                {
                    DeleteCourseImage(existingCourse.ImageUrl);
                }

                // Save new image
                var imagePath = await SaveCourseImageAsync(course.Id, imageFile, imageFileName);
                existingCourse.ImageUrl = imagePath;
            }

            _context.Courses.Update(existingCourse);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated course with ID: {CourseId}", course.Id);
            return existingCourse;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating course with ID: {CourseId}", course.Id);
            throw;
        }
    }

    /// Deletes a course and its image
    public async Task<bool> DeleteCourseAsync(string id)
    {
        try
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return false;
            }

            // Delete course image if exists
            if (!string.IsNullOrEmpty(course.ImageUrl))
            {
                DeleteCourseImage(course.ImageUrl);
            }

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted course with ID: {CourseId}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting course with ID: {CourseId}", id);
            throw;
        }
    }


    /// Saves a course image to the file system
    private async Task<string> SaveCourseImageAsync(string courseId, Stream imageFile, string fileName)
    {
        try
        {
            // Validate file extension
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            if (!AllowedImageExtensions.Contains(extension))
            {
                throw new InvalidOperationException($"Invalid image format. Allowed formats: {string.Join(", ", AllowedImageExtensions)}");
            }

            // Validate file size
            if (imageFile.Length > MaxImageSize)
            {
                throw new InvalidOperationException($"Image size exceeds maximum allowed size of {MaxImageSize / (1024 * 1024)}MB");
            }

            // Generate unique filename
            var uniqueFileName = $"{courseId}_{Guid.NewGuid()}{extension}";
            var relativePath = Path.Combine(CourseImagesFolder, uniqueFileName);
            var fullPath = Path.Combine(_environment.WebRootPath, relativePath);

            // Save the file
            using (var fileStream = new FileStream(fullPath, FileMode.Create))
            {
                await imageFile.CopyToAsync(fileStream);
            }

            _logger.LogInformation("Saved course image: {ImagePath}", relativePath);

            // Return path with forward slashes for web URLs
            return "/" + relativePath.Replace("\\", "/");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving course image");
            throw;
        }
    }

    /// Deletes a course image from the file system
    private void DeleteCourseImage(string imagePath)
    {
        try
        {
            if (string.IsNullOrEmpty(imagePath))
                return;

            // Remove leading slash if present
            var relativePath = imagePath.TrimStart('/');
            var fullPath = Path.Combine(_environment.WebRootPath, relativePath);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
                _logger.LogInformation("Deleted course image: {ImagePath}", imagePath);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting course image: {ImagePath}", imagePath);
            // Don't throw - image deletion failure shouldn't prevent course deletion
        }
    }

    /// Validates image file
    public string? ValidateImageFile(string fileName, long fileSize)
    {
        var extension = Path.GetExtension(fileName).ToLowerInvariant();

        if (!AllowedImageExtensions.Contains(extension))
        {
            return $"Invalid image format. Allowed formats: {string.Join(", ", AllowedImageExtensions)}";
        }

        if (fileSize > MaxImageSize)
        {
            return $"Image size exceeds maximum allowed size of {MaxImageSize / (1024 * 1024)}MB";
        }

        return null;
    }

    /// Retrieves all levels for dropdown
    public async Task<List<Level>> GetAllLevelsAsync()
    {
        try
        {
            return await _context.Levels.OrderBy(l => l.Name).ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving levels");
            throw;
        }
    }

    /// Retrieves all languages for dropdown
    public async Task<List<Language>> GetAllLanguagesAsync()
    {
        try
        {
            return await _context.Languages.OrderBy(l => l.Name).ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving languages");
            throw;
        }
    }
}
