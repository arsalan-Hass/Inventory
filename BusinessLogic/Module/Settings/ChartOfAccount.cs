using HtmlAgilityPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Settings
{
    public sealed class ChartOfAccount : DataAccess.Module.Settings.ChartOfAccount
    {
        #region Add/Update/Delete

        public new int UpdateChartOfAccount(Entity.ChartOfAccountMaster ChartOfAccountMaster_, int UserId, out int id)
        {
            try
            {
                return base.UpdateChartOfAccount(ChartOfAccountMaster_, UserId, out id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new bool DeleteChartOfAccount(int Id)
        {
            try
            {
                return base.DeleteChartOfAccount(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new List<Entity.GetAllChartOFAccount_Result> GetAllChartOFAccount()
        {
            try
            {
                return base.GetAllChartOFAccount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new Entity.ChartOfAccountMaster GetChartOfAccountId(int? id)
        {
            try
            {
                return base.GetChartOfAccountId(id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }
        #endregion

        public new string GetChartOfAccountCount()
        {
            try
            {
                return base.GetChartOfAccountCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public byte[] ChartAccImportTemplateDownload(string Culture)
        {
            try
            {
                string TemplateFile = "";
                if (Culture == "en-US")
                {
                    TemplateFile = "Templates\\SampleChartOfAccountTemplate.xlsx";
                }
                else
                {
                    TemplateFile = "Templates\\SampleChartOfAccountTemplate.xlsx";
                }
                Aspose.Cells.Workbook wb = CommonFunctions.ReadExcel(TemplateFile, "bin");
                Aspose.Cells.Worksheet sheet = wb.Worksheets[0];
                //sheet = FillSheet(CurrentUser, Search, sheet, plist, type_, Filter, IsArchived);
                //sheet.AutoFitColumns();
                sheet.Name = "Import Template";
                return wb.SaveToStream().ToArray();
            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

    }
}
