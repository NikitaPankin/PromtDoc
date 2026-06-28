export type CourseSummaryDto = {
  id: number;
  title: string;
};

export type TenantListItemDto = {
  domain: string;
  courses: CourseSummaryDto[];
};

export type TenantPageDto = {
  domain: string;
  courses: CourseSummaryDto[];
};

export type ModuleSummaryDto = {
  id: number;
  title: string;
  description: string;
};

export type CoursePageDto = {
  id: number;
  title: string;
  description: string;
  modules: ModuleSummaryDto[];
};

export type ArticleSummaryDto = {
  id: number;
  title: string;
};

export type ModulePageDto = {
  id: number;
  title: string;
  description: string;
  articles: ArticleSummaryDto[];
};

export type ArticleContentBlockDto = {
  id: number;
  order: number;
  heading: string;
  text: string;
  example: string;
};

export type ArticleLinkDto = {
  id: number;
  url: string;
};

export type ArticlePageDto = {
  id: number;
  title: string;
  introduction: string;
  summary: string;
  blocks: ArticleContentBlockDto[];
  links: ArticleLinkDto[];
};