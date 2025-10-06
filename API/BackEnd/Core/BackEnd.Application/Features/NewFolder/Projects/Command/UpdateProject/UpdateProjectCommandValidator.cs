using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Application.Features.NewFolder.Projects.Command.UpdateProject
{
    public class UpdateProjectCommandValidator : AbstractValidator<UpdateProjectCommandRequest>
    {
        public UpdateProjectCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty();

            RuleFor(x => x.Title)
                .NotEmpty()
                .WithName("Başlık");

            RuleFor(x => x.ShortDescription)
                .NotEmpty()
                .WithName("Açıklama");

            RuleFor(x => x.CategoryId)
                .NotEmpty()
                .WithName("Kategori");

            RuleFor(x => x.TeknolojiIds)
                .NotEmpty()
                .Must(Teknoloji => Teknoloji.Any())
                .WithName("Teknoloji");

            RuleFor(x => x.LongDescription)
                .NotEmpty()
                .WithName("Uzun Açıklama");
        }
    }
}
