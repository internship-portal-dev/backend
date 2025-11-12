using InternManager.Common.Utils;
using MediatR;
using InternManager.Models;
using System;
using Microsoft.EntityFrameworkCore;

namespace InternManager.Features.Intern.TimeKeeping
{
    public class TimekeepingHandler : IRequestHandler<TimekeepingCommand, BaseResponse>
    {
        private readonly InternManagerContext _dbContext;

        public TimekeepingHandler(InternManagerContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<BaseResponse> Handle(TimekeepingCommand request, CancellationToken cancellationToken)
        {
            var validStudentCodes = request.Timekeepings
                .Select(t => t.StudentCode)
                .Where(code => !string.IsNullOrWhiteSpace(code))
                .Distinct()
                .ToList();

            var interns = await _dbContext.Interns
                .Where(p => validStudentCodes.Contains(p.StudentCode))
                .ToListAsync(cancellationToken);

            var notFound = validStudentCodes
                .Except(interns.Select(p => p.StudentCode))
                .ToList();

            if (notFound.Any())
                return new BaseResponse { Message = $"Không tồn tại: {string.Join(", ", notFound)}" };

            foreach (var x in request.Timekeepings)
            {
                var intern = interns.First(i => i.StudentCode == x.StudentCode);
                var workDay = DateOnly.FromDateTime(x.Date);

                var existingRecord = await _dbContext.Timesheets
                    .FirstOrDefaultAsync(ts => ts.IdIntern == intern.Id && ts.WorkDay == workDay, cancellationToken);

                if (existingRecord != null)
                    existingRecord.Hours = x.Hours;
                else
                {
                    var newRecord = new Timesheet
                    {
                        IdIntern = intern.Id,
                        WorkDay = workDay,
                        Hours = x.Hours
                    };
                    await _dbContext.Timesheets.AddAsync(newRecord, cancellationToken);
                }
            }

            await _dbContext.SaveChangesAsync(cancellationToken);
            return new BaseResponse
            {
                Success = true,
                Message = "Chấm giờ thành công"
            };
        }
    }
}
