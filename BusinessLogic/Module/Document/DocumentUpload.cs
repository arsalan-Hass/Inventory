using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic.Module.Document
{
    public sealed class DocumentUpload : DataAccess.Module.Document.DocumentUpload
    {
        public new int AddDocument(Entity.Document Document_, int UserId)
        {
            try
            {
                return base.AddDocument(Document_, UserId);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }

        public new List<Entity.GetAllDocuments_Result> GetAllDocument()
        {
            try
            {
                return base.GetAllDocument();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                return null;
            }
        }

        public new bool DeleteDocument(int Id)
        {
            try
            {
                return base.DeleteDocument(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new Entity.Document GetDocumentById(int Id)
        {
            try
            {
                return base.GetDocumentById(Id);

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
        public new string GetEmployeeCount()
        {
            try
            {
                return base.GetEmployeeCount();

            }
            catch (Exception e)
            {
                base.ExceptionHandler(this, e, System.Reflection.MethodBase.GetCurrentMethod().Name);
                throw;
            }
        }
    }
}