using System;
using System.Collections.Generic;
using System.Data.Entity.Core.Objects;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
    public class Asset : Base
    {

        protected int UpdateAsset(Entity.Asset IT_, int UserId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (IT_.AssetID == 0)
                    {
                        IT_.CreatedDate = DateTime.Now;
                        IT_.CreatedBy = UserId;
                        IT_.IsDeleted = false;
                        context.Assets.Add(IT_);
                        context.SaveChanges();
                        return 1;
                    }
                    else
                    {
                        var obj = context.Assets.Where(x => x.AssetID == IT_.AssetID).FirstOrDefault();
                        obj.AssetCode = IT_.AssetCode;
                        obj.AssetMergeCode = IT_.AssetMergeCode;
                        obj.AssetType = IT_.AssetType;
                        obj.AssetName = IT_.AssetName;
                        obj.CurrentStatus = IT_.CurrentStatus;
                        obj.DateOfPurchase = IT_.DateOfPurchase;
                        obj.PurchasePrice = IT_.PurchasePrice;
                        obj.DepartmentID = IT_.DepartmentID;
                        obj.AllocatedToEmployeeID = IT_.AllocatedToEmployeeID;
                        obj.MachineType = IT_.MachineType;
                        obj.AssetUsefulTimePeriod = IT_.AssetUsefulTimePeriod;
                        obj.AssetLocation = IT_.AssetLocation;
                        obj.Description = IT_.Description;
                        obj.SerialNumber = IT_.SerialNumber;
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

        protected bool DeleteAsset(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var obj = context.Assets.Where(x => x.AssetID == Id).FirstOrDefault();                  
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
        public List<Entity.GetAllAsset_Result> GetAllAssets()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllAsset_Result>();
                    List = context.GetAllAsset().ToList();
                    return List;
                }


            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.Asset GetAssetbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ServicesList = BusinessObject.Module.Servicess.Services;
                    var objServices = context.Assets.Where(x => x.AssetID == id).FirstOrDefault();

                    return objServices;
                }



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
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetAssetCount().FirstOrDefault();
                    var Code = "A-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.GetAllAsset_Result> GetAllAssetById(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllAsset_Result>();

                    List = context.GetAllAsset().Where(x=>x.AssetID == id).ToList();

                    return List.ToList();
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.Asset GetAssetCharges(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var ItemList = context.Assets.Where(x => x.AssetID == id).FirstOrDefault();
                    return ItemList;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #region Asset Transfer

        protected int UpdateAssetTransfer(BusinessObject.Module.Settings.AssetTransfer AssetTransfer, int UserId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (AssetTransfer.AssetTransferID == null)
                    {
                        Entity.AssetTransfer _AssetTransfer = new Entity.AssetTransfer();
                        _AssetTransfer.AssetTransferCode = AssetTransfer.AssetTransferCode;
                        _AssetTransfer.AssetCode = AssetTransfer.AssetCode;
                        _AssetTransfer.AssetTransDepartmentID = AssetTransfer.AssetTransDepartmentID;
                        _AssetTransfer.AssetTransAssetLocation = AssetTransfer.AssetTransAssetLocation;
                        _AssetTransfer.AllocatedToEmployeeID = AssetTransfer.AllocatedToEmployeeID;
                        _AssetTransfer.Reason = AssetTransfer.Reason;
                        _AssetTransfer.NatureOfTransfer = AssetTransfer.NatureOfTransfer;
                        _AssetTransfer.Duration = AssetTransfer.Duration;
                        _AssetTransfer.AssetTransferProcedure = AssetTransfer.AssetTransferProcedure;
                        _AssetTransfer.ReceiverBy = AssetTransfer.ReceiverBy;
                        _AssetTransfer.SupplierBy = AssetTransfer.SupplierBy;
                        _AssetTransfer.CreatedDate = DateTime.Now;
                        _AssetTransfer.CreatedBy = UserId;
                        _AssetTransfer.IsDeleted = false;
                        context.AssetTransfers.Add(_AssetTransfer);
                        context.SaveChanges();
                        return 1;
                    }
                    else
                    {
                        var ObjAssetTransfer = context.AssetTransfers.Where(x => x.AssetTransferID == AssetTransfer.AssetTransferID).FirstOrDefault();
                        ObjAssetTransfer.AssetTransferCode = AssetTransfer.AssetTransferCode;
                        ObjAssetTransfer.AssetCode = AssetTransfer.AssetCode;
                        ObjAssetTransfer.AssetTransDepartmentID = AssetTransfer.AssetTransDepartmentID;
                        ObjAssetTransfer.AssetTransAssetLocation = AssetTransfer.AssetTransAssetLocation;
                        ObjAssetTransfer.AllocatedToEmployeeID = AssetTransfer.AllocatedToEmployeeID;
                        ObjAssetTransfer.Reason = AssetTransfer.Reason;
                        ObjAssetTransfer.NatureOfTransfer = AssetTransfer.NatureOfTransfer;
                        ObjAssetTransfer.Duration = AssetTransfer.Duration;
                        ObjAssetTransfer.AssetTransferProcedure = AssetTransfer.AssetTransferProcedure;
                        ObjAssetTransfer.ReceiverBy = AssetTransfer.ReceiverBy;
                        ObjAssetTransfer.SupplierBy = AssetTransfer.SupplierBy;
                        ObjAssetTransfer.ModifiedDate = DateTime.Now;
                        ObjAssetTransfer.ModifiedBy = UserId;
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

        public List<Entity.GetAllTransferOfAsset_Result> GetAllTransferOfAssets()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllTransferOfAsset_Result>();
                    List = context.GetAllTransferOfAsset().ToList();
                    return List;
                }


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
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetAssetTransferCount().FirstOrDefault();
                    var Code = "AT-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.GetAllAsset_Result> GetAssetDetailInfo(string AssetCode)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllAsset_Result>();
                    List = context.GetAllAsset().Where(x => x.AssetCode == AssetCode && x.IsDeleted == false).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.AssetTransfer GetTransferOfAssetbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ServicesList = BusinessObject.Module.Servicess.Services;
                    var objAssetTransfer = context.AssetTransfers.Where(x => x.AssetTransferID == id).FirstOrDefault();

                    return objAssetTransfer;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteAssetTransfer(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var obj = context.AssetTransfers.Where(x => x.AssetTransferID == Id).FirstOrDefault();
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

        public new List<Entity.GetAssetTransferForPrint_Result> GetAssetTransferForPrint(string ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAssetTransferForPrint(ID).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }


        #endregion Asset Transfer

        #region Asset Classification

        protected int UpdateAssetClassification(Entity.AssetClassification AC_, int UserId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (AC_.AssetClassificationId == 0)
                    {
                        AC_.CreatedDate = DateTime.Now;
                        AC_.CreatedBy = UserId;
                        AC_.IsDeleted = false;
                        context.AssetClassifications.Add(AC_);
                        context.SaveChanges();
                        return 1;
                    }
                    else
                    {
                        var objAC = context.AssetClassifications.Where(x => x.AssetClassificationId == AC_.AssetClassificationId).FirstOrDefault();
                        objAC.AssetClassificationCode = AC_.AssetClassificationCode;
                        objAC.AssetClassificationTitle = AC_.AssetClassificationTitle;
                        objAC.AssetClassificationDescription = AC_.AssetClassificationDescription;
                        objAC.ModifiedDate = DateTime.Now;
                        objAC.ModifiedBy = UserId;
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

        public new string GetAssetClassificationCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetAssetClassificationCount().FirstOrDefault();
                    var Code = "ASSC-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        public List<Entity.GetAllAssetClassification_Result> GetAllAssetClassifications()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllAssetClassification_Result>();
                    List = context.GetAllAssetClassification().ToList();
                    return List;
                }


            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.AssetClassification GetAssetClassificationbyId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ServicesList = BusinessObject.Module.Servicess.Services;
                    var objAssetClassification = context.AssetClassifications.Where(x => x.AssetClassificationId == id).FirstOrDefault();

                    return objAssetClassification;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool DeleteAssetClassification(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var obj = context.AssetClassifications.Where(x => x.AssetClassificationId == Id).FirstOrDefault();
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

        #endregion

        #region Asset Repair List
        public List<Entity.GetAllAssetRepairList_Result> GetAllAssetRepairList()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllAssetRepairList_Result>();
                    List = context.GetAllAssetRepairList().ToList();
                    return List;
                }


            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllAssetRepairOrder_Result> GetAllAssetRepairOrderList()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllAssetRepairOrder().ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllAssetRepairDetailOrder_Result> GetAllAssetRepairDetailList(string MergeId)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAllAssetRepairDetailOrder(MergeId).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        protected bool UpdateAssetDetails(string Id, string Supplier, string ReceiverBy, string JamiaReceiverBy, string RepairReturnDate, string JamiaReceiverDate, string TotalAmountSpent, string RepairDetails)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {

                    var objMasterPur = context.PurchaseOrderMasters.Where(x => x.MergeOrderID == Id).FirstOrDefault();
                    var ObjDetailPur = context.PurchaseOrderDetails.Where(x => x.PurchaseOrderMasterID == objMasterPur.PurchaseOrderMasterID).FirstOrDefault();
                    var ObjAsset = context.Assets.Where(x => x.AssetID == ObjDetailPur.AssetId).ToList();
                    if (ObjAsset.Count > 0)
                    {
                        foreach (var item in ObjAsset)
                        {
                            //item.SupplierId = int.Parse(Supplier);
                            item.SupplierId = (Supplier != null) ? (int?)Convert.ToInt32(Supplier) : null;
                            item.ReceiverBy = (ReceiverBy != null) ? (int?)Convert.ToInt32(ReceiverBy) : null;
                            item.JamiaReceiverBy = (JamiaReceiverBy != null) ? (int?)Convert.ToInt32(JamiaReceiverBy) : null;
                            item.JamiaReceiverDate = (JamiaReceiverDate != null) ? (DateTime?)Convert.ToDateTime(JamiaReceiverDate) : null;
                            item.ReturnDate = (RepairReturnDate != null) ? (DateTime?)Convert.ToDateTime(RepairReturnDate) : null;
                            item.TotalAmountSpent = Convert.ToDecimal(TotalAmountSpent);
                            item.RepairDetails = RepairDetails;
                            item.ISAssetRepairReturn = true;
                            context.SaveChanges();
                        }
                       

                    }
                    return true;
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        #endregion

        #region Asset Requirement
        protected int UpdateAssetRequirementOrder(BusinessObject.Module.Settings.AssetRequirementOrder obj, string AssetRequirementList, int UserId)
        {
            try
            {
                ObjectParameter OutputId = new ObjectParameter("OutputId", typeof(int));
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var RQM = context.AssetRequirementOrderMasters.Where(x => x.AssetRQRequestNumber == obj.AssetRequirementMaster.AssetRQRequestNumber).FirstOrDefault();
                    if (RQM != null)
                    {
                        return -1;
                    }
                    if (obj.AssetRequirementMaster.AssetRQIssuanceProcess == "کرنسی")
                    {
                        obj.AssetRequirementMaster.AssetRQIssuanceProcess = "Currency";
                    }
                    else if (obj.AssetRequirementMaster.AssetRQIssuanceProcess == "منظوری")
                    {
                        obj.AssetRequirementMaster.AssetRQIssuanceProcess = "Approval";
                    }
                    else if (obj.AssetRequirementMaster.AssetRQIssuanceProcess == "ادھار")
                    {
                        obj.AssetRequirementMaster.AssetRQIssuanceProcess = "Credit";
                    }
                    if (obj.IsGenerateOrderChecked)
                    {
                        obj.AssetRequirementMaster.AssetRQIsGenerateOrder = true;
                    }
                    else
                    {
                        obj.AssetRequirementMaster.AssetRQIsGenerateOrder = false;
                    }
                    //var Status = context.LookupTypes.Where(x => x.Type == "PurchaseOrderStatus" && x.Values == "1").Select(x => x.Text).FirstOrDefault();
                    base.SaveAssetRequirement_Order(obj.AssetRequirementMaster.AssetRQRequestNumber,
                        obj.AssetRequirementMaster.AssetRQDepartmentId,
                        obj.AssetRequirementMaster.AssetRQRequestBy,
                        obj.AssetRequirementMaster.AssetRQReceivedBy,
                        UserId,
                        obj.AssetRequirementMaster.AssetRQCreatedDate,
                        obj.AssetRequirementMaster.AssetRQModifiedBy,
                        obj.AssetRequirementMaster.AssetRQModifiedDate,
                        obj.AssetRequirementDetail.AssetRQItemRecievedBy,
                        obj.AssetRequirementDetail.AssetRQItemRecievedDate,
                        obj.AssetRequirementMaster.AssetRQEmployeeID,
                        obj.AssetRequirementMaster.AssetRQItemReceiptNo,
                        obj.AssetRequirementMaster.AssetRQExplanation,
                        obj.AssetRequirementMaster.AssetLastMergeOrderID,
                        obj.AssetRequirementMaster.AssetRQSectionID,
                        obj.AssetRequirementMaster.AssetRQDivisionID,
                        obj.AssetRequirementMaster.AssetRQIssuanceProcess,
                        obj.AssetRequirementMaster.AssetRQIsGenerateOrder,
                        AssetRequirementList,
                        OutputId);
                    return (int)OutputId.Value;

                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new string GetAssetRequirementOrderCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetAssetRequirementOrderCount().FirstOrDefault();
                    var Code = "ASSRQ-" + Count;
                    return Code;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return "";
            }
        }

        protected bool UpdateAssetPrice(int Id, string ItemPrice, string OrderId)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var POMId = context.RequirementItemOrderMasters.Where(x => x.RQRequestNumber == OrderId).FirstOrDefault();
                    var objAsset = context.Assets.Where(x => x.AssetID == Id).FirstOrDefault();
                    var Items = context.Items.Where(x => x.ID == Id).FirstOrDefault();
                    if (objAsset != null)
                    {                      
                        objAsset.PurchasePrice = Convert.ToDecimal(ItemPrice);
                        context.SaveChanges();
                        return true;
                    }
                    else if (Items != null)
                    {
                        Items.Price = Convert.ToDecimal(ItemPrice);
                        context.SaveChanges();
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                base.ExceptionHandler(this, ex, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public List<Entity.GetAllPurchaseDetailAssetOrder_Result> GetAllPurchaseDetailAssetOrder(string id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllPurchaseDetailAssetOrder_Result>();
                    if (id != string.Empty)
                    {
                        var Check = context.PurchaseOrderMasters.Where(x => x.MergeOrderID == id).FirstOrDefault();
                        if (Check != null)
                        {
                            if (Check.Status == 4)
                                List = context.GetAllPurchaseDetailAssetOrder().Where(x => x.MergeOrderId == id && x.ItemStatus == "4" && x.IsDeleted == false && x.AssetName != string.Empty).ToList();
                            else
                                List = context.GetAllPurchaseDetailAssetOrder().Where(x => x.MergeOrderId == id && x.IsDeleted == false && x.AssetName != null).ToList();
                        }
                    }
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllAssetRequirementMasterList_Result> GetAllAssetRequirementMasterList(String Search)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var AssetRequirementList = new List<Entity.GetAllAssetRequirementMasterList_Result>();

                    AssetRequirementList = context.GetAllAssetRequirementMasterList(Search).ToList();

                    return AssetRequirementList;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public List<Entity.GetAllAssetRequirementDetailList_Result> GetAllAssetRequirementDetailListById(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var AssetRequirementDetailList = context.GetAllAssetRequirementDetailList().Where(x => x.AssetRequirementsMasterID == id).ToList();
                    return AssetRequirementDetailList;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new List<Entity.GetAssetOrderRequirementForPrint_Result> GetAssetOrderRequirementForPrint(string ID)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = context.GetAssetOrderRequirementForPrint(ID).ToList();
                    return List;
                }
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        #region Amount To Word
        public String changeToWords(String numb, bool isCurrency)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            String val = "", wholeNo = numb, points = "", andStr = "", pointStr = "";
            String endStr = (isCurrency) ? ("Only") : ("");
            try
            {
                int decimalPlace = numb.IndexOf(".");
                if (decimalPlace > 0)
                {
                    wholeNo = numb.Substring(0, decimalPlace);
                    points = numb.Substring(decimalPlace + 1);
                    if (Convert.ToInt32(points) > 0)
                    {
                        andStr = (isCurrency) ? ("and") : (".");// just to separate whole numbers from points/cents
                        endStr = (isCurrency) ? ("Cents " + endStr) : ("");
                        pointStr = translateCents(points);
                    }
                }
                if (Culture == "en-US")
                    val = String.Format("{0} {1}{2} {3}", translateWholeNumberInEng(wholeNo).Trim(), andStr, pointStr, endStr);
                else
                {
                    val = String.Format("{0} {1}{2} {3}", translateWholeNumberInUrdu(wholeNo).Trim(), andStr, pointStr, endStr);
                }
            }
            catch {; }
            return val;
        }
        private String translateWholeNumberInEng(String number)
        {
            string word = "";
            try
            {
                bool beginsZero = false;//tests for 0XX
                bool isDone = false;//test if already translated
                double dblAmt = (Convert.ToDouble(number));
                //if ((dblAmt > 0) && number.StartsWith("0"))
                if (dblAmt > 0)
                {//test for zero or digit zero in a nuemric
                    beginsZero = number.StartsWith("0");
                    int numDigits = number.Length;
                    int pos = 0;//store digit grouping
                    String place = "";//digit grouping name:hundres,thousand,etc...
                    switch (numDigits)
                    {
                        case 1://ones' range
                            word = onesInEng(number);
                            isDone = true;
                            break;
                        case 2://tens' range
                            word = tensInEng(number);
                            isDone = true;
                            break;
                        case 3://hundreds' range
                            if (beginsZero == false)
                            {
                                pos = (numDigits % 3) + 1;
                                place = " Hundred ";
                            }
                            else
                            {
                                pos = (numDigits % 3) + 1;
                                place = "";
                            }
                            break;
                        case 4://thousands' range
                        case 5:
                            //case 6:
                            pos = (numDigits % 4) + 1;
                            place = " Thousand ";
                            break;
                        case 6://millions' range
                        case 7:
                        case 8:
                        case 9:
                            pos = (numDigits % 6) + 1;
                            place = " Million ";
                            break;
                        case 10://Billions's range
                            pos = (numDigits % 10) + 1;
                            place = " Billion ";
                            break;
                        //add extra case options for anything above Billion...
                        default:
                            isDone = true;
                            break;
                    }
                    if (!isDone)
                    {//if transalation is not done, continue...(Recursion comes in now!!)
                        word = translateWholeNumberInEng(number.Substring(0, pos)) + place + translateWholeNumberInEng(number.Substring(pos));
                        //check for trailing zeros
                        if (beginsZero) word = " and " + word.Trim();
                    }
                    //ignore digit grouping names
                    if (word.Trim().Equals(place.Trim())) word = "";
                }
            }
            catch {; }
            return word.Trim();
        }

        private String translateWholeNumberInUrdu(String number)
        {
            string word = "";
            try
            {
                bool beginsZero = false;//tests for 0XX
                bool isDone = false;//test if already translated
                double dblAmt = (Convert.ToDouble(number));
                //if ((dblAmt > 0) && number.StartsWith("0"))
                if (dblAmt > 0)
                {//test for zero or digit zero in a nuemric
                    beginsZero = number.StartsWith("0");
                    int numDigits = number.Length;
                    int pos = 0;//store digit grouping
                    String place = "";//digit grouping name:hundres,thousand,etc...
                    switch (numDigits)
                    {
                        case 1://ones' range
                            word = onesInUrdu(number);
                            isDone = true;
                            break;
                        case 2://tens' range
                            word = tensInUrdu(number);
                            isDone = true;
                            break;
                        case 3://hundreds' range
                            if (beginsZero == false)
                            {
                                pos = (numDigits % 3) + 1;
                                place = " سو ";
                            }
                            else
                            {
                                pos = (numDigits % 3) + 1;
                                place = "";
                            }
                            break;
                        case 4://thousands' range
                        case 5:
                            //case 6:
                            pos = (numDigits % 4) + 1;
                            place = " ہزار ";
                            break;
                        case 6: //millions' range
                        case 7:
                        case 8:
                        case 9:
                            pos = (numDigits % 6) + 1;
                            place = " لاکھ ";
                            break;
                        case 10://Billions's range
                            pos = (numDigits % 10) + 1;
                            place = " ارب ";
                            break;
                        //add extra case options for anything above Billion...
                        default:
                            isDone = true;
                            break;
                    }
                    if (!isDone)
                    {//if transalation is not done, continue...(Recursion comes in now!!)
                        word = translateWholeNumberInUrdu(number.Substring(0, pos)) + place + translateWholeNumberInUrdu(number.Substring(pos));
                        //check for trailing zeros
                        if (beginsZero) word = " اور " + word.Trim();
                    }
                    //ignore digit grouping names
                    if (word.Trim().Equals(place.Trim())) word = "";
                }
            }
            catch {; }
            return word.Trim();
        }

        private String tensInEng(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = null;
            switch (digt)
            {
                case 10:
                    name = "Ten";
                    break;
                case 11:
                    name = "Eleven";
                    break;
                case 12:
                    name = "Twelve";
                    break;
                case 13:
                    name = "Thirteen";
                    break;
                case 14:
                    name = "Fourteen";
                    break;
                case 15:
                    name = "Fifteen";
                    break;
                case 16:
                    name = "Sixteen";
                    break;
                case 17:
                    name = "Seventeen";
                    break;
                case 18:
                    name = "Eighteen";
                    break;
                case 19:
                    name = "Nineteen";
                    break;
                case 20:
                    name = "Twenty";
                    break;
                case 30:
                    name = "Thirty";
                    break;
                case 40:
                    name = "Fourty";
                    break;
                case 50:
                    name = "Fifty";
                    break;
                case 60:
                    name = "Sixty";
                    break;
                case 70:
                    name = "Seventy";
                    break;
                case 80:
                    name = "Eighty";
                    break;
                case 90:
                    name = "Ninety";
                    break;
                default:
                    if (digt > 0)
                    {
                        name = tensInEng(digit.Substring(0, 1) + "0") + " " + onesInEng(digit.Substring(1));
                    }
                    break;
            }
            return name;
        }

        private String tensInUrdu(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = null;
            switch (digt)
            {
                case 10:
                    name = "دس";
                    break;
                case 11:
                    name = "گیارہ";
                    break;
                case 12:
                    name = "بارہ";
                    break;
                case 13:
                    name = "تیرہ";
                    break;
                case 14:
                    name = "چودہ";
                    break;
                case 15:
                    name = "پندرہ";
                    break;
                case 16:
                    name = "سولہ";
                    break;
                case 17:
                    name = "سترہ";
                    break;
                case 18:
                    name = "اٹھارہ";
                    break;
                case 19:
                    name = "انیس";
                    break;
                case 20:
                    name = "بیس";
                    break;
                case 21:
                    name = "اکیس";
                    break;
                case 22:
                    name = "بائیس";
                    break;
                case 23:
                    name = "تئیس";
                    break;
                case 24:
                    name = "چوبیس";
                    break;
                case 25:
                    name = "پچیس";
                    break;
                case 26:
                    name = "چھببیس";
                    break;
                case 27:
                    name = "ستائیس";
                    break;
                case 28:
                    name = "اٹھائیس";
                    break;
                case 29:
                    name = "انتیس";
                    break;
                case 30:
                    name = "تیس";
                    break;
                case 31:
                    name = "اکتیس";
                    break;
                case 32:
                    name = "بتیس";
                    break;
                case 33:
                    name = "تینتیس";
                    break;
                case 34:
                    name = "چونتیس";
                    break;
                case 35:
                    name = "پینتیس";
                    break;
                case 36:
                    name = "چھتیس";
                    break;
                case 37:
                    name = "سینتیس";
                    break;
                case 38:
                    name = "اٹھتیس";
                    break;
                case 39:
                    name = "انتالیس";
                    break;
                case 40:
                    name = "چالیس";
                    break;
                case 41:
                    name = "اکتالیس";
                    break;
                case 42:
                    name = "بیالیس";
                    break;
                case 43:
                    name = "تینتالیس";
                    break;
                case 44:
                    name = "چوالیس";
                    break;
                case 45:
                    name = "پینتالس";
                    break;
                case 46:
                    name = "چھیالیس";
                    break;
                case 47:
                    name = "سینتالیس";
                    break;
                case 48:
                    name = "اڑتالیس";
                    break;
                case 49:
                    name = "انچاس";
                    break;
                case 50:
                    name = "پچاس";
                    break;
                case 51:
                    name = "اکیاون";
                    break;
                case 52:
                    name = "باون";
                    break;
                case 53:
                    name = "تریپن";
                    break;
                case 54:
                    name = "چون";
                    break;
                case 55:
                    name = "پچپن";
                    break;
                case 56:
                    name = "چھپن";
                    break;
                case 57:
                    name = "ستاون";
                    break;
                case 58:
                    name = "اٹھاون";
                    break;
                case 59:
                    name = "انسٹھ";
                    break;
                case 60:
                    name = "ساٹھ";
                    break;
                case 61:
                    name = "اکسٹھ";
                    break;
                case 62:
                    name = "باسٹھ";
                    break;
                case 63:
                    name = "تریسٹھ";
                    break;
                case 64:
                    name = "چوسٹھ";
                    break;
                case 65:
                    name = "پینسٹھ";
                    break;
                case 66:
                    name = "چھیاسٹھ";
                    break;
                case 67:
                    name = "سڑساٹھ";
                    break;
                case 68:
                    name = "اڑسٹھ";
                    break;
                case 69:
                    name = "انہتر";
                    break;
                case 70:
                    name = "ستر";
                    break;
                case 71:
                    name = "اکھتر";
                    break;
                case 72:
                    name = "بھتر";
                    break;
                case 73:
                    name = "تہتر";
                    break;
                case 74:
                    name = "چوہتر";
                    break;
                case 75:
                    name = "پچھتر";
                    break;
                case 76:
                    name = "چھہتر";
                    break;
                case 77:
                    name = "ستتر";
                    break;
                case 78:
                    name = "اٹھہتر";
                    break;
                case 79:
                    name = "اناسی";
                    break;
                case 80:
                    name = "اسی";
                    break;
                case 81:
                    name = "اکیاسی";
                    break;
                case 82:
                    name = "بیاسی";
                    break;
                case 83:
                    name = "تراسی";
                    break;
                case 84:
                    name = "چوراسی";
                    break;
                case 85:
                    name = "پچھاسي";
                    break;
                case 86:
                    name = "چھیاسی";
                    break;
                case 87:
                    name = "ستاسی";
                    break;
                case 88:
                    name = "اٹھاسی";
                    break;
                case 89:
                    name = "نواسی";
                    break;
                case 90:
                    name = "نوے";
                    break;
                case 91:
                    name = "اکانوے";
                    break;
                case 92:
                    name = "بانوے";
                    break;
                case 93:
                    name = "ترانوے";
                    break;
                case 94:
                    name = "چورانوے";
                    break;
                case 95:
                    name = "پچانوے";
                    break;
                case 96:
                    name = "چھیانوے";
                    break;
                case 97:
                    name = "ستانوے";
                    break;
                case 98:
                    name = "اٹھانوے";
                    break;
                case 99:
                    name = "ننانوے";
                    break;
                default:
                    if (digt > 0)
                    {
                        name = tensInUrdu(digit.Substring(0, 1) + "0") + " " + onesInUrdu(digit.Substring(1));
                    }
                    break;
            }
            return name;
        }


        private String onesInEng(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = "";
            switch (digt)
            {
                case 1:
                    name = "One";
                    break;
                case 2:
                    name = "Two";
                    break;
                case 3:
                    name = "Three";
                    break;
                case 4:
                    name = "Four";
                    break;
                case 5:
                    name = "Five";
                    break;
                case 6:
                    name = "Six";
                    break;
                case 7:
                    name = "Seven";
                    break;
                case 8:
                    name = "Eight";
                    break;
                case 9:
                    name = "Nine";
                    break;
            }
            return name;
        }

        private String onesInUrdu(String digit)
        {
            int digt = Convert.ToInt32(digit);
            String name = "";
            switch (digt)
            {
                case 1:
                    name = "ایک";
                    break;
                case 2:
                    name = "دو";
                    break;
                case 3:
                    name = "تین";
                    break;
                case 4:
                    name = "چار";
                    break;
                case 5:
                    name = "پانچ";
                    break;
                case 6:
                    name = "چھ";
                    break;
                case 7:
                    name = "سات";
                    break;
                case 8:
                    name = "آٹھ";
                    break;
                case 9:
                    name = "نو";
                    break;
            }
            return name;
        }

        private String translateCents(String cents)
        {
            var Culture = CultureInfo.CurrentCulture.ToString();
            String cts = "", digit = "", engOne = "";
            for (int i = 0; i < cents.Length; i++)
            {
                digit = cents[i].ToString();
                if (digit.Equals("0"))
                    if (Culture == "en-US")
                    {
                        engOne = "Zero";
                    }
                    else
                    {
                        engOne = "صفر";
                    }

                else
                {
                    if (Culture == "en-US")
                    {
                        engOne = onesInEng(digit);
                    }
                    else
                    {
                        engOne = onesInUrdu(digit);
                    }
                }
                cts += " " + engOne;
            }
            return cts;
        }



        #endregion

        #endregion
    }
}
