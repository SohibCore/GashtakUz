using GashtakUz.Application.Penalties.Commands.CreatePenalty;
using GashtakUz.Application.Penalties.Commands.DeletePenalty;
using GashtakUz.Application.Penalties.Commands.UpdatePanlty;
using GashtakUz.Application.Penalties.Dtos;
using GashtakUz.Application.Penalties.Queries.GetById;
using GashtakUz.Application.Penalties.Queries.GetList;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace GashtakUz.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class PenaltyController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PenaltyController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet]
        public async Task<ActionResult> GetList([FromQuery] PenaltyFilterDto filter)
        {
            var result = await _mediator.Send(new GetListQuery(filter));

            if (result is null || result.Count() == 0)
                return NotFound("Penalty not found");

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
                return NotFound("Penalty not found");

            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreatePenaltyDlDto dto, CancellationToken cancellation)
        {
            var result = await _mediator.Send(new CreatePenaltyCommand(dto), cancellation);
            return CreatedAtAction(nameof(Get), new { id = result.Id }, result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPatch]
        public async Task<ActionResult> Update([FromBody] UpdatePenaltyDlDto dto, CancellationToken cancellation)
        {
            var result = await _mediator.Send(new UpdatePenaltyCommand(dto), cancellation);
            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpDelete("{Id}")]
        public async Task<ActionResult> Delete([FromRoute] long Id, CancellationToken cancellation)
        {
            var result = await _mediator.Send(new DeletePenaltyCommand(Id), cancellation);
            return Ok(result);
        }
    }
}
