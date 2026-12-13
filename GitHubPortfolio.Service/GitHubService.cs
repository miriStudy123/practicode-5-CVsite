
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Octokit;
using Microsoft.Extensions.Options;

namespace GitHubPortfolio.Service
{
    public class GitHubService : IGitHubService
    {
        private readonly GitHubClient _client;
        private readonly string _userName;

        public GitHubService(IOptions<GitHubOptions> options)
        {
            _userName = options.Value.UserName;

            _client = new GitHubClient(new ProductHeaderValue("my-portfolio-app"))
            {
                Credentials = new Credentials(options.Value.Token)
            };
        }
        public async Task<List<Repository>> SearchRepositories(string? name, string? language, string? user)
        {
            var request = string.IsNullOrEmpty(name)
                ? new SearchRepositoriesRequest()
                : new SearchRepositoriesRequest(name);

            if (Enum.TryParse<Language>(language, true, out var lang))
                request.Language = lang;

            if (!string.IsNullOrEmpty(user))
                request.User = user;

            var result = await _client.Search.SearchRepo(request);
            return result.Items.ToList();
        }
        public async Task<List<PortfolioRepo>> GetPortfolio()
        {
            var repos = await _client.Repository.GetAllForUser(_userName);
            var result = new List<PortfolioRepo>();

            foreach (var repo in repos)
            {
                var languages = await _client.Repository.GetAllLanguages(repo.Id);

                var pulls = await _client.PullRequest.GetAllForRepository(
                    repo.Id, new PullRequestRequest { State = ItemStateFilter.All });

                DateTimeOffset? lastCommitDate = null;
                try
                {
                    var commits = await _client.Repository.Commit.GetAll(
                        repo.Id, new ApiOptions { PageSize = 1, PageCount = 1 });
                    lastCommitDate = commits.FirstOrDefault()?.Commit.Author.Date;
                }
                catch (ApiException) { }

                result.Add(new PortfolioRepo
                {
                    Name = repo.Name,
                    Languages = languages.Select(l => l.Name).ToList(),
                    LastCommitDate = lastCommitDate,
                    Stars = repo.StargazersCount,
                    PullRequestsCount = pulls.Count,
                    HtmlUrl = repo.HtmlUrl,
                    Homepage = repo.Homepage
                });
            }

            return result;
        }
        public async Task<DateTimeOffset?> GetLastActivityTime()
        {
            var events = await _client.Activity.Events.GetAllUserPerformed(_userName);
            return events.FirstOrDefault()?.CreatedAt;
        }

    }
}
