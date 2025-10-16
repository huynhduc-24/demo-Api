using DemoApi.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DemoApi.Features.News.Queries
{
    public record GetAllNewsQuery() : IRequest<List<DemoApi.Models.News>>;

    public class GetAllNewsHandler : IRequestHandler<GetAllNewsQuery, List<DemoApi.Models.News>>
    {
        private readonly AppDbContext _context;

        public GetAllNewsHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<DemoApi.Models.News>> Handle(GetAllNewsQuery request, CancellationToken cancellationToken)
        {
            return await _context.News.Include(n => n.Menu).ToListAsync(cancellationToken);
        }
    }
}
