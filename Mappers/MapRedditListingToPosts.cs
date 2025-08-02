using SentimentAnalyser.Model;
using System.Diagnostics.Eventing.Reader;
using System.Runtime.CompilerServices;

namespace SentimentAnalyser.Mappers
{
    public static class MapRedditListingToPosts
    {
        public static List<string> Map(this RedditListing listing)
        {
            var posts = new List<string>();

            if (listing == null || listing.Data == null || listing.Data.Children == null || !listing.Data.Children.Any())
            {
                return posts;
            }
            else {
                foreach (var child in listing.Data.Children)
                {
                    if (child.Data.Selftext != null && !string.IsNullOrWhiteSpace(child.Data.Selftext))
                    {
                        posts.Add(child.Data.Selftext);
                    }
                    else if (child.Data.Title != null && !string.IsNullOrWhiteSpace(child.Data.Title))
                    {
                        posts.Add(child.Data.Title);
                    }
                }

                return posts;

            }

               
        }
    }
}
