using AeroTool_API.Entity;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace AeroTool_API.Data
{
    public class SqlAuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;

        // Dependency Injection
        public SqlAuthRepository(AppDbContext context)
        {
            _context = context;
        }

        // -------------------------
        // Admin User/Auth Implementation
        // -------------------------

        public async Task<AdminUser?> GetAdminUserByUsernameAsync(string username)
        {
            // Find the user by username. Use AsNoTracking for read-only query.
            return await _context.AdminUsers
                .AsNoTracking()
                .FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task<bool> AdminUserExistsAsync(string username)
        {
            // Checks if any user exists with the given username.
            return await _context.AdminUsers.AnyAsync(u => u.Username == username);
        }
    }
}