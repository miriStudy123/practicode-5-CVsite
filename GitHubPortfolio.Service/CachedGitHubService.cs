using Microsoft.Extensions.Caching.Memory;
using Octokit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GitHubPortfolio.Service
{
    public class CachedGitHubService : IGitHubService
    {
        private readonly IGitHubService _inner;
        private readonly IMemoryCache _cache;
        private const string PortfolioKey = "portfolio";
        private const string FetchedAtKey = "portfolio-fetched-at";

        public CachedGitHubService(IGitHubService inner, IMemoryCache cache)
        {
            _inner = inner;
            _cache = cache;
        }

        public async Task<List<PortfolioRepo>> GetPortfolio()
        {
            var lastActivity = await _inner.GetLastActivityTime();

            if (_cache.TryGetValue(PortfolioKey, out List<PortfolioRepo>? cached) && cached != null
                && _cache.TryGetValue(FetchedAtKey, out DateTimeOffset fetchedAt)
                && (lastActivity == null || lastActivity <= fetchedAt))
            {
                return cached;
            }

            var portfolio = await _inner.GetPortfolio();
            _cache.Set(PortfolioKey, portfolio);
            _cache.Set(FetchedAtKey, DateTimeOffset.UtcNow);
            return portfolio;
        }

        public Task<List<Repository>> SearchRepositories(string? name, string? language, string? user)
        {
            return _inner.SearchRepositories(name, language, user);
        }
        public Task<DateTimeOffset?> GetLastActivityTime()
        {
            return _inner.GetLastActivityTime();
        }
    }
}
