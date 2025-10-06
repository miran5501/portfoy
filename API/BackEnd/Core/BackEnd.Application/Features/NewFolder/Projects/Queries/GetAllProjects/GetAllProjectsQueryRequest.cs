using MediatR;


namespace BackEnd.Application.Features.NewFolder.Projects.Queries.GetAllProjects
{
    public class GetAllProjectsQueryRequest : IRequest<IList<GetAllProjectsQueryResponse>>
    {
    }
}
