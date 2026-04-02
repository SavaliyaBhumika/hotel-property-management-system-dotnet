using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.AspNetCore.Http;  //ifromfiel 

namespace DBconnection.Model
{
    public class ItemModel
    {
       
        public string ItemID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }

        [Required(ErrorMessage = "Code is Required.")]
        [StringLength(10, MinimumLength = 1)]
        public string Code { get; set; }

        [Required(ErrorMessage = "Item Name is Required.")]
        [StringLength(61)]
        public string ItemName { get; set; }
        [Required(ErrorMessage = "Mapping Type Term is Required.")]
        public string MapItemName_Term { get; set; }
        [Required(ErrorMessage = "Detail is Required.")]
        [StringLength(321)]
        public string ItemDetail { get; set; }
        [Required(ErrorMessage = "Item Type is Required.")]
        public string ItemType_Term { get; set; }
        [Required(AllowEmptyStrings = false)]
        public string Status_Term { get; set; }
        [Required(ErrorMessage = "PostingAcct is Required.")]
        public string PostingAcctID { get; set; }
        public string COGSAcctID { get; set; }
        public string AssetAcctID { get; set; }
        public string PreferredVendorID { get; set; }
        [Required(ErrorMessage = "Min Stock is Required.")]
        [RegularExpression(@"^\d{0,6}(\.\d{1,2})?$", ErrorMessage = "Minimum Stock should be a digit.")]
        public decimal? MinStock { get; set; }
        [Required(ErrorMessage = "Max Stock is Required.")]
        [RegularExpression(@"^\d{0,6}(\.\d{1,2})?$", ErrorMessage = "Maximum Stock should be a digit.")]
        
        public decimal? MaxStock { get; set; }
        [Required(ErrorMessage = "Unit Of Measure is Required.")]
        public string UnitOfMeasure_Term { get; set; }
        [Required(ErrorMessage = "This Sales Price Required.")]
        [RegularExpression(@"^\d{0,6}(\.\d{1,2})?$", ErrorMessage = "Sales Price should be a digit.")]
        public decimal? SalesPrice { get; set; }
        public string Thumbnail { get; set; }
        public string BarcodeText { get; set; }
        [Required(ErrorMessage = "Purchase Price is Required.")]
        [RegularExpression(@"^\d{0,6}(\.\d{1,2})?$", ErrorMessage = "Purchase price should be a digit.")]
        public decimal? PurchasePrice { get; set; }
        [Required(ErrorMessage = "Stock On Hand is Required.")]
        [RegularExpression(@"^\d{0,6}(\.\d{1,2})?$", ErrorMessage = "Current Stock should be a digit.")]
        public decimal? StockOnHand { get; set; }
        public int? SeqNo { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; }
        public bool? IsActive { get; set; }
        public DateTime? UpdateLog { get; set; }
        public DateTime? CreatedOn { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public string UpdatedBy { get; set; }

        //ratecard
        public bool israteservices { get; set; }
        public string PostingFrequency { get; set; }
        public string ServiceFrequency { get; set; }
        public ItemThumbnail ThumbnailImageModel { get; set; }


        //ratecard

        //Item TAX

        public Decimal TAX { get; set;}
        public int Qty { get; set; }
        public Decimal TotalAmt { get; set; }
        //Item TAX

        //Item Posting Account

        public String PostingAcctName { get; set; }
        public string jsonOldData { get; set; }
        //Item Posting Account
        public string ThumbnailImagePath { get; set; }
    }
    public class ItemThumbnail
    { 
        public IFormFile ThumbnailImage { get; set; }
    }
}
