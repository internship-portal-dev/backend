using InternManager.Common.Utils;
using InternManager.Models;
using Microsoft.EntityFrameworkCore;

namespace InternManager.Service.ICreateAccount;

public class CreateAccount : IAccountService
{
    private readonly InternManagerContext _context;

    public CreateAccount(InternManagerContext context)
    {
        _context = context;
    }

    public async Task<BaseResponse> CreateInternAccountAsync(string studentCode, string defaultPassword)
    {
        var existingAccount = await _context.Accounts
            .FirstOrDefaultAsync(a => a.AccountCode == studentCode);

        if (existingAccount != null)
            return new BaseResponse { Message = "Tài khoản đã tồn tại" };

        var newAccount = new Account
        {
            AccountCode = studentCode,
            Password = BCrypt.Net.BCrypt.HashPassword(defaultPassword),
            Role = RoleEnum.sinhvien
        };

        _context.Accounts.Add(newAccount);
        await _context.SaveChangesAsync();

        return new BaseResponse
        {
            Success = true,
            Message = "Tạo tài khoản thực tập sinh thành công"
        };
    }
}
