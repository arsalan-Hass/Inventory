using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.Settings
{
    public class AssetRequirementOrder
    {
        public Entity.AssetRequirementOrderMaster AssetRequirementMaster { get; set; }
        public Entity.AssetRequirementOrderDetail AssetRequirementDetail { get; set; }
        public string ItemIssuanceReqCode { get; set; }
        public string SerialNo { get; set; }
        public Nullable<decimal> ItemInStock { get; set; }
        public bool IsGenerateOrderChecked { get; set; }
    }
}
