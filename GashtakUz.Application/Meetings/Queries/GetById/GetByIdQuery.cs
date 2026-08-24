using MediatR;
using GashtakUz.Application.Meetings.Dtos;

namespace GashtakUz.Application.Meetings.Queries.GetById
{
    public record GetByIdQuery(long Id) : IRequest<MeetingDto>;
}
