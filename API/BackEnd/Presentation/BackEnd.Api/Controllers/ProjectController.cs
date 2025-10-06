using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MediatR;
using BackEnd.Application.Features.NewFolder.Projects.Queries.GetAllProjects;
using BackEnd.Application.Features.NewFolder.Projects.Command.CreateProject;
using BackEnd.Application.Features.NewFolder.Projects.Command.UpdateProject;
using BackEnd.Application.Features.NewFolder.Projects.Command.DeleteProject;

namespace BackEnd.Api.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        private readonly IMediator mediator;

        public ProjectController(IMediator mediator)
        {
            this.mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPrjects()
        {
            var response = await mediator.Send(new GetAllProjectsQueryRequest());
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateProject(CreateProjectCommandRequest request)
        {
            await mediator.Send(request);

            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> UpdateProject(UpdateProjectCommandRequest request)
        {
            await mediator.Send(request);

            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> DeleteProject(DeleteProjectCommandRequest request)
        {
            await mediator.Send(request);

            return Ok();
        }
    }
}
