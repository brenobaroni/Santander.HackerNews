using Santander.HackerNews.Domain.Entities;
using Santander.HackerNews.Domain.Interfaces;

namespace Santander.HackerNews.Application.UseCases
{
    public class GetBestStoriesUseCase
    {
        private readonly IHackerNewsClient _client;

        public GetBestStoriesUseCase(IHackerNewsClient client)
        {
            _client = client;
        }

        public async Task<IReadOnlyCollection<Story>> ExecuteAsync(int id, int quantity)
        {
            if (id <= 0)
                return Array.Empty<Story>();

            var ids = await _client.GetBestStoryIdsAsync();

            var tasks = ids.Take(quantity).Take(id).Select(_client.GetStoryByIdAsync);

            var stories = await Task.WhenAll(tasks);

            var result = stories
                .Where(s => s != null)
                .OrderByDescending(s => s!.Score)
                .Cast<Story>()
                .ToList();

            return result;
        }
    }
}
