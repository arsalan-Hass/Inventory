using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entity;
using NReco.PdfGenerator;
using System.Globalization;

namespace BusinessLogic
{
    public static class Extesion
    {
        public static string UppercaseFirst(string s)
        {

            if (string.IsNullOrEmpty(s))
            {
                return string.Empty;
            }

            return char.ToUpper(s[0]) + s.Substring(1);
        }
        public static int GetInt(this string str)
        {
            int integer = default(int);
            int.TryParse(str, out integer);
            return integer;
        }

        public static bool HasValue(this string str, string value)
        {
            return str.ToLower().Trim().Equals(value.ToLower().Trim());
        }

        public static string GetString(this string str)
        {
            return !String.IsNullOrEmpty(str) ? str : String.Empty;
        }

        public static bool GetBool(this string str)
        {
            bool boolean = default(bool);
            bool.TryParse(str, out boolean);
            return boolean;
        }

        public static decimal GetDecimal(this string str)
        {
            decimal dec = default(decimal);
            decimal.TryParse(str, out dec);
            return dec;
        }
    }
    public class CommonFunctions : DataAccess.Base
    {
        public static string PrivledgesListToXml(List<BusinessObject.Module.User.PrivledgesList> obj)
        {
            DataSet SLds = new DataSet();

            DataTable dt = new DataTable();
            dt.Columns.Add("DetailID");
            dt.Columns.Add("Permission");
            dt.Columns.Add("PermissionType");

            foreach (var row in obj)
            {
                if (!String.IsNullOrEmpty(row.Id))
                {
                    DataRow dr = dt.NewRow();
                    string[] split = row.Id.Split('_');
                    dr[0] = split[1];
                    if (row.Privledge == "Granted" || row.Privledge == "Limited")
                    {
                        dr[1] = 1;
                    }
                    else
                    {
                        dr[1] = 0;
                    }



                    dr[2] = split[0];
                    dt.Rows.Add(dr);
                }
            }
            SLds.Tables.Add(dt);
            return SLds.GetXml();
        }

        public static string IssuanceListToXml(List<BusinessObject.IssuanceReceiptItem> obj)
        {
            DataSet SLds = new DataSet();

            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("UnitMeasures");
            dt.Columns.Add("ApprovedQuantity");
            dt.Columns.Add("TotalRate");

            foreach (var row in obj)
            {
                if (!String.IsNullOrEmpty(row.ID))
                {
                    DataRow dr = dt.NewRow();
                    // string[] split = row.ID.Split('_');
                    // dr[0] = split[1];
                    dr["ID"] = row.ID;
                    dr["UnitMeasures"] = row.UnitMeasures;
                    dr["ApprovedQuantity"] = row.ApprovedQuantity;
                    dr["TotalRate"] = row.TotalRate;

                    //dr[2] = split[0];
                    dt.Rows.Add(dr);

                }
            }

            SLds.Tables.Add(dt);
            return SLds.GetXml();
        }

        public static string ItemRequirementToXml(List<BusinessObject.ItemRequirementOrder> obj)
        {
            DataSet SLds = new DataSet();

            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("UnitMeasures");
            dt.Columns.Add("ApprovedQuantity");
            dt.Columns.Add("Rate");
            dt.Columns.Add("TotalRate");
            dt.Columns.Add("Discounts");

            foreach (var row in obj)
            {
                if (!String.IsNullOrEmpty(row.ID))
                {
                    DataRow dr = dt.NewRow();
                    // string[] split = row.ID.Split('_');
                    // dr[0] = split[1];
                    dr["ID"] = row.ID;
                    dr["UnitMeasures"] = row.UnitMeasures;
                    dr["ApprovedQuantity"] = row.ApprovedQuantity;
                    dr["Rate"] = row.Rate;
                    dr["TotalRate"] = row.TotalRate;
                    dr["Discounts"] = row.Discounts;
                    
                    //dr[2] = split[0];
                    dt.Rows.Add(dr);

                }
            }

            SLds.Tables.Add(dt);
            return SLds.GetXml();
        }

