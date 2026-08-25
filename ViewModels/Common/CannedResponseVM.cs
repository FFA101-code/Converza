using System;

namespace ViewModels.Common
{
    public class CannedResponseVM
    {
        public long Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public string Shortcut { get; set; }
        public long? CategoryId { get; set; }
        public string CategoryName { get; set; }
        public bool IsActive { get; set; } = true;
        public bool IsPersonal { get; set; }
        public long CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
    }

    public class CannedResponseCategoryVM
    {
        public long Id { get; set; }
        public string Name { get; set; }
    }
}
