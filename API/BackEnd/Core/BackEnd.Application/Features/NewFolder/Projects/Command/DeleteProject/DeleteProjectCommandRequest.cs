using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Application.Features.NewFolder.Projects.Command.DeleteProject
{
    public class DeleteProjectCommandRequest : IRequest<Unit>
    {
        public Guid Id { get; set; }
    }
}
