using MediatR;
using Microsoft.AspNetCore.Mvc;
using GashtakUz.Application.PenaltyRules.Dtos;
using GashtakUz.Application.PenaltyRules.Queries.GetById;
using GashtakUz.Application.PenaltyRules.Queries.GetList;
using GashtakUz.Application.PenaltyRules.Commands.CreatePenaltyRule;
using GashtakUz.Application.PenaltyRules.Commands.DeletePenaltyRule;
using GashtakUz.Application.PenaltyRules.Commands.UpdatePenaltyRule;

namespace GashtakUz.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class PenaltyRuleController : ControllerBase
    {
        private readonly IMediator _mediator;
        public PenaltyRuleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet]
        public async Task<ActionResult> GetList([FromQuery] PenaltyRuleFilterDto filter)
        {
            var result = await _mediator.Send(new GetListQuery(filter));

            if (result is null || result.Count == 0)
                return NotFound("Attendance not found");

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
                return NotFound("Attendance not found");

            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreatePenaltyRuleDlDto dto, CancellationToken cancellation)
        {
            var result = await _mediator.Send(new CreatePenaltyRuleCommand(dto), cancellation);
            return CreatedAtAction(nameof(Get), new { Id = result.Id }, result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPatch]
        public async Task<ActionResult> Update([FromBody] UpdatePenaltyRuleDlDto dto, CancellationToken cancellation)
        {
            var result = await _mediator.Send(new UpdatePenaltyRuleCommand(dto), cancellation);

            if (result is null)
                return NotFound("Rule not found");

            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpDelete("{Id}")]
        public async Task<ActionResult> Delete([FromRoute] long Id)
        {
            var result = await _mediator.Send(new DeletePenaltyRuleCommand(Id));
            return Ok(result);
        }

    }
}
