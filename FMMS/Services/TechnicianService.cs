using FMMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FMMS.Services
{
    public class TechnicianService
    {
        public bool AddTechnician(Technician technician)
        {
            if (technician == null ||
                technician.Id <= 0 ||
                string.IsNullOrWhiteSpace(technician.FullName) ||
                technician.HourlyRate <= 0)
                return false;

            foreach (Technician item in DataStore.Technicians)
            {
                if (item.Id == technician.Id)
                    return false;
            }

            technician.IsAvailable = true;
            DataStore.Technicians.Add(technician);
            return true;
        }
    }
