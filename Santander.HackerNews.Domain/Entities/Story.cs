namespace Santander.HackerNews.Domain.Entities
{
    public class Story
    {
        public string Title { get; }
        public string Uri { get; }
        public string PostedBy { get; }
        public DateTime Time { get; }
        public long Score { get; }
        public long CommentCount { get; }

        //Class Constructor
        public Story(string title, string uri, string postedBy, DateTime time, long score, long commentCount)
        {
            Title = title;
            Uri = uri;
            PostedBy = postedBy;
            Time = time;
            Score = score;
            CommentCount = commentCount;
        }
    }
}
