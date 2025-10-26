using AeroTool_API.Entity;
using System.Threading.Tasks;

namespace AeroTool_API.Data
{
    public interface IAuthRepository
    {
        // Used to find the AdminUser during the login process (for password verification).
        Task<AdminUser?> GetAdminUserByUsernameAsync(string username);

        // Optional Best Practice: Method to check if an AdminUser exists (useful during setup).
        Task<bool> AdminUserExistsAsync(string username);
    }
}