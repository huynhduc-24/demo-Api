using DemoApi.Data;
using MediatR;

namespace DemoApi.Features.News.Commands
{
    public record CreateNewsCommand(string Title, string Content, int MenuId) : IRequest<DemoApi.Models.News>;

    public class CreateNewsHandler : IRequestHandler<CreateNewsCommand, DemoApi.Models.News>
    {
        private readonly AppDbContext _context;

        public CreateNewsHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DemoApi.Models.News> Handle(CreateNewsCommand request, CancellationToken cancellationToken)
        {
            var news = new DemoApi.Models.News
            {
                Title = request.Title,
                Content = request.Content,
                MenuId = request.MenuId
            };

            _context.News.Add(news);
            await _context.SaveChangesAsync(cancellationToken);

            return news;
        }
    }
}
