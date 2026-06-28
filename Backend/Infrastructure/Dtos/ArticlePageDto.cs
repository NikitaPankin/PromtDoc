using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Dtos
{
    public class ArticlePageDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Introduction { get; set; } = string.Empty;
        public string Summary { get; set; } = string.Empty;
        public List<ArticleContentBlockDto> Blocks { get; set; } = new();
        public List<ArticleLinkDto> Links { get; set; } = new();
    }
}
