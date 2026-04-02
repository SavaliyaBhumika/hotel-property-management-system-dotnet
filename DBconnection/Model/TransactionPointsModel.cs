using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DBconnection.Model
{
    public class TransactionPointsModel
    {
        public string TransactionPointID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public int? SeqNo { get; set; }
        [Required(ErrorMessage = "Location is Required.")]
        public string Location_Term { get; set; }
        [Required(ErrorMessage = "Location is Required.")]
        public string TransactionPointName { get; set; }
        [Required(ErrorMessage = "Transaction Point Name is Required.")]
        public string MapTransPointName_Term { get; set; }
        public string Detail { get; set; }
        public string Thumbnail { get; set; }
        public bool IsRunByThirdpartyVendor { get; set; }
        public string VendorID { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }
        public bool IsCheckedLocation { get; set; }
        public string jsonOldData { get; set; }
    }
}
