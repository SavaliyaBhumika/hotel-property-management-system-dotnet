using System;
using System.Collections.Generic;
using System.Text;

namespace DBconnection.Model.ViewModel
{
    public class BlockRoomViewModel
    {
        public BlockRoomViewModel()
        {
            BlockRoom = new BlockRoomModel();
        }

        public BlockRoomModel BlockRoom { get; set; }
    }
}
