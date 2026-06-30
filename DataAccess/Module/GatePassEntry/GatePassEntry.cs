using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.GatePassEntry
{
    public class GatePassEntry : Base
    {
        protected int UpdateGatePassItemOrder(BusinessObject.Module.GatePassEntry.GatePassEntry obj, string GatePasstList, int UserId)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var RQM = context.GatePassEntryMasters.Where(x => x.GatePassNumber == obj.GatePassEntryMaster.GatePassNumber).FirstOrDefault();
                    if (RQM != null)
                    {
                        return -1;
                    }
                    
                    //var Status = context.LookupTypes.Where(x => x.Type == "PurchaseOrderStatus" && x.Values == "1").Select(x => x.Text).FirstOrDefault();
                    base.SaveGatePassEntry_Order(obj.GatePassEntryMaster.GatePassRequestNumber,
                        obj.GatePassEntryMaster.GatePassSupplierID,
                        obj.GatePassEntryMaster.GatePassEmployeeID,
                        obj.GatePassEntryMaster.GatePassReceiptNo,
                        obj.GatePassEntryMaster.GatePassDepartmentID,
                        obj.GatePassEntryMaster.GatePassStore,
                        obj.GatePassEntryMaster.DriverName,
                        obj.GatePassEntryMaster.DriverNIC,
                        obj.GatePassEntryMaster.VehicleName,
                        obj.GatePassEntryMaster.VehicleNumber,
                        obj.GatePassEntryMaster.VehicleEntryTime,
                        obj.GatePassEntryMaster.VehicleLeaveTime,
                        DateTime.Now,
                        obj.GatePassEntryMaster.GatePassDivisionID,
                        UserId,
                        obj.GatePassEntryMaster.GatePassNumber,
                        GatePasstList,
                        OutputId);
                    return (int)OutputId.Value;

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetGatePassEntryCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetGatePassEntryCount().FirstOrDefault();
                    var Code = "GTP-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.GetAllPurchaseDetailGetPass_Result> GetAllPurchaseDetailGetPass(string id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllPurchaseDetailGetPass_Result>();
                    if (id != string.Empty)
                    {
                        var Check = context.PurchaseOrderMasters.Where(x => x.MergeOrderID == id).FirstOrDefault();
                        if (Check != null)
                        {
                            if (Check.Status == 4)
                                List = context.GetAllPurchaseDetailGetPass().Where(x => x.MergeOrderId == id && x.ItemStatus == "4" && x.IsDeleted == false && x.Name != null).ToList();
                            else
                                List = context.GetAllPurchaseDetailGetPass().Where(x => x.MergeOrderId == id && x.IsDeleted == false && x.Name != null).ToList();
                        }
                    }
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllGatePassEntryMaster_Result> GetAllGatePassEntryMaster()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var GatePassItemList = new List<Entity.GetAllGatePassEntryMaster_Result>();
                    GatePassItemList = context.GetAllGatePassEntryMaster().ToList();
                    return GatePassItemList;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllGatePassEntryDetail_Result> GetAllGatePassEntryMasterById(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var GatePassDetailList = context.GetAllGatePassEntryDetail().Where(x => x.GatePassEntryID == id).ToList();
                    return GatePassDetailList;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteGatepassItemOrderMaster(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objGTPMaster = context.GatePassEntryMasters.Where(x => x.GatePassEntryID == Id).FirstOrDefault();
                    objGTPMaster.GatePassIsDeleted = true;
                    context.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
    }
}
