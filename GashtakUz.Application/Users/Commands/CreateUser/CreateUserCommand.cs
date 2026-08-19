using MediatR;
using GashtakUz.Application.Users.Dtos;

namespace GashtakUz.Application.Users.Commands.CreateUser
{
    public record CreateUserCommand(CreateUserDlDto dto) : IRequest<UserDto>;
}
