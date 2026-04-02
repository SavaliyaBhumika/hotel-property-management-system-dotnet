using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
   public class DiscountsViewModel: DiscountsModel
    {
        public DiscountsViewModel()
        {
            DiscountMapping = new List<ProjectTermResultVM>();
            Discount_Type_Term = new List<ProjectTermResultVM>();
            DiscountTransType = new List<ProjectTermResultVM>();
        }
        public List<ProjectTermResultVM> DiscountMapping { get; set; }
        public List<ProjectTermResultVM> Discount_Type_Term { get; set; }
        public List<ProjectTermResultVM> DiscountTransType { get; set; }
    }
}
