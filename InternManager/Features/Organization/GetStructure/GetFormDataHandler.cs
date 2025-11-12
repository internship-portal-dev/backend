using InternManager.Common.Utils;
using InternManager.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InternManager.Features.Organization.GetStructure
{
    public class GetFormDataHandler : IRequestHandler<GetFormDataQuery, BaseResponse<GetFormDataResponse>>
    {
        private readonly InternManagerContext _dbContext;

        public GetFormDataHandler(InternManagerContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BaseResponse<GetFormDataResponse>> Handle(GetFormDataQuery request, CancellationToken cancellationToken)
        {
            var faculties = await _dbContext.Faculties
                .Select(f => new Faculty { Id = f.Id, Name = f.Name })
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var departments = await _dbContext.Departments
                .Select(d => new Department { Id = d.Id, Name = d.Name, IdFaculty = d.IdFaculty })
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            var positions = await _dbContext.Positions
                .Select(p => new Position { Id = p.Id, Name = p.Name, IdDepartment = p.IdDepartment })
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return new BaseResponse<GetFormDataResponse>
            {
                Success = true,
                Data = new GetFormDataResponse()
                {
                    Faculties = faculties,
                    Departments = departments,
                    Positions = positions
                }
            };
        }
    }
}