        public static string AssetRequirementToXml(List<BusinessObject.AssetRequirementOrder> obj)
        {
            DataSet SLds = new DataSet();

            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("UnitMeasures");
            dt.Columns.Add("ApprovedQuantity");
            dt.Columns.Add("Rate");
            dt.Columns.Add("TotalRate");
            dt.Columns.Add("AssetRQItemDetails");
            dt.Columns.Add("SupplierTypes");
            
            foreach (var row in obj)
            {
                if (!String.IsNullOrEmpty(row.ID))
                {
                    DataRow dr = dt.NewRow();
                    // string[] split = row.ID.Split('_');
                    // dr[0] = split[1];
                    dr["ID"] = row.ID;
                    dr["UnitMeasures"] = row.UnitMeasures;
                    dr["ApprovedQuantity"] = row.ApprovedQuantity;
                    dr["Rate"] = row.Rate;
                    dr["TotalRate"] = row.TotalRate;
                    dr["AssetRQItemDetails"] = row.AssetRQItemDetails;
                    dr["SupplierTypes"] = row.SupplierTypes;

                    //dr[2] = split[0];
                    dt.Rows.Add(dr);

                }
            }

            SLds.Tables.Add(dt);
            return SLds.GetXml();
        }

        public static string IssuanceRequirementListToXml(List<BusinessObject.IssuanceRequirementItem> obj)
        {
            DataSet SLds = new DataSet();

            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("UnitMeasures");
            dt.Columns.Add("ApprovedQuantity");
            dt.Columns.Add("Rate");
            dt.Columns.Add("TotalRate");
            dt.Columns.Add("SupplierTypes");
            dt.Columns.Add("Discounts");
            dt.Columns.Add("DiscountPrRate");

            foreach (var row in obj)
            {
                if (!String.IsNullOrEmpty(row.ID))
                {
                    DataRow dr = dt.NewRow();
                    // string[] split = row.ID.Split('_');
                    // dr[0] = split[1];
                    var FinalRate = (row.Rate * (row.Discounts / 100));
                    var FinalRate1 = (row.Rate - FinalRate);
                    dr["ID"] = row.ID;
                    dr["UnitMeasures"] = row.UnitMeasures;
                    dr["ApprovedQuantity"] = row.ApprovedQuantity;
                    dr["Rate"] = row.Rate;
                    dr["DiscountPrRate"] = FinalRate1;
                    dr["TotalRate"] = row.TotalRate;
                    dr["SupplierTypes"] = row.SupplierTypes;
                    dr["Discounts"] = row.Discounts;

                    //dr[2] = split[0];
                    dt.Rows.Add(dr);

                }
            }

            SLds.Tables.Add(dt);
            return SLds.GetXml();
        }

        public static string IssuanceCompeteReturnListToXml(List<BusinessObject.IssuanceCompleteReturn> obj)
        {
            DataSet SLds = new DataSet();

            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("ApprovedQuantity");
            dt.Columns.Add("IssuanceQuantity");
            foreach (var row in obj)
            {
                if (!String.IsNullOrEmpty(row.ID))
                {
                    DataRow dr = dt.NewRow();
                    // string[] split = row.ID.Split('_');
                    // dr[0] = split[1];
                    dr["ID"] = row.ID;
                    dr["ApprovedQuantity"] = row.ApprovedQuantity;
                    dr["IssuanceQuantity"] = row.IssuanceQuantity;
                    //dr[2] = split[0];
                    dt.Rows.Add(dr);

                }
            }

            SLds.Tables.Add(dt);
            return SLds.GetXml();
        }

        public static string EventNameIDToXml(List<BusinessObject.EventNameID> obj)
        {
            DataSet SLds = new DataSet();

            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("sortOrder");
            string EventsID = string.Empty;
           

            foreach (var row in obj.OrderBy(x=>x.sortOrder))
            {
                if (!String.IsNullOrEmpty(row.ID))
                {
                    DataRow dr = dt.NewRow();
                    // string[] split = row.ID.Split('_');
                    // dr[0] = split[1];
                    dr["ID"] = row.ID;
                    dr["sortOrder"] = row.sortOrder;


                    //dr[2] = split[0];
                    dt.Rows.Add(dr);

                }
            }

            SLds.Tables.Add(dt);
            return SLds.GetXml();
        }

