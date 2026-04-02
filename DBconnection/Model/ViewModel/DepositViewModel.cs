using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
  public class DepositViewModel : DepositModel
    {
        public DepositViewModel()
        {
            MapDepositName = new List<ProjectTermResultVM>();
            DepositTypeTerm = new List<ProjectTermResultVM>();
            Accountgroup = new List<AccountModel>();
        }
        public List<ProjectTermResultVM> MapDepositName { get; set; }
        public List<ProjectTermResultVM> DepositTypeTerm { get; set; }
        public List<AccountModel> Accountgroup { get; set; }

    }
}
