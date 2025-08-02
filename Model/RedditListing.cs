namespace SentimentAnalyser.Model
{
    public class RedditListing
    {
        public string Kind { get; set; }
        public RedditListingData Data { get; set; }
    }

    public class RedditListingData
    {
        public string Modhash { get; set; }
        public int? Dist { get; set; }
        public Dictionary<string, object> Facets { get; set; }
        public string After { get; set; }
        public string Geo_Filter { get; set; }
        public List<RedditChild> Children { get; set; }
        public string Before { get; set; }
    }

    public class RedditChild
    {
        public string Kind { get; set; }
        public RedditPostData Data { get; set; }
    }

    public class RedditPostData
    {
        public string Subreddit { get; set; }
        public string Selftext { get; set; }
        public string Author_Fullname { get; set; }
        public string Title { get; set; }
        public string Subreddit_Name_Prefixed { get; set; }
        public string Name { get; set; }
        public string Link_Flair_Text { get; set; }
        public float Upvote_Ratio { get; set; }
        public int Ups { get; set; }
        public string Thumbnail { get; set; }
        public string Post_Hint { get; set; }
        public double Created_Utc { get; set; }
        public string Domain { get; set; }
        public string Url { get; set; }
        public string Permalink { get; set; }
        public int Num_Comments { get; set; }
        public bool Is_Video { get; set; }
        public RedditPreview Preview { get; set; }
    }

    public class RedditPreview
    {
        public List<RedditImage> Images { get; set; }
        public bool Enabled { get; set; }
    }

    public class RedditImage
    {
        public RedditSource Source { get; set; }
        public List<RedditResolution> Resolutions { get; set; }
        public Dictionary<string, object> Variants { get; set; }
        public string Id { get; set; }
    }

    public class RedditSource
    {
        public string Url { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
    }

    public class RedditResolution
    {
        public string Url { get; set; }
        public int Width { get; set; }
        public int Height { get; set; }
    }
}
