using AeroTool_API.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AeroTool_API.Data
{
    public interface IToolRepository
    {
        // -------------------------
        // Public Tool Catalog Methods (Read-Only)
        // -------------------------

        // Retrieves ALL tools for the technician catalog view.
        Task<IEnumerable<Tool>> GetAllToolsAsync();

        // Retrieves a single tool by ID.
        Task<Tool?> GetToolByIdAsync(int id);

        // -------------------------
        // Admin CRUD Methods
        // -------------------------

        // C - Create
        Task AddToolAsync(Tool tool);

        // U - Update
        Task UpdateToolAsync(Tool tool);

        // D - Delete
        Task DeleteToolAsync(int id);

        // Persistence: Saves changes made by Add, Update, or Delete operations
        Task<bool> SaveChangesAsync();
    }
}