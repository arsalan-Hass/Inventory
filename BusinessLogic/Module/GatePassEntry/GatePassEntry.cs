using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.GatePassEntry
{
    public sealed class GatePassEntry : DataAccess.Module.GatePassEntry.GatePassEntry
    {
        public new int UpdateGatePassItemOrder(BusinessObject.Module.GatePassEntry.GatePassEntry obj, string List, int UserId)
        {
            try
            {
                List<BusinessObject.GatePassItemOrder> myDeserializedObjList = (List<BusinessObject.GatePassItemOrder>)Newtonsoft.Json.JsonConvert.DeserializeObject(List, typeof(List<BusinessObject.GatePassItemOrder>));
                string GatePassItemOrderList = CommonFunctions.GatePassItemOrderToXml(myDeserializedObjList);
                return base.UpdateGatePassItemOrder(obj, GatePassItemOrderList, UserId);
                // return "true";

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetGatePassEntryCount()
        {
            try
            {
                return base.GetGatePassEntryCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public List<Entity.GetAllGatePassEntryMaster_Result> GetAllGatePassEntryMaster()
        {
            try
            {                
                return base.GetAllGatePassEntryMaster();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.GetAllGatePassEntryDetail_Result> GetAllGatePassEntryMasterById(int? id)
        {
            try
            {
                return base.GetAllGatePassEntryMasterById(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteGatepassItemOrderMaster(int Id)
        {
            try
            {
                return base.DeleteGatepassItemOrderMaster(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

    }
}
