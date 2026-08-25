using MediatR;
using Microsoft.AspNetCore.Mvc;
using GashtakUz.Application.Users.Dtos;
using GashtakUz.Application.Users.Queries.GetList;
using GashtakUz.Application.Users.Queries.GetById;
using GashtakUz.Application.Users.Commands.UpdateUser;
using GashtakUz.Application.Users.Commands.DeleteUser;
using GashtakUz.Application.Users.Commands.CreateUser;

namespace GashtakUz.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class UserController : ControllerBase
    {
        private readonly IMediator _mediator;
        public UserController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [ProducesResponseType(typeof(List<UserDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet]
        public async Task<ActionResult> GetList([FromQuery] UserFilterDto filter)
        {
            var result = await _mediator.Send(new GetListQuery(filter));

            if (result is null || result.Count == 0)
                return NotFound("User not found");

            return Ok(result);
        }

        [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpGet("{Id}")]
        public async Task<ActionResult> Get([FromRoute] long Id)
        {
            var result = await _mediator.Send(new GetByIdQuery(Id));

            if (result is null)
                return NotFound("User not found");

            return Ok(result);
        }

        [ProducesResponseType(typeof(long), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CreateUserDlDto dto, CancellationToken cancellation)
        {
            var result = await _mediator.Send(new CreateUserCommand(dto), cancellation);
            return CreatedAtAction(nameof(Get), new { Id = result.Id }, result);
        }

        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpPatch]
        public async Task<ActionResult> Update([FromBody] UpdateUserDlDto dto, CancellationToken cancellation)
        {
            var result = await _mediator.Send(new UpdateUserCommand(dto), cancellation);

            if (result is null)
                return NotFound("User not found");

            return Ok(result);
        }

        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [HttpDelete("{Id}")]
        public async Task<ActionResult> Delete([FromRoute] long Id, CancellationToken cancellation)
        {
            var result = await _mediator.Send(new DeleteUserCommand(Id), cancellation);
            return NoContent();
        }
    }
}
