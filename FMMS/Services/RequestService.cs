using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FMMS.Enums;
using FMMS.Models;
using global::FMMS.Enums;
using global::FMMS.Models;


namespace FMMS.Services
{
   
    public class RequestService
    {
        public bool AddRequest(MaintenanceRequest request)
        {
            if (request == null || request.Id <= 0 ||
                request.Customer == null ||
                string.IsNullOrWhiteSpace(request.ProblemDescription))
                return false;

            foreach (MaintenanceRequest item in DataStore.Requests)
            {
                if (item.Id == request.Id)
                    return false;
            }

            request.Status = RequestStatus.Pending;
            request.AssignedTechnician = null;
            request.CreationDate = DateTime.Now;

            DataStore.Requests.Add(request);
            return true;
        }

        public bool AssignTechnician(int requestId, int technicianId)
        {
            MaintenanceRequest request = null;
            Technician technician = null;

            foreach (MaintenanceRequest item in DataStore.Requests)
                if (item.Id == requestId)
                    request = item;

            foreach (Technician item in DataStore.Technicians)
                if (item.Id == technicianId)
                    technician = item;

            if (request == null || technician == null ||
                request.Status != RequestStatus.Pending ||
                !technician.IsAvailable ||
                technician.Specialization != request.ServiceType)
                return false;

            request.AssignedTechnician = technician;
            request.Status = RequestStatus.Assigned;
            technician.IsAvailable = false;

            return true;
        }

        public bool UpdateStatus(int requestId, RequestStatus newStatus)
        {
            foreach (MaintenanceRequest request in DataStore.Requests)
            {
                if (request.Id != requestId)
                    continue;

                bool valid =
                    (request.Status == RequestStatus.Assigned &&
                     newStatus == RequestStatus.InProgress) ||
                    (request.Status == RequestStatus.Pending &&
                     newStatus == RequestStatus.Cancelled) ||
                    (request.Status == RequestStatus.Assigned &&
                     newStatus == RequestStatus.Cancelled) ||
                    (request.Status == RequestStatus.InProgress &&
                     newStatus == RequestStatus.Completed);

                if (!valid)
                    return false;

                request.Status = newStatus;

                if (newStatus == RequestStatus.Cancelled ||
                    newStatus == RequestStatus.Completed)
                {
                    if (request.AssignedTechnician != null)
                        request.AssignedTechnician.IsAvailable = true;
                }

                return true;
            }

            return false;
        }

        public bool CompleteRequest(
            int requestId,
            decimal workingHours,
            decimal materialCost,
            decimal laborCost,
            decimal additionalCharge)
        {
            if (workingHours <= 0 || materialCost < 0)
                return false;

            foreach (MaintenanceRequest request in DataStore.Requests)
            {
                if (request.Id != requestId ||
                    request.Status != RequestStatus.InProgress ||
                    request.AssignedTechnician == null)
                    continue;

                decimal baseFee = 0;
                decimal extra = 0;
                decimal surcharge = 0;

                switch (request.ServiceType)
                {
                    case MaintenanceServiceType.Electrical:
                        baseFee = 150;
                        break;

                    case MaintenanceServiceType.Plumbing:
                        baseFee = 100;
                        additionalCharge = materialCost * 0.10m;
                        break;

                    case MaintenanceServiceType.HVAC:
                        baseFee = 250;
                        additionalCharge = laborCost * 0.15m;
                        break;
                }

                laborCost = workingHours *
                            request.AssignedTechnician.HourlyRate;

                decimal subtotal = baseFee + laborCost +
                                   materialCost + additionalCharge;

                switch (request.Priority)
                {
                    case Priority.High:
                        surcharge = 0.10m;
                        break;

                    case Priority.Emergency:
                        surcharge = 0.25m;
                        break;
                }

                request.FinalCost = Math.Round(
                    subtotal * (1 + surcharge), 2);

                return UpdateStatus(requestId, RequestStatus.Completed);
            }

            return false;
        }
    }
}
