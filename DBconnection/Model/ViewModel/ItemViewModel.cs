using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class ItemViewModel
    {
        public ItemViewModel()
        {
            itemModel = new ItemModel();
            postingAccountList = new List<AccountModel>();
            unitOfMessureList = new List<ProjectTermResultVM>();
            mappingList = new List<ProjectTermResultVM>();
            itemTypeTermList = new List<ProjectTermResultVM>();
            categoryList = new List<CategoryModel>();
            categoryLocationList = new List<CategoryLocationModel>();
            itemCategory = new ItemCategoryModelView();
            itemCategoryList = new List<ItemCategoryModel>();
            taxAccountList = new List<ItemTaxJoinModel>();
        }
        public ItemModel itemModel { get; set; }
        public List<AccountModel> postingAccountList { get; set; }
        public List<ProjectTermResultVM> unitOfMessureList { get; set; }
        public List<ProjectTermResultVM> mappingList { get; set; }
        public List<ProjectTermResultVM> itemTypeTermList { get; set; }
        public List<CategoryModel> categoryList { get; set; }
        public List<CategoryLocationModel> categoryLocationList { get; set; }

        public ItemCategoryModelView itemCategory { get; set; }
        public List<ItemCategoryModel> itemCategoryList { get; set; } 

        public List<ItemTaxJoinModel> taxAccountList { get; set; }
    }

    public class ItemCategory
    {
        public ItemCategory()
        {
            itemCategory = new ItemCategoryModelView();
            itemCategoryList = new List<ItemCategoryModel>();
        }
        public ItemCategoryModelView itemCategory { get; set; }

        public List<ItemCategoryModel> itemCategoryList { get; set; }
        public int? IterationIdForDelete { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public string ItemID { get; set; }
        public string ErrorMessage { get; set; }

    }

    public class ItemCategoryModelView
    {
        public string ItemCategoryID { get; set; }
        public string ItemID { get; set; }  
        public string CategoryID { get; set; }
        public string Location_Term { get; set; }
        public string TransactionPointID { get; set; }
        public string CompanyID { get; set; }
        public string PropertyID { get; set; }
        public bool? IsActive { get; set; }
        public int? SeqNo { get; set; }
        public bool? IsSynch { get; set; }
        public DateTime? SynchOn { get; set; } 
        public string Category_Location_Term { get; set; }  
        public string CategoryName { get; set; }
        public bool IsTempDelete { get; set; }

    } 
}
