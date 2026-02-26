using Santander.HackerNews.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Santander.HackerNews.Domain.Interfaces
{
    public interface IHackerNewsClient
    {
        Task<IReadOnlyCollection<long>> GetBestStoryIdsAsync();
        Task<Story?> GetStoryByIdAsync(long id);
    }
}
