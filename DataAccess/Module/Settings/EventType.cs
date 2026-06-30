using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
    public class EventType : Base
    {

        protected int UpdateEventsType(Entity.EventsType ET_, int UserId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (ET_.EventsID == 0)
                    {
                        ET_.CreatedDate = DateTime.Now;
                        ET_.CreatedBy = UserId;
                        ET_.IsDeleted = false;
                        context.EventsTypes.Add(ET_);
                        context.SaveChanges();
                        return 1;
                    }
                    else
                    {
                        var obj = context.EventsTypes.Where(x => x.EventsID == ET_.EventsID).FirstOrDefault();
                        obj.EventsCode = ET_.EventsCode;
                        obj.EventsName = ET_.EventsName;
                        obj.Remarks = ET_.Remarks;
                        obj.EventsDate = ET_.EventsDate;
                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        return 2;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        protected bool DeleteEventsType(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var obj = context.EventsTypes.Where(x => x.EventsID == Id).FirstOrDefault();
                    if (obj != null)
                        obj.IsDeleted = true;
                    else
                    {
                        return false;
                    }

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

        public List<Entity.GetAllEventsType_Result> GetAllEventsTypes()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllEventsType_Result>();
                    List = context.GetAllEventsType().ToList();
                    return List;
                }


            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.EventsType GetEventsTypebyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ServicesList = BusinessObject.Module.Servicess.Services;
                    var objEvents = context.EventsTypes.Where(x => x.EventsID == id).FirstOrDefault();

                    return objEvents;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetEventsTypeCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetEventsTypeCount().FirstOrDefault();
                    var Code = "Eve-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

    }
}
