using InternManager.Common.Utils;

namespace InternManager.Service.ICreateAccount;

public interface IAccountService
{
    Task<BaseResponse> CreateInternAccountAsync(string studentCode, string defaultPassword);
}
