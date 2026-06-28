using OpenAI;
using OpenAI.Chat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Infrastructure.Models;

namespace WebsiteGenerator.Services
{
    public class ChatGPTClient
    {
        private readonly ChatClient _chatClient;
        private readonly PromptService _promptService = new();

        public ChatGPTClient()
        {
            var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            var json = File.ReadAllText(path);

            var settings = JsonSerializer.Deserialize<AppSettings>(json);
            var apiKey = settings.ConnectionStrings.OpenAIApiKey;

            var client = new OpenAIClient(apiKey);
            _chatClient = client.GetChatClient("gpt-5.2");
        }

        private static ChatCompletionOptions CreateJsonOptions(string schemaName, string schemaJson)
        {
            return new ChatCompletionOptions
            {
                ResponseFormat = ChatResponseFormat.CreateJsonSchemaFormat(
                    jsonSchemaFormatName: schemaName,
                    jsonSchema: BinaryData.FromString(schemaJson),
                    jsonSchemaIsStrict: true)
            };
        }

        private async Task<T> GenerateThenRepairAsync<T>(string schemaName, string schemaJson, string requestText, string repairInstruction)
        {
            const int maxRetries = 3;

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    var draftResponse = await _chatClient.CompleteChatAsync(
                        new List<ChatMessage>
                        {
                        new SystemChatMessage("Always respond ONLY with valid JSON. Validate JSON before sending."),
                        new UserChatMessage(requestText)
                        },
                        CreateJsonOptions(schemaName, schemaJson));

                    var draftJson = draftResponse.Value.Content[0].Text;

                    var repairResponse = await _chatClient.CompleteChatAsync(
                        new List<ChatMessage>
                        {
                            new SystemChatMessage("Check if the JSON matches the original request. If not, fix it. Return only the final JSON without explanation."),
                            new UserChatMessage($"""
                            Tnitial request:
                            {requestText}

                            Draft JSON:
                            {draftJson}

                            Instruction:
                            {repairInstruction}
                            """)
                        },
                        CreateJsonOptions(schemaName, schemaJson));

                    var finalJson = repairResponse.Value.Content[0].Text;

                    return JsonSerializer.Deserialize<T>(finalJson)
                        ?? throw new Exception("Failed to deserialize final JSON");
                }
                catch(Exception ex)
                {
                    Console.WriteLine($"Attempt {attempt} failed: {ex.Message}");
                    if (attempt == maxRetries)
                    {
                        throw;
                    }
                    Console.WriteLine("Retrying...");
                }
            }

            throw new Exception("Unreachable code in GenerateThenRepairAsync");
        }

        public async Task<CourseList> GetCourseList(string topic)
        {
            var prompt = _promptService.BuildPrompt("CreateCourseList",
            new()
            {
                { "topic", topic }
            });

            return await GenerateThenRepairAsync<CourseList>(
                "course_list",
                PromptSchemas.CourseListSchema,
                prompt,
                "Please check that the language, topic, course titles, and module list match your request. Correct any errors or unnecessary fields.");
        }

        public async Task<CoursePlan> GetCoursePlan(string topic, CourseList courseList)
        {
            var prompt = _promptService.BuildPrompt("CreateCoursePlan",
            new()
            {
                { "topic", topic },
                { "courseListJson", JsonSerializer.Serialize(courseList) }
            });

            return await GenerateThenRepairAsync<CoursePlan>(
                "course_plan",
                PromptSchemas.CoursePlanSchema,
                prompt,
                "Check that the course plan matches the topic and the input courseListJson. Correct the structure of modules and sections.");
        }

        public async Task<SectionArticle> GetSectionArticle(string topic, CoursePlan coursePlan)
        {
            var prompt = _promptService.BuildPrompt("CreateSectionArticle",
            new()
            {
                { "topic", topic },
                { "coursePlanJson", JsonSerializer.Serialize(coursePlan) }
            });

            return await GenerateThenRepairAsync<SectionArticle>(
                "section_article",
                PromptSchemas.SectionArticleSchema,
                prompt,
                "Make sure the article is relevant to the topic, course outline, and contains correct links, structure, and content blocks.");
        }
    }
}
