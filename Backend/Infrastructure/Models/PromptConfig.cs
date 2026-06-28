using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Models
{
    public class PromptConfig
    {
        public Dictionary<string, string> Prompts { get; set; } = new();
        public Dictionary<string, string> JsonTemplates { get; set; } = new();
    }
}
