using System;
using System.Collections.Generic;

#nullable disable

namespace DataAccessLayer.Models
{
    public partial class Businesshour
    {
        public int HourId { get; set; }
        public int? DayId { get; set; }
        public int? StartTime { get; set; }
        public int? EndTime { get; set; }

        public virtual Businessday Day { get; set; }
    }
}
