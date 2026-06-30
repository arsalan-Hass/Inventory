using REPPortal.Content.Texts;
using REPPortal.Properties;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace REPPortal.Controllers
{
    public class AssetController : BaseController
    {
        // GET: Asset      
        #region Add Asset
        public ActionResult AssetList()
        {
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            ViewBag.ListDepartment = blDepartment.GetAllDepartments().Where(x => x.DivisionID == (int)Session["GetDivisionID"]).Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
            return View();
        }

        [HttpGet]
        public ActionResult AddEdit(int? id)
        {
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            List<SelectListItem> ObjCurrentStatus = new List<SelectListItem>()
            {
               new SelectListItem { Text = RHome.BadCondition, Value = RHome.BadCondition },
               new SelectListItem { Text = RHome.WorkingCondition, Value =  RHome.WorkingCondition },

            };
            ViewBag.ListObjCurrentStatus = ObjCurrentStatus;
            if (Session["Lang"].ToString() == "ur-PK")
            {
                List<SelectListItem> ObjMachineType = new List<SelectListItem>()
            {

          new SelectListItem {Text="پی سی",Value="پی سی" },
          new SelectListItem {Text="لیپ ٹاپ",Value="لیپ ٹاپ"},
          new SelectListItem {Text="پرنٹر",Value="پرنٹر"},
          new SelectListItem {Text="ملٹی میڈیا ",Value="ملٹی میڈیا " },
          new SelectListItem {Text="ملٹی میڈیا سکرین",Value="ملٹی میڈیا سکرین" },
          new SelectListItem {Text="یو پی ایس",Value="یو پی ایس" },
          new SelectListItem {Text="سکینر",Value="سکینر" },
          new SelectListItem {Text=RHome.Other,Value="Other" },
          };
                ViewBag.ListMachineType = ObjMachineType;
            }
            else
            {
                List<SelectListItem> ObjMachineType = new List<SelectListItem>()
            {
                    new SelectListItem {Text="PC ",Value="PC "},
                    new SelectListItem {Text="Laptop",Value="Laptop"},
                    new SelectListItem {Text="Printer",Value="Printer"},
                    new SelectListItem {Text="Multimedia",Value="Multimedia"},
                    new SelectListItem {Text="Multimedia screen",Value="Multimedia screen" },
                    new SelectListItem {Text="UPS",Value="UPS" },
                    new SelectListItem {Text="Scanner",Value="Scanner" },
                    new SelectListItem {Text=RHome.Other,Value="Other" },
          };
                ViewBag.ListMachineType = ObjMachineType;
            }
            if (id == null)
            {
                if (Session["GetDepartmentID"] != null)
                {
                    ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                    ViewBag.ListEmployee = blEmployee.GetAllEmployees().Where(a => a.DepartmentId == (int)Session["GetDepartmentID"] && a.Status == "Active").Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                }
                else
                {
                    ViewBag.ListDepartment = blDepartment.GetAllDepartments().Where(x => x.DivisionID == (int)Session["GetDivisionID"]).Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                    ViewBag.ListEmployee = blEmployee.GetAllEmployees().Where(x => x.Status == "Active").Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                }
                ViewBag.Heading = RHome.AddAsset;
                return View();
            }
            else
            {
                if (Session["GetDepartmentID"] != null)
                {
                    ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                    ViewBag.ListEmployee = blEmployee.GetAllEmployees().Where(a => a.DepartmentId == (int)Session["GetDepartmentID"] && a.Status == "Active").Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                }
                else
                {
                    ViewBag.ListDepartment = blDepartment.GetAllDepartments().Where(x => x.DivisionID == (int)Session["GetDivisionID"]).Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                    ViewBag.ListEmployee = blEmployee.GetAllEmployees().Where( x => x.Status == "Active").Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                }
                ViewBag.Heading = RHome.UpdateAsset;
                BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
                var Services = blAsset.GetAssetbyId(id);
                ViewBag.Page = "Edit";
                return View(Services);
            }
        }

        [HttpPost]
        public JsonResult SaveAddEdit(Entity.Asset objServices)
        {
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            if (Session["GetDivisionID"] != null)
            {
                objServices.DivisionID = (int)Session["GetDivisionID"];
            }
            var result = blAsset.UpdateAsset(objServices, CurrentUser.UserID);
            if (result == 1) // 1 for Add Services; 2 for update Services
            {
                Msg = RHome.AssetAddMsg;
            }
            else
            {
                Msg = RHome.AssetUpdateMsg;
            }
            return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult DeleteAsset(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();

            var result = blAsset.DeleteAsset(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }
        [HttpGet]
        public JsonResult GetAllAssets()
        {
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();                    
            if (Session["GetDepartmentID"] != null)
            {
                var check = blAsset.GetAllAsset().Where(x => x.DepartmentID == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).OrderByDescending(x => x.AssetID);
                foreach (var item in check)
                {
                    item.CreatedDate = item.CreatedDate.Value.Date;
                }
                return new JsonResult()
                {
                    Data = check,
                    MaxJsonLength = Int32.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
                //return Json(check, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var check = blAsset.GetAllAsset().Where(x => x.DivisionID == (int)Session["GetDivisionID"]).OrderByDescending(x => x.AssetID);
                foreach (var item in check)
                {
                    item.CreatedDate = item.CreatedDate.Value.Date;
                }
                return new JsonResult()
                {
                    Data = check,
                    MaxJsonLength = Int32.MaxValue,
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
                //return Json(check, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetEmployeeByDepart(int Id)
        {
            try
            {
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();

                //var List = blEmployee.GetEmployeeListbyDepart(Id).Select(a => new { Value = a.EmployeeId, Text = a.FirstName + " " + a.LastName }).ToList();
                var List = blEmployee.GetEmployeeListbyDepart(Id).Select(a => new { Value = a.EmployeeId, Text = a.FirstName + " " + a.LastName }).ToList();

                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetAssetCount()
        {
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            var Count = blAsset.GetAssetCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        public JsonResult PrintAssetCode(string AssetCodes)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
            obj = blAsset.AssetCodeSelctedPrint(AssetCodes, CurrentUser, Culture);

            return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
        }

        public JsonResult PrintDepartmentWiseAssetList(string DeptID)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
            obj = blAsset.PrintDepartmentWiseAssetList(DeptID, CurrentUser, Culture);

            return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
        }

        #endregion Add Asset

        #region Transfer Of Asset
        public ActionResult TransferOfAssetList()
        {
            return View();
        }

        public ActionResult TransferOfAssetAddEdit(int? id)
        {
            BusinessObject.Module.Settings.AssetTransfer blAssetTransfer  = new BusinessObject.Module.Settings.AssetTransfer();
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            List<SelectListItem> ObjCurrentStatus = new List<SelectListItem>()
            {
                new SelectListItem { Text = RHome.BadCondition, Value = RHome.BadCondition },
               new SelectListItem { Text = RHome.WorkingCondition, Value =  RHome.WorkingCondition },

            };
            List<SelectListItem> ObjNatureOfTransfer = new List<SelectListItem>()
            {
                new SelectListItem { Text = RHome.Temporary, Value = "Temporary" },
               new SelectListItem { Text = RHome.Permanent, Value =  "Permanent" },

            };
            List<SelectListItem> ObjTransferProcedure = new List<SelectListItem>()
            {
                new SelectListItem { Text = RHome.ApprovalEditor, Value = "ApprovalEditor" },
               new SelectListItem { Text = RHome.ApprovalAdmin, Value =  "ApprovalAdmin" },

            };

            ViewBag.ListObjCurrentStatus = ObjCurrentStatus;
            ViewBag.ListObjNatureOfTransfer = ObjNatureOfTransfer;
            ViewBag.ListObjTransferProcedure = ObjTransferProcedure;
            if (Session["Lang"].ToString() == "ur-PK")
            {
                List<SelectListItem> ObjMachineType = new List<SelectListItem>()
            {

          new SelectListItem {Text="پی سی",Value="پی سی" },
          new SelectListItem {Text="لیپ ٹاپ",Value="لیپ ٹاپ"},
          new SelectListItem {Text="پرنٹر",Value="پرنٹر"},
          new SelectListItem {Text="ملٹی میڈیا ",Value="ملٹی میڈیا " },
          new SelectListItem {Text="ملٹی میڈیا سکرین",Value="ملٹی میڈیا سکرین" },
          new SelectListItem {Text="یو پی ایس",Value="یو پی ایس" },
          new SelectListItem {Text="سکینر",Value="سکینر" },
          new SelectListItem {Text=RHome.Other,Value="Other" },
          };
                ViewBag.ListMachineType = ObjMachineType;
            }
            else
            {
                List<SelectListItem> ObjMachineType = new List<SelectListItem>()
            {
                    new SelectListItem {Text="PC ",Value="PC "},
                    new SelectListItem {Text="Laptop",Value="Laptop"},
                    new SelectListItem {Text="Printer",Value="Printer"},
                    new SelectListItem {Text="Multimedia",Value="Multimedia"},
                    new SelectListItem {Text="Multimedia screen",Value="Multimedia screen" },
                    new SelectListItem {Text="UPS",Value="UPS" },
                    new SelectListItem {Text="Scanner",Value="Scanner" },
                    new SelectListItem {Text=RHome.Other,Value="Other" },
          };
                ViewBag.ListMachineType = ObjMachineType;
            }
            if (id == null)
            {
                if (Session["GetDepartmentID"] != null)
                {
                    ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                    ViewBag.ListEmployee = blEmployee.GetAllEmployees().Where(a => a.DepartmentId == (int)Session["GetDepartmentID"] && a.Status == "Active").Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                }
                else
                {
                    ViewBag.ListDepartment = blDepartment.GetAllDepartments().Where(x => x.DivisionID == (int)Session["GetDivisionID"]).Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                    ViewBag.ListEmployee = blEmployee.GetAllEmployees().Where(x => x.Status == "Active").Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                }
                ViewBag.ListAssetCode = blAsset.GetAllAsset().Where(x => x.IsDeleted == false ).OrderByDescending(x => x.AssetCode).Select(a => new { Value = a.AssetCode, Text = a.AssetCode }).ToList();
                ViewBag.Heading = RHome.AddTransferAsset;
                return View(blAssetTransfer);
            }
            else
            {
                Entity.AssetTransfer Order = blAsset.GetTransferOfAssetbyId(id);
                if (Session["GetDepartmentID"] != null)
                {
                    ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                    ViewBag.ListEmployee = blEmployee.GetAllEmployees().Where(a => a.DepartmentId == (int)Session["GetDepartmentID"] && a.Status == "Active").Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                }
                else
                {
                    ViewBag.ListDepartment = blDepartment.GetAllDepartments().Where(x => x.DivisionID == (int)Session["GetDivisionID"]).Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                    ViewBag.ListEmployee = blEmployee.GetAllEmployees().Where(x => x.Status == "Active").Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
                }
                ViewBag.ListAssetCode = blAsset.GetAllAsset().Where(x => x.IsDeleted == false).OrderByDescending(x => x.AssetCode).Select(a => new { Value = a.AssetCode, Text = a.AssetCode }).ToList();
                ViewBag.Heading = RHome.UpdateTransferAssets;
                blAssetTransfer.AssetTransferID = Order.AssetTransferID;
                blAssetTransfer.AssetTransferCode = Order.AssetTransferCode;
                blAssetTransfer.AssetCode = Order.AssetCode;
                blAssetTransfer.AssetTransDepartmentID = Order.AssetTransDepartmentID;
                blAssetTransfer.AssetTransAssetLocation = Order.AssetTransAssetLocation;
                blAssetTransfer.AllocatedToEmployeeID = Order.AllocatedToEmployeeID;
                blAssetTransfer.Reason = Order.Reason;
                blAssetTransfer.NatureOfTransfer = Order.NatureOfTransfer;
                blAssetTransfer.Duration = Order.Duration;
                blAssetTransfer.AssetTransferProcedure = Order.AssetTransferProcedure;
                blAssetTransfer.ReceiverBy = Order.ReceiverBy;
                blAssetTransfer.SupplierBy = Order.SupplierBy;
                //blAssetTransfer = blAsset.GetTransferOfAssetbyId(id);
                ViewBag.Page = "Edit";
                return View(blAssetTransfer);
            }
        }

        [HttpPost]
        public JsonResult AssetTransferSaveAddEdit(BusinessObject.Module.Settings.AssetTransfer AssetTransfer)
        {
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();           
            var result = blAsset.UpdateAssetTransfer(AssetTransfer, CurrentUser.UserID);
            if (result == 1) // 1 for Add Services; 2 for update Services
            {
                Msg = RHome.AssetTransferAddMsg;
            }
            else
            {
                Msg = RHome.AssetTransferUpdateMsg;
            }
            return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllTransferOfAssets()
        {
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            if (Session["GetDepartmentID"] != null)
            {
                var check = blAsset.GetAllTransferOfAssets().Where(x => x.AssetTransDepartmentID == (int)Session["GetDepartmentID"] );
                foreach (var item in check)
                {
                    item.CreatedDate = item.CreatedDate.Value.Date;
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var check = blAsset.GetAllTransferOfAssets();
                foreach (var item in check)
                {
                    item.CreatedDate = item.CreatedDate.Value.Date;
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetAssetTransferCount()
        {
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            var Count = blAsset.GetAssetTransferCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAssetAutoFillData(string Assetcode)
        {
            try
            {
                BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
                var List = blAsset.GetAssetDetailInfo(Assetcode);
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpPost]
        public JsonResult DeleteAssetTransfer(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            var result = blAsset.DeleteAssetTransfer(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult PrintAssetTransfer(string OrderId)
        {
            try
            {
                var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
                var Culture = CultureInfo.CurrentCulture.ToString();
                BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
                BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
                obj = blAsset.AssetTransferOrderPrint(OrderId, CurrentUser, Culture);
                return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
            }
            catch (Exception Err)
            {
                return Json(Err.Message.ToString(), JsonRequestBehavior.AllowGet);
            }
        }

        #endregion Transfer Of Asset

        #region Asset Classification

        public ActionResult AssetClassificationList()
        {
            return View();
        }

        public ActionResult AssetClassificationAddEdit(int? id)
        {
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            if (id == null)
            {                
                ViewBag.Heading = RHome.AddAssetType;
                return View();
            }
            else
            {
                ViewBag.Heading = RHome.UpdateAssetType;              
                var Item = blAsset.GetAssetClassificationbyId(id);
                ViewBag.Page = "Edit";
                return View(Item);
            }
        }

        [HttpPost]
        public JsonResult AssetClassificationSaveAddEdit(Entity.AssetClassification objAssetClassification)
        {
            var Msg = "";
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();            
            var result = blAsset.UpdateAssetClassification(objAssetClassification, CurrentUser.UserID);
            if (result == 1) // 1 for Add Item; 2 for update item
            {
                Msg = RHome.AddAssetTypes;
            }
            else
            {
                Msg = RHome.UpdateAssetTypes;
            }
            return Json(new { result, Msg = Msg }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAssetClassificationCounts()
        {
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            var Count = blAsset.GetAssetClassificationCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllAssetClassification()
        {
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();           
                var check = blAsset.GetAllAssetClassifications();
                foreach (var item in check)
                {
                    item.CreatedDate = item.CreatedDate.Value.Date;
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            
            
        }

        [HttpPost]
        public JsonResult DeleteAssetClassification(int Id)
        {

            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            var result = blAsset.DeleteAssetClassification(Id);

            return Json(new { result }, JsonRequestBehavior.AllowGet);
        }

        #endregion Asset Classification

        #region Asset Repair List
        public ActionResult AssetRepairList()
        {
            return View();
        }

        [HttpGet]
        public JsonResult GetAllAssetRepairLists()
        {
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            if (Session["GetDepartmentID"] != null)
            {
                var check = blAsset.GetAllAssetRepairList().Where(x => x.DepartmentID == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).OrderByDescending(x => x.AssetID);
                foreach (var item in check)
                {
                    item.CreatedDate = item.CreatedDate.Value.Date;
                    item.RepairDate = item.RepairDate.Date;
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var check = blAsset.GetAllAssetRepairList().Where(x => x.DivisionID == (int)Session["GetDivisionID"]).OrderByDescending(x => x.AssetID);
                foreach (var item in check)
                {
                    item.CreatedDate = item.CreatedDate.Value.Date;
                    item.RepairDate = item.RepairDate.Date;
                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
        }
        #endregion

        #region Asset Requirements

        [HttpGet]
        public ActionResult AssetRequirementsAddEdit()
        {
            BusinessLogic.Module.Item.Items blItem = new BusinessLogic.Module.Item.Items();
            BusinessLogic.Module.Settings.Section blSection = new BusinessLogic.Module.Settings.Section();
            BusinessLogic.Module.Supplier.Supplier blSupplier = new BusinessLogic.Module.Supplier.Supplier();
            BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();
            BusinessLogic.Module.Settings.Department blDepartment = new BusinessLogic.Module.Settings.Department();
            BusinessLogic.Module.Settings.ServicesType blServiceType = new BusinessLogic.Module.Settings.ServicesType();
            BusinessLogic.Module.Settings.Asset blAssetType = new BusinessLogic.Module.Settings.Asset();
            BusinessObject.Module.Settings.AssetRequirementOrder objAssetReq = new BusinessObject.Module.Settings.AssetRequirementOrder();
            BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchase = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
            objAssetReq.AssetRequirementMaster = new Entity.AssetRequirementOrderMaster();
            objAssetReq.AssetRequirementDetail = new Entity.AssetRequirementOrderDetail();

            if (Session["Lang"].ToString() == "ur-PK")
            {
                List<SelectListItem> ObjItem = new List<SelectListItem>()
            {

          new SelectListItem {Text="بالٹی",Value="بالٹی" },
          new SelectListItem {Text="بوتل",Value="بوتل"},
          new SelectListItem {Text="بوری",Value="بوری"},
          new SelectListItem {Text="بیگ",Value="بیگ" },
          new SelectListItem {Text="پیٹی",Value="پیٹی" },
          new SelectListItem {Text="پیکٹ",Value="پیکٹ" },
          new SelectListItem {Text="جار",Value="جار" },
          new SelectListItem {Text="جوڑی",Value="جوڑی"},
          new SelectListItem {Text="درجن",Value="درجن"},
          new SelectListItem {Text="ڈبہ",Value="ڈبہ" },
          new SelectListItem {Text="ڈبے",Value="ڈبے" },
          new SelectListItem {Text="ڈبی",Value="ڈبی" },
          new SelectListItem {Text="رم",Value="رم" },
          new SelectListItem {Text="رول",Value="رول"},
          new SelectListItem {Text="سوٹ",Value="سوٹ"},
          new SelectListItem {Text="سیٹ",Value="سیٹ" },
          new SelectListItem {Text="عدد",Value="عدد" },
          new SelectListItem {Text="فٹ",Value="فٹ" },
          new SelectListItem {Text="کارٹن",Value="کارٹن" },
          new SelectListItem {Text="کلوگرام",Value="کلوگرام"},
          new SelectListItem {Text="کین",Value="کین"},
          new SelectListItem {Text="گرام",Value="گرام" },
          new SelectListItem {Text="گز",Value="گز" },
          new SelectListItem {Text="لنگر",Value="لنگر" },
          new SelectListItem {Text="لیٹر",Value="لیٹر" },
          new SelectListItem {Text="میٹر",Value="میٹر"},
          new SelectListItem {Text="نلکی",Value="نلکی"},
          new SelectListItem {Text="پلی",Value="پلی"},
          new SelectListItem {Text="بلاک",Value="بلاک"},
          new SelectListItem {Text="گٹھی",Value="گٹھی"},
          new SelectListItem {Text="گیلن",Value="گیلن"},
          new SelectListItem {Text="کوارٹر",Value="کوارٹر"},
          new SelectListItem {Text="من",Value="من"},
          new SelectListItem {Text="ایکڑ",Value="ایکڑ"}
          };
                ViewBag.ListItem = ObjItem;
            }
            else
            {
                List<SelectListItem> ObjItem = new List<SelectListItem>()
            {
                    new SelectListItem {Text="Can ",Value="Can "},
                    new SelectListItem {Text="Dozen",Value="Dozen"},
                    new SelectListItem {Text="Each",Value="Each"},
                    new SelectListItem {Text="Foot",Value="Foot"},
                    new SelectListItem {Text="Gram",Value="Gram" },
                    new SelectListItem {Text="Kilogram",Value="Kilogram" },
                    new SelectListItem {Text="Liter",Value="Liter" },
                    new SelectListItem {Text="Meter",Value="Meter" },
                    new SelectListItem {Text="Pair",Value="Pair"},
                    new SelectListItem {Text="Pack",Value="Pack" },
                    new SelectListItem {Text="Piece",Value="Piece" },
                    new SelectListItem {Text="Rim",Value="Rim" },
                    new SelectListItem {Text="Roll",Value="Roll" },
                    new SelectListItem {Text="Set",Value="Set" },
                    new SelectListItem {Text="Yard",Value="Yard"},
          };
                ViewBag.ListItem = ObjItem;
            }
            List<SelectListItem> ObjCurrency = new List<SelectListItem>()
            {
          new SelectListItem {Text=RHome.Currency,Value=RHome.Currency },
          new SelectListItem {Text=RHome.Approval,Value=RHome.Approval},
          new SelectListItem {Text=RHome.Borrowed,Value=RHome.Borrowed},
            };
            ViewBag.ListCurrency = ObjCurrency;

            ViewBag.ListEmployee = blEmployee.GetAllEmployees().Where(x => x.DivisionId == (int)Session["GetDivisionID"] && x.Status == "Active").Select(a => new { Value = a.EmployeeId, Text = a.Name }).ToList();
            ViewBag.Supplier = blSupplier.GetAllSupplier().Where(x => x.DivisionID == (int)Session["GetDivisionID"]).Select(a => new { Value = a.ID, Text = a.CompanyName }).ToList();
            ViewBag.ListServicesType = blServiceType.GetAllServicesTypes().Select(a => new { Value = a.ServicesId, Text = a.Title }).ToList();
            ViewBag.ListAssetType = blAssetType.GetAllAsset().Select(a => new { Value = a.AssetID, Text = a.AssetName }).ToList();
            if (Session["GetDepartmentID"] != null)
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Select(a => new { Value = a.DepartmentId, Text = a.Title }).Where(x => x.Value == (int)Session["GetDepartmentID"]).ToList();
                ViewBag.ListItems = blItem.GetAllItems().Where(x => x.Status == "Active" && x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).Select(a => new { Value = a.ID, Text = a.ItemName }).ToList();
                ViewBag.ListRequestOrderNo = blPurchase.GetAllPurchaseOrderMaster().Where(x => x.IsAnonymous == false && x.IsCompleteIssuance == false && x.MergeOrderID != null && x.DepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).OrderByDescending(x => x.MergeOrderID).Select(a => new { Value = a.MergeOrderID, Text = a.MergeOrderID }).Distinct().OrderByDescending(x => x.Text).ToList();
            }
            else
            {
                ViewBag.ListDepartment = blDepartment.GetAllDepartments().Where(x => x.DivisionID == (int)Session["GetDivisionID"]).Select(a => new { Value = a.DepartmentId, Text = a.Title }).ToList();
                ViewBag.ListItems = blItem.GetAllItems().Where(x => x.Status == "Active" && x.DivisionID == (int)Session["GetDivisionID"]).Select(a => new { Value = a.ID, Text = a.ItemName }).ToList();
                ViewBag.ListRequestOrderNo = blPurchase.GetAllPurchaseOrderMaster().Where(x => x.IsAnonymous == false && x.IsCompleteIssuance == false && x.MergeOrderID != null && x.DivisionID == (int)Session["GetDivisionID"]).OrderByDescending(x => x.MergeOrderID).Select(a => new { Value = a.MergeOrderID, Text = a.MergeOrderID }).Distinct().OrderByDescending(x => x.Text).ToList();
            }
            ViewBag.ListSection = blSection.GetAllSections().Select(a => new { Value = a.SectionId, Text = a.Title }).ToList();

            ViewBag.PageType = "Add";
            return View(objAssetReq);

        }

        public ActionResult AssetRequirementOrderList()
        {
            List<SelectListItem> OrderTypesList = new List<SelectListItem>()
            {
          new SelectListItem {Text= RHome.IsGenerateOrder,Value="1"},
          new SelectListItem {Text= RHome.AfterGenerateOrder,Value="2" },
            };
            ViewBag.OrderTypes = OrderTypesList;
            return View();
        }

        public JsonResult AssetRequirementsSaveAddEdit(BusinessObject.Module.Settings.AssetRequirementOrder objAssetReq, string List)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            if (Session["GetDivisionID"] != null)
            {
                objAssetReq.AssetRequirementMaster.AssetRQDivisionID = (int)Session["GetDivisionID"];
            }
            var response = blAsset.UpdateAssetRequirementOrder(objAssetReq, List, CurrentUser.UserID);
            return Json(response, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAssetRequirementOrderCounts()
        {
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            var Count = blAsset.GetAssetRequirementOrderCount();

            return Json(Count, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetAllAssetRequirementDetailList(string MergeOrderId)
        {
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            var List = blAsset.GetAllPurchaseDetailAssetOrder(MergeOrderId).Where(x => x.IsDeleted == false);
            Session["PurchaseMasterId"] = null;
            return Json(List, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetPOOrderAutoFillData(string Id)
        {
            try
            {
                BusinessLogic.Module.PurchaseOrder.PurchaseOrder blPurchase = new BusinessLogic.Module.PurchaseOrder.PurchaseOrder();
                var List = blPurchase.GetAllPurchaseOrderMaster().Where(a => a.MergeOrderID == Id && a.IsAnonymous == false).ToList();
                Session["MergeOrdeId"] = Id;
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult GetLastAssetRQOrderNUm(int? Id, int? RqDepartmentId)
        {
            BusinessLogic.Module.ItemRequirementOrder.ItemRequirementOrder blItemRQOrder = new BusinessLogic.Module.ItemRequirementOrder.ItemRequirementOrder();
            var List = blItemRQOrder.GetLastItemRQOrderNumDetail(Id, RqDepartmentId);

            return Json(List, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetEmployeesByDepart(string Id)
        {
            try
            {
                BusinessLogic.Module.Employee.Employee blEmployee = new BusinessLogic.Module.Employee.Employee();

                var List = blEmployee.GetEmployeeListbyDepart(Convert.ToInt32(Id)).Select(a => new { Value = a.EmployeeId, Text = a.FirstName + " " + a.LastName }).ToList();


                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetSectionByDepartment(string Id)
        {
            try
            {
                BusinessLogic.Module.Settings.Section blSection = new BusinessLogic.Module.Settings.Section();
                var List = blSection.GetAllSections().Where(x => x.DepartmentId == Convert.ToInt32(Id)).Select(a => new { Value = a.SectionId, Text = a.Title }).ToList();
                return Json(List, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json("false", JsonRequestBehavior.AllowGet);
            }
        }

        public JsonResult UpdatePriceItemWiseOrder(int Id, string ItemPrice, string MergeOrderId)
        {
            var Msg = "";
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            var Item = blAsset.UpdateAssetPrice(Id, ItemPrice, MergeOrderId);
            if (Item == true)
                Msg = RHome.POQuantityMSg;
            else
                Msg = RHome.POItemUpdateMsg;
            return Json(new { Item, Msg }, JsonRequestBehavior.AllowGet);
        }

        public JsonResult GetItemRate(int? Id)
        {
            var Msg = "";
            decimal? Rate = 0;
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            var Count = blAsset.GetAssetbyId(Id);            
            Rate = Count.PurchasePrice;        
            var UnitMeasures = "عدد";
            var ItemInstock = 0;          
            return Json(new { Rate, Msg = Msg, UnitMeasures, ItemInstock }, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetAllRequirementItemMaster(string StartDate, string EndDate, string IsGenOrder)
        {
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            if (Session["GetDepartmentID"] != null)
            {
                var check = blAsset.GetAllAssetRequirementMasterList(StartDate, EndDate, IsGenOrder).Where(x => x.AssetRQDepartmentId == (int)Session["GetDepartmentID"] && x.DivisionID == (int)Session["GetDivisionID"]).OrderByDescending(x => x.AssetRQRequestNumber);
                foreach (var item in check)
                {
                    if (item.AssetRQIssuanceProcess == "Currency")
                    {
                        item.AssetRQIssuanceProcess = RHome.Currency;
                    }
                    else if (item.AssetRQIssuanceProcess == "Approval")
                    {
                        item.AssetRQIssuanceProcess = RHome.Approval;
                    }
                    else if (item.AssetRQIssuanceProcess == "Credit")
                    {
                        item.AssetRQIssuanceProcess = RHome.Borrowed;
                    }
                    if (item.AssetReqStatus == "Pending")
                    {
                        item.AssetReqStatus = RHome.POPending;
                    }
                    else if (item.AssetReqStatus == "Issued")
                    {
                        item.AssetReqStatus = RHome.Issued;
                    }

                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
            else
            {
                var check = blAsset.GetAllAssetRequirementMasterList(StartDate, EndDate, IsGenOrder).Where(x => x.DivisionID == (int)Session["GetDivisionID"]).OrderByDescending(x => x.AssetRQRequestNumber);
                foreach (var item in check)
                {
                    if (item.AssetRQIssuanceProcess == "Currency")
                    {
                        item.AssetRQIssuanceProcess = RHome.Currency;
                    }
                    else if (item.AssetRQIssuanceProcess == "Approval")
                    {
                        item.AssetRQIssuanceProcess = RHome.Approval;
                    }
                    else if (item.AssetRQIssuanceProcess == "Credit")
                    {
                        item.AssetRQIssuanceProcess = RHome.Borrowed;
                    }
                    if (item.AssetReqStatus == "Pending")
                    {
                        item.AssetReqStatus = RHome.POPending;
                    }
                    else if (item.AssetReqStatus == "Issued")
                    {
                        item.AssetReqStatus = RHome.Issued;
                    }

                }
                return Json(check, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult GetIssuanceItemByMasterId(int Id)
        {
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            var check = blAsset.GetAllAssetRequirementDetailListById(Id);
            return Json(check, JsonRequestBehavior.AllowGet);
        }

        public JsonResult PrintOrderList(string OrderId, string _SellingPriceChecked)
        {
            var CurrentUser = (Entity.User)Session[Resources.AdminSessionUsers];
            var Culture = CultureInfo.CurrentCulture.ToString();
            BusinessLogic.Module.Settings.Asset blAsset = new BusinessLogic.Module.Settings.Asset();
            BusinessObject.OrderReceipt obj = new BusinessObject.OrderReceipt();
            obj = blAsset.AssetRequirementOrderList(OrderId, _SellingPriceChecked, CurrentUser, Culture);

            return Json(obj.OrderNo, JsonRequestBehavior.AllowGet);
        }

        #endregion

    }
}