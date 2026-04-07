namespace SV22T1020082.DataLayers.Interfaces
{
    /// <summary>
    /// Ð?nh nghia các phép x? lý d? li?u s? d?ng cho t? di?n d? li?u
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IDataDictionaryRepository<T> where T : class
    {
        /// <summary>
        /// L?y danh sách d? li?u
        /// </summary>
        /// <returns></returns>
        Task<List<T>> ListAsync();
    }
}
