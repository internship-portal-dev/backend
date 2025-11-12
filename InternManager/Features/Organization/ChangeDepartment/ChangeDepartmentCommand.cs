using InternManager.Common.Utils;
using MediatR;

namespace InternManager.Features.Organization.ChangeDepartment
{
    public class ChangeDepartmentCommand : IRequest<BaseResponse>
    {
        public string? OldName { get; set; } = string.Empty;
        public string? NewName { get; set; } = string.Empty; 
        public short? OldIdFaculty { get; set; }
        public short? NewIdFaculty { get; set; }
    }
}
