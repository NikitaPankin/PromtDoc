using Infrastructure.Dtos;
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
    public class LlmDataService
    {
        private readonly ApplicationDbContext _db;
        public LlmDataService(ApplicationDbContext db) => _db = db;

        public async Task SaveCourseListAsync(CourseList dto)
        {
            var tenant = await LlmEntityMapper.MapCourseListToTenantAndCoursesAsync(_db, dto);

            if (_db.Entry(tenant).State == EntityState.Detached)
            {
                _db.Tenants.Add(tenant);
            }

            await _db.SaveChangesAsync();
        }

        public async Task SaveCoursePlanAsync(string courseTitle, string courseDescription, CoursePlan dto, string tenantDomain)
        {
            var course = await LlmEntityMapper.MapCoursePlanToCourseAndModulesAsync(_db, courseTitle, courseDescription, dto, tenantDomain);

            if (_db.Entry(course).State == EntityState.Detached)
            {
                _db.Courses.Add(course);
            }

            await _db.SaveChangesAsync();
        }

        public async Task SaveSectionArticleAsync(string moduleTitle, SectionArticle dto, string articleTitle, string tenantDomain)
        {
            var article = await LlmEntityMapper.MapSectionArticleToArticleAsync(_db, moduleTitle, dto, articleTitle, tenantDomain);

            if (_db.Entry(article).State == EntityState.Detached)
            {
                _db.Articles.Add(article);
            }

            await _db.SaveChangesAsync();
        }

        public async Task<List<Course>> GetCoursesForTenantAsync(string tenantDomain)
        {
            return await _db.Courses
                .Include(c => c.Tenant)
                .Include(c => c.Language)
                .Include(c => c.Modules)
                .ThenInclude(m => m.Articles)
                .Where(c => c.Tenant!.Domain == tenantDomain)
                .ToListAsync();
        }

        public async Task<Article> GetArticleBySectionTitleAsync(string sectionTitle, string tenantDomain)
        {
            var article = await _db.Articles
                .Include(a => a.Blocks)
                .Include(a => a.Links)
                .Include(a => a.Language)
                .Include(a => a.Module)
                .ThenInclude(m => m.Course)
                .ThenInclude(c => c.Tenant)
                .FirstOrDefaultAsync(a => a.Title == sectionTitle && a.Module!.Course!.Tenant!.Domain == tenantDomain)
                ?? throw new Exception("Article not found");

            return article;
        }

        public async Task<List<TenantListItemDto>> GetTenantsAsync()
        {
            var tenants = await _db.Tenants
                .AsNoTracking()
                .Include(t => t.Courses)
                .ToListAsync();

            return tenants
                .OrderBy(t => t.Domain)
                .Select(DtoMapper.ToTenantListItemDto)
                .ToList();
        }

        public async Task<TenantPageDto> GetTenantPageAsync(string tenantDomain)
        {
            var tenant = await _db.Tenants
                .AsNoTracking()
                .Include(t => t.Courses)
                .FirstOrDefaultAsync(t => t.Domain == tenantDomain)
                ?? throw new KeyNotFoundException("Tenant not found");

            return DtoMapper.ToTenantPageDto(tenant);
        }

        public async Task<CoursePageDto> GetCoursePageAsync(string tenantDomain, int courseId)
        {
            var course = await _db.Courses
                .AsNoTracking()
                .Include(c => c.Tenant)
                .Include(c => c.Modules)
                .FirstOrDefaultAsync(c => c.Id == courseId && c.Tenant!.Domain == tenantDomain)
                ?? throw new KeyNotFoundException("Course not found");

            return DtoMapper.ToCoursePageDto(course);
        }

        public async Task<ModulePageDto> GetModulePageAsync(int moduleId)
        {
            var module = await _db.Modules
                .AsNoTracking()
                .Include(m => m.Articles)
                .FirstOrDefaultAsync(m => m.Id == moduleId)
                ?? throw new KeyNotFoundException("Module not found");

            return DtoMapper.ToModulePageDto(module);
        }

        public async Task<ArticlePageDto> GetArticlePageAsync(int articleId)
        {
            var article = await _db.Articles
                .AsNoTracking()
                .Include(a => a.Blocks)
                .Include(a => a.Links)
                .FirstOrDefaultAsync(a => a.Id == articleId)
                ?? throw new KeyNotFoundException("Article not found");

            return DtoMapper.ToArticlePageDto(article);
        }
    }
}