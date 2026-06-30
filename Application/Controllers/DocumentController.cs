using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class DocumentController : Controller
    {
        // GET: Document
        public ActionResult DocumentList()
        {
            return View();
        }

        public ActionResult AddEdit() {

            return PartialView("~/Views/Shared/_UploadDocument.cshtml");
        }
        [HttpPost]
        public JsonResult SaveAddEdit(Entity.Document obj , HttpPostedFileBase Path)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Document.DocumentUpload blDocument = new BusinessLogic.Module.Document.DocumentUpload();
            if (Path.ContentLength > 0)
            {
               // Random objRand = new Random(DateTime.Now.Millisecond);
                var Dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
                string extension = System.IO.Path.GetExtension(Path.FileName);
                string filename = DateTime.Now.ToString("ddMMyyyHmmss") + Path.FileName;
                var filePath = Dir + filename;
                Path.SaveAs(filePath);
                obj.Path ="/Files/UploadDocument/" + filename;
            }
            blDocument.AddDocument(obj, CurrentUser.UserID);
           
            return Json(true, JsonRequestBehavior.AllowGet);
        }
    }
}