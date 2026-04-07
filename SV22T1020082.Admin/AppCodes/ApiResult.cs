namespace SV22T1020082.Admin
{
    /// <summary>
    /// Bi?u di?n k?t qu? tr? v? c?a API
    /// <summary
    public class ApiResult
    {
        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="code"></param>
        /// <param name="message"></param>
        public ApiResult(int code , string message = "")
        {
            Code = code;
            Message = message;
        }
        /// <summary>
        /// Mã thông báo k?t qu? c?a API (0 = l?i ho?c không thành công)
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// Thông báo l?i n?u có
        /// </summary>
        public string Message { get; set; } = "";

    }
}
