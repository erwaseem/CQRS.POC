
using MediatR;

namespace CQRS_P.CQRS.Commands
{
    public class CreateUserCommand : IRequest<int>
    {
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
    }
}
