using Application.Command.Create;
using Application.Command.Delete;
using Application.Command.Update;
using Application.Cource.Query.Get;
using Application.HrSystem.Command.Create;
using Application.HrSystem.Command.Delete;
using Application.HrSystem.Command.Edit;
using Application.HrSystem.Query.Read;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Controllers.Base;

namespace Presentation.Controllers.Cource
{
    internal class CourceController : ApiController
    {
        [Authorize(Roles ="Coordinator")]
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateCourseDto input, CancellationToken cancellationToken)
        {
            return Ok(await Sender.Send(input, cancellationToken));

        }


        [Authorize(Roles = "Coordinator")]
        [HttpPut]
        public async Task<IActionResult> Edit([FromForm] UpdateCourceDto input, CancellationToken cancellationToken)
        {
            var result = await Sender.Send(input, cancellationToken);

            if (result.IsSuccess)
                return Ok(result.Value);

            return BadRequest(new { Errors = result.Error });

        }


        [Authorize(Roles = "Coordinator")]
        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody] DeleteCource id, CancellationToken cancellationToken)
        {
            var result = await Sender.Send(id, cancellationToken);

            if (result.IsSuccess)
                return Ok(result.Value);

            return BadRequest(new { Errors = result.Error });
        }

        [Authorize(Roles = "Coordinator,Teacher,Student")]
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            return Ok(await Sender.Send(new GetAllCources(), cancellationToken));

        }

    }
}


