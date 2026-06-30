using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.ItemRequirementOrder
{
   public class ItemItemRequirementOrder
    {
        public Entity.RequirementItemOrderMaster RequirementItemMaster { get; set; }
        public Entity.RequirementItemOrderDetail RequirementItemDetail { get; set; }
        public string ItemIssuanceReqCode { get; set; }
        public string SerialNo { get; set; }
        public Nullable<decimal> ItemInStock { get; set; }
        public bool IsGenerateOrderChecked { get; set; }
        public bool isChecked { get; set; }
        public string IsItemAsset { get; set; }


    }
}
