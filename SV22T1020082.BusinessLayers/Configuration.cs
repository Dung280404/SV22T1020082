namespace SV22T1020082.BusinessLayers
{
    /// <summary>
    /// L?p luu gi? các thông tin c?u hình s? d?ng cho BusinessLayer
    /// </summary>
    public static class Configuration
    {
        private static string _connectionString = "";
        /// <summary>
        /// Kh?i t?o c?u hình cho t?ng Business Layer
        /// (Hàm này ph?i du?c g?i tru?c khi ch?y ?ng d?ng)
        /// </summary>
        /// <param name="connectionString">Chu?i tham s? k?t n?i d?n CSDL</param>
        public static void Initiallize(string connectionString)
        {
            _connectionString = connectionString;
        }
        /// <summary>
        /// L?y chu?i tham s? k?t n?i d?n co s? d? li?u
        /// </summary>
        public static string ConnectionString => _connectionString;
    }
}
