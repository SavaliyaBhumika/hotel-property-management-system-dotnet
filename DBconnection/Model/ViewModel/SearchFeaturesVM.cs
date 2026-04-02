using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class SearchFeaturesVM : PaginationModel
    {
        public string FeatureID { get; set; }

        [Required]
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string FeatureName { get; set; }
        public string MapFeatureName_Term { get; set; }
    }
}
