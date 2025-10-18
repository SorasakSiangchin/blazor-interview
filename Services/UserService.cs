using BlazorInterview.Data;
using BlazorInterview.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorInterview.Services;

/// <summary>
/// Service for managing user operations including CRUD and image handling
/// </summary>
public class UserService
{
    private readonly ApplicationDbContext _context;
    private readonly IWebHostEnvironment _environment;
    private readonly ILogger<UserService> _logger;
    private const string UserImagesFolder = "images/users";
    private const long MaxImageSize = 2 * 1024 * 1024; // 2MB
    private readonly string[] AllowedImageExtensions = { ".jpg", ".jpeg", ".png" };

    public UserService(
        ApplicationDbContext context,
        IWebHostEnvironment environment,
        ILogger<UserService> logger)
    {
        _context = context;
        _environment = environment;
        _logger = logger;
        EnsureUserImagesFolderExists();
    }

    /// <summary>
    /// Ensures the user images folder exists in wwwroot
    /// </summary>
    private void EnsureUserImagesFolderExists()
    {
        var folderPath = Path.Combine(_environment.WebRootPath, UserImagesFolder);
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
            _logger.LogInformation("Created user images folder at: {FolderPath}", folderPath);
        }
    }

    /// <summary>
    /// Retrieves all users from the database
    /// </summary>
    /// <returns>List of all users</returns>
    public async Task<List<User>> GetAllUsersAsync()
    {
        try
        {
            return await _context.Users
                .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving all users");
            throw;
        }
    }

    /// <summary>
    /// Retrieves a user by their ID
    /// </summary>
    /// <param name="id">User ID</param>
    /// <returns>User if found, null otherwise</returns>
    public async Task<User?> GetUserByIdAsync(string id)
    {
        try
        {
            return await _context.Users.FindAsync(id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving user with ID: {UserId}", id);
            throw;
        }
    }

    /// <summary>
    /// Creates a new user with optional profile image
    /// </summary>
    /// <param name="user">User to create</param>
    /// <param name="imageFile">Optional profile image</param>
    /// <param name="imageFileName">Original filename of the image</param>
    /// <returns>Created user</returns>
    public async Task<User> CreateUserAsync(User user, Stream? imageFile = null, string? imageFileName = null)
    {
        try
        {
            // Generate a new ID if not provided
            if (string.IsNullOrEmpty(user.Id))
            {
                user.Id = Guid.NewGuid().ToString();
            }

            // Hash the password (in a real app, use proper password hashing like BCrypt or Identity)
            if (!string.IsNullOrEmpty(user.PasswordHash))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
            }

            // Handle image upload if provided
            if (imageFile != null && !string.IsNullOrEmpty(imageFileName))
            {
                var imagePath = await SaveUserImageAsync(user.Id, imageFile, imageFileName);
                user.ProfileImageUrl = imagePath;
            }

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Created user with ID: {UserId}", user.Id);
            return user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            throw;
        }
    }

    /// <summary>
    /// Updates an existing user with optional new profile image
    /// </summary>
    /// <param name="user">User with updated information</param>
    /// <param name="imageFile">Optional new profile image</param>
    /// <param name="imageFileName">Original filename of the new image</param>
    /// <param name="updatePassword">Whether to update the password</param>
    /// <returns>Updated user</returns>
    public async Task<User> UpdateUserAsync(User user, Stream? imageFile = null, string? imageFileName = null, bool updatePassword = false)
    {
        try
        {
            var existingUser = await _context.Users.FindAsync(user.Id);
            if (existingUser == null)
            {
                throw new InvalidOperationException($"User with ID {user.Id} not found");
            }

            // Update user properties
            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.Email = user.Email;
            existingUser.PhoneNumber = user.PhoneNumber;
            existingUser.Role = user.Role;

            // Update password only if specified and new password provided
            if (updatePassword && !string.IsNullOrEmpty(user.PasswordHash))
            {
                existingUser.PasswordHash = BCrypt.Net.BCrypt.HashPassword(user.PasswordHash);
            }

            // Handle image upload if provided
            if (imageFile != null && !string.IsNullOrEmpty(imageFileName))
            {
                // Delete old image if exists
                if (!string.IsNullOrEmpty(existingUser.ProfileImageUrl))
                {
                    DeleteUserImage(existingUser.ProfileImageUrl);
                }

                // Save new image
                var imagePath = await SaveUserImageAsync(user.Id, imageFile, imageFileName);
                existingUser.ProfileImageUrl = imagePath;
            }

            _context.Users.Update(existingUser);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Updated user with ID: {UserId}", user.Id);
            return existingUser;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user with ID: {UserId}", user.Id);
            throw;
        }
    }

    /// <summary>
    /// Deletes a user and their profile image
    /// </summary>
    /// <param name="id">User ID to delete</param>
    /// <returns>True if deleted successfully</returns>
    public async Task<bool> DeleteUserAsync(string id)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return false;
            }

            // Delete profile image if exists
            if (!string.IsNullOrEmpty(user.ProfileImageUrl))
            {
                DeleteUserImage(user.ProfileImageUrl);
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Deleted user with ID: {UserId}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user with ID: {UserId}", id);
            throw;
        }
    }

    /// <summary>
    /// Saves a user's profile image to the file system
    /// </summary>
    /// <param name="userId">User ID</param>
    /// <param name="imageFile">Image file stream</param>
    /// <param name="fileName">Original filename</param>
    /// <returns>Relative path to the saved image</returns>
    private async Task<string> SaveUserImageAsync(string userId, Stream imageFile, string fileName)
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
            var uniqueFileName = $"{userId}_{Guid.NewGuid()}{extension}";
            var relativePath = Path.Combine(UserImagesFolder, uniqueFileName);
            var fullPath = Path.Combine(_environment.WebRootPath, relativePath);

            // Save the file
            using (var fileStream = new FileStream(fullPath, FileMode.Create))
            {
                // No need to reset position - stream from IBrowserFile is already at position 0
                // and may not support seeking (non-seekable stream)
                await imageFile.CopyToAsync(fileStream);
            }

            _logger.LogInformation("Saved user image: {ImagePath}", relativePath);

            // Return path with forward slashes for web URLs
            return "/" + relativePath.Replace("\\", "/");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error saving user image");
            throw;
        }
    }

    /// <summary>
    /// Deletes a user's profile image from the file system
    /// </summary>
    /// <param name="imagePath">Relative path to the image</param>
    private void DeleteUserImage(string imagePath)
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
                _logger.LogInformation("Deleted user image: {ImagePath}", imagePath);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting user image: {ImagePath}", imagePath);
            // Don't throw - image deletion failure shouldn't prevent user deletion
        }
    }

    /// <summary>
    /// Searches users by name or email
    /// </summary>
    /// <param name="searchTerm">Search term</param>
    /// <returns>List of matching users</returns>
    public async Task<List<User>> SearchUsersAsync(string searchTerm)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return await GetAllUsersAsync();
            }

            var term = searchTerm.ToLower();
            return await _context.Users
                .Where(u => u.FirstName.ToLower().Contains(term) ||
                           u.LastName.ToLower().Contains(term) ||
                           u.Email.ToLower().Contains(term))
                .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error searching users with term: {SearchTerm}", searchTerm);
            throw;
        }
    }

    /// <summary>
    /// Validates image file
    /// </summary>
    /// <param name="fileName">File name</param>
    /// <param name="fileSize">File size in bytes</param>
    /// <returns>Error message if invalid, null if valid</returns>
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
}
