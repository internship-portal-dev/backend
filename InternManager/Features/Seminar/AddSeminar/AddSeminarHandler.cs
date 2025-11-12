using InternManager.Common.Utils;
using InternManager.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Security.Claims;

namespace InternManager.Features.Seminar.AddSeminar
{
    public class AddSeminarHandler : IRequestHandler<AddSeminarCommand, BaseResponse>
    {
        private readonly InternManagerContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;
        public AddSeminarHandler(InternManagerContext dbcontext, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbcontext;
            _httpContextAccessor = httpContextAccessor;
        }
        public async Task<BaseResponse> Handle(AddSeminarCommand request, CancellationToken cancellationToken)
        {
            var studentCode = _httpContextAccessor.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(studentCode))
                return new BaseResponse { Message = "Có lỗi xảy ra" };
            
            var currentIntern = await _dbContext.Interns
                .Where(p => p.StudentCode == studentCode)
                .FirstOrDefaultAsync(cancellationToken);
            if (currentIntern == null)
                return new BaseResponse { Message = "Có lỗi xảy ra" };
            
            var existingSeminar = await _dbContext.Reports
                .Where(p => p.Title == request.Title && p.WorkDay == request.Date)
                .FirstOrDefaultAsync(cancellationToken);
            if(existingSeminar != null) 
                return new BaseResponse { Message = "Seminar đã tồn tại" };

            List<Models.Intern> interns = new();
            if (request.StudentCodeGroup.Any())
            {
                var validStudentCodes = request.StudentCodeGroup
                .Where(code => !string.IsNullOrWhiteSpace(code))
                .Distinct()
                .ToList();

                var internsLst = await _dbContext.Interns
                    .Where(p => validStudentCodes.Contains(p.StudentCode))
                    .ToListAsync(cancellationToken);

                var notFound = validStudentCodes
                    .Except(internsLst.Select(p => p.StudentCode))
                    .ToList();

                if (notFound.Any())
                    return new BaseResponse { Message = $"Không tồn tại: {string.Join(", ", notFound)}" };
            }
            interns.Add(currentIntern);

            await _dbContext.Reports.AddAsync(new Models.Report
            {
                    Title = request.Title,
                    Note = request.Note,
                    WorkDay = request.Date,
                    IdInternsNavi = interns.DistinctBy(p=>p.StudentCode).ToList()
            });
            await _dbContext.SaveChangesAsync();
            return new BaseResponse { Success = true, Message = "Thêm seminar thành công" };
            }
    }
}
