using ClosedXML.Excel;
using InternManager.Common.Utils;
using InternManager.Features.Intern.GetDetailsIntern;
using InternManager.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace InternManager.Features.Intern.ExportIntern
{
    public class ExportInternHandler : IRequestHandler<ExportInternQuery, byte[]>
    {
        private readonly InternManagerContext _dbContext;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ExportInternHandler(InternManagerContext dbContext, IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<byte[]> Handle(ExportInternQuery request, CancellationToken cancellationToken)
        {
            var role = "";

            var query = _dbContext.Interns
                .Where(i => i.Status == InternStatusEnum.active)
                .Include(i => i.IdFacultyNavigation)
                .Include(i => i.IdDepartmentNavigation)
                .Include(i => i.IdPositionNavigation)
                .AsNoTracking();

            if (request.Type == "donvi")
            {
                role = _httpContextAccessor.HttpContext?.User.FindFirstValue("department");
                if (!string.IsNullOrEmpty(role) && short.TryParse(role, out var deptId))
                    query = query.Where(i => i.IdDepartment == deptId);
            }
            else
            {
                role = _httpContextAccessor.HttpContext?.User.FindFirstValue("faculty");
                if (!string.IsNullOrEmpty(role) && short.TryParse(role, out var facId))
                    query = query.Where(i => i.IdFaculty == facId);
            }

            var interns = await query.Select(i => new
            {
                i.StudentCode,
                i.FullName,
                i.Class,
                i.PhoneNumber,
                i.Email,
                i.IdCard,
                i.IsFirst,
                Faculty = i.IdFacultyNavigation.Name,
                Department = i.IdDepartmentNavigation.Name,
                Position = i.IdPositionNavigation.Name,
                i.Batch,
                Status = i.Status.ToString(),
                HoursTotals = _dbContext.Timesheets.Where(t => t.IdIntern == i.Id).Sum(t => t.Hours)
            }).ToListAsync(cancellationToken);

            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Danh sách thực tập sinh");

                var headerRange = worksheet.Range("A1:L1");
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightBlue;
                headerRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                headerRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;

                worksheet.Cell(1, 1).Value = "Họ và tên";
                worksheet.Cell(1, 2).Value = "MSSV";
                worksheet.Cell(1, 3).Value = "Lớp";
                worksheet.Cell(1, 4).Value = "Số điện thoại";
                worksheet.Cell(1, 5).Value = "Email";
                worksheet.Cell(1, 6).Value = "CCCD";
                worksheet.Cell(1, 7).Value = "Lần đầu";
                worksheet.Cell(1, 8).Value = "Khoa";
                worksheet.Cell(1, 9).Value = "Đơn vị";
                worksheet.Cell(1, 10).Value = "Vị trí";
                worksheet.Cell(1, 11).Value = "Khóa";


                for (int i = 0; i < interns.Count; i++)
                {
                    var intern = interns[i];
                    var row = i + 2;

                    worksheet.Cell(row, 1).Value = intern.StudentCode;
                    worksheet.Cell(row, 2).Value = intern.FullName;
                    worksheet.Cell(row, 3).Value = intern.Class;
                    worksheet.Cell(row, 4).Value = intern.PhoneNumber;
                    worksheet.Cell(row, 5).Value = intern.Email;
                    worksheet.Cell(row, 6).Value = intern.IdCard;
                    worksheet.Cell(row, 7).Value = intern.IsFirst ? "Có" : "Không";
                    worksheet.Cell(row, 8).Value = intern.Faculty;
                    worksheet.Cell(row, 9).Value = intern.Department;
                    worksheet.Cell(row, 10).Value = intern.Position;
                    worksheet.Cell(row, 11).Value = intern.Batch;


                    var dataRange = worksheet.Range(row, 1, row, 13);
                    dataRange.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    dataRange.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                }

                worksheet.Columns().AdjustToContents();

                worksheet.Column(1).Width = 15; 
                worksheet.Column(2).Width = 25; 
                worksheet.Column(3).Width = 15; 
                worksheet.Column(4).Width = 15; 
                worksheet.Column(5).Width = 25; 
                worksheet.Column(6).Width = 15; 
                worksheet.Column(7).Width = 10;
                worksheet.Column(8).Width = 20; 
                worksheet.Column(9).Width = 20; 
                worksheet.Column(10).Width = 20; 
                worksheet.Column(11).Width = 10; 

                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return stream.ToArray();
                }
            }
        }
    }
}