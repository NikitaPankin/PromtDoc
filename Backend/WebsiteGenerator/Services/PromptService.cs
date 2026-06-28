using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using Infrastructure.Models;

namespace WebsiteGenerator.Services
{
    internal class PromptService
    {
        private readonly PromptConfig _config;

        internal PromptService()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "prompts.json");
            var json = File.ReadAllText(path);
            _config = JsonSerializer.Deserialize<PromptConfig>(json)
                ?? throw new Exception("Failed to load prompts.json");
        }

        internal string BuildPrompt(string key, Dictionary<string, string> parameters)
        {
            if (!_config.Prompts.ContainsKey(key))
            {
                throw new Exception($"Prompt '{key}' not found");
            }

            var template = _config.Prompts[key];

            foreach (var param in parameters)
            {
                template = template.Replace("{{" + param.Key + "}}", param.Value);
            }

            return template;
        }
    }
}
