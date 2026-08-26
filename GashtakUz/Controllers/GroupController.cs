using MediatR;
using Microsoft.AspNetCore.Mvc;
using GashtakUz.Application.Groups.Dtos;
using GashtakUz.Application.Groups.Queries.GetById;
using GashtakUz.Application.Groups.Queries.GetList;
using GashtakUz.Application.Groups.Commands.CreateGroup;
using GashtakUz.Application.Groups.Commands.DeleteGroup;
using GashtakUz.Application.Groups.Commands.UpdateGroup;

namespace GashtakUz.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class GroupController : ControllerBase
    {
        private readonly IMediator _mediator;
        public GroupController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet]
        public async Task<ActionResult> GetList([FromQuery] GroupFilterDto filter)
        {
            var result = await _mediator.Send(new GetListQuery(filter));

            if (result is null || result.Count() == 0)
                return NotFound("Group not found");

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
                return NotFound("Group not found");

            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateGroupDlDto dto, CancellationToken cancellation)
        {
            var result = await _mediator.Send(new CreateGroupCommand(dto), cancellation);
            return CreatedAtAction(nameof(Get), new { Id = result.Id }, result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPatch]
        public async Task<ActionResult> Update([FromBody] UpdateGroupDlDto dto, CancellationToken cancellation)
        {
            var result = await _mediator.Send(new UpdateGroupCommand(dto), cancellation);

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
            var result = await _mediator.Send(new DeleteGroupCommand(Id), cancellation);
            return Ok(result);
        }
    }
}
