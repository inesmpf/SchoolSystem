using Microsoft.AspNetCore.Identity;
using SchoolSystem.Data.Entities;
using SchoolSystem.Models;

namespace SchoolSystem.Helpers
{
    public interface IProfileHelper
    {
        /// <summary>
        /// Validates a profile image
        /// </summary>
        /// <param name="imageFile">Image file</param>
        /// <returns>Validation message</returns>
        string? ValidateImage(IFormFile? imageFile);

        /// <summary>
        /// Gets the profile image path
        /// </summary>
        /// <param name="imageId">Image ID</param>
        /// <returns>Image path</returns>
        string? GetImageFullPath(Guid imageId);

        /// <summary>
        /// Updates a user profile
        /// </summary>
        /// <param name="user">User</param>
        /// <param name="model">Profile data</param>
        /// <returns>Identity result</returns>
        Task<IdentityResult> UpdateProfileAsync(User user, ProfileViewModel model);
    }
}