using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace WebsiteGenerator.Data.Entities
{
    public class Article
    {
        public int Id { get; set; }
        public int ModuleId { get; set; }
        public Module? Module { get; set; }

        public string Title { get; set; } = string.Empty;

        public int LanguageId { get; set; }
        public Language? Language { get; set; }

        public string Introduction { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;

        public ICollection<ArticleContentBlock> Blocks { get; set; } = new List<ArticleContentBlock>();
        public ICollection<ArticleLink> Links { get; set; } = new List<ArticleLink>();
    }
}
