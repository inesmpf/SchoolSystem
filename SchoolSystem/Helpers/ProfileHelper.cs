using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using SchoolSystem.Data.Entities;
using SchoolSystem.Models;

namespace SchoolSystem.Helpers
{
    public class ProfileHelper : IProfileHelper
    {
        private readonly IUserHelper _userHelper;
        private readonly IBlobHelper _blobHelper;


        public ProfileHelper(IUserHelper userHelper, IBlobHelper blobHelper)
        {
            _userHelper = userHelper;
            _blobHelper = blobHelper;
        }


        public string? ValidateImage(IFormFile? imageFile)
        {
            if (imageFile == null || imageFile.Length == 0)
            {
                return null;
            }

            if (!imageFile.ContentType.StartsWith("image/"))
            {
                return "Please select a valid image file.";
            }

            if (imageFile.Length > 5 * 1024 * 1024)
            {
                return "The image must be smaller than 5 MB.";
            }

            return null;
        }


        public string? GetImageFullPath(Guid imageId)
        {
            if (imageId == Guid.Empty)
            {
                return null;
            }

            return _blobHelper.GetBlobSasUrl(imageId, "profiles");
        }


        public async Task<IdentityResult> UpdateProfileAsync(User user, ProfileViewModel model)
        {
            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.PhoneNumber = model.PhoneNumber;

            Guid oldImageId = user.ImageId;
            Guid newImageId = Guid.Empty;

            if (model.ImageFile != null && model.ImageFile.Length > 0)
            {
                newImageId = await _blobHelper.UploadBlobAsync(model.ImageFile, "profiles");

                user.ImageId = newImageId;
            }

            var result = await _userHelper.UpdateUserAsync(user);

            if (result.Succeeded)
            {
                if (newImageId != Guid.Empty && oldImageId != Guid.Empty)
                {
                    await _blobHelper.DeleteBlobAsync(oldImageId, "profiles");
                }

                return result;
            }

            if (newImageId != Guid.Empty)
            {
                await _blobHelper.DeleteBlobAsync(newImageId, "profiles");

                user.ImageId = oldImageId;
            }

            return result;
        }
    }
}