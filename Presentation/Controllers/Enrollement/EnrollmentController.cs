using Application.Enrollement.Command.Create;
using Application.Enrollement.Command.Delete;
using Application.Enrollement.Command.Update;
using Application.Enrollement.Query.Read;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Controllers.Base;

namespace Presentation.Controllers.Enrollement
{
    internal class EnrollmentController : ApiController
    {
        [Authorize(Roles = "Student")]
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateEnrollementDto input, CancellationToken cancellationToken)
        {
            return Ok(await Sender.Send(input, cancellationToken));

        }

        [Authorize(Roles = "Student")]
        [HttpPut]
        public async Task<IActionResult> Edit([FromForm] UpdateEnrollementDto input, CancellationToken cancellationToken)
        {
            var result = await Sender.Send(input, cancellationToken);

            if (result.IsSuccess)
                return Ok(result.Value);

            return BadRequest(new { Errors = result.Error });

        }

        [Authorize(Roles = "Coordinator,Student")]
        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody] DeleteEnrollement id, CancellationToken cancellationToken)
        {
            var result = await Sender.Send(id, cancellationToken);

            if (result.IsSuccess)
                return Ok(result.Value);

            return BadRequest(new { Errors = result.Error });
        }

        [Authorize(Roles = "Coordinator")]
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            return Ok(await Sender.Send(new GetAllEnrollements(), cancellationToken));

        }


    }
}
