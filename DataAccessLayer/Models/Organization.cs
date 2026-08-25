using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class Organization
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Address { get; set; }
        public string Displayname { get; set; }
        public string Timezone { get; set; }
        public string Orgcolor { get; set; }
        public string Logo { get; set; }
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
