using DemoApi.Data;
using DemoApi.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DemoApi.Features.Menus.Queries
{
    public record GetMenuByIdQuery(int Id) : IRequest<Menu?>;

    public class GetMenuByIdHandler(AppDbContext context) : IRequestHandler<GetMenuByIdQuery, Menu?>
    {
        public async Task<Menu?> Handle(GetMenuByIdQuery request, CancellationToken cancellationToken)
        {
            return await context.Menus
                .Include(m => m.NewsList)
                .FirstOrDefaultAsync(m => m.Id == request.Id, cancellationToken);
        }
    }
}
