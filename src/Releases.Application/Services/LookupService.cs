using Releases.Application.Interfaces.Repositories;
using Releases.Application.Interfaces.Services;
using Releases.Application.Results;
using Releases.Domain.Entities;

namespace Releases.Application.Services;

public sealed class LookupService(ILookupRepository repo) : ILookupService
{
    public async Task<Result<IReadOnlyList<LookupItem>>> GetActiveAsync(string tableName)
        => Result.Ok(await repo.GetActiveAsync(tableName));

    public async Task<Result<IReadOnlyList<LookupItem>>> GetAllAsync(string tableName)
        => Result.Ok(await repo.GetAllAsync(tableName));

    public async Task<Result> CreateAsync(string tableName, string name)
    {
        var item = new LookupItem { Name = name };
        return await repo.CreateAsync(item, tableName);
    }

    public async Task<Result> UpdateAsync(string tableName, int id, string name)
    {
        var item = new LookupItem { Id = id, Name = name };
        return await repo.UpdateAsync(item, tableName);
    }

    public async Task<Result> DeactivateAsync(string tableName, int id)
        => await repo.DeactivateAsync(id, tableName);

    public async Task<Result> ReactivateAsync(string tableName, int id)
        => await repo.ReactivateAsync(id, tableName);
}
