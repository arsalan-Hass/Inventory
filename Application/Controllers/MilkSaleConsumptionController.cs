using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class MilkSaleConsumptionController : BaseController
    {
        // GET: Project
        public ActionResult MilkSaleConsumptionList()
        {
            return View();
        }
        public ActionResult AddEdit(int? id)
        {
            List<SelectListItem> ObjMilkSaleConsumptionTime = new List<SelectListItem>()
                {
                    new SelectListItem {Text=RHome.Morning,Value="Morning" },
                    new SelectListItem {Text=RHome.Evening,Value="Evening"},

                };
            ViewBag.ListMilkSaleConsumptionTime = ObjMilkSaleConsumptionTime;

            List<SelectListItem> ObjMilkSaleConsumptionUser = new List<SelectListItem>()
                {
                    new SelectListItem {Text=RHome.Admin,Value="Admin" },
                    new SelectListItem {Text=RHome.Book,Value="Book"},
                    new SelectListItem {Text=RHome.Staff,Value="Staff"},
                    new SelectListItem {Text=RHome.TeaYogurt,Value="TeaYogurt"},
                    new SelectListItem {Text=RHome.Other,Value="Other"},

                };
            ViewBag.ListMilkSaleConsumptionUser = ObjMilkSaleConsumptionUser;
            Session["ControllerName"] = "MilkSaleConsumption";
            if (id == null)
            {
                ViewBag.Heading = RHome.MilksaleConsumptionTitle;
                ViewData["EmpId"] = 0;
                //ViewBag.DocumentModel = new Entity.Document();
                Entity.MilkSaleConsumption obj = new Entity.MilkSaleConsumption();               
                return View(obj);
            }
            else
            {
                BusinessLogic.Module.Settings.MilkSaleConsumption blMilkSaleConsumption = new BusinessLogic.Module.Settings.MilkSaleConsumption();
                ViewBag.Heading = RHome.MilkSaleupdate;                           
                ViewBag.Page = "Edit";
                ViewBag.DocumentModel = new Entity.Document();
                Entity.MilkSaleConsumption obj = blMilkSaleConsumption.GetMilkSaleConsumptionbyId(id);
                obj.MilkSaleConsumptionDateTime.Value.ToString("dd/MM/yyyy");            
                return View(obj);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEditMilkSaleConsumption(Entity.MilkSaleConsumption MilkSaleConsumption_)
        {
            int id;
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.MilkSaleConsumption blMilkSaleConsumption = new BusinessLogic.Module.Settings.MilkSaleConsumption();

            var result = blMilkSaleConsumption.UpdateMilkSaleConsumption(MilkSaleConsumption_, CurrentUser.UserID, out id);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.MilkSaleAddMsg;
            }
            else
            {
                Msg = RHome.MilkSaleUpdateMsg;
            }
            return Json(new { result, Msg = Msg , id}, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteMilkSaleConsumption(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.MilkSaleConsumption blMilkSaleConsumption = new BusinessLogic.Module.Settings.MilkSaleConsumption();

            var result = blMilkSaleConsumption.DeleteMilkSaleConsumption(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllMilkSaleConsumption()
        {
            BusinessLogic.Module.Settings.MilkSaleConsumption blMilkSaleConsumption = new BusinessLogic.Module.Settings.MilkSaleConsumption();

            var check = blMilkSaleConsumption.GetAllMilkSaleConsumption();
            foreach (var item in check)
            {
                item.MilkSaleConsumptionDateTime = item.MilkSaleConsumptionDateTime.Value.Date;
            }
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetMilkSaleConsumptionCounts()
        {
            BusinessLogic.Module.Settings.MilkSaleConsumption blMilkSaleConsumption = new BusinessLogic.Module.Settings.MilkSaleConsumption();
            var Count = blMilkSaleConsumption.GetMilkSaleConsumptionCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult SaveMilkImportDocument(HttpPostedFileBase PathMilkConsumtion)
        {
            try
            {
                Entity.InventoryManagementEntities context = new Entity.InventoryManagementEntities();
                var Culture = CultureInfo.CurrentCulture.ToString();
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Msg = "";
                DataSet ds = new DataSet();
                if (PathMilkConsumtion.ContentLength > 0)
                {
                    var Dir = System.Configuration.ConfigurationManager.AppSettings["Websitepath"] + "UploadDocument/";
                    string fileExtension = System.IO.Path.GetExtension(PathMilkConsumtion.FileName);
                    if (fileExtension == ".xls" || fileExtension == ".xlsx")
                    {
                        string filename = DateTime.Now.ToString("ddMMyyyHmmss") + PathMilkConsumtion.FileName;
                        string fileLocation = Dir + filename;
                        if (System.IO.File.Exists(fileLocation))
                        {
                            System.IO.File.Delete(fileLocation);
                        }
                        PathMilkConsumtion.SaveAs(fileLocation);
                        string excelConnectionString = string.Empty;
                        excelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
                        fileLocation + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                        //connection String for xls file format.
                        if (fileExtension == ".xls")
                        {
                            excelConnectionString = "Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" +
                            fileLocation + ";Extended Properties=\"Excel 8.0;HDR=Yes;IMEX=2\"";
                        }
                        //connection String for xlsx file format.
                        else if (fileExtension == ".xlsx")
                        {
                            excelConnectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" +
                            fileLocation + ";Extended Properties=\"Excel 12.0;HDR=Yes;IMEX=2\"";
                        }
                        OleDbConnection excelConnection = new OleDbConnection(excelConnectionString);
                        excelConnection.Open();
                        DataTable dt = new DataTable();

                        dt = excelConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                        if (dt == null)
                        {
                            return null;
                        }
                        String[] excelSheets = new String[dt.Rows.Count];
                        int t = 0;
                        //excel data saves in temp file here.
                        foreach (DataRow row in dt.Rows)
                        {
                            excelSheets[t] = row["TABLE_NAME"].ToString();
                            t++;
                        }
                        OleDbConnection excelConnection1 = new OleDbConnection(excelConnectionString);

                        string query = string.Format("Select * from [{0}]", excelSheets[0]);

                        using (OleDbDataAdapter dataAdapter = new OleDbDataAdapter(query, excelConnection1))
                        {
                            dataAdapter.Fill(ds);
                        }
                        
                        if (Culture == "en-US")
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                var MilkSaleConsumptionCode = ds.Tables[0].Rows[i][0].ToString();                               
                                var MilkConsumptionList = context.MilkSaleConsumptions.Where(x => x.MilkSaleConsumptionCode == MilkSaleConsumptionCode && x.IsDeleted == false).FirstOrDefault();
                                if (MilkConsumptionList == null)
                                {
                                    Entity.MilkSaleConsumption MilkSaleConsumption = new Entity.MilkSaleConsumption();
                                    MilkSaleConsumption.MilkSaleConsumptionCode = ds.Tables[0].Rows[i][0].ToString();
                                    MilkSaleConsumption.MilkSaleConsumptionDateTime = DateTime.Parse(ds.Tables[0].Rows[i][1].ToString());
                                    MilkSaleConsumption.MilkSaleConsumptionTime = ds.Tables[0].Rows[i][2].ToString();
                                    MilkSaleConsumption.MilkSaleConsumptionQty = Convert.ToDecimal(ds.Tables[0].Rows[i][3].ToString());
                                    MilkSaleConsumption.MilkSaleConsumptionUser = ds.Tables[0].Rows[i][4].ToString();
                                    MilkSaleConsumption.MilkSaleConsumptionStaffName = ds.Tables[0].Rows[i][5].ToString();
                                    MilkSaleConsumption.CreatedDate = DateTime.Now;
                                    MilkSaleConsumption.CreatedBy = CurrentUser.UserID;
                                    MilkSaleConsumption.IsDeleted = false;
                                    context.MilkSaleConsumptions.Add(MilkSaleConsumption);
                                    context.SaveChanges();
                                }
                                else
                                {
                                    MilkConsumptionList.MilkSaleConsumptionCode = ds.Tables[0].Rows[i][0].ToString();
                                    MilkConsumptionList.MilkSaleConsumptionDateTime = DateTime.Parse(ds.Tables[0].Rows[i][1].ToString());
                                    MilkConsumptionList.MilkSaleConsumptionTime = ds.Tables[0].Rows[i][2].ToString();
                                    MilkConsumptionList.MilkSaleConsumptionQty = Convert.ToDecimal(ds.Tables[0].Rows[i][3].ToString());
                                    MilkConsumptionList.MilkSaleConsumptionUser = ds.Tables[0].Rows[i][4].ToString();
                                    MilkConsumptionList.MilkSaleConsumptionStaffName = ds.Tables[0].Rows[i][5].ToString();
                                    MilkConsumptionList.ModifiedDate = DateTime.Now;
                                    MilkConsumptionList.ModifiedBy = CurrentUser.UserID;
                                    context.SaveChanges();
                                }
                            }
                        }
                        else
                        {
                            for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                            {
                                var MilkSaleConsumptionCode = ds.Tables[0].Rows[i][0].ToString();
                                var MilkConsumptionList = context.MilkSaleConsumptions.Where(x => x.MilkSaleConsumptionCode == MilkSaleConsumptionCode && x.IsDeleted == false).FirstOrDefault();
                                if (MilkConsumptionList == null)
                                {
                                    Entity.MilkSaleConsumption MilkSaleConsumption = new Entity.MilkSaleConsumption();
                                    MilkSaleConsumption.MilkSaleConsumptionCode = ds.Tables[0].Rows[i][0].ToString();
                                    MilkSaleConsumption.MilkSaleConsumptionDateTime = DateTime.Parse(ds.Tables[0].Rows[i][1].ToString());
                                    MilkSaleConsumption.MilkSaleConsumptionTime = ds.Tables[0].Rows[i][2].ToString();
                                    MilkSaleConsumption.MilkSaleConsumptionQty = Convert.ToDecimal(ds.Tables[0].Rows[i][3].ToString());
                                    MilkSaleConsumption.MilkSaleConsumptionUser = ds.Tables[0].Rows[i][4].ToString();
                                    MilkSaleConsumption.MilkSaleConsumptionStaffName = ds.Tables[0].Rows[i][5].ToString();
                                    MilkSaleConsumption.CreatedDate = DateTime.Now;
                                    MilkSaleConsumption.CreatedBy = CurrentUser.UserID;
                                    MilkSaleConsumption.IsDeleted = false;
                                    context.MilkSaleConsumptions.Add(MilkSaleConsumption);
                                    context.SaveChanges();
                                }
                                else
                                {
                                    MilkConsumptionList.MilkSaleConsumptionCode = ds.Tables[0].Rows[i][0].ToString();
                                    MilkConsumptionList.MilkSaleConsumptionDateTime = DateTime.Parse(ds.Tables[0].Rows[i][1].ToString());
                                    MilkConsumptionList.MilkSaleConsumptionTime = ds.Tables[0].Rows[i][2].ToString();
                                    MilkConsumptionList.MilkSaleConsumptionQty = Convert.ToDecimal(ds.Tables[0].Rows[i][3].ToString());
                                    MilkConsumptionList.MilkSaleConsumptionUser = ds.Tables[0].Rows[i][4].ToString();
                                    MilkConsumptionList.MilkSaleConsumptionStaffName = ds.Tables[0].Rows[i][5].ToString();
                                    MilkConsumptionList.ModifiedDate = DateTime.Now;
                                    MilkConsumptionList.ModifiedBy = CurrentUser.UserID;
                                    context.SaveChanges();
                                }
                            }

                        }
                    }
                }

                return Json(new { resultID = 1, Msg = " Milk Consumption Import Successfully" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {              
                return Json(new { Msg = " Milk Consumption Import UnSuccessfully" }, JsonRequestBehavior.AllowGet);
            }
        } 

        public ActionResult ImportTemplate()
        {
            BusinessLogic.Module.Settings.MilkSaleConsumption Blobject = new BusinessLogic.Module.Settings.MilkSaleConsumption();

            var Culture = CultureInfo.CurrentCulture.ToString();
            string filepath = "";
            string contentType = "";
            byte[] filedata = null;
            if (Culture == "en-US")
            {
                filedata = Blobject.MilkImportTemplateDownload(Culture);
                filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/MilkConsumtionImportTemplate_Eng.xls";
                contentType = MimeMapping.GetMimeMapping(filepath);
            }
            else
            {
                filedata = Blobject.MilkImportTemplateDownload(Culture);
                filepath = AppDomain.CurrentDomain.BaseDirectory + "/Templates/MilkConsumtionImportTemplate_Urdu.xls";
                contentType = MimeMapping.GetMimeMapping(filepath);
            }

            return File(filedata, contentType);
        }
    }
}