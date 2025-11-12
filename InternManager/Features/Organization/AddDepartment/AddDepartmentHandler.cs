using InternManager.Common.Utils;
using InternManager.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InternManager.Features.Organization.AddDepartment
{
    public class AddDepartmentHandler : IRequestHandler<AddDepartmentCommand, BaseResponse>
    {
        private readonly InternManagerContext _dbContext;

        public AddDepartmentHandler(InternManagerContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BaseResponse> Handle(AddDepartmentCommand request, CancellationToken cancellationToken)
        {
            var existingDepartment = await _dbContext.Departments
                .AnyAsync(d => d.Name == request.Name, cancellationToken);

            if (existingDepartment)
                return new BaseResponse { Message = "Tên đơn vị đã tồn tại" };

            if (request.IdFaculty.HasValue)
            {
                var facultyExists = await _dbContext.Faculties
                    .AnyAsync(f => f.Id == request.IdFaculty.Value, cancellationToken);

                if (!facultyExists)
                    return new BaseResponse { Message = "Không tìm thấy khoa" };
            }

            var newDepartment = new Models.Department
            {
                Name = request.Name,
                IdFaculty = request.IdFaculty
            };

            await _dbContext.Departments.AddAsync(newDepartment, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new BaseResponse
            {
                Success = true,
                Message = "Thêm đơn vị thành công"
            };
        }
    }
}
