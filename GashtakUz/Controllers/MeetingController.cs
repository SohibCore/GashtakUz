using MediatR;
using Microsoft.AspNetCore.Mvc;
using GashtakUz.Application.Meetings.Dtos;
using GashtakUz.Application.Meetings.Queries.GetById;
using GashtakUz.Application.Meetings.Queries.GetList;
using GashtakUz.Application.Meetings.Commands.CreateMeeting;
using GashtakUz.Application.Meetings.Commands.DeleteMeeting;
using GashtakUz.Application.Meetings.Commands.UpdateMeeting;

namespace GashtakUz.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class MeetingController : ControllerBase
    {
        private readonly IMediator _mediator;
        public MeetingController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet]
        public async Task<ActionResult> GetList([FromQuery] MeetingFilterDto filter)
        {
            var result = await _mediator.Send(new GetListQuery(filter));

            if (result is null || result.Count() == 0)
                return NotFound("Meeting not found");

            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet("{Id}")]
        public async Task<ActionResult> Get([FromRoute] long Id)
        {
            var result = await _mediator.Send(new GetByIdQuery(Id));

            if (result is null)
                return NotFound("Meeting not found");

            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateMeetingDlDto dto, CancellationToken cancellation)
        {
            var result = await _mediator.Send(new CreateMeetingCommand(dto), cancellation);
            return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPatch]
        public async Task<ActionResult> Update([FromBody] UpdateMeetingDlDto dto, CancellationToken cancellation)
        {
            var result = await _mediator.Send(new UpdateMeetingCommand(dto), cancellation);

            if (result is null)
                return NotFound("Not found");

            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpDelete("{Id}")]
        public async Task<ActionResult> Delete([FromRoute] long Id, CancellationToken cancellation)
        {
            var result = await _mediator.Send(new DeleteMeetingCommand(Id), cancellation);
            return Ok(result);
        }
    }
}
