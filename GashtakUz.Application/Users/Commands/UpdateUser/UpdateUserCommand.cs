using GashtakUz.Application.Users.Dtos;
using MediatR;

namespace GashtakUz.Application.Users.Commands.UpdateUser
{
    public record UpdateUserCommand(UpdateUserDlDto dto) : IRequest<UserDto>;
}
