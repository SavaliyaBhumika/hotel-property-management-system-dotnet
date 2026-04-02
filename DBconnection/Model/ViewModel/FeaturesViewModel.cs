using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
   public class FeaturesViewModel : FeaturesModel
    {
        public FeaturesViewModel()
        {
            MapFeatureNameTerm = new List<ProjectTermResultVM>();
        }
        public List<ProjectTermResultVM> MapFeatureNameTerm { get; set; }
    }
}
