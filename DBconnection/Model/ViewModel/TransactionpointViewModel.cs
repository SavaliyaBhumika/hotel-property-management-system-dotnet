using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
   public class TransactionpointViewModel :TransactionPointsModel
    {
        public TransactionpointViewModel()
        {
            LocationTerm = new List<ProjectTermResultVM>();
            MapTransPointNameTerm = new List<ProjectTermResultVM>();
        }
        public List<ProjectTermResultVM> LocationTerm { get; set; }
        public List<ProjectTermResultVM> MapTransPointNameTerm { get; set; }
    }
}
