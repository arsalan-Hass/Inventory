using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
    public sealed class EventType : DataAccess.Module.Settings.EventType
    {
        #region Add/Update/Delete

        public new int UpdateEventsType(Entity.EventsType ET_, int UserId)
        {
            try
            {
                return base.UpdateEventsType(ET_, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteEventsType(int Id)
        {
            try
            {
                return base.DeleteEventsType(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllEventsType_Result> GetAllEventsTypes()
        {
            try
            {
                return base.GetAllEventsTypes();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.EventsType GetEventsTypebyId(int? id)
        {
            try
            {
                return base.GetEventsTypebyId(id);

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
                return base.GetEventsTypeCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
 
        #endregion

   
    }
}
