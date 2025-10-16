using DemoApi.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DemoApi.Features.News.Queries
{
    public record GetNewsByIdQuery(int Id) : IRequest<DemoApi.Models.News>;

    public class GetNewsByIdHandler : IRequestHandler<GetNewsByIdQuery, DemoApi.Models.News>
    {
        private readonly AppDbContext _context;

        public GetNewsByIdHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DemoApi.Models.News> Handle(GetNewsByIdQuery request, CancellationToken cancellationToken)
        {
            var news = await _context.News
                .Include(n => n.Menu)
                .FirstOrDefaultAsync(n => n.Id == request.Id, cancellationToken);

            if (news == null)
                throw new Exception("News not found");

            return news;
        }
    }
}
