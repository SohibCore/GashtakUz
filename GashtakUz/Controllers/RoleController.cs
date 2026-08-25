using MediatR;
using Microsoft.AspNetCore.Mvc;
using GashtakUz.Application.Users.Dtos;
using GashtakUz.Application.Roles.Dtos;
using GashtakUz.Application.Roles.Queries.GetList;
using GashtakUz.Application.Roles.Queries.GetById;
using GashtakUz.Application.Roles.Commands.CreateRole;
using GashtakUz.Application.Roles.Commands.DeleteRole;
using GashtakUz.Application.Roles.Commands.UpdateRole;

namespace GashtakUz.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class RoleController : ControllerBase
    {
        private readonly IMediator _mediator;
        public RoleController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [ProducesResponseType(typeof(List<RoleDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet]
        public async Task<ActionResult> GetList([FromQuery] RoleFilterDto filter)
        {
            var result = await _mediator.Send(new GetListQuery(filter));

            if (result is null || result.Count == 0)
                return NotFound("Role not found");

            return Ok(result);
        }

        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet("{Id}")]
        public async Task<ActionResult> Get([FromRoute] int Id)
        {
            var result = await _mediator.Send(new GetByIdQuery(Id));

            if (result is null)
                return NotFound("Role not found");

            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateRoleDlDto dto, CancellationToken cancellation)
        {
            var result = await _mediator.Send(new CreateRoleCommand(dto), cancellation);
            return CreatedAtAction(nameof(Get), new { Id = result.Id }, result);
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPatch]
        public async Task<ActionResult> Update([FromBody] UpdateRoleDlDto dto, CancellationToken cancellation)
        {
            var result = await _mediator.Send(new UpdateRoleCommand(dto), cancellation);

            if (result is null)
                return NotFound("Role not found");

            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpDelete("{Id}")]
        public async Task<ActionResult> Delete([FromRoute] int Id, CancellationToken cancellation)
        {
            var result = await _mediator.Send(new DeleteRoleCommand(Id), cancellation);
            return Ok(result);
        }
    }
}
