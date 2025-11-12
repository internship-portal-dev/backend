using InternManager.Common.Utils;
using InternManager.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace InternManager.Features.Organization.AddFaculty
{
    public class AddFacultyHandler : IRequestHandler<AddFacultyCommand, BaseResponse>
    {
        private readonly InternManagerContext _dbContext;

        public AddFacultyHandler(InternManagerContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BaseResponse> Handle(AddFacultyCommand request, CancellationToken cancellationToken)
        {
            var existingFaculty = await _dbContext.Faculties
                .AnyAsync(f => f.Name == request.Name, cancellationToken);

            if (existingFaculty)
                return new BaseResponse { Message = "Tên khoa đã tồn tại" };

            var newFaculty = new Models.Faculty
            {
                Name = request.Name
            };

            await _dbContext.Faculties.AddAsync(newFaculty, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);

            return new BaseResponse
            {
                Success = true,
                Message = "Thêm khoa thành công"
            };
        }
    }
}
