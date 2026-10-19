using Microsoft.AspNetCore.Identity;
using SchoolSystem.Data.Entities;
using SchoolSystem.Models;

namespace SchoolSystem.Helpers
{
    public interface IProfileHelper
    {
        string? ValidateImage(IFormFile? imageFile);

        string? GetImageFullPath(Guid imageId);

        Task<IdentityResult> UpdateProfileAsync(User user, ProfileViewModel model);
    }
}