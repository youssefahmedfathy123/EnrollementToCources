using Application.Auth.Command;
using Application.Auth.Query;
using Application.HrSystem.Command.Create;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Controllers.Base;

namespace Presentation.Controllers.Auth
{
    public class AuthController : ApiController
    {
        [Authorize(Roles = "Coordinator")]
        [HttpPost("R")]
        public async Task<IActionResult> RegisterByHr([FromForm] RegisterByHrCommand input, CancellationToken cancellationToken)
        {
            var result = await Sender.Send(input, cancellationToken);

            if (result.IsSuccess)
                return Ok(result.Value);

            return BadRequest(new { Errors = result.Error });

        }

        [AllowAnonymous]
        [HttpPost]
        public async Task<IActionResult> Login([FromForm] LoginQuery input, CancellationToken cancellationToken)
        {
            var result = await Sender.Send(input, cancellationToken);

            if (result.IsSuccess)
                return Ok(result.Value);

            return BadRequest(new { Errors = result.Error });

        }



    }
}
