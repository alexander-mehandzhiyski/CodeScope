using CodeScope.Application.Abstractions;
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
    }
}
