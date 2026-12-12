using FMMS.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FMMS.Services
{
    public class CustomerService
    {
        public bool AddCustomer(Customer customer)
        {
            if (customer == null ||
                customer.Id <= 0 ||
                string.IsNullOrWhiteSpace(customer.FullName) ||
                string.IsNullOrWhiteSpace(customer.PhoneNumber) ||
                string.IsNullOrWhiteSpace(customer.Address))
                return false;

            foreach (Customer item in DataStore.Customers)
            {
                if (item.Id == customer.Id ||
                    item.PhoneNumber == customer.PhoneNumber)
                    return false;
            }

            DataStore.Customers.Add(customer);
            return true;
        }
    }
