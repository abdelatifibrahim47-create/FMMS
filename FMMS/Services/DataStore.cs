using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FMMS.Enums;

namespace FMMS.Services
{
   
    
        public static class DataStore
        {
            public static List<Customer> Customers = new List<Customer>();
            public static List<Technician> Technicians = new List<Technician>();
            public static List<MaintenanceRequest> Requests = new List<MaintenanceRequest>();
        }
    
}
