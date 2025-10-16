using DemoApi.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DemoApi.Features.News.Commands
{
    public record DeleteNewsCommand(int Id) : IRequest<bool>;

    public class DeleteNewsHandler : IRequestHandler<DeleteNewsCommand, bool>
    {
        private readonly AppDbContext _context;

        public DeleteNewsHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> Handle(DeleteNewsCommand request, CancellationToken cancellationToken)
        {
            var news = await _context.News.FirstOrDefaultAsync(n => n.Id == request.Id, cancellationToken);

            if (news == null)
                return false;

            _context.News.Remove(news);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
