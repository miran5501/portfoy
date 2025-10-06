using BackEnd.Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Application.Features.NewFolder.Projects.Command.CreateProject
{
    public class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommandRequest>
    {
        public CreateProjectCommandValidator()
        {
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
