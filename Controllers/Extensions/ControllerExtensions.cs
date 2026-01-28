using Microsoft.AspNetCore.Mvc;
using ServerSide.DAL.Domain;
using System.Security.Claims;

namespace ServerSide.Controllers.Extensions
{
    public static class ControllerExtensions
    {
        /// <summary>
        /// Gets the current user ID from the JWT token claims
        /// </summary>
        public static int? GetUserId(this ControllerBase controller)
        {
            var userIdClaim = controller.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return null;
            }
            return userId;
        }

        /// <summary>
        /// Gets the current user role from the JWT token claims
        /// </summary>
        public static Role? GetUserRole(this ControllerBase controller)
        {
            var roleClaim = controller.User.FindFirst(ClaimTypes.Role)?.Value;
            if (string.IsNullOrEmpty(roleClaim))
            {
                roleClaim = controller.User.FindFirst("role")?.Value ?? controller.User.FindFirst("Role")?.Value;
            }

            if (string.IsNullOrEmpty(roleClaim) || !int.TryParse(roleClaim, out int roleValue))
            {
                return null;
            }

            return (Role)roleValue;
        }

        /// <summary>
        /// Checks if the current user is an admin
        /// </summary>
        public static bool IsAdmin(this ControllerBase controller)
        {
            var role = controller.GetUserRole();
            return role.HasValue && role.Value == Role.Admin;
        }

        /// <summary>
        /// Returns an Unauthorized result if the user is not an admin
        /// </summary>
        public static IActionResult? RequireAdmin(this ControllerBase controller)
        {
            if (!controller.IsAdmin())
            {
                return controller.StatusCode(403, new { message = "Access denied. Administrator privileges required." });
            }
            return null;
        }

        /// <summary>
        /// Returns an Unauthorized result if the user ID cannot be determined
        /// </summary>
        public static IActionResult? RequireUserId(this ControllerBase controller, out int userId)
        {
            userId = 0;
            var id = controller.GetUserId();
            if (!id.HasValue)
            {
                return controller.Unauthorized(new { message = "Invalid user token" });
            }
            userId = id.Value;
            return null;
        }
    }
}
