using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.GatePassEntry
{
    public class GatePassEntry
    {
        public Entity.GatePassEntryMaster GatePassEntryMaster { get; set; }
        public Entity.GatePassEntryDetail GatePassEntryDetail { get; set; }
        public string ItemIssuanceReqCode { get; set; }
        public string SerialNo { get; set; }
        public Nullable<decimal> ItemInStock { get; set; }
        public bool IsGenerateOrderChecked { get; set; }
        public bool isChecked { get; set; }
        public string IsItemAsset { get; set; }
    }
}
