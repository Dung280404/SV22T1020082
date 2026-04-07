using SV22T1020082.DataLayers.Interfaces;
using SV22T1020082.DataLayers.SQLServer;
using SV22T1020082.Models.DataDictionary;

namespace SV22T1020082.BusinessLayers
{
    /// <summary>
    /// Cung c?p các ch?c nang x? lý d? li?u liên quan d?n t? di?n d? li?u c?a ?ng d?ng
    /// </summary>
    public static class DictionaryDataService
    {
        private static readonly IDataDictionaryRepository<Province> provinceDB;

        /// <summary>
        /// Constructor tinh d? kh?i t?o các repository
        /// </summary>
        static DictionaryDataService()
        {
            provinceDB = new ProvinceRepository(Configuration.ConnectionString);
        }

        /// <summary>
        /// L?y danh sách toàn b? t?nh thành
        /// </summary>
        /// <returns></returns>
        public static async Task<List<Province>> ListProvincesAsync()
        {
            return await provinceDB.ListAsync();
        }
    }
}