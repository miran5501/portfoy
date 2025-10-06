using BackEnd.Application.Interfaces.UnitOfWorks;
using BackEnd.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Application.Features.NewFolder.Projects.Command.DeleteProject
{
    public class DeleteProjectCommandHandler : IRequestHandler<DeleteProjectCommandRequest, Unit>
    {
        private readonly IUnitOfWork unitOfWork;
        public DeleteProjectCommandHandler(IUnitOfWork unitOfWork) 
        {
            this.unitOfWork = unitOfWork;
        }
        public async Task<Unit> Handle(DeleteProjectCommandRequest request, CancellationToken cancellationToken)
        {
            var project = await unitOfWork.GetReadRepository<Project>().GetAsync(x => x.Id == request.Id && !x.IsDeleted);

            project.IsDeleted = true;

            await unitOfWork.GetWriteRepository<Project>().UpdateAsync(project);
            await unitOfWork.SaveAsync();

            return Unit.Value;
        }
    }
}
