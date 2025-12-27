using EOD.APIs.Abstract;
using EOD.Model;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EOD.APIs
{
    internal class SearchAPI : BaseAPI, ISearchAPI
    {
        private const string sourceQuerySearch = @"https://eodhd.com/api/search/{0}";
        private const string sourceQuerySearchExtended = @"https://eodhistoricaldata.com/api/query-search-extended/?q={0}";
        public SearchAPI(string apiToken, System.Net.IWebProxy? proxy, string? source) : base(apiToken, proxy, source) { }

        public async Task<List<SearchResult>> GetQuerySearchAsync(string searchString) {
            string uri = string.Format(sourceQuerySearch, Uri.EscapeDataString(searchString));
            return await ExecuteQueryAsync<List<SearchResult>>(uri);
        }
        public async Task<SearchExtendedResult> GetQuerySearchExtendedAsync(string searchString)
        {
            string uri = string.Format(sourceQuerySearchExtended, searchString);
            return await ExecuteQueryAsync<SearchExtendedResult>(uri);
        }

    }
}
