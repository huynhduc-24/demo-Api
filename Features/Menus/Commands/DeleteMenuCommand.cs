using DemoApi.Data;
using MediatR;

namespace DemoApi.Features.Menus.Commands
{
    public record DeleteMenuCommand(int Id) : IRequest<bool>;

    public class DeleteMenuHandler(AppDbContext context) : IRequestHandler<DeleteMenuCommand, bool>
    {
        public async Task<bool> Handle(DeleteMenuCommand request, CancellationToken cancellationToken)
        {
            var menu = await context.Menus.FindAsync(new object[] { request.Id }, cancellationToken);
            if (menu == null) return false;

            context.Menus.Remove(menu);
            await context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
