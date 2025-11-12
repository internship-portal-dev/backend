using InternManager.Common.Utils;
using InternManager.Common.Configuration;
using MediatR;
using InternManager.Models;
using Microsoft.EntityFrameworkCore;
using InternManager.Service.ICreateAccount;
using InternManager.Service.IIntern;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace InternManager.Features.Department.ApproveDepartment
{
    public class ApproveDepartmentHandler : IRequestHandler<ApproveDepartmentCommand, BaseResponse>
    {
        private readonly InternManagerContext _dbContext;
        private readonly IAccountService _accountService;
        private readonly IInternService _internService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ApproveDepartmentHandler(
            InternManagerContext dbContext, 
            IAccountService accountService,
            IInternService internService,
            IHttpContextAccessor httpContextAccessor)
        {
            _dbContext = dbContext;
            _accountService = accountService;
            _internService = internService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<BaseResponse> Handle(ApproveDepartmentCommand request, CancellationToken cancellationToken)
        {
            var accountCode = _httpContextAccessor.HttpContext?.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            
            if (string.IsNullOrEmpty(accountCode))
                return new BaseResponse { Message = "Không tìm thấy thông tin người dùng" };

            var account = await _dbContext.Accounts
                .FirstOrDefaultAsync(a => a.AccountCode == accountCode, cancellationToken);
            
            if (account == null)
                return new BaseResponse { Message = "Không tìm thấy tài khoản" };

            var lecturer = await _dbContext.Lecturers
                .FirstOrDefaultAsync(l => l.IdAccount == account.Id, cancellationToken);
            
            if (lecturer == null)
                return new BaseResponse { Message = "Không tìm thấy thông tin giảng viên" };

            await using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);           
            try
            {
                var applicationForms = await _dbContext.ApplicationForms
                    .Where(af => request.StudentCodes.Contains(af.StudentCode))
                    .ToListAsync(cancellationToken);

                if (applicationForms.Count != request.StudentCodes.Count)
                {
                    var foundCodes = applicationForms.Select(af => af.StudentCode).ToList();
                    var missingCodes = request.StudentCodes.Except(foundCodes).ToList();
                    return new BaseResponse { Message = $"Không tìm thấy đơn đăng ký cho các mã sinh viên: {string.Join(", ", missingCodes)}" };
                }

                var invalidForms = applicationForms.Where(af => af.Status != FormStatusEnum.approve_faculty).ToList();
                if (invalidForms.Any())
                {
                    var invalidCodes = invalidForms.Select(af => af.StudentCode).ToList();
                    return new BaseResponse { Message = $"Các đơn của sinh viên chưa được khoa duyệt hoặc đã được xử lý: {string.Join(", ", invalidCodes)}" };
                }

                foreach (var applicationForm in applicationForms)
                    applicationForm.Status = FormStatusEnum.approve;

                foreach (var applicationForm in applicationForms)
                {
                    var createAccountResult = await _accountService.CreateInternAccountAsync(
                        applicationForm.StudentCode, 
                       applicationForm.StudentCode);
                    
                    if (!createAccountResult.Success && !createAccountResult.Message.Contains("đã tồn tại"))
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return new BaseResponse { Message = $"Lỗi khi tạo tài khoản cho {applicationForm.StudentCode}: {createAccountResult.Message}" };
                    }

                    var internAccount = await _dbContext.Accounts
                        .FirstOrDefaultAsync(a => a.AccountCode == applicationForm.StudentCode, cancellationToken);
                    
                    if (internAccount == null)
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return new BaseResponse { Message = $"Không tìm thấy tài khoản cho {applicationForm.StudentCode}" };
                    }

                    var createInternResult = await _internService.CreateInternFromApplicationFormAsync(
                        applicationForm,
                        internAccount.Id,
                        lecturer.Id);
                    
                    if (!createInternResult.Success && !createInternResult.Message.Contains("đã tồn tại"))
                    {
                        await transaction.RollbackAsync(cancellationToken);
                        return new BaseResponse { Message = $"Lỗi khi tạo hồ sơ intern cho {applicationForm.StudentCode}: {createInternResult.Message}" };
                    }
                }

                await _dbContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                return new BaseResponse { Success = true, Message = "Đã duyệt thành công đơn đăng ký, tạo tài khoản và hồ sơ thực tập sinh" };
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync(cancellationToken);
                return new BaseResponse { Message = $"Có lỗi xảy ra: {ex.Message}" };
            }
        }
    }
}
