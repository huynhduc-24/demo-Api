using DemoApi.Data;
using DemoApi.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace DemoApi.Features.Menus.Queries
{
    public record GetAllMenusQuery() : IRequest<List<Menu>>;

    public class GetAllMenusHandler(AppDbContext context) : IRequestHandler<GetAllMenusQuery, List<Menu>>
    {
        public async Task<List<Menu>> Handle(GetAllMenusQuery request, CancellationToken cancellationToken)
        {
            return await context.Menus.Include(m => m.NewsList).ToListAsync(cancellationToken);
        }
    }
}
