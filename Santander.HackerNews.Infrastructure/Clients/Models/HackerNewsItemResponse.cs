using System;
using System.Collections.Generic;
using System.Text;

namespace Santander.HackerNews.Infrastructure.Clients.Models
{
    internal sealed class HackerNewsItemResponse
    {
        public string by { get; set; } = string.Empty;
        public long descendants { get; set; }
        public long id { get; set; }
        public long score { get; set; }
        public long time { get; set; }
        public string title { get; set; } = string.Empty;
        public string type { get; set; } = string.Empty;
        public string url { get; set; } = string.Empty;
    }
}
