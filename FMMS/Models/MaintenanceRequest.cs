using FMMS.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FMMS.Models
{
    public class MaintenanceRequest
    {
        public int Id { get; set; }
        public Customer Customer { get; set; }
        public MaintenanceServiceType ServiceType { get; set; }
        public string ProblemDescription { get; set; }
        public Priority Priority { get; set; }
        public RequestStatus Status { get; set; }
        public DateTime CreationDate { get; set; }
        public Technician AssignedTechnician { get; set; }
        public decimal FinalCost { get; set; }
    }
}
