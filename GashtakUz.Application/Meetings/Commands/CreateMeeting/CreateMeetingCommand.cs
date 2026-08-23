using MediatR;
using GashtakUz.Application.Meetings.Dtos;

namespace GashtakUz.Application.Meetings.Commands.CreateMeeting
{
    public record CreateMeetingCommand(CreateMeetingDlDto dto) : IRequest<MeetingDto>;
}
