using BackEnd.Application.DTOs;
using BackEnd.Application.Interfaces.AutoMapper;
using BackEnd.Application.Interfaces.UnitOfWorks;
using BackEnd.Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BackEnd.Application.Features.NewFolder.Projects.Queries.GetAllProjects
{
    public class GetAllProjectsQueryHandler : IRequestHandler<GetAllProjectsQueryRequest, IList<GetAllProjectsQueryResponse>>
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        public GetAllProjectsQueryHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }
        public async Task<IList<GetAllProjectsQueryResponse>> Handle(GetAllProjectsQueryRequest request, CancellationToken cancellationToken)
        {
            var projects = await unitOfWork.GetReadRepository<Project>().GetAllAsync(include:x=>x.Include(c=>c.Category));

            var category = mapper.Map<CategoryDto, Category>(new Category());

            var map = mapper.Map<GetAllProjectsQueryResponse, Project>(projects);

            //return map;
            throw new Exception("hata mesajı" );
        }
    }
}
