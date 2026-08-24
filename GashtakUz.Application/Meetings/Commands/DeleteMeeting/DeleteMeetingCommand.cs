using MediatR;

namespace GashtakUz.Application.Meetings.Commands.DeleteMeeting
{
    public record DeleteMeetingCommand(long Id) : IRequest<bool>;
}
