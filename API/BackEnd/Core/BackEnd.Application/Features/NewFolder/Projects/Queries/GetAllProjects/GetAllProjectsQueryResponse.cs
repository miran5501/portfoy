using BackEnd.Application.DTOs;
using BackEnd.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Application.Features.NewFolder.Projects.Queries.GetAllProjects
{
    public class GetAllProjectsQueryResponse
    {
        public string Title { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty;
        public string LongDescription { get; set; } = string.Empty;

        public CategoryDto Category { get; set; }
    }
}