        public static string GatePassItemOrderToXml(List<BusinessObject.GatePassItemOrder> obj)
        {
            DataSet SLds = new DataSet();

            DataTable dt = new DataTable();
            dt.Columns.Add("ID");
            dt.Columns.Add("UnitMeasures");
            dt.Columns.Add("ApprovedQuantity");
            dt.Columns.Add("Rate");
            dt.Columns.Add("TotalRate");
            dt.Columns.Add("Discounts");
            dt.Columns.Add("ItemReceivedQuantity");
            dt.Columns.Add("PaymentPaidAmount");
            dt.Columns.Add("Quality");
            dt.Columns.Add("Observation");
            foreach (var row in obj)
            {
                if (!String.IsNullOrEmpty(row.ID))
                {
                    DataRow dr = dt.NewRow();
                    // string[] split = row.ID.Split('_');
                    // dr[0] = split[1];
                    dr["ID"] = row.ID;
                    dr["UnitMeasures"] = row.UnitMeasures;
                    dr["ApprovedQuantity"] = row.ApprovedQuantity;
                    dr["Rate"] = row.Rate;
                    dr["TotalRate"] = row.TotalRate;
                    dr["Discounts"] = row.Discounts;
                    dr["ItemReceivedQuantity"] = row.ItemReceivedQuantity;
                    dr["PaymentPaidAmount"] = row.PaymentPaidAmount;
                    dr["Quality"] = row.Quality;
                    dr["Observation"] = row.Observation;

                    //dr[2] = split[0];
                    dt.Rows.Add(dr);

                }
            }

            SLds.Tables.Add(dt);
            return SLds.GetXml();
        }

