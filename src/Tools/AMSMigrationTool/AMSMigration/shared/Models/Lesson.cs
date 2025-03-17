using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace shared.Models
{
    public class Lesson
    {
        public int? LessonId { get; set; }

        public string? AuthorId { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public string? Url { get; set; }

        public string? DownloadUrl { get; set; }

        public string? ThumbnailUrl { get; set; }

        public string? VideoAsset { get; set; }

        public string? AlternativeMediaId { get; set; }

        public string? FileExtension { get; set; }
    }
}
