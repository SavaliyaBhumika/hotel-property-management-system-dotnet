using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
     public class LocationsViewModel
    {
        public LocationsViewModel()
        {
            locations = new Locations();
            wherehoueslist =new List<Warehouse>();
        }
       public Locations locations { get; set; }
        public List<Warehouse> wherehoueslist { get; set; }
    }
}
