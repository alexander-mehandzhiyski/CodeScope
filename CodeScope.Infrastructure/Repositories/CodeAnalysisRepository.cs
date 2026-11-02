using CodeScope.Application.Abstractions;
using CodeScope.Application.Models.Filters;
using CodeScope.Domain.Entites;
using CodeScope.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CodeScope.Infrastructure.Repositories
{
    public class CodeAnalysisRepository : ICodeAnalysisRepository
    {
        private readonly ApplicationDbContext dbContext;

        public CodeAnalysisRepository(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task AddAsync(CodeAnalysis codeAnalysis)
        {
            await dbContext.CodeAnalyses.AddAsync(codeAnalysis);
            await dbContext.SaveChangesAsync();
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var analysis = await dbContext.CodeAnalyses.FirstOrDefaultAsync(ca => ca.Id == id);

            if (analysis == null)
            {
                return false;
            }

            dbContext.CodeAnalyses.Remove(analysis);

            await dbContext.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<CodeAnalysis>> GetAllAsync()
        {
            return await dbContext.CodeAnalyses
                .AsNoTracking()
                .OrderByDescending(ca => ca.CreatedAt)
                .ToListAsync();
        }

        public async Task<CodeAnalysis?> GetByIdAsync(Guid id)
        {
            return await dbContext.CodeAnalyses
                .AsNoTracking()
                .FirstOrDefaultAsync(ca=>ca.Id == id);
        }

        public async Task<(IEnumerable<CodeAnalysis> Items, int TotalCount)> GetPagesAsync(int page, int pageSize, AnalysisFilter filter)
        {
            var query = dbContext.CodeAnalyses
                .AsNoTracking()
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                query = query.Where(a =>
                    a.SourceCode.Contains(filter.SearchTerm));
            }

            if (filter.FromDate.HasValue)
            {
                query = query.Where(a =>
                    a.CreatedAt >= filter.FromDate.Value);
            }

            if (filter.ToDate.HasValue)
            {
                query = query.Where(a =>
                    a.CreatedAt <= filter.ToDate.Value);
            }

            query = filter.SortBy.ToLower() switch
            {
                "createdat" => filter.SortDescending
                    ? query.OrderByDescending(a => a.CreatedAt)
                    : query.OrderBy(a => a.CreatedAt),

                "id" => filter.SortDescending
                    ? query.OrderByDescending(a => a.Id)
                    : query.OrderBy(a => a.Id),

                _ => query.OrderByDescending(a => a.CreatedAt)
            };

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (items, totalCount);
        }
    }
}
