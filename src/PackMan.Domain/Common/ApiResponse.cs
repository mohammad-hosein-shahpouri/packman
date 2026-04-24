using FluentValidation.Results;

namespace PackMan.Domain.Common;

public class ApiResponse
{
    public bool Succeeded { get => Status == EnumApiResponseStatus.Success; }
    public EnumApiResponseStatus Status { get; set; }
    public IEnumerable<string> Messages { get; set; } = [];

    [JsonIgnore]
    public Exception? Exception { get; set; }

    [JsonIgnore]
    public int HttpStatusCode { get => (int)Status; }

    #region Methods

    #region Unauthorized

    public static ApiResponse Unauthorized() => new()
    {
        Status = EnumApiResponseStatus.Unauthorized,
        Messages = [EnumApiResponseStatus.Unauthorized.ToString()]
    };

    public static ApiResponse<T> Unauthorized<T>(T data) => new()
    {
        Status = EnumApiResponseStatus.Unauthorized,
        Data = data,
        Messages = [EnumApiResponseStatus.Unauthorized.ToString()]
    };

    #endregion Unauthorized

    #region Success

    public static ApiResponse Success() => new()
    {
        Status = EnumApiResponseStatus.Success,
        Messages = [EnumApiResponseStatus.Success.ToString()]
    };

    public static ApiResponse<T> Success<T>(T data) => new()
    {
        Status = EnumApiResponseStatus.Success,
        Data = data,
        Messages = [EnumApiResponseStatus.Success.ToString()]
    };

    #endregion Success

    #region Fail

    public static ApiResponse Failure(IEnumerable<string>? messages = null) => new()
    {
        Status = EnumApiResponseStatus.Failure,
        Messages = messages ?? []
    };

    public static ApiResponse Failure(string message) => Failure(new List<string> { message });

    public static ApiResponse Failure(IEnumerable<IdentityError> errors) => Failure(errors.Select(s => s.Description));

    public static ApiResponse<TData> Failure<TData>(IEnumerable<string>? messages = null) => new()
    {
        Status = EnumApiResponseStatus.Failure,
        Messages = messages ?? [EnumApiResponseStatus.Failure.ToString()]
    };

    public static ApiResponse<TData> Failure<TData>(string message) => Failure<TData>(new List<string> { message });

    public static ApiResponse<TData> Failure<TData>(IEnumerable<IdentityError> errors) => Failure<TData>(errors.Select(s => s.Description));

    #endregion Fail

    #region Exception

    public static ApiResponse Error(Exception exception) => new()
    {
        Status = EnumApiResponseStatus.Error,
        Messages = [EnumApiResponseStatus.Error.ToString()],
        Exception = IsProduction ? null : exception
    };

    public static ApiResponse<TData> Error<TData>(Exception exception) => new()
    {
        Status = EnumApiResponseStatus.Error,
        Messages = [EnumApiResponseStatus.Error.ToString()],
        Exception = exception
    };

    #endregion Exception

    #region NotFound

    public static ApiResponse NotFound() => new()
    {
        Status = EnumApiResponseStatus.NotFound,
        Messages = [EnumApiResponseStatus.NotFound.ToString()]
    };

    public static ApiResponse<T> NotFound<T>() => new()
    {
        Status = EnumApiResponseStatus.NotFound,
        Messages = [EnumApiResponseStatus.NotFound.ToString()]
    };

    #endregion NotFound

    #region InvalidData

    public static ApiResponse InvalidData() => new()
    {
        Status = EnumApiResponseStatus.InvalidData,
        Messages = [EnumApiResponseStatus.InvalidData.ToString()]
    };

    public static ApiResponse<T> InvalidData<T>() => new()
    {
        Status = EnumApiResponseStatus.InvalidData,
        Messages = [EnumApiResponseStatus.InvalidData.ToString()]
    };

    public static ApiResponse InvalidData(string message) => new()
    {
        Status = EnumApiResponseStatus.InvalidData,
        Messages = [message]
    };

    public static ApiResponse<T> InvalidData<T>(string message) => new()
    {
        Status = EnumApiResponseStatus.InvalidData,
        Messages = [message]
    };

    public static ApiResponse InvalidData(List<ValidationFailure> failures) => new()
    {
        Status = EnumApiResponseStatus.InvalidData,
        Messages = failures.Select(x => x.ErrorMessage).ToList()
    };

    #endregion InvalidData

    #endregion Methods
}

public class ApiResponse<T> : ApiResponse
{
    public T? Data { get; set; }
}
