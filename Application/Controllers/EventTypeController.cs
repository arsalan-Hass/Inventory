using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class EventTypeController : BaseController
    {
        
        public ActionResult EventTypeList()
        {
            return View();
        }

        public ActionResult AddEdit(int? id)
        {
            if (id == null)
            {
                ViewBag.Heading = RHome.AddEventTypes;
                return View();
            }
            else
            {
                ViewBag.Heading = RHome.UpdateServicesType;
                BusinessLogic.Module.Settings.EventType blEventType = new BusinessLogic.Module.Settings.EventType();
                var Events = blEventType.GetEventsTypebyId(id);
                ViewBag.Page = "Edit";
                return View(Events);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(Entity.EventsType objEvents)
        {
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.EventType blEventType = new BusinessLogic.Module.Settings.EventType();           
            var result = blEventType.UpdateEventsType(objEvents, CurrentUser.UserID);
            if (result == 1) // 1 for Add Services; 2 for update Services
            {
                Msg = RHome.EventsTypeAddMsg;
            }
            else
            {
                Msg = RHome.EventsTypeUpdateMsg;
            }
            return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteEventsType(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.EventType blEventType = new BusinessLogic.Module.Settings.EventType();

            var result = blEventType.DeleteEventsType(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllEventsTypes()
        {
            BusinessLogic.Module.Settings.EventType blEventType = new BusinessLogic.Module.Settings.EventType();
            var check = blEventType.GetAllEventsTypes();
            foreach (var Event in check)
            {
                Event.EventsDate = Event.EventsDate.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetEventTypeCounts()
        {
            BusinessLogic.Module.Settings.EventType blEventType = new BusinessLogic.Module.Settings.EventType();
            var Count = blEventType.GetEventsTypeCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }
    }
}