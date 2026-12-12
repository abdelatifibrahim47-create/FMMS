using FMMS.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FMMS.Models
{
    public class Technician
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public MaintenanceServiceType Specialization { get; set; }
        public decimal HourlyRate { get; set; }
        public bool IsAvailable { get; set; }
    }
}
