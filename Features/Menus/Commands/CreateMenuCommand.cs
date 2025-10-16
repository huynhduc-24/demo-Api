using DemoApi.Data;
using MediatR;

namespace DemoApi.Features.Menus.Commands
{
    public record CreateMenuCommand(string Name) : IRequest<DemoApi.Models.Menu>;

    public class CreateMenuHandler : IRequestHandler<CreateMenuCommand, DemoApi.Models.Menu>
    {
        private readonly AppDbContext _context;

        public CreateMenuHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DemoApi.Models.Menu> Handle(CreateMenuCommand request, CancellationToken cancellationToken)
        {
            var menu = new DemoApi.Models.Menu
            {
                Name = request.Name
            };

            _context.Menus.Add(menu);
            await _context.SaveChangesAsync(cancellationToken);
            return menu;
        }
    }
}
