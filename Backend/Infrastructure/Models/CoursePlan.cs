using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Models
{
    public class CoursePlan
    {
        public string Language {  get; set; } = string.Empty;
        public List<ModuleInfo> Modules{ get; set; } = new();
    }

    public class ModuleInfo
    {
        public string ModuleTitle { get; set; } = string.Empty;
        public string ModuleDescription { get; set; } = string.Empty;
        public List<string> Sections { get; set; } = new();
    }
}
