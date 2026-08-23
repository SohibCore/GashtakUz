using MediatR;

namespace GashtakUz.Application.Meetings.Commands.DeleteMeeting
{
    public record DeleteMeetingCommand(int Id) : IRequest<bool>;
}
