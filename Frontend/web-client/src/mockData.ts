import type {
  TenantListItemDto,
  TenantPageDto,
  CoursePageDto,
  ModulePageDto,
  ArticlePageDto,
} from './types/DtoTypes';

export const mockTenants: TenantListItemDto[] = [
  {
    domain: "csharp",
    courses: [
      { id: 1, title: "C# Basics" },
      { id: 2, title: "Advanced C#" }
    ]
  },
  {
    domain: "dotnet",
    courses: [
      { id: 3, title: ".NET Fundamentals" }
    ]
  }
];

export const mockTenantPages: Record<string, TenantPageDto> = {
  "csharp": {
    domain: "csharp",
    courses: [
      { id: 1, title: "C# Basics" },
      { id: 2, title: "Advanced C#" }
    ]
  },
  "dotnet": {
    domain: "dotnet",
    courses: [
      { id: 3, title: ".NET Fundamentals" }
    ]
  }
};

export const mockCourses: Record<number, CoursePageDto> = {
  1: {
    id: 1,
    title: "C# Basics",
    description: "Learn the basics of C# language",
    modules: [
      { id: 11, title: "Variables", description: "Variables overview" },
      { id: 12, title: "Methods", description: "Methods in C#" }
    ]
  },
  2: {
    id: 2,
    title: "Advanced C#",
    description: "Deep dive into C# internals",
    modules: [
      { id: 21, title: "LINQ", description: "LINQ introduction" }
    ]
  },
  3: {
    id: 3,
    title: ".NET Fundamentals",
    description: ".NET ecosystem overview",
    modules: [
      { id: 31, title: "CLR", description: "Common Language Runtime" }
    ]
  },
};

export const mockModules: Record<number, ModulePageDto> = {
  11: {
    id: 11,
    title: "Variables",
    description: "Variables in C#",
    articles: [
      { id: 101, title: "What is a variable?" },
      { id: 102, title: "Variable types" }
    ]
  },
  12: {
    id: 12,
    title: "Methods",
    description: "Methods in C#",
    articles: [
      { id: 103, title: "Defining a method" }
    ]
  },
  21: {
    id: 21,
    title: "LINQ",
    description: "LINQ basics",
    articles: [
      { id: 104, title: "LINQ syntax" }
    ]
  },
  31: {
    id: 31,
    title: "CLR",
    description: "What is CLR?",
    articles: [
      { id: 105, title: "CLR overview" }
    ]
  },
};

export const mockArticles: Record<number, ArticlePageDto> = {
  101: {
    id: 101,
    title: "What is a variable?",
    introduction: "Variables store data in memory.",
    summary: "Variables are fundamental in C#.",
    blocks: [
      {
        id: 1,
        order: 1,
        heading: "Declaration",
        text: "Use int x = 5; to declare an integer variable.",
        example: "int x = 5;"
      }
    ],
    links: [{ id: 1, url: "https://learn.microsoft.com" }]
  },

  102: {
    id: 102,
    title: "Variable types",
    introduction: "C# includes many built-in types.",
    summary: "Know your data types.",
    blocks: [
      {
        id: 1,
        order: 1,
        heading: "Integers",
        text: "int, long, short — integer types.",
        example: "long number = 1000L;"
      }
    ],
    links: []
  },

  103: {
    id: 103,
    title: "Defining a method",
    introduction: "Methods contain reusable code.",
    summary: "",
    blocks: [],
    links: []
  },

  104: {
    id: 104,
    title: "LINQ syntax",
    introduction: "LINQ lets you query data.",
    summary: "",
    blocks: [],
    links: []
  },

  105: {
    id: 105,
    title: "CLR overview",
    introduction: "CLR is .NET runtime.",
    summary: "",
    blocks: [],
    links: []
  }
};