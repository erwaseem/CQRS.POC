using CQRS_P.Data;
using CQRS_P.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CQRS_P.CQRS.Queries
{
    public class GetUserByIdHandler : IRequestHandler<GetUserByIdQuery, UserDTO>
    {
        private readonly AppDbContext _context;

        public GetUserByIdHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserDTO> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == request.Id);
            return user == null ? null! : new UserDTO { Name = user.Name, Email = user.Email };
        }
    }
}
