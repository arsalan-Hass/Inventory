using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
    public sealed class Asset : DataAccess.Module.Settings.Asset
    {
        #region Add/Update/Delete
        public new int UpdateAsset(Entity.Asset IT_, int UserId)
        {
            try
            {
                return base.UpdateAsset(IT_, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteAsset(int Id)
        {
            try
            {
                return base.DeleteAsset(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllAsset_Result> GetAllAsset()
        {
            try
            {
                return base.GetAllAssets();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.Asset GetAssetbyId(int? id)
        {
            try
            {
                return base.GetAssetbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetAssetCount()
        {
            try
            {
                return base.GetAssetCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllAsset_Result> GetAllAssetById(int? id)
        {
            return base.GetAllAssetById(id);
        }

        public BusinessObject.OrderReceipt AssetCodeSelctedPrint(string AssetCodes, Entity.User User, string Culture)
        {
            try
            {
                string path_ = "";
                string header_ = "";
                string footer_ = "";
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();
                var assestList = AssetCodes.Split(',');
                var rowHtml = "";


                var myString = "";
                var Assetcodid = base.Assets.Where(a => assestList.Contains(a.AssetCode)).Select(a => a.AssetID).ToList();

                if (Assetcodid != null && assestList.Count() > 0)
                {
                    var codes = base.Assets.Where(a => a.AssetID >= Assetcodid.Min() && a.AssetID <= Assetcodid.Max()).Select(a => a.AssetCode).ToList();
                    //rowHtml = $@"<tr>";

                    codes.ForEach(c =>
                    {
                        rowHtml += $@"<tr><td style=""text-align: center;""""><h1>{c}</h1></td></tr>";
                    });

                    //rowHtml += "</tr>";
                }


                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/ItemRequirementOrder.html";
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/SelectedAssetCodePrint_Urdu.html";

                    textAlign = "text-align:right;";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;

                myString = myString.Replace("{AssetCodes}", rowHtml);

                //int AssetCodeFrom_ = Convert.ToInt32(AssetCodeFrom.Split('-')[1]);
                //int AssetCodeTo_ = Convert.ToInt32(AssetCodeTo.Split('-')[1]);             

                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                myString = myString.Replace(rowHtml, rowHtml);
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "OrderPrint";
                string ReportNo = "Asst01";
                objPdf.HtmlToPDFAssetCodePrint("Asst01", myString, PathFolder);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "Asst01";
                reader.Close();
                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.OrderReceipt PrintDepartmentWiseAssetList(string ID, Entity.User User, string Culture)
        {
            try
            {
                int counter = 1;
                int DeptID = 0;
                string path_ = "";               
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();
                var FinalmyString = "";
                var List = new List<Entity.GetAllAsset_Result>();
                //Int32 DeptID = Convert.ToInt32(ID);
                
                Int32.TryParse(ID, out DeptID);
                if (DeptID > 0)
                {
                    List = base.GetAllAsset().Where(x => x.DepartmentID == DeptID).OrderByDescending(x => x.AssetID).ToList();
                }
                else
                {
                    List = base.GetAllAsset().ToList();
                }               
                var myString = "";              
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (Culture == "en-US")
                {
                    path_ = FolderPath + "OrderPrintTemplete/AssetDepartmentWiseList.html";                    
                    textAlign = "text-align:center;";
                }
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/AssetDepartmentWiseList_Urdu.html";                    
                    textAlign = "text-align:center;";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();

                //System.IO.StreamReader Childheader = new System.IO.StreamReader(path_ChildHeader);
                //Childheader_ = Childheader.ReadToEnd();

                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;
                             

                myString = myString.Replace("{Orderdate}", DateTime.Now.ToShortDateString());
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";                   
                    foreach (var entry in List)
                    {

                        innerHtml += "<tr>";
                        innerHtml += "<td width=\"4%\" style=\"font-size:22px;\">" + counter + "</td> ";
                        innerHtml += "<td width=\"7%\" style=\"direction: center;font-size:22px;\">" + entry.AssetCode + "</td> ";
                        innerHtml += "<td width=\"9%\" style=\"text-align:center;font-size:22px;\">" + entry.AssetMergeCode + "</td> ";
                        innerHtml += "<td width=\"11.0%\" style=\"text-align:center;font-size:22px;\">" + entry.AssetName + "</td> ";
                        innerHtml += "<td width=\"9%\" style=\"text-align:center;font-size:22px;\">" + entry.DpttName + "</td> ";
                        innerHtml += "<td width=\"9%\" style=\"text-align:center;font-size:22px;;\">" + entry.EmpName + "</td> ";
                        innerHtml += "<td width=\"9%\" style=\"text-align:center;font-size:22px;\">" + entry.AssetLocation + "</td> ";
                        innerHtml += "<td width=\"9%\" style=\"text-align:center;font-size:22px;\">" + entry.Status + "</td> ";
                        innerHtml += "<td width=\"9%\" style=\"text-align:center;font-size:22px;\">" + entry.CurrentStatus + "</td> ";
                        innerHtml += "</tr>";
                        counter++;
                    }

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);                    
                }
                FinalmyString += string.Concat(myString);
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "OrderPrint";
                string ReportNo = "AssT01";
                objPdf.HtmlToPDF("AssT01", FinalmyString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "AssT01";
                reader.Close();
                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion

        public new Entity.Asset GetAssetCharges(int? id)
        {
            try
            {
                return base.GetAssetCharges(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }


        #region Asset Transfer 

        public new int UpdateAssetTransfer(BusinessObject.Module.Settings.AssetTransfer AssetTransfer, int UserId)
        {
            try
            {
                return base.UpdateAssetTransfer(AssetTransfer, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllTransferOfAsset_Result> GetAllTransferOfAssets()
        {
            try
            {
                return base.GetAllTransferOfAssets();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new string GetAssetTransferCount()
        {
            try
            {
                return base.GetAssetTransferCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllAsset_Result> GetAssetDetailInfo(string AssetCode)
        {
            try
            {
                return base.GetAssetDetailInfo(AssetCode);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.AssetTransfer GetTransferOfAssetbyId(int? id)
        {
            try
            {
                return base.GetTransferOfAssetbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteAssetTransfer(int Id)
        {
            try
            {
                return base.DeleteAssetTransfer(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public BusinessObject.OrderReceipt AssetTransferOrderPrint(string ID, Entity.User User, string Culture)
        {
            try
            {
                int counter = 1;
                string path_ = "";
                var myString1 = "";
                string OrderDate = "";
                string path_ChildHeader = "";
                string Childheader_ = "";
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();
                var FinalmyString = "";


                var List = base.GetAssetTransferForPrint(ID);
                var myString = "";
                Int32 AssetRequirementsMasterID = Convert.ToInt32(ID);
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (Culture == "en-US")
                {
                    path_ = FolderPath + "OrderPrintTemplete/AssetTransferList.html";
                    path_ChildHeader = FolderPath + "OrderPrintTemplete/AssetTransferListChild.html";
                    textAlign = "text-align:center;";
                }
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/AssetTransferList_Urdu.html";
                    path_ChildHeader = FolderPath + "OrderPrintTemplete/AssetTransferListChild_Urdu.html";
                    textAlign = "text-align:center;";
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();

                //System.IO.StreamReader Childheader = new System.IO.StreamReader(path_ChildHeader);
                //Childheader_ = Childheader.ReadToEnd();

                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;

                System.IO.StreamReader reader1 = new System.IO.StreamReader(path_ChildHeader);
                string readFile1 = reader1.ReadToEnd();

                htmlDocument.LoadHtml(readFile1);
                var recordsContainerNode1 = htmlDocument.GetElementbyId("itemRow1");
                myString1 = readFile1;

                myString = myString.Replace("{Orderdate}", DateTime.Now.ToShortDateString());
                if (recordsContainerNode != null)
                {
                    var innerHtml = "";
                    var innerHtml1 = "";
                    foreach (var entry in List)
                    {

                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"7%\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"18.6%\"  style=\"direction: center; " + textAlign + "\">" + entry.AssetCode + "</td> ";
                        innerHtml += "<td  width=\"10.6%\" style=\"text-align:center;\">" + entry.AssetName + "</td> ";
                        innerHtml += "<td width=\"10.6%\" style=\"text-align:center;\">" + entry.CurrentDpttName + "</td> ";
                        innerHtml += "<td width=\"10.6%\" style=\"text-align:center;\">" + entry.CurrentAssetLocation + "</td> ";
                        innerHtml += "<td width=\"10.6%\" style=\"text-align:center;\">" + entry.CurrentEmpName + "</td> ";
                        innerHtml += "<td width=\"10.6%\" style=\"text-align:center;\">" + entry.Status + "</td> ";

                        innerHtml += "</tr>";
                        counter++;
                    }

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);

                    foreach (var entry in List)
                    {

                        innerHtml1 += "<tr>";
                        innerHtml1 += "<td  width=\"8%\"  style=\"direction: center; " + textAlign + "\">" + entry.NewDpttName + "</td> ";
                        innerHtml1 += "<td  width=\"8%\" style=\"text-align:center;\">" + entry.NewEmpName + "</td> ";
                        innerHtml1 += "<td width=\"8%\" style=\"text-align:center;\">" + entry.Duration + "</td> ";
                        innerHtml1 += "<td width=\"10%\" style=\"text-align:center;\">" + entry.NatureOfTransfer + "</td> ";
                        innerHtml1 += "<td width=\"10%\" style=\"text-align:center;\">" + entry.AssetTransferProcedure + "</td> ";
                        innerHtml1 += "<td width=\"10%\" style=\"text-align:center;\">" + entry.ReceiverName + "</td> ";
                        innerHtml1 += "<td width=\"10%\" style=\"text-align:center;\">" + entry.SupplierName + "</td> ";
                        innerHtml1 += "<td width=\"10%\" style=\"text-align:center;\">" + entry.AssetTransAssetLocation + "</td> ";
                        innerHtml1 += "<td width=\"10%\" style=\"text-align:center;\">" + entry.Reason + "</td> ";

                        innerHtml1 += "</tr>";
                        counter++;
                    }

                    recordsContainerNode1.InnerHtml = innerHtml1;
                    myString1 = myString1.Replace("{td1}", innerHtml1);
                }
                FinalmyString += string.Concat(myString, myString1);
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "OrderPrint";
                string ReportNo = "AssT01";
                objPdf.HtmlToPDF("AssT01", FinalmyString, PathFolder, ReportNo);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "AssT01";
                reader.Close();
                //Ord.Pdf = objfile;
                return Ord;
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }


        #endregion

        #region Asset Classification

        public new int UpdateAssetClassification(Entity.AssetClassification AC_, int UserId)
        {
            try
            {
                return base.UpdateAssetClassification(AC_, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetAssetClassificationCount()
        {
            try
            {
                return base.GetAssetClassificationCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllAssetClassification_Result> GetAllAssetClassifications()
        {
            try
            {
                return base.GetAllAssetClassifications();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.AssetClassification GetAssetClassificationbyId(int? id)
        {
            try
            {
                return base.GetAssetClassificationbyId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteAssetClassification(int Id)
        {
            try
            {
                return base.DeleteAssetClassification(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        #endregion Asset Classification

        #region Asset Repair List

        public new List<Entity.GetAllAssetRepairList_Result> GetAllAssetRepairList()
        {
            try
            {
                return base.GetAllAssetRepairList();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.GetAllAssetRepairOrder_Result> GetAllAssetRepairOrderList()
        {
            try
            {
                return base.GetAllAssetRepairOrderList();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllAssetRepairDetailOrder_Result> GetAllAssetRepairDetailList(string MergeId)
        {
            try
            {

                return base.GetAllAssetRepairDetailList(MergeId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool UpdateAssetDetails(string Id, string Supplier, string ReceiverBy, string JamiaReceiverBy, string RepairReturnDate, string JamiaReceiverDate, string TotalAmountSpent, string RepairDetails)
        {
            try
            {
                return base.UpdateAssetDetails(Id, Supplier, ReceiverBy, JamiaReceiverBy, RepairReturnDate, JamiaReceiverDate, TotalAmountSpent, RepairDetails);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Asset Requirement

        public new int UpdateAssetRequirementOrder(BusinessObject.Module.Settings.AssetRequirementOrder obj, string List, int UserId)
        {
            try
            {
                List<BusinessObject.AssetRequirementOrder> myDeserializedObjList = (List<BusinessObject.AssetRequirementOrder>)Newtonsoft.Json.JsonConvert.DeserializeObject(List, typeof(List<BusinessObject.AssetRequirementOrder>));
                string AssetRequirement = CommonFunctions.AssetRequirementToXml(myDeserializedObjList);
                return base.UpdateAssetRequirementOrder(obj, AssetRequirement, UserId);
                // return "true";

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetAssetRequirementOrderCount()
        {
            try
            {
                return base.GetAssetRequirementOrderCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool UpdateAssetPrice(int Id, string ItemPrice, string OrderId)
        {
            try
            {
                return base.UpdateAssetPrice(Id, ItemPrice, OrderId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public List<Entity.GetAllAssetRequirementMasterList_Result> GetAllAssetRequirementMasterList(string StartDate, string EndDate, string IsGenOrder)
        {
            try
            {
                string Search = "";
                if (StartDate == "" && EndDate == "" && IsGenOrder == "")
                    Search = "where 1=1 And RIOD.AssetRQIsDeleted = 0";
                if (StartDate != "" && EndDate == "")
                    Search = "where cast(RIOM.AssetRqCreatedDate as date) ='" + StartDate + "'";
                if (StartDate == "" && EndDate != "")
                    Search = "where cast(RIOM.AssetRqCreatedDate as date) ='" + EndDate + "'";
                if (StartDate != "" && EndDate != "")
                    Search = "where cast(RIOM.AssetRqCreatedDate as date) between'" + StartDate + "'and'" + EndDate + "'";
                if (IsGenOrder == "1")
                    Search = " where ISNULL(RIOM.AssetRQIsGenerateOrder,0) = 1 AND ISNULL(IIM.IssuanceRqNumber,'Pending') = 'Pending' And RIOD.AssetRQIsDeleted = 0";
                if (IsGenOrder == "2")
                    Search = " where ISNULL(RIOM.AssetRQIsGenerateOrder,0) = 0 AND ISNULL(IIM.IssuanceRqNumber,'Pending') = 'Pending' And RIOD.AssetRQIsDeleted = 0";


                return base.GetAllAssetRequirementMasterList(Search);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.GetAllAssetRequirementDetailList_Result> GetAllAssetRequirementDetailListById(int? id)
        {
            try
            {
                return base.GetAllAssetRequirementDetailListById(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public BusinessObject.OrderReceipt AssetRequirementOrderList(string ID, string _SellingPriceChecked, Entity.User User, string Culture)
        {
            try
            {
                int counter = 1;
                string path_ = "";
                string OrderNo = "";
                string OrderDate = "";
                string ReceiptNo = "";
                string DepartmentName = "";
                string Explanation = "";
                string Requestby = "";
                string CompanyName = "";
                string path_Header = "";
                string path_Footer = "";
                string header_ = "";
                string footer_ = "";
                var textAlign = "text-align:left;";
                var htmlDocument = new HtmlDocument();

                var List = base.GetAssetOrderRequirementForPrint(ID);
                var myString = "";
                Int32 AssetRequirementsMasterID = Convert.ToInt32(ID);
                string FolderPath = System.Configuration.ConfigurationManager.AppSettings["Websitepath"];
                BusinessLogic.CommonFunctions GetEmailPath = new BusinessLogic.CommonFunctions();
                if (Culture == "en-US")
                    path_ = FolderPath + "OrderPrintTemplete/AssetRequirementOrder.html";
                else
                {
                    path_ = FolderPath + "OrderPrintTemplete/AssetRequirementOrder_Urdu.html";
                    path_Header = FolderPath + "OrderPrintTemplete/AssetRequirementOrder_HeaderUrdu.html";
                    path_Footer = FolderPath + "OrderPrintTemplete/AssetRequirementOrder_FooterUrdu.html";
                    textAlign = "text-align:right;";


                    System.IO.StreamReader header = new System.IO.StreamReader(path_Header);
                    header_ = header.ReadToEnd();

                    System.IO.StreamReader footer = new System.IO.StreamReader(path_Footer);
                    footer_ = footer.ReadToEnd();
                }
                System.IO.StreamReader reader = new System.IO.StreamReader(path_);
                string readFile = reader.ReadToEnd();
                htmlDocument.LoadHtml(readFile);
                var recordsContainerNode = htmlDocument.GetElementbyId("itemRow");
                myString = readFile;


                OrderNo = List[0].AssetRQRequestNumber.ToString();
                OrderDate = List[0].RequestDate.Value.ToShortDateString();
                ReceiptNo = List[0].RQItemReceiptNo.ToString();
                DepartmentName = List[0].Department.ToString();
                Requestby = List[0].Requestby.ToString();
                CompanyName = List[0].ResponseName;
                Explanation = List[0].Explanation;
                decimal TotalAmount = Math.Round(Convert.ToDecimal(List.Where(x => x.AssetRequirementsMasterID == AssetRequirementsMasterID && x.AssetRQIsDeleted == false).Select(x => x.OrderTotal).Sum()), 2);
                string TotalAmountInWords = base.changeToWords(TotalAmount.ToString("0.00"), false);
                if (Culture == "en-US")
                {
                    TotalAmountInWords = TotalAmountInWords + " Only";
                }
                else
                {
                    TotalAmountInWords = " صرف " + TotalAmountInWords;
                }
                myString = myString.Replace("{TotalAmountInWords}", TotalAmountInWords);

                if (recordsContainerNode != null)
                {
                    var innerHtml = "";

                    foreach (var entry in List)
                    {

                        innerHtml += "<tr>";
                        innerHtml += "<td  width=\"7%\">" + counter + "</td> ";
                        innerHtml += "<td  width=\"18.6%\"  style=\"direction: rtl; " + textAlign + "\">" + entry.AssetName + "</td> ";
                        innerHtml += "<td  width=\"10.6%\" style=\"text-align:center;\">" + entry.AssetRQRequestQuantity + "</td> ";
                        innerHtml += "<td width=\"10.6%\" style=\"text-align:center;\">" + entry.UnitMeasures + "</td> ";
                        innerHtml += "<td width=\"10.6%\" style=\"text-align:center;\">" + entry.AssetRQRate + "</td> ";

                        innerHtml += "</tr>";
                        counter++;
                    }

                    recordsContainerNode.InnerHtml = innerHtml;
                    myString = myString.Replace("{td}", innerHtml);
                }
                BusinessLogic.PdfGenerator objPdf = new BusinessLogic.PdfGenerator();

                //Gererate PDF
                string PathFolder = "OrderPrint";
                string ReportNo = "RPTARQ0123";
                objPdf.HtmlToPDFItemReqOrderReport("RPTARQ0123", myString, PathFolder, ReportNo, OrderDate, ReceiptNo, OrderNo, CompanyName, Explanation, DepartmentName, TotalAmountInWords, TotalAmount.ToString("0.00"), header_, footer_);
                BusinessObject.OrderReceipt Ord = new BusinessObject.OrderReceipt();
                Ord.OrderNo = "RPTARQ0123";
                reader.Close();
                //Ord.Pdf = objfile;
                return Ord;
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
