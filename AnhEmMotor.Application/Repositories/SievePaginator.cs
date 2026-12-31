using Application.Interfaces.Repositories;
using Application.Sieve;
using Domain.Constants;
using Domain.Primitives;
using Mapster;
using Microsoft.EntityFrameworkCore;
using Sieve.Models;
using Sieve.Services;

namespace Infrastructure.Repositories
{
    public class SievePaginator(ISieveProcessor sieveProcessor) : ISievePaginator
    {
        public async Task<PagedResult<TResponse>> ApplyAsync<TEntity, TResponse>(
            IQueryable<TEntity> query,
            SieveModel sieveModel,
            DataFetchMode? defaultSortMode = DataFetchMode.ActiveOnly,
            CancellationToken cancellationToken = default)
            where TEntity : class
        {
            if (defaultSortMode.HasValue)
            {
                SieveHelper.ApplyDefaultSorting(sieveModel, defaultSortMode.Value);
            }
            var noTrackingQuery = query.AsNoTrackingWithIdentityResolution();
            var totalCount = await sieveProcessor
                .Apply(sieveModel, noTrackingQuery, applyPagination: false)
                .CountAsync(cancellationToken)
                .ConfigureAwait(false);
            var pagedQuery = sieveProcessor.Apply(sieveModel, noTrackingQuery);
            var entities = await pagedQuery
                .ToListAsync(cancellationToken)
                .ConfigureAwait(false);
            var responses = entities.Adapt<List<TResponse>>();
            return new PagedResult<TResponse>(responses, totalCount, sieveModel.Page ?? 1, sieveModel.PageSize ?? 10);
        }
    }
}
