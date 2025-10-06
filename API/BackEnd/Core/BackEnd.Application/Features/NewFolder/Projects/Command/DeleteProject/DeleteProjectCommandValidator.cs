using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Application.Features.NewFolder.Projects.Command.DeleteProject
{
    public class DeleteProjectCommandValidator : AbstractValidator<DeleteProjectCommandRequest>
    {
        public DeleteProjectCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
