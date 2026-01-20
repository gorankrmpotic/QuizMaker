using Contract.Repositories;
using Repository.Context;

namespace Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly QuizMakerContext _context;

        public UnitOfWork(QuizMakerContext context)
        {
            _context = context;
        }

        public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
