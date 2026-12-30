using Application.ApiContracts.Brand.Responses;
using Application.Interfaces.Repositories;
using Application.Interfaces.Repositories.Brand;
using Domain.Constants;
using Domain.Primitives;
using Infrastructure.DBContexts;
using Microsoft.EntityFrameworkCore;
using Sieve.Models;
using Sieve.Services;
using System.Globalization;
using System.Text.Json;
using BrandEntity = Domain.Entities.Brand;

namespace Infrastructure.Repositories.Brand;

public class BrandReadRepository(
    ApplicationDBContext context,
    ISievePaginator paginator,
    ISieveProcessor sieveProcessor) : IBrandReadRepository
{
    public Task<PagedResult<TResponse>> GetPagedAsync<TResponse>(
        SieveModel sieveModel,
        DataFetchMode mode = DataFetchMode.ActiveOnly,
        CancellationToken cancellationToken = default)
    {
        var query = GetQueryable(mode);
        return paginator.ApplyAsync<BrandEntity, TResponse>(query, sieveModel, mode, cancellationToken);
    }

    public Task<List<BrandEntity>> GetFilteredListAsync(
        SieveModel sieveModel,
        DataFetchMode mode = DataFetchMode.ActiveOnly,
        CancellationToken cancellationToken = default)
    {
        var query = GetQueryable(mode).AsNoTracking();
        var filteredQuery = sieveProcessor.Apply(sieveModel, query, applyPagination: false);
        return filteredQuery.ToListAsync(cancellationToken);
    }

    public Task<IEnumerable<BrandEntity>> GetAllAsync(
        CancellationToken cancellationToken,
        DataFetchMode mode = DataFetchMode.ActiveOnly)
    {
        return context.GetQuery<BrandEntity>(mode)
            .AsNoTracking()
            .ToListAsync(cancellationToken)
            .ContinueWith<IEnumerable<BrandEntity>>(t => t.Result, cancellationToken);
    }

    public Task<BrandEntity?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken,
        DataFetchMode mode = DataFetchMode.ActiveOnly)
    {
        return context.GetQuery<BrandEntity>(mode)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken)
            .ContinueWith(t => t.Result, cancellationToken);
    }

    public Task<IEnumerable<BrandEntity>> GetByIdAsync(
        IEnumerable<int> ids,
        CancellationToken cancellationToken,
        DataFetchMode mode = DataFetchMode.ActiveOnly)
    {
        return context.GetQuery<BrandEntity>(mode)
            .Where(b => ids.Contains(b.Id))
            .ToListAsync(cancellationToken)
            .ContinueWith<IEnumerable<BrandEntity>>(t => t.Result, cancellationToken);
    }

    public Task<List<BrandEntity>> GetByNameAsync(
        string name,
        CancellationToken cancellationToken,
        DataFetchMode dataFetchMode = DataFetchMode.ActiveOnly)
    {
        return context.GetQuery<BrandEntity>(dataFetchMode).Where(b => b.Name == name).ToListAsync(cancellationToken);
    }

    internal IQueryable<BrandEntity> GetQueryable(DataFetchMode mode = DataFetchMode.ActiveOnly)
    {
        return context.GetQuery<BrandEntity>(mode);
    }
}
