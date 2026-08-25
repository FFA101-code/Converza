using System;
using System.Collections.Generic;
using System.Text;

namespace ViewModels.Common
{
    public class OrganizationVM
    {
        public int Id { get; set; }
        public string OrgName { get; set; } = "";
        public string Email { get; set; } = "";
        public string Phone { get; set; } = "";
        public string Address { get; set; } = "";
        public string Displayname { get; set; } = "";
        public string Timezone { get; set; }
        public string Orgcolor { get; set; }
        public string Logo { get; set; }
        public int ErrorCode { get; set; }
        public string ChatResolvedMessage { get; set; }
        public string WidgetWelcomeMessage { get; set; }
        public string WidgetColor { get; set; }
        public string WidgetPosition { get; set; }
        public string WidgetButtonText { get; set; }
        public bool WidgetShowAgentPhoto { get; set; }
        public bool CsatEnabled { get; set; }
        public string CsatQuestion { get; set; }
    }
}
