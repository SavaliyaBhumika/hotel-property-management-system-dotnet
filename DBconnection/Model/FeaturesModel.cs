using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class FeaturesModel
    {
        public string FeatureID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public int SeqNo { get; set; }
        [Required(ErrorMessage = "Feature Name is Required.")]
        public string FeatureName { get; set; }
        [Required(ErrorMessage = "Mapping is Required.")]
        public string MapFeatureName_Term { get; set; }
        [Required(ErrorMessage = "Feature Detail is Required.")]
        public string FeatureDetail { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public decimal? OnDemagePricing { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public bool IsFeatureChecked { get; set; }
         public string jsonOldData { get; set; }

    }
}
