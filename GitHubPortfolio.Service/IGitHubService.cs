using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Octokit;
namespace GitHubPortfolio.Service
{
    public interface IGitHubService
    {
       public Task<List<Repository>> SearchRepositories(string? name, string? language, string? user);

        Task<List<PortfolioRepo>> GetPortfolio();
        Task<DateTimeOffset?> GetLastActivityTime();
    }
}
