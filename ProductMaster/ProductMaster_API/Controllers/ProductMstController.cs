using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProductMaster_Model;
using System.Data;
using System.Data.SqlClient;

namespace ProductMaster_API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    [Authorize]
    public class ProductMstController : ControllerBase
    {
        //string connectionString = "Data Source=LAPTOP-E9B0GGE1;Initial Catalog=ProductManagement;User ID=sa;Password=sql@2021;";
        string connectionString = "Server=DHRUMIL_MODI\\SQLEXPRESS;Database=products;User Id=sa;Password=admin@123;Encrypt=True;TrustServerCertificate=True;Pooling=false;";

        [HttpPost]
        public IActionResult getProductList()
        {
            string errorMsg = "";
            DataSet ds = getProductList(ref errorMsg);
            ReturnValue objReturnValue = new ReturnValue();

            if (ds == null)
            {
                objReturnValue.isSuccess = false;
                objReturnValue.message = errorMsg;
                objReturnValue.retData = "";
            }
            else
            {
                objReturnValue.isSuccess = true;
                objReturnValue.message = "";
                objReturnValue.retData = JsonConvert.SerializeObject(ds.Tables[0]);
            }
            return new JsonResult(objReturnValue);
        }
        private DataSet getProductList(ref string errorMsg)
        {
            DataSet ds = null;
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand sqlComm = new SqlCommand("proc_getProductDetails", conn);

                    sqlComm.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = sqlComm;
                    ds = new DataSet();
                    da.Fill(ds);
                }
            }
            catch (Exception ex)
            {
                errorMsg = ex.Message.ToString();
            }
            return ds;
        }

        [HttpPost]
        public IActionResult InsertUpdateProductMst(InsertUpdateProductMstModel objInsertUpdateProductMstModel)
        {
            string errorMsg = "";
            DataSet ds = new DataSet();
            bool result = InsertUpdateProductMst(objInsertUpdateProductMstModel.action, objInsertUpdateProductMstModel.productId, 
                objInsertUpdateProductMstModel.productName, objInsertUpdateProductMstModel.groupId, objInsertUpdateProductMstModel.isActive, 
                objInsertUpdateProductMstModel.userId, ref ds, ref errorMsg);
            ReturnValue objReturnValue = new ReturnValue();

            if (result == false)
            {
                objReturnValue.isSuccess = false;
                objReturnValue.message = errorMsg;
                objReturnValue.retData = "";
            }
            else
            {
                objReturnValue.isSuccess = true;
                objReturnValue.message = "Product " + (objInsertUpdateProductMstModel.action == 0 ? "Inserted" : "Updated") + " successfully.";
                objReturnValue.retData = "";
            }
            return new JsonResult(objReturnValue);
        }

        [HttpPost]
        public IActionResult DeleteProductMst(DeleteProductModel objDeleteProductModel)
        {
            string errorMsg = "";
            string productName = "";
            int groupId = 0;
            bool isActive = false;
            DataSet ds = new DataSet();
            bool result = InsertUpdateProductMst(2, objDeleteProductModel.productId, productName, groupId, isActive, objDeleteProductModel.userId, ref ds, ref errorMsg);
            ReturnValue objReturnValue = new ReturnValue();

            if (result == false)
            {
                objReturnValue.isSuccess = false;
                objReturnValue.message = errorMsg;
                objReturnValue.retData = "";
            }
            else
            {
                objReturnValue.isSuccess = true;
                objReturnValue.message = "Product deleted successfully.";
                objReturnValue.retData = "";
            }
            return new JsonResult(objReturnValue);
        }
        private bool InsertUpdateProductMst(int action, int productId, string productName, int groupId, bool isActive, int userId, ref DataSet ds, ref string errorMsg)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand sqlComm = new SqlCommand("proc_InsertUpdateProductMst", conn);
                    sqlComm.Parameters.AddWithValue("@action", action);
                    sqlComm.Parameters.AddWithValue("@productId", productId);
                    sqlComm.Parameters.AddWithValue("@productName", productName);
                    sqlComm.Parameters.AddWithValue("@groupId", groupId);
                    sqlComm.Parameters.AddWithValue("@isActive", isActive);
                    sqlComm.Parameters.AddWithValue("@userId", userId);

                    sqlComm.CommandType = CommandType.StoredProcedure;

                    SqlDataAdapter da = new SqlDataAdapter();
                    da.SelectCommand = sqlComm;
                    ds = new DataSet();
                    da.Fill(ds);
                }
            }
            catch (Exception ex)
            {
                errorMsg = ex.Message.ToString();
                return false;
            }
            return true;
        }
        
        
    }
}
