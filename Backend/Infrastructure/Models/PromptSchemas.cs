using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Models
{
    public static class PromptSchemas
    {
        public const string CourseListSchema = """
        {
          "type": "object",
          "properties": {
            "Language": { "type": "string" },
            "Domain": { "type": "string" },
            "Courses": {
              "type": "array",
              "items": {
                "type": "object",
                "properties": {
                  "Title": { "type": "string" },
                  "Description": { "type": "string" },
                  "TopicsCovered": {
                    "type": "array",
                    "items": { "type": "string" }
                  }
                },
                "required": ["Title", "Description", "TopicsCovered"],
                "additionalProperties": false
              }
            }
          },
          "required": ["Language", "Domain", "Courses"],
          "additionalProperties": false
        }
        """;

        public const string CoursePlanSchema = """
        {
          "type": "object",
          "properties": {
            "Language": { "type": "string" },
            "Modules": {
              "type": "array",
              "items": {
                "type": "object",
                "properties": {
                  "ModuleTitle": { "type": "string" },
                  "ModuleDescription": { "type": "string" },
                  "Sections": {
                    "type": "array",
                    "items": { "type": "string" }
                  }
                },
                "required": ["ModuleTitle", "ModuleDescription", "Sections"],
                "additionalProperties": false
              }
            }
          },
          "required": ["Language", "Modules"],
          "additionalProperties": false
        }
        """;

        public const string SectionArticleSchema = """
        {
          "type": "object",
          "properties": {
            "Language": { "type": "string" },
            "Content": {
              "type": "object",
              "properties": {
                "Introduction": { "type": "string" },
                "MainContent": {
                  "type": "array",
                  "items": {
                    "type": "object",
                    "properties": {
                      "Heading": { "type": "string" },
                      "Text": { "type": "string" },
                      "Example": { "type": "string" }
                    },
                    "required": ["Heading", "Text", "Example"],
                    "additionalProperties": false
                  }
                },
                "Summary": { "type": "string" }
              },
              "required": ["Introduction", "MainContent", "Summary"],
              "additionalProperties": false
            },
            "Links": {
              "type": "array",
              "items": { "type": "string" }
            }
          },
          "required": ["Language", "Content", "Links"],
          "additionalProperties": false
        }
        """;
    }
}
