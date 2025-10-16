using DemoApi.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DemoApi.Features.News.Commands
{
    public record UpdateNewsCommand(int Id, string Title, string Content, int MenuId) : IRequest<DemoApi.Models.News>;

    public class UpdateNewsHandler : IRequestHandler<UpdateNewsCommand, DemoApi.Models.News>
    {
        private readonly AppDbContext _context;

        public UpdateNewsHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DemoApi.Models.News> Handle(UpdateNewsCommand request, CancellationToken cancellationToken)
        {
            var news = await _context.News.FirstOrDefaultAsync(n => n.Id == request.Id, cancellationToken);

            if (news == null)
                throw new Exception("News not found");

            news.Title = request.Title;
            news.Content = request.Content;
            news.MenuId = request.MenuId;

            await _context.SaveChangesAsync(cancellationToken);
            return news;
        }
    }
}
