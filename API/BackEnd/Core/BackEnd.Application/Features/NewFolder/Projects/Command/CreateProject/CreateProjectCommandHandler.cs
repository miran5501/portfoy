using BackEnd.Application.Interfaces.UnitOfWorks;
using BackEnd.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Application.Features.NewFolder.Projects.Command.CreateProject
{
    public class CreateProjectCommandHandler : IRequestHandler<CreateProjectCommandRequest, Unit>
    {
        private readonly IUnitOfWork unitOfWork;
        public CreateProjectCommandHandler(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public async Task<Unit> Handle(CreateProjectCommandRequest request, CancellationToken cancellationToken)
        {
            Project project = new(request.Title, request.ShortDescription, request.LongDescription, request.CategoryId);

            await unitOfWork.GetWriteRepository<Project>().AddAsync(project);
            if (await unitOfWork.SaveAsync() > 0)
            {
                foreach (var teknolojiId in request.TeknolojiIds)
                {
                    await unitOfWork.GetWriteRepository<ProjectTeknoloji>().AddAsync(new()
                    {
                        ProjectId = project.Id,
                        TeknolojiId = teknolojiId,
                    });
                }

                await unitOfWork.SaveAsync();
            }

            return Unit.Value;
        }
    }
}