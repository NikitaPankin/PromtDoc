using Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebsiteGenerator.Data.Entities;

namespace WebsiteGenerator.Data
{
    internal class LlmEntityMapper
    {
        private static async Task<Language> GetLanguageAsync(ApplicationDbContext db, string lang)
        {
            if (string.IsNullOrWhiteSpace(lang))
            {
                throw new Exception("Unknown language");
            }

            var language = await db.Languages.FirstOrDefaultAsync(l => l.Name == lang)
                ?? throw new Exception("Unknown language");
 
            return language;
        }

        internal static async Task<Tenant> MapCourseListToTenantAndCoursesAsync(ApplicationDbContext db, CourseList dto)
        {
            var language = await GetLanguageAsync(db, dto.Language);

            var tenant = await db.Tenants
                .Include(t => t.Courses)
                .FirstOrDefaultAsync(t => t.Domain == dto.Domain);

            if (tenant == null)
            {
                tenant = new Tenant
                {
                    Domain = dto.Domain,
                    LanguageId = language.Id,
                    Courses = new List<Course>()
                };

                foreach (var courseDto in dto.Courses)
                {
                    tenant.Courses.Add(new Course
                    {
                        LanguageId = language.Id,
                        Title = courseDto.Title,
                        Description = courseDto.Description
                    });
                }

                return tenant;
            }

            tenant.LanguageId = language.Id;

            db.Courses.RemoveRange(tenant.Courses);
            tenant.Courses.Clear();

            foreach (var courseDto in dto.Courses)
            {
                tenant.Courses.Add(new Course
                {
                    LanguageId = language.Id,
                    Title = courseDto.Title,
                    Description = courseDto.Description
                });
            }

            return tenant;
        }

        internal static async Task<CourseList> MapTenantAndCoursesAndModulesToCourseListAsync(ApplicationDbContext db, string domain)
        {
            var tenant = await db.Tenants
                .Include(t => t.Courses)
                .ThenInclude(c => c.Modules)
                .FirstOrDefaultAsync(t => t.Domain == domain)
                ?? throw new Exception("Tenant not found");


            CourseList courseList = new CourseList
            {
                Language = tenant.Language!.Name,
                Domain = domain,
                Courses = new List<CourseInfo>()
            };

            foreach(var course in tenant.Courses)
            {
                var courseInfo = new CourseInfo
                {
                    Description = course.Description,
                    Title = course.Title,
                    TopicsCovered = new List<string>()
                };

                foreach(var module in course.Modules)
                {
                    courseInfo.TopicsCovered.Add(module.Title);
                }

                courseList.Courses.Add(courseInfo);
            }

            return courseList;
        }

        internal static async Task<Course> MapCoursePlanToCourseAndModulesAsync(ApplicationDbContext db, string courseTitle, string courseDescription, CoursePlan dto, string tenantDomain)
        {
            var language = await GetLanguageAsync(db, dto.Language);

            var tenant = await db.Tenants
                .FirstOrDefaultAsync(t => t.Domain == tenantDomain)
                ?? throw new Exception("Tenant not found");

            var course = await db.Courses
                .Include(c => c.Modules)
                .ThenInclude(m => m.Articles)
                .FirstOrDefaultAsync(c => c.Title == courseTitle && c.TenantId == tenant.Id);

            if (course == null)
            {
                course = new Course
                {
                    TenantId = tenant.Id,
                    LanguageId = language.Id,
                    Title = courseTitle,
                    Description = courseDescription,
                    Modules = new List<Module>()
                };

                foreach (var mDto in dto.Modules)
                {
                    course.Modules.Add(new Module
                    {
                        Title = mDto.ModuleTitle,
                        Description = mDto.ModuleDescription
                    });
                }

                return course;
            }

            course.LanguageId = language.Id;

            db.Modules.RemoveRange(course.Modules);
            course.Modules.Clear();

            foreach (var mDto in dto.Modules)
            {
                course.Modules.Add(new Module
                {
                    Title = mDto.ModuleTitle,
                    Description = mDto.ModuleDescription
                });
            }

            return course;
        }

        internal static async Task<Article> MapSectionArticleToArticleAsync(ApplicationDbContext db, string moduleTitle, SectionArticle dto, string articleTitle, string tenantDomain)
        {
            var language = await GetLanguageAsync(db, dto.Language);

            var module = await db.Modules
                .Include(m => m.Course!)
                .ThenInclude(c => c.Tenant)
                .FirstOrDefaultAsync(m => m.Title == moduleTitle && m.Course!.Tenant!.Domain == tenantDomain)
                ?? throw new Exception("Module not found");

            var article = await db.Articles
                .Include(a => a.Blocks)
                .Include(a => a.Links)
                .FirstOrDefaultAsync(a => a.Title == articleTitle && a.ModuleId == module.Id);

            if (article == null)
            {
                article = new Article
                {
                    Title = articleTitle,
                    LanguageId = language.Id,
                    ModuleId = module.Id,
                    Introduction = dto.Content.Introduction,
                    Summary = dto.Content.Summary,
                    Blocks = new List<ArticleContentBlock>(),
                    Links = new List<ArticleLink>()
                };

                int order = 0;
                foreach (var blockDto in dto.Content.MainContent)
                {
                    article.Blocks.Add(new ArticleContentBlock
                    {
                        LanguageId = language.Id,
                        Order = order++,
                        Heading = blockDto.Heading,
                        Text = blockDto.Text,
                        Example = blockDto.Example
                    });
                }

                foreach (var link in dto.Links)
                {
                    article.Links.Add(new ArticleLink
                    {
                        Url = link
                    });
                }

                return article;
            }

            article.LanguageId = language.Id;
            article.ModuleId = module.Id;
            article.Introduction = dto.Content.Introduction;
            article.Summary = dto.Content.Summary;

            db.ArticleBlocks.RemoveRange(article.Blocks);
            db.ArticleLinks.RemoveRange(article.Links);
            article.Blocks.Clear();
            article.Links.Clear();

            int idx = 0;
            foreach (var blockDto in dto.Content.MainContent)
            {
                article.Blocks.Add(new ArticleContentBlock
                {
                    LanguageId = language.Id,
                    Order = idx++,
                    Heading = blockDto.Heading,
                    Text = blockDto.Text,
                    Example = blockDto.Example
                });
            }

            foreach (var link in dto.Links)
            {
                article.Links.Add(new ArticleLink
                {
                    Url = link
                });
            }

            return article;
        }
    }
}