using InternManager.Common.Utils;
using InternManager.Models;
using Microsoft.EntityFrameworkCore;

namespace InternManager.Service.IIntern;

public class InternService : IInternService
{
    private readonly InternManagerContext _context;

    public InternService(InternManagerContext context)
    {
        _context = context;
    }

    public async Task<BaseResponse> CreateInternFromApplicationFormAsync(ApplicationForm applicationForm, short idAccount, short idLecturer)
    {
        var existingIntern = await _context.Interns
            .FirstOrDefaultAsync(i => i.StudentCode == applicationForm.StudentCode);

        if (existingIntern != null)
            return new BaseResponse { Message = "Mã sinh viên đã tồn tại trong hệ thống thực tập" };

        var currentBatch = DateTime.Now.ToString("yyyy/MM");

        var newIntern = new Models.Intern
        {
            StudentCode = applicationForm.StudentCode,
            FullName = applicationForm.FullName,
            Batch = currentBatch,
            Class = applicationForm.Class,
            Email = applicationForm.Email,
            PhoneNumber = applicationForm.PhoneNumber,
            IdCard = applicationForm.IdCard,
            Status = InternStatusEnum.active,
            IsFirst = applicationForm.IsFirst,
            IdAccount = idAccount,
            IdLecturer = idLecturer,
            IdFaculty = applicationForm.IdFaculty,
            IdDepartment = applicationForm.IdDepartment,
            IdPosition = applicationForm.IdPosition,
            IdProject = null,
        };

        _context.Interns.Add(newIntern);

        return new BaseResponse
        {
            Success = true,
            Message = "Tạo hồ sơ thực tập sinh thành công"
        };
    }
}
