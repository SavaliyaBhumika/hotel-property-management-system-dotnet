using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
   public class AttributesViewModel: AttributesModel
    {
        public AttributesViewModel()
        {
            MapAttributeNameTerm = new List<ProjectTermResultVM>();
        }
        public List<ProjectTermResultVM> MapAttributeNameTerm { get; set; }
    }
}
