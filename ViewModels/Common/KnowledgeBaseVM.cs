using System;
using System.Collections.Generic;

namespace ViewModels.Common
{
    public class KnowledgeBaseCategoryVM
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Icon { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public int ArticleCount { get; set; }
    }

    public class KnowledgeBaseArticleVM
    {
        public long Id { get; set; }
        public long CategoryId { get; set; }
        public string CategoryName { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Slug { get; set; }
        public int ViewCount { get; set; }
        public bool IsPublished { get; set; }
        public string CreatedByName { get; set; }
        public DateTime CreatedOn { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }

    public class KnowledgeBaseSearchResultVM
    {
        public long ArticleId { get; set; }
        public string Title { get; set; }
        public string Snippet { get; set; }
        public string CategoryName { get; set; }
    }
}
