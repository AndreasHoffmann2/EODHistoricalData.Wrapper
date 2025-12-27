using EOD.Model;
using EODHistoricalData.Wrapper.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EOD.APIs.Abstract
{
    /// <summary>
    /// Search API for Stocks, ETFs, Mutual Funds and Indices
    /// </summary>
    internal interface ISearchAPI
    {
        Task<List<SearchResult>> GetQuerySearchAsync(string searchString);
        Task<SearchExtendedResult> GetQuerySearchExtendedAsync(string searchString);

    }
}
