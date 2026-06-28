using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Models
{
    public class SectionArticle
    {
        public string Language { get; set; } = string.Empty;
        public ArticleContent Content { get; set; } = new();
        public List<string> Links { get; set; } = new();
    }

    public class ArticleContent
    {
        public string Introduction { get; set; } = string.Empty;
        public List<ArticleBlock> MainContent { get; set; } = new();
        public string Summary { get; set; } = string.Empty;
    }

    public class ArticleBlock
    {
        public string Heading { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string Example { get; set; } = string.Empty;
    }
}
