using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model
{
    public class CategoryViewModel : CategoryModel
    {
        public CategoryViewModel()
        {
            MapCategoryName = new List<ProjectTermResultVM>();
            parentCategory = new List<CategoryModel>();
            Location = new List<TransactionPointsModel>();
            locationCategory = new List<CategoryLocationModel>();
        }
        public List<ProjectTermResultVM> MapCategoryName { get; set; }
        public List<CategoryModel> parentCategory { get; set; }
        public List<TransactionPointsModel> Location { get; set; }
        public List<CategoryLocationModel> locationCategory { get; set; }
    }
}
