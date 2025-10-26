using AeroTool_API.Entity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AeroTool_API.Data
{
    public class SqlToolRepository : IToolRepository
    {
        // Private field to hold the database context
        private readonly AppDbContext _context;

        // Dependency Injection: The AppDbContext is injected here
        public SqlToolRepository(AppDbContext context)
        {
            _context = context;
        }

        // -------------------------
        // Public Tool Catalog Implementation (Read-Only)
        // -------------------------

        public async Task<IEnumerable<Tool>> GetAllToolsAsync()
        {
            // Use ToListAsync() to fetch all data asynchronously.
            return await _context.Tools.AsNoTracking().ToListAsync();
        }

        public async Task<Tool?> GetToolByIdAsync(int id)
        {
            // Finds a single tool by its primary key (Id).
            return await _context.Tools.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
        }

        // -------------------------
        // Admin CRUD Implementation
        // -------------------------

        public async Task AddToolAsync(Tool tool)
        {
            // Mark the entity to be added to the database on SaveChanges
            await _context.Tools.AddAsync(tool);
        }

        public Task UpdateToolAsync(Tool tool)
        {
            // EF Core tracks the entity, so we just mark it as modified.
            // Note: Since this doesn't call SaveChanges, we can return Task.CompletedTask
            _context.Tools.Update(tool);
            return Task.CompletedTask;
        }

        public async Task DeleteToolAsync(int id)
        {
            var tool = await _context.Tools.FindAsync(id);
            if (tool != null)
            {
                // Mark the entity for deletion on SaveChanges
                _context.Tools.Remove(tool);
            }
        }

        public async Task<bool> SaveChangesAsync()
        {
            // Executes all tracked changes (Add, Update, Delete) to the database
            return await _context.SaveChangesAsync() >= 0;
        }
    }
}