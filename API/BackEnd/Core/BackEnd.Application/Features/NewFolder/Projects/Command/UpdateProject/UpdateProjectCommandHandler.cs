using BackEnd.Application.Interfaces.AutoMapper;
using BackEnd.Application.Interfaces.UnitOfWorks;
using BackEnd.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Application.Features.NewFolder.Projects.Command.UpdateProject
{
    public class UpdateProjectCommandHandler : IRequestHandler<UpdateProjectCommandRequest , Unit>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        public UpdateProjectCommandHandler(IUnitOfWork unitOfWork , IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }
        public async Task<Unit> Handle(UpdateProjectCommandRequest request, CancellationToken cancellationToken)
        {
            var project = await unitOfWork.GetReadRepository<Project>().GetAsync(x => x.Id == request.Id && !x.IsDeleted);
            var map = mapper.Map<Project, UpdateProjectCommandRequest>(request);
            var projectTeknolojiler = await unitOfWork.GetReadRepository<ProjectTeknoloji>()
                .GetAllAsync(x => x.ProjectId == project.Id);

            await unitOfWork.GetWriteRepository<ProjectTeknoloji>()
                .HardDeleteRangeAsync(projectTeknolojiler);

            foreach (var teknolojiId in request.TeknolojiIds)
            {
                await unitOfWork.GetWriteRepository<ProjectTeknoloji>()
                    .AddAsync(new() { TeknolojiId = teknolojiId, ProjectId = project.Id });
            }

            await unitOfWork.GetWriteRepository<Project>().UpdateAsync(map);
            await unitOfWork.SaveAsync();

            return Unit.Value;
        }
    }
}
