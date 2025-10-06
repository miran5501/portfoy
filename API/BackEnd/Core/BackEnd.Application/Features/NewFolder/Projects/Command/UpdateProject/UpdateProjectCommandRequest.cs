using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Application.Features.NewFolder.Projects.Command.UpdateProject
{
    public class UpdateProjectCommandRequest : IRequest<Unit>
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string LongDescription { get; set; } = string.Empty;
        public Guid CategoryId { get; set; }

        public IList<Guid> TeknolojiIds { get; set; }
    }
}
