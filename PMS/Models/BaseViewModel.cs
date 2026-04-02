using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PMS.Models
{
    public class BaseViewModel
    {
        public string UserID { get; set; }
        public List<string> Header { get; set; } = new List<string>();
        public string ActiveMenuName { get; set; } = "";
        public List<string> GeneralMenuForControllers { get; set; } = new List<string> { "Home", "Property", "Company", "CompanyConfig" , "InfillSetup",  "ScriptSetup", "PolicySetup", "SOPSetup" }.ToList();
        public List<string> UserSetupMenuForControllers { get; set; } = new List<string> { "Employee", "User", "Role", "Department" }.ToList();

        public List<string> CommunicationSetup { get; set; } = new List<string> { "EmailTemplate", "EmailConfig" }.ToList();
        public List<string> Setup { get; set; } = new List<string> { "Floor", "Wing", "Amenities","RoomType","Room", "ControlINumber" }.ToList();
        public List<string> ServiceSetup { get; set; } = new List<string> { "Location", "Item","Category" }.ToList();
        public List<string> RateSetup { get; set; } = new List<string> { "DiscountSetUp", "Deposit","RateCard","Service" }.ToList();
        public List<string> ReservationSetup { get; set; } = new List<string> { "reservationconfig", "LatePaymentPolicy", "CancellationPolicy" }.ToList();
    }
}