        public new int SaveSearch(string entity, string keyWord, string searchBy)
        {
            try
            {
                return base.SaveSearch(entity, keyWord, searchBy);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.Get_SavedSearchByEntityAndUser_Result> GetSavedSearchByEntityAndUser(string entity, string searchBy)
        {
            try
            {
                return base.GetSavedSearchByEntityAndUser(entity, searchBy);
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        //public new List<Entity.LookupTypeCheck_Result> LookupTypeCheck()
        //{
        //    try
        //    {
        //        return base.LookupTypeCheck();
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}
        //public object EmailTemplatePath(string EmailTemplate)
        //{
        //    try
        //    {

        //        return base.EmailTemplatePath(EmailTemplate);
        //    }
        //    catch (Exception e)
        //    {
        //        base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
        //        throw;
        //    }
        //}
        public string UserPrivsGet(List<Entity.GetMenuByPrivilages_Result> List, string Link)
        {
            try
            {
                bool EditCheck = (bool)List.Where(x => x.TargetLink == Link).Select(x => x.WritePermission).First();
                if (EditCheck)
                {
                    return "Allow";
                }
                else
                {
                    return "Deny";
                }
            }
            catch (Exception)
            {

                return "Deny";
            }

        }
        public static Aspose.Cells.Workbook ReadExcel(string TemplateFile, string ReplaceWith = "bin")
        {
            var appDomain = System.AppDomain.CurrentDomain;
            var basePath = appDomain.RelativeSearchPath ?? appDomain.BaseDirectory;

            if (ReplaceWith != "")
                basePath = basePath.Replace("bin", TemplateFile);
            else
                basePath = basePath + "/" + TemplateFile;

            return new Aspose.Cells.Workbook(basePath);
        }

    }
    public class PdfGenerator
    {
        public void HtmlToPDF(string reference, string Body, string PathFolder, string ReportNo)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 5;
                margin.Bottom = 5;
                footerhtml = $@"<div style='padding-left:986px'>Report  # " + ReportNo + "</div>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 5;
                margin.Bottom = 6;
                footerhtml = $@"<div style='padding-left:26px'>Report  # " + ReportNo + "</div>";
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = @"<div style='height: 50px; font-size:13px ;color:Black; padding-left:15px'></div>";
            }
            else
            {
                obj.PageFooterHtml = header;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 5;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;

            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFIssuanceReceipt(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string HeaderReportType, string Header_Path, string Footer_Path, string Header_1, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 58;
                margin.Bottom = 35;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                Header_Path = Header_Path.Replace("{HeaderReportType}", HeaderReportType);
                Header_Path = Header_Path.Replace("{PramFromDate}", objSearch.DateStart);
                Header_Path = Header_Path.Replace("{PramTodate}", objSearch.DateEnd);
                if (objSearch.Department > 0)
                {
                    Module.Settings.Department blDepartment = new Module.Settings.Department();
                    string DepartmentName = blDepartment.GetAllDepartments().Where(x => x.DepartmentId == objSearch.Department).Select(x => x.Title).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{DepartMentName}", DepartmentName);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{DepartMentName}", "ALL");
                }
                if (objSearch.Items > 0)
                {
                    Module.Item.Items blItems = new Module.Item.Items();
                    string ItemName = blItems.GetAllItems().Where(x => x.Status == "Active" && x.ID == objSearch.Items).Select(a => a.ItemName).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{ItemName}", ItemName);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{ItemName}", "ALL");
                }
                if (objSearch.IssuanceReceiptNo != null)
                {
                    Header_Path = Header_Path.Replace("{IssuanceReceiptNo}", objSearch.IssuanceReceiptNo);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{IssuanceReceiptNo}", "ALL");
                }
                if (objSearch.IssuedTo > 0)
                {
                    Module.Employee.Employee blEmployee = new Module.Employee.Employee();
                    string IssuedBy = blEmployee.GetEmployeeList().Where(x => x.EmployeeId == objSearch.IssuedTo).Select(a => a.FirstName + " " + a.LastName).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{IssuedBy}", IssuedBy);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{IssuedBy}", "ALL");
                }
                if (objSearch.ApprovedBy > 0)
                {
                    Module.Employee.Employee blEmployee = new Module.Employee.Employee();
                    string ApprovedBy = blEmployee.GetEmployeeList().Where(x => x.EmployeeId == objSearch.ApprovedBy).Select(a => a.FirstName + " " + a.LastName).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{ApprovedBy}", ApprovedBy);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{ApprovedBy}", "ALL");
                }
                if (objSearch.IssuanceProcess != null)
                {
                    Header_Path = Header_Path.Replace("{IssuanceProcess}", objSearch.IssuanceProcess);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{IssuanceProcess}", "ALL");
                }
                if (objSearch.Discount != null)
                {
                    Header_Path = Header_Path.Replace("{Discount}", objSearch.Discount);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{Discount}", "ALL");
                }
                if (objSearch.IssuranceReceivedReport > 0)
                {
                    Header_Path = Header_Path.Replace("{ReportType}", HeaderReportType);
                }
                //else
                //{
                //    Header_Path = Header_Path.Replace("{ReportType}", "ALL");
                //}
                Headerhtml = Header_Path;
                //$@"<table width='100%' border='0' cellspacing='0' cellpadding='0' style ='font-family: 'Tagesschrift';'><td width='24%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><strong style='border-bottom: 1px solid #ccc;text-align: left; padding-bottom: 5px;'> <span style='direction:rtl'> تاریخ : {IssueDate}</span><br /><br /> <span class=""page""></span> / <span class=""topage""></span> : صفحہ نمبر  </strong></td><td width='57%' height='70' align='center'><h1> جامعۃ العروۃ الوثقی</h1></td><td width='19%' rowspan='2' align='right' valign='top' style='padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td></tr><tr><td height='69' align='center'><h1> وصولی و  فراہمی  اشیاء  - شعبہ انبار  </h1></td></tr></table>";
                //myStringHeader = Header_Path;
                //myStringHeader = myStringHeader.Replace("{IssueDate}", IssueDate);


            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFStockStatusItem(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string Header_Path, string Footer_Path)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Footer_Path;

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                Headerhtml = Header_Path;
                //footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                //Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 10;
                margin.Bottom = 15;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                Headerhtml = Header_Path; //$@"<table width='100%' border='0' cellspacing='0' cellpadding='0' style ='font-family: 'Tagesschrift';'><td width='24%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><strong style='border-bottom: 1px solid #ccc;text-align: left; padding-bottom: 5px;'> <span style='direction:rtl'> تاریخ : {IssueDate}</span><br /><br /> <span class=""page""></span> / <span class=""topage""></span> : صفحہ نمبر  </strong></td><td width='57%' height='70' align='center'><h1> جامعۃ العروۃ الوثقی</h1></td><td width='19%' rowspan='2' align='right' valign='top' style='padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td></tr><tr><td height='69' align='center'><h1> وصولی و  فراہمی  اشیاء  - شعبہ انبار  </h1></td></tr></table>";
                //myStringHeader = Header_Path;
                //myStringHeader = myStringHeader.Replace("{IssueDate}", IssueDate);

            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFIssuanceLoanReport(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string HeaderReportType, string Header_Path, string Footer_Path, string Header_1, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 58;
                margin.Bottom = 15;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                Header_Path = Header_Path.Replace("{HeaderReportType}", HeaderReportType);
                // Header_Path = Header_Path.Replace("{PramFromDate}", objSearch.DateStart);
                //Header_Path = Header_Path.Replace("{PramTodate}", objSearch.DateEnd);
                if (objSearch.DateStart != null)
                {
                    Header_Path = Header_Path.Replace("{PramFromDate}", objSearch.DateStart);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{PramFromDate}", "All");
                }
                if (objSearch.DateEnd != null)
                {
                    Header_Path = Header_Path.Replace("{PramTodate}", objSearch.DateEnd);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{PramTodate}", "All");
                }
                if (objSearch.Department > 0)
                {
                    Module.Settings.Department blDepartment = new Module.Settings.Department();
                    string DepartmentName = blDepartment.GetAllDepartments().Where(x => x.DepartmentId == objSearch.Department).Select(x => x.Title).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{DepartMentName}", DepartmentName);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{DepartMentName}", "ALL");
                }


