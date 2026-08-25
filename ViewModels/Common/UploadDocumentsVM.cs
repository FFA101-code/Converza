using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.Common
{
    public class UploadDocumentsVM
    {
        public string DocumentOrignalName { get; set; }
        public string DocumentName { get; set; }
        public string DocumentType { get; set; }
        public int ErrorCode { get; set; }
        public string TempChatId { get; set; }
    }
}
