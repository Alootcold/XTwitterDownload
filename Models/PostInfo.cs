using System;
using System.Collections.Generic;

namespace XTwitterDownload.Models
{
    public class PostInfo
    {
        public string PostId { get; set; } = string.Empty;
        public string AuthorName { get; set; } = string.Empty;
        public string AuthorUsername { get; set; } = string.Empty;
        public string AuthorAvatarUrl { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime PostedAt { get; set; }
        public List<string> ImageUrls { get; set; } = new();
        public List<VideoInfo> Videos { get; set; } = new();
        public int LikeCount { get; set; }
        public int RetweetCount { get; set; }
        public int ReplyCount { get; set; }
    }

    public class VideoInfo
    {
        public string Url { get; set; } = string.Empty;
        public int Width { get; set; }
        public int Height { get; set; }
        public string Duration { get; set; } = string.Empty;
        public List<VideoQuality> Qualities { get; set; } = new();
    }

    public class VideoQuality
    {
        public string Quality { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public long Bitrate { get; set; }
    }
}
