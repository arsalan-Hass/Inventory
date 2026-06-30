using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.Settings
{
    public class AssetTransfer
    {
        public int? AssetTransferID { get; set; }
        public string AssetTransferCode { get; set; }
        public string AssetCode { get; set; }
        public Nullable<int> AssetTransDepartmentID { get; set; }
        public string AssetTransAssetLocation { get; set; }
        public Nullable<int> AllocatedToEmployeeID { get; set; }
        public string Reason { get; set; }
        public string NatureOfTransfer { get; set; }
        public string Duration { get; set; }
        public string AssetTransferProcedure { get; set; }
        public Nullable<int> ReceiverBy { get; set; }
        public Nullable<int> SupplierBy { get; set; }
        public Nullable<int> CreatedBy { get; set; }
        public Nullable<System.DateTime> CreatedDate { get; set; }
        public Nullable<int> ModifiedBy { get; set; }
        public Nullable<System.DateTime> ModifiedDate { get; set; }      
        public Nullable<bool> IsDeleted { get; set; }                     

    }
}
