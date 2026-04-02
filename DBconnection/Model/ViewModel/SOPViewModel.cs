using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
   public class SOPViewModel: SOPModel
    {
        public SOPViewModel()
        {
            ModuleTerm = new List<ModuleNames>();
            menuNameList = new List<MenuNames>();

        }
        public List<ModuleNames> ModuleTerm { get; set; }
        public List<MenuNames> menuNameList { get; set; }


    }
}
