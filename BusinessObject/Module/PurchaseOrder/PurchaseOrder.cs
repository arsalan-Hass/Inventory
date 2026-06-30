using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Module.PurchaseOrder
{
   public class PurchaseOrder 
    {
        public Entity.PurchaseOrderMaster PurchaseOrderMaster { get; set; }
        public Entity.PurchaseOrderDetail PurchaseOrderDetail { get; set; }
        public string Type { get; set; }
        public bool isSupplierTypeChecked { get; set; }
        public string AssetStatus { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime? RepairReturnDate { get; set; }
        public Nullable<bool> checkRate { get; set; }
    }

    public class SORTABC
    {
        public List<GetEventOrderDetailForPrint> OrderDetailForPrintList { get; set; }
        public int SortOrder { get; set; }
    }
    public class GetEventOrderDetailForPrint
    {
        public int SortOrder { get; set; }
        public int PurchaseOrderMasterID { get; set; }
        public Nullable<decimal> TotalAmountItems { get; set; }
        public string RequestNumber { get; set; }
        public string Requestby { get; set; }
        public Nullable<System.DateTime> OrderDate { get; set; }
        public string OrderBy { get; set; }
        public Nullable<decimal> RequestQuantity { get; set; }
        public string ItemsEn { get; set; }
        public string ItemsUr { get; set; }
        public Nullable<decimal> Price { get; set; }
        public Nullable<decimal> ApprovedQuantity { get; set; }
        public Nullable<decimal> Rate { get; set; }
        public Nullable<int> ItemRecievedBy { get; set; }
        public Nullable<System.DateTime> ItemRecievedDate { get; set; }
        public string Approvedby { get; set; }
        public string ReceivedBy { get; set; }
        public string UserName { get; set; }
        public Nullable<decimal> RecievedQuantity { get; set; }
        public string ShortDescription { get; set; }
        public string observation { get; set; }
        public string Department { get; set; }
        public string UnitMeasures { get; set; }
        public string ResponseName { get; set; }
        public string CompanyName { get; set; }
        public string SupplierTypes { get; set; }
        public string EventName { get; set; }
        public Nullable<decimal> ItemInStock { get; set; }

        public static explicit operator GetEventOrderDetailForPrint(GetEventOrderDetailForPrint_Result v)
        {
            throw new NotImplementedException();
        }
    }
}