                if (objSearch.IssuedTo > 0)
                {
                    Module.Employee.Employee blEmployee = new Module.Employee.Employee();
                    string IssuedBy = blEmployee.GetEmployeeList().Where(x => x.EmployeeId == objSearch.IssuedTo).Select(a => a.FirstName + " " + a.LastName).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{IssuedBy}", IssuedBy);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{IssuedBy}", "ALL");
                }

                if (objSearch.IssuanceProcess != null)
                {
                    Header_Path = Header_Path.Replace("{IssuanceProcess}", HeaderReportType);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{IssuanceProcess}", "ALL");
                }
                if (objSearch.RequestNumber != null)
                {
                    Header_Path = Header_Path.Replace("{RequestNumber}", objSearch.RequestNumber);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{RequestNumber}", "ALL");
                }
                Headerhtml = Header_Path;
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFIssuanceDetailReport(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string Header_Path, string Footer_Path, string Header_1, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 58;
                margin.Bottom = 15;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                if (objSearch.DateStart != null)
                {
                    Header_Path = Header_Path.Replace("{PramFromDate}", objSearch.DateStart);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{PramFromDate}", "All");
                }
                if (objSearch.DateEnd != null)
                {
                    Header_Path = Header_Path.Replace("{PramTodate}", objSearch.DateEnd);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{PramTodate}", "All");
                }
                if (objSearch.Items > 0)
                {
                    Module.Item.Items blItems = new Module.Item.Items();
                    string ItemName = blItems.GetAllItems().Where(x => x.Status == "Active" && x.ID == objSearch.Items).Select(a => a.ItemName).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{ItemName}", ItemName);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{ItemName}", "ALL");
                }

