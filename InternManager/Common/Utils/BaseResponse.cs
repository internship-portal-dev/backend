namespace InternManager.Common.SharedLogic
{
    public record BaseResponse
    {
        public bool Success { get; init; } = false;
        public string Message { get; init; } = string.Empty;
    }

    public record BaseResponse<T>
    {
        public bool Success { get; init; } = false;
        public string Message { get; init; } = string.Empty;
        public T? Data { get; init; }
    }
}
