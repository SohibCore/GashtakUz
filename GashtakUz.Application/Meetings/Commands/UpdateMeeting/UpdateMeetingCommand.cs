using MediatR;
using GashtakUz.Application.Meetings.Dtos;

namespace GashtakUz.Application.Meetings.Commands.UpdateMeeting
{
    public record UpdateMeetingCommand(UpdateMeetingDlDto dto) : IRequest<MeetingDto>;
}
