using Application.Student.Command.Create;
using Application.Student.Command.Delete;
using Application.Student.Command.Update;
using Application.Student.Query.Get;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Presentation.Controllers.Base;

namespace Presentation.Controllers.Student
{
    [Authorize(Roles ="Coordinator")]
    internal class StudentController : ApiController
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateStudentDto input, CancellationToken cancellationToken)
        {
            return Ok(await Sender.Send(input, cancellationToken));

        }

        [HttpPut]
        public async Task<IActionResult> Edit([FromForm] UpdateStudentDto input, CancellationToken cancellationToken)
        {
            var result = await Sender.Send(input, cancellationToken);

            if (result.IsSuccess)
                return Ok(result.Value);

            return BadRequest(new { Errors = result.Error });

        }


        [HttpDelete]
        public async Task<IActionResult> Delete([FromBody] DeleteStudent id, CancellationToken cancellationToken)
        {
            var result = await Sender.Send(id, cancellationToken);

            if (result.IsSuccess)
                return Ok(result.Value);

            return BadRequest(new { Errors = result.Error });
        }


        [HttpGet]
        public async Task<IActionResult> GetAllStudents(CancellationToken cancellationToken)
        {
            return Ok(await Sender.Send(new GetAllStudents(), cancellationToken));

        }


    }
}
