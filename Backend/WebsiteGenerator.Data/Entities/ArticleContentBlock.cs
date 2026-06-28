using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebsiteGenerator.Data.Entities
{
    public class ArticleContentBlock
    {
        public int Id { get; set; }
        public int ArticleId { get; set; }
        public Article? Article { get; set; }

        public int LanguageId { get; set; }
        public Language? Language { get; set; }

        public int Order { get; set; }
        public string Heading { get; set; } = string.Empty;
        public string Text { get; set; } = string.Empty;
        public string Example { get; set; } = string.Empty;
    }
}
