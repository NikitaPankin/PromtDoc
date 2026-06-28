using Infrastructure.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Threading.Tasks;
using WebsiteGenerator.Data;
using WebsiteGenerator.Services;
using System;
using WebsiteGenerator.Data.Entities;
using Microsoft.Extensions.Options;

class Program
{
    static async Task Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        var options = new JsonSerializerOptions
        {
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            WriteIndented = true
        };

        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
        var json = File.ReadAllText(path);

        var settings = JsonSerializer.Deserialize<AppSettings>(json);
        var defaultDBConnection = settings.ConnectionStrings.DefaultDBConnection;

        var services = new ServiceCollection();

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(settings.ConnectionStrings.DefaultDBConnection));

        services.AddScoped<LlmDataService>();

        var provider = services.BuildServiceProvider();

        Console.WriteLine("Enter the website theme:");
        var theme = Console.ReadLine();

        Console.WriteLine("ChatGPT is generating response...");
        var chatGPTClient = new ChatGPTClient();

        var courseList = await GenerateCourseList(chatGPTClient, theme, options, provider);

        var coursePlans = await GenerateCoursePlans(chatGPTClient, options, provider, courseList);
        
        var courseArticles = await GenerateCourseArticles(chatGPTClient, provider, courseList, coursePlans);

        Console.WriteLine("ChatGPT is finished");
        Console.ReadLine();
    }

    static async Task<CourseList> GenerateCourseList(ChatGPTClient chatGPTClient,
                                                     string theme,
                                                     JsonSerializerOptions options,
                                                     ServiceProvider provider)
    {
        CourseList courseList;

        while (true)
        {
            courseList = await chatGPTClient.GetCourseList(theme);
            Console.WriteLine(JsonSerializer.Serialize(courseList, options));
            Console.WriteLine("\nTry to generate again? (Yes|No|New theme)");

            var response = Console.ReadLine();
            if (response.ToLower() == "yes")
            {
                continue;
            }
            else if (response.ToLower() == "no")
            {
                break;
            }
            else if (response.ToLower() == "new theme")
            {
                Console.WriteLine("Enter the website theme:");
                theme = Console.ReadLine();
            }
        }

        using (var scope = provider.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            var service = scope.ServiceProvider.GetRequiredService<LlmDataService>();

            await service.SaveCourseListAsync(courseList);
        }

        return courseList;
    }

    static async Task<List<CoursePlan>> GenerateCoursePlans(ChatGPTClient chatGPTClient,
                                                     JsonSerializerOptions options,
                                                     ServiceProvider provider,
                                                     CourseList courseList)
    {
        var coursePlans = new List<CoursePlan>();
        var count = 0;
        var isAll = false;
        foreach (var сourse in courseList.Courses)
        {
            Console.WriteLine("ChatGPT is generating response...");
            coursePlans.Add(await chatGPTClient.GetCoursePlan(сourse.Title, courseList));

            while (!isAll)
            {
                Console.WriteLine(JsonSerializer.Serialize(coursePlans.ElementAt(count), options));
                Console.WriteLine("\nTry to generate again? (Yes|No|All)");

                var response = Console.ReadLine();
                if (response.ToLower() == "yes")
                {
                    Console.WriteLine("ChatGPT is generating response...");
                    coursePlans[count] = await chatGPTClient.GetCoursePlan(сourse.Title, courseList);
                    continue;
                }
                else if (response.ToLower() == "no")
                {
                    count++;
                    break;
                }
                else if (response.ToLower() == "all")
                {
                    isAll = true;
                    break;
                }
            }

            using (var scope = provider.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var service = scope.ServiceProvider.GetRequiredService<LlmDataService>();

                await service.SaveCoursePlanAsync(сourse.Title, сourse.Description, coursePlans.ElementAt(count), courseList.Domain);
            }
        }

        return coursePlans;
    }

    static async Task<List<SectionArticle>> GenerateCourseArticles(ChatGPTClient chatGPTClient,
                                                     ServiceProvider provider,
                                                     CourseList courseList,
                                                     List<CoursePlan> coursePlans)
    {
        var courseArticles = new List<SectionArticle>();
        var count = 0;
        var isAll = false;

        Console.WriteLine("ChatGPT is generating responses...");

        for (int i = 0; i < coursePlans.Count; i++)
        {
            foreach (var courseModule in coursePlans[i].Modules)
            {
                foreach (var courseSection in courseModule.Sections)
                {
                    courseArticles.Add(await chatGPTClient.GetSectionArticle(courseSection, coursePlans[i]));

                    using (var scope = provider.CreateScope())
                    {
                        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                        var service = scope.ServiceProvider.GetRequiredService<LlmDataService>();

                        await service.SaveSectionArticleAsync(courseModule.ModuleTitle,
                                                              courseArticles.ElementAt(count),
                                                              courseSection,
                                                              courseList.Domain);
                    }

                    count++;
                }
            }
        }

        return courseArticles;
    }
}