using Microsoft.EntityFrameworkCore;

namespace HRHub.Infrastructure.Data;

public static class AppDbContextExtensions
{
    /// <summary>
    /// The Status.Code value that represents "deleted". Every entity that carries a StatusId
    /// (Title, Suffix, Gender, MaritalStatus, Company, Department, Position, Employee) is
    /// "soft deleted" by its PATCH endpoint re-pointing StatusId at the Status row with this code,
    /// rather than physically removing the row.
    /// </summary>
    public const string DeletedStatusCode = "DEL";

    /// <summary>
    /// Looks up the Id of the Status row whose Code is "DEL" (the status every soft-delete PATCH
    /// endpoint points StatusId at). Returns null if no such Status exists yet - callers should
    /// surface that as a 409/400 telling the caller to create one first (e.g. POST /api/statuses
    /// with Code "DEL").
    /// </summary>
    public static async Task<int?> GetDeletedStatusIdAsync(this AppDbContext db, CancellationToken ct)
    {
        return await db.Statuses
            .Where(s => s.Code == DeletedStatusCode)
            .Select(s => (int?)s.Id)
            .FirstOrDefaultAsync(ct);
    }
}
