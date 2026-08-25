using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class Businessday
    {
        public Businessday()
        {
            Businesshours = new HashSet<Businesshour>();
        }

        public int DayId { get; set; }
        public int? BusinessId { get; set; }
        public int DayIndex { get; set; }
        public bool IsActive { get; set; }

        public virtual Business Business { get; set; }
        public virtual ICollection<Businesshour> Businesshours { get; set; }
    }
}
