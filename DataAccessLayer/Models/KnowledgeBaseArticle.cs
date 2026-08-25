using System;

#nullable disable

namespace DataAccessLayer.Models
{
    public class KnowledgeBaseArticle
    {
        public long Id { get; set; }
        public int Organizationid { get; set; }
        public long CategoryId { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Slug { get; set; }
        public int ViewCount { get; set; }
        public bool IsPublished { get; set; }
        public long CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public long? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
    }
}
