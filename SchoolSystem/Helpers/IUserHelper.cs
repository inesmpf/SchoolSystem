using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using SchoolSystem.Data.Entities;
using SchoolSystem.Models;

namespace SchoolSystem.Helpers
{
    public interface IUserHelper
    {
        /// <summary>
        /// Gets a user by email
        /// </summary>
        /// <param name="email">User email</param>
        /// <returns>User</returns>
        Task<User?> GetUserByEmailAsync(string email);

        /// <summary>
        /// Adds a user with a password
        /// </summary>
        /// <param name="user">User</param>
        /// <param name="password">Password</param>
        /// <returns>Identity result</returns>
        Task<IdentityResult> AddUserAsync(User user, string password);

        /// <summary>
        /// Adds a user without a password
        /// </summary>
        /// <param name="user">User</param>
        /// <returns>Identity result</returns>
        Task<IdentityResult> AddUserAsync(User user);

        /// <summary>
        /// Logs in a user
        /// </summary>
        /// <param name="model">Login data</param>
        /// <returns>Sign in result</returns>
        Task<SignInResult> LoginAsync(LoginViewModel model);

        /// <summary>
        /// Logs out the current user
        /// </summary>
        /// <returns>Task</returns>
        Task LogoutAsync();

        /// <summary>
        /// Updates a user
        /// </summary>
        /// <param name="user">User</param>
        /// <returns>Identity result</returns>
        Task<IdentityResult> UpdateUserAsync(User user);

        /// <summary>
        /// Changes a user password
        /// </summary>
        /// <param name="user">User</param>
        /// <param name="oldPassword">Old password</param>
        /// <param name="newPassword">New password</param>
        /// <returns>Identity result</returns>
        Task<IdentityResult> ChangePasswordAsync(User user, string oldPassword, string newPassword);

        /// <summary>
        /// Checks if a role exists
        /// </summary>
        /// <param name="roleName">Role name</param>
        /// <returns>Task</returns>
        Task CheckRoleAsync(string roleName);

        /// <summary>
        /// Adds a user to a role
        /// </summary>
        /// <param name="user">User</param>
        /// <param name="roleName">Role name</param>
        /// <returns>Task</returns>
        Task AddUserToRoleAsync(User user, string roleName);

        /// <summary>
        /// Checks if a user belongs to a role
        /// </summary>
        /// <param name="user">User</param>
        /// <param name="roleName">Role name</param>
        /// <returns>True or false</returns>
        Task<bool> IsUserInRoleAsync(User user, string roleName);

        /// <summary>
        /// Validates a user password
        /// </summary>
        /// <param name="user">User</param>
        /// <param name="password">Password</param>
        /// <returns>Sign in result</returns>
        Task<SignInResult> ValidatePasswordAsync(User user, string password);

        /// <summary>
        /// Generates an email confirmation token
        /// </summary>
        /// <param name="user">User</param>
        /// <returns>Confirmation token</returns>
        Task<string> GenerateEmailConfirmationTokenAsync(User user);

        /// <summary>
        /// Confirms a user email
        /// </summary>
        /// <param name="user">User</param>
        /// <param name="token">Confirmation token</param>
        /// <returns>Identity result</returns>
        Task<IdentityResult> ConfirmEmailAsync(User user, string token);

        /// <summary>
        /// Gets a user by ID
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <returns>User</returns>
        Task<User?> GetUserByIdAsync(string userId);

        /// <summary>
        /// Generates a password reset token
        /// </summary>
        /// <param name="user">User</param>
        /// <returns>Password reset token</returns>
        Task<string> GeneratePasswordResetTokenAsync(User user);

        /// <summary>
        /// Resets a user password
        /// </summary>
        /// <param name="user">User</param>
        /// <param name="token">Reset token</param>
        /// <param name="password">New password</param>
        /// <returns>Identity result</returns>
        Task<IdentityResult> ResetPasswordAsync(User user, string token, string password);

        /// <summary>
        /// Gets all users
        /// </summary>
        /// <returns>Users</returns>
        IQueryable<User> GetAllUsers();

        /// <summary>
        /// Gets the user role
        /// </summary>
        /// <param name="user">User</param>
        /// <returns>Role name</returns>
        Task<string> GetUserRoleAsync(User user);

        /// <summary>
        /// Gets the available roles
        /// </summary>
        /// <returns>Roles</returns>
        IEnumerable<SelectListItem> GetComboRoles();

        /// <summary>
        /// Removes a user from a role
        /// </summary>
        /// <param name="user">User</param>
        /// <param name="roleName">Role name</param>
        /// <returns>Task</returns>
        Task RemoveUserFromRoleAsync(User user, string roleName);

        /// <summary>
        /// Gets a managed user by ID
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <returns>User</returns>
        Task<User?> GetManagedUserByIdAsync(string userId);

        /// <summary>
        /// Gets all managed users
        /// </summary>
        /// <returns>Users</returns>
        Task<List<User>> GetManagedUsersAsync();

        /// <summary>
        /// Deletes a user
        /// </summary>
        /// <param name="user">User</param>
        /// <returns>Identity result</returns>
        Task<IdentityResult> DeleteUserAsync(User user);
    }
}