using Infrastructure.Dtos;
using Infrastructure.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebsiteGenerator.Data.Entities;

namespace WebsiteGenerator.Data
{
    internal class DtoMapper
    {
        internal static CourseSummaryDto ToCourseSummaryDto(Course course)
        {
            return new CourseSummaryDto
            {
                Id = course.Id,
                Title = course.Title
            };
        }

        internal static TenantListItemDto ToTenantListItemDto(Tenant tenant)
        {
            return new TenantListItemDto
            {
                Domain = tenant.Domain,
                Courses = tenant.Courses
                          .OrderBy(c => c.Id)
                          .Select(ToCourseSummaryDto)
                          .ToList()
            };
        }

        internal static TenantPageDto ToTenantPageDto(Tenant tenant)
        {
            return new TenantPageDto
            {
                Domain = tenant.Domain,
                Courses = tenant.Courses
                          .OrderBy(c => c.Id)
                          .Select(ToCourseSummaryDto)
                          .ToList()
            };
        }

        internal static ModuleSummaryDto ToModuleSummaryDto(Module module)
        {
            return new ModuleSummaryDto
            {
                Id = module.Id,
                Title = module.Title,
                Description = module.Description
            };
        }

        internal static CoursePageDto ToCoursePageDto(Course course)
        {
            return new CoursePageDto
            {
                Id = course.Id,
                Title = course.Title,
                Description = course.Description,
                Modules = course.Modules
                          .OrderBy(m => m.Id)
                          .Select(ToModuleSummaryDto)
                          .ToList()
            };
        }

        internal static ArticleSummaryDto ToArticleSummaryDto(Article article)
        {
            return new ArticleSummaryDto
            {
                Id = article.Id,
                Title = article.Title
            };
        }

        internal static ModulePageDto ToModulePageDto(Module module)
        {
            return new ModulePageDto
            {
                Id = module.Id,
                Title = module.Title,
                Description = module.Description,
                Articles = module.Articles
                          .OrderBy(a => a.Id)
                          .Select(ToArticleSummaryDto)
                          .ToList()
            };
        }

        internal static ArticleContentBlockDto ToArticleContentBlockDto(ArticleContentBlock block)
        {
            return new ArticleContentBlockDto
            {
                Id = block.Id,
                Order = block.Order,
                Heading = block.Heading,
                Text = block.Text,
                Example = block.Example
            };
        }

        internal static ArticleLinkDto ToArticleLinkDto(ArticleLink link)
        {
            return new ArticleLinkDto
            {
                Id = link.Id,
                Url = link.Url
            };
        }

        internal static ArticlePageDto ToArticlePageDto(Article article)
        {
            return new ArticlePageDto
            {
                Id = article.Id,
                Title = article.Title,
                Introduction = article.Introduction,
                Summary = article.Summary,
                Blocks = article.Blocks
                         .OrderBy(b => b.Order)
                         .Select(ToArticleContentBlockDto)
                         .ToList(),
                Links = article.Links
                        .OrderBy(l => l.Id)
                        .Select(ToArticleLinkDto)
                        .ToList()
            };
        }
    }
}
