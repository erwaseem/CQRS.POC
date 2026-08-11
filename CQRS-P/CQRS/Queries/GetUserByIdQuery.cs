using CQRS_P.Models;
using MediatR;

namespace CQRS_P.CQRS.Queries
{
    public class GetUserByIdQuery : IRequest<UserDTO>
    {
        public int Id { get; set; }
    }
}
