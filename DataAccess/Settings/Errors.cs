using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Settings
{
    public class Errors : Base
    {
        
        public object GetValue(dynamic thisobj, dynamic exobj, string CallerName, string Code = null, string OtherDetail = null)
        {
            //throw new Exception();
            //PowerEnergy.DataAccess.Settings.Context context = SetContext();
            //PowerEnergy.BusinessObjects.Settings.ErrorLog obj;

            //using (context)
            //{
            //    obj = new PowerEnergy.BusinessObjects.Settings.ErrorLog();
            //    if (obj.ErrorLogId == 0)
            //    {
            //        System.Diagnostics.StackTrace trace = new System.Diagnostics.StackTrace(exobj, true);
            //        obj.ErrorTypeId = 1;
            //        obj.UserId = 1;
            //        obj.Source = thisobj + trace.GetFrame(0).GetMethod().ReflectedType.FullName;
            //        obj.Method = CallerName;
            //        obj.Messages = ((Exception)exobj).ToString();
            //        obj.ErrorDate = DateTime.Now;
            //        context.ErrorLogs.Add(obj);
            //        context.SaveChanges(obj.UserId.ToString());
            //    }
            //}
            return null;
        }

       

    }
}
