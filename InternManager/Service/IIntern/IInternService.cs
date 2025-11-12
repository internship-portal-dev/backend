using InternManager.Common.Utils;
using InternManager.Models;

namespace InternManager.Service.IIntern;

public interface IInternService
{
    Task<BaseResponse> CreateInternFromApplicationFormAsync(ApplicationForm applicationForm, short idAccount, short idLecturer);
}
