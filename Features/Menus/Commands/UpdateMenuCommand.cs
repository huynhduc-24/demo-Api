using DemoApi.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DemoApi.Features.Menus.Commands
{
    public record UpdateMenuCommand(int Id, string Name) : IRequest<DemoApi.Models.Menu>;

    public class UpdateMenuHandler : IRequestHandler<UpdateMenuCommand, DemoApi.Models.Menu>
    {
        private readonly AppDbContext _context;

        public UpdateMenuHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DemoApi.Models.Menu> Handle(UpdateMenuCommand request, CancellationToken cancellationToken)
        {
            var menu = await _context.Menus.FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);
            if (menu == null)
                throw new Exception("Menu not found");

            menu.Name = request.Name;

            await _context.SaveChangesAsync(cancellationToken);
            return menu;
        }
    }
}
