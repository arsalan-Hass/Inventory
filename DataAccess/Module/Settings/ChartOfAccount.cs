using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Module.Settings
{
    public class ChartOfAccount : Base
    {
        protected int UpdateChartOfAccount(Entity.ChartOfAccountMaster ChartOfAccountMaster_, int UserId, out int id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    if (ChartOfAccountMaster_.ChartOfAccountID == 0)
                    {

                        ChartOfAccountMaster_.CreatedDate = DateTime.Now;
                        ChartOfAccountMaster_.CreatedBy = UserId;
                        ChartOfAccountMaster_.IsDeleted = false;
                        context.ChartOfAccountMasters.Add(ChartOfAccountMaster_);
                        context.SaveChanges();
                        id = ChartOfAccountMaster_.ChartOfAccountID;
                        return 1;
                    }
                    else
                    {
                        var obj = context.ChartOfAccountMasters.Where(x => x.ChartOfAccountID == ChartOfAccountMaster_.ChartOfAccountID).FirstOrDefault();
                        obj.ChartOfAccountCode = ChartOfAccountMaster_.ChartOfAccountCode;
                        obj.ChartOfAccountName = ChartOfAccountMaster_.ChartOfAccountName;
                        obj.ChartOfAccountGroup = ChartOfAccountMaster_.ChartOfAccountGroup;
                        obj.ChartOfAccountLevel = ChartOfAccountMaster_.ChartOfAccountLevel;
                        obj.ModifiedDate = DateTime.Now;
                        obj.ModifiedBy = UserId;
                        context.SaveChanges();
                        id = 0;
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

        protected bool DeleteChartOfAccount(int Id)
        {
            try
            {

                using (var context = new Entity.InventoryManagementEntities())
                {
                    var objitem = context.ChartOfAccountMasters.Where(x => x.ChartOfAccountID == Id).FirstOrDefault();
                    objitem.IsDeleted = true;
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
        public new List<Entity.GetAllChartOFAccount_Result> GetAllChartOFAccount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var List = new List<Entity.GetAllChartOFAccount_Result>();
                    List = context.GetAllChartOFAccount().ToList();

                    return List.ToList();
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public Entity.ChartOfAccountMaster GetChartOfAccountId(int? id)
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    //var ItemList = BusinessObject.Module.Items.Item;
                    var List = context.ChartOfAccountMasters.Where(x => x.ChartOfAccountID == id).FirstOrDefault();

                    return List;
                }



            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public string GetChartOfAccountCount()
        {
            try
            {
                using (var context = new Entity.InventoryManagementEntities())
                {
                    var Count = context.GetChartOfAccountCount().FirstOrDefault();
                    var Code = "ChACC-" + Count;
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