                if (objSearch.IssuedTo > 0)
                {
                    Module.Employee.Employee blEmployee = new Module.Employee.Employee();
                    string IssuedTo = blEmployee.GetEmployeeList().Where(x => x.EmployeeId == objSearch.IssuedTo).Select(a => a.FirstName + " " + a.LastName).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{IssuedTo}", IssuedTo);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{IssuedTo}", "ALL");
                }
                if (objSearch.IssuedBy > 0)
                {
                    Module.Employee.Employee blEmployee = new Module.Employee.Employee();
                    string IssuedBy = blEmployee.GetAllUsers().Where(x => x.UserID == objSearch.IssuedBy).Select(a => a.Fullname).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{IssuedBy}", IssuedBy);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{IssuedBy}", "ALL");
                }


                Headerhtml = Header_Path;
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFItemReqOrderReport(string reference, string Body, string PathFolder, string ReportNo, string Orderdate, string ReceiptNo, string OrderNo, string ResponseName,string Explanation, string DepartmentName, string TotalAmountInWords, string TotalAmount, string Header_Path, string Footer_Path)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Portrait;
            //obj.Size = PageSize.A4;
            obj.PageHeight = 210;
            obj.PageWidth = 170;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {Orderdate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 15;
                margin.Top = 50;
                margin.Bottom = 41;

                Footer_Path = Footer_Path.Replace("{TotalAmount}", TotalAmount);
                Footer_Path = Footer_Path.Replace("{TotalAmountInWords}", TotalAmountInWords);
                //footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{Orderdate}", Orderdate);
                Header_Path = Header_Path.Replace("{OrderReceiptNo}", ReceiptNo);
                Header_Path = Header_Path.Replace("{OrderNo}", OrderNo);
                Header_Path = Header_Path.Replace("{ResponseName}", ResponseName);
                Header_Path = Header_Path.Replace("{Department}", DepartmentName);
                Header_Path = Header_Path.Replace("{Explanation}", Explanation);

                Headerhtml = Header_Path;

            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            //var outPdfBuffer = new byte[10000];
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFReceivedOrderReport(string reference, string Body, string PathFolder, string ReportNo, string InvoiceNumber, string Orderdate, string OrderNo, string ResponseName, string DepartmentName, string SupplierName ,string ShortDescription, string TotalAmountInWords, string TotalAmount,string CurrentUserName, string Header_Path, string Footer_Path, string HeaderReportType)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 5;
                margin.Bottom = 35;
                footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {12 / 16 / 2020}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 49;
                margin.Bottom = 10;

                Footer_Path = Footer_Path.Replace("{TotalAmount}", TotalAmount);
                Footer_Path = Footer_Path.Replace("{TotalAmountInWords}", TotalAmountInWords);
                Footer_Path = Footer_Path.Replace("{CurrentUserName}", CurrentUserName);
                //footerhtml = Header_1;
                footerhtml += Footer_Path;

                Header_Path = Header_Path.Replace("{InvoiceNumbers}", InvoiceNumber);
                Header_Path = Header_Path.Replace("{Orderdate}", Orderdate);
                Header_Path = Header_Path.Replace("{Supplier}", SupplierName);
                Header_Path = Header_Path.Replace("{ShortDescription}", ShortDescription); 
                Header_Path = Header_Path.Replace("{OrderdateNow}", DateTime.Now.Date.ToShortDateString());
                Header_Path = Header_Path.Replace("{HeaderReportTypes}", HeaderReportType);
                Headerhtml = Header_Path;

            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {          
                obj.PageFooterHtml = null;                
            }
            else
            {
                margin.Bottom = 49;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFComprehensiveExpenseReport(string reference, string Body, string PathFolder, string ReportNo, string IssueDate,decimal? FTotalAmount, string Header_Path, string Footer_Path)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.A3;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Footer_Path;

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                Headerhtml = Header_Path;
                //footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                //Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 10;
                margin.Bottom = 40;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                Footer_Path = Footer_Path.Replace("{FTotalAmount}", FTotalAmount.ToString());
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                Headerhtml = Header_Path; //$@"<table width='100%' border='0' cellspacing='0' cellpadding='0' style ='font-family: 'Tagesschrift';'><td width='24%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><strong style='border-bottom: 1px solid #ccc;text-align: left; padding-bottom: 5px;'> <span style='direction:rtl'> تاریخ : {IssueDate}</span><br /><br /> <span class=""page""></span> / <span class=""topage""></span> : صفحہ نمبر  </strong></td><td width='57%' height='70' align='center'><h1> جامعۃ العروۃ الوثقی</h1></td><td width='19%' rowspan='2' align='right' valign='top' style='padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td></tr><tr><td height='69' align='center'><h1> وصولی و  فراہمی  اشیاء  - شعبہ انبار  </h1></td></tr></table>";
                //myStringHeader = Header_Path;
                //myStringHeader = myStringHeader.Replace("{IssueDate}", IssueDate);

            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFFillingStation(string reference, string Body, string PathFolder, string ReportNo, string Culture)
        {
            //var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            //obj.Size = PageSize.A4;
            obj.PageHeight = 240;
            obj.PageWidth = 180;
            var margin = new PageMargins();
            string footerhtml = "";
            if (Culture == "en-US")
            {
                margin.Left = 6;
                margin.Right = 5;
                margin.Top = 5;
                margin.Bottom = 1;
                //footerhtml = $@"<div style='padding-left:1130px'>Report  # " + ReportNo + "</div>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 5;
                margin.Bottom = 6;
                footerhtml = $@"<div style='padding-left:26px'>Report  # " + ReportNo + "</div>";
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = @"<div style='height: 50px; font-size:13px ;color:Black; padding-left:15px'></div>";
            }
            else
            {
                obj.PageFooterHtml = header;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 5;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;

            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFLoanPaymentTransactionReport(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string Header_Path, string Footer_Path, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 58;
                margin.Bottom = 15;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                if (objSearch.DateStart != null)
                {
                    Header_Path = Header_Path.Replace("{PramFromDate}", objSearch.DateStart);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{PramFromDate}", "All");
                }
                if (objSearch.DateEnd != null)
                {
                    Header_Path = Header_Path.Replace("{PramTodate}", objSearch.DateEnd);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{PramTodate}", "All");
                }
                if (objSearch.Department > 0)
                {
                    Module.Settings.Department blDepartment = new Module.Settings.Department();
                    string DepartmentName = blDepartment.GetAllDepartments().Where(x => x.DepartmentId == objSearch.Department).Select(x => x.Title).FirstOrDefault();
                    Header_Path = Header_Path.Replace("{DepartMentName}", DepartmentName);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{DepartMentName}", "ALL");
                }

                if (objSearch.RequestNumber != null)
                {
                    Header_Path = Header_Path.Replace("{RequestNumber}", objSearch.RequestNumber);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{RequestNumber}", "ALL");
                }
                Headerhtml = Header_Path;
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFSupplierDetailReport(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string Header_Path, string Footer_Path, string Header_1, BusinessObject.Module.ReportFilters.SearchFilter objSearch)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {IssueDate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 58;
                margin.Bottom = 15;

                Footer_Path = Footer_Path.Replace("{ReportNo}", ReportNo);
                footerhtml = Header_1;
                footerhtml += Footer_Path;//$@"<table width='600' border='0' align='left' cellpadding='0' cellspacing='0' style ='font-family: 'Tagesschrift';'><tr><td width='10' align='right' style='text-align: right;padding: 10px; direction:rtl'><h4>&nbsp;</h4></td> <td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td><td width='5%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='200' style='text-align: right;padding: 10px;'>&nbsp;</td></tr><tr><td align='right' style='text-align: right;padding: 10px; direction:rtl'>&nbsp;</td><td style='text-align: right;padding: 10px; border-top:1px solid #ccc'><strong> دستخط مسؤل انبار</strong></td><td style='text-align: right;padding: 10px;'>&nbsp;</td><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>دستخط اکاؤنٹ افسر</strong></td></tr></table><div style='padding-left:12px; position: absolute; bottom:-5px; left:17px'>Report  # " + ReportNo + "</div>";

                Header_Path = Header_Path.Replace("{IssueDate}", IssueDate);
                if (objSearch.DateStart != null)
                {
                    Header_Path = Header_Path.Replace("{PramFromDate}", objSearch.DateStart);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{PramFromDate}", "All");
                }
                if (objSearch.DateEnd != null)
                {
                    Header_Path = Header_Path.Replace("{PramTodate}", objSearch.DateEnd);
                }
                else
                {
                    Header_Path = Header_Path.Replace("{PramTodate}", "All");
                }

                Headerhtml = Header_Path;
            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFMilkSaleConsumption(string reference, string Body, string PathFolder, string ReportNo, string IssueDate, string Header_Path, string Footer_Path)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;

            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 10;
                margin.Bottom = 15;


            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDEventOrderDetailReport(string reference, string Body, string PathFolder, string ReportNo, string EventName, string TotalAmountInWords, string TotalAmount, string Header_Path, string Footer_Path)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Landscape;
            obj.Size = PageSize.Letter;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 5;
                margin.Bottom = 35;
                footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {12 / 16 / 2020}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 5;
                margin.Right = 20;
                margin.Top = 46;
                margin.Bottom = 10;

                Footer_Path = Footer_Path.Replace("{TotalAmount}", TotalAmount);
                Footer_Path = Footer_Path.Replace("{TotalAmountInWords}", TotalAmountInWords);
                //footerhtml = Header_1;
                footerhtml += Footer_Path;
              
                Header_Path = Header_Path.Replace("{EventName}", EventName);             
                Header_Path = Header_Path.Replace("{OrderdateNow}", DateTime.Now.Date.ToShortDateString());               
                Headerhtml = Header_Path;

            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = null;
            }
            else
            {
                margin.Bottom = 49;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

        public void HtmlToPDFAssetCodePrint(string reference, string Body, string PathFolder)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
            string outputFile = FolderPath + (PathFolder + "/" + reference) + @".pdf";
            string header = "";
            string footer = "";
            HtmlToPdfConverter obj = new HtmlToPdfConverter();
            obj.Orientation = PageOrientation.Portrait;
            //obj.Size = PageSize.A4;
            obj.PageHeight = 20;
            obj.PageWidth = 40;
            var margin = new PageMargins();
            string footerhtml = "";
            string Headerhtml = "";
            var myStringHeader = "";
            if (Culture == "en-US")
            {
                margin.Left = 20;
                margin.Right = 5;
                margin.Top = 40;
                margin.Bottom = 35;
                //footerhtml = $@"<table width='600' border='0' align='right' cellpadding='0' cellspacing='0' style='border-bottom: 0px solid #ccc;'><tr><td width='38%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td><td width='4%' style='text-align: right; font-style:normal; color: black;padding: 10px;'><h4>&nbsp;</h4></td><td width='39%' style='text-align: right;padding: 10px;'><h4>&nbsp;</h4></td></tr><tr><td style='text-align: right;padding: 10px;border-top:1px solid #ccc'><strong>Signature Account Officer</strong></td><td style='text-align: right; font-style:normal; color: black;padding: 10px;'>&nbsp;</td><td align='right' style='text-align: left;padding: 10px;border-top:1px solid #ccc'><strong><span style='text-align: right; font-style:normal; color: black;padding:10px;'>Signature Head of Department</span></strong></td></tr></table><div style='padding-left:986px; position: absolute; bottom:-10px; left:17px'>Report# " + ReportNo + "</div>";
                //Headerhtml = $@"<table width='100%' border='0' cellspacing='0' cellpadding='0'><td width='30%' rowspan='2' valign='top' style='padding-left:20px;padding-top:15px'><img src='http://34.212.144.160:817/Images/logo.png' style='margin:0px 0px 0px 0px' /></td><td width='43%' height='70' align='center'><h1> Jamia Urwa Tul Wusqa</h1></td><td width='27%' rowspan='2' align='right' valign='top' style='padding-top:15px'><strong style='border-bottom: 1px solid #ccc; padding-bottom: 5px;'>Issued Date : {Orderdate}<br /><br />Page No:<span class=""page""></span> of <span class=""topage""></span></strong></td></tr><tr><td height='69' align='center'><h1>Issuance Received Item  </h1></td></tr></table>";
            }
            else
            {
                margin.Left = 0;
                margin.Right = 0;
                margin.Top = 0;
                margin.Bottom = 0;              

            }

            if (header == string.Empty)
            {
                obj.PageHeaderHtml = Headerhtml;
            }
            else
            {
                obj.PageHeaderHtml = Headerhtml;
            }

            if (footer == string.Empty)
            {
                obj.PageFooterHtml = footerhtml;
            }
            else
            {
                margin.Bottom = 35;
                obj.PageFooterHtml = footer;
            }

            obj.Margins = margin;
            string outPDFFile = outputFile;
            //var outPdfBuffer = new byte[10000];
            byte[] outPdfBuffer = obj.GeneratePdf(Body);
            System.IO.File.WriteAllBytes(outPDFFile, outPdfBuffer);
            GC.Collect();
            //return outPdfBuffer;
        }

    }
}
