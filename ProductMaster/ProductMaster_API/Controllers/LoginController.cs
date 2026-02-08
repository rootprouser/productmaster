using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProductMaster_Model;
using System;
using System.Data;
using System.Data.SqlClient;

namespace ProductMaster_API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        //string connectionString = "Data Source=LAPTOP-E9B0GGE1;Initial Catalog=ProductManagement;User ID=sa;Password=sql@2021;";
        string connectionString = "Server=;Database=;User Id=sa;Password=admin@123;Encrypt=True;TrustServerCertificate=True;Pooling=false;";

        [HttpPost]
        public IActionResult VerifyLogin(LoginModel objLoginModel)
        {
            string errorMsg = "";
            DataSet ds = new DataSet();
            bool result = getVerifyLogin(objLoginModel.emailId, objLoginModel.password, ref ds, ref errorMsg);
            ReturnValue objReturnValue = new ReturnValue();

            if (result == false)
            {
                objReturnValue.isSuccess = false;
                objReturnValue.message = errorMsg;
                objReturnValue.retData = "";
            }
            else
            {
                if (ds.Tables.Count == 0)
                {
                    objReturnValue.isSuccess = false;
                    objReturnValue.message = "Wrong email id or password";
                    objReturnValue.retData = "";
                }
                else if (ds.Tables[0].Rows.Count == 0)
                {
                    objReturnValue.isSuccess = false;
                    objReturnValue.message = "Wrong email id or password";
                    objReturnValue.retData = "";
                }
                else
                {
                    objReturnValue.isSuccess = true;
                    objReturnValue.message = GetToken(ds.Tables[0].Rows[0]["userId"].ToString());
                    objReturnValue.retData = "";
                }
                    
            }
            return new JsonResult(objReturnValue);
        }
        private bool getVerifyLogin(string emailId, string password, ref DataSet ds, ref string errorMsg)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand sqlComm = new SqlCommand("proc_getUserLoginDetails", conn); 
                    sqlComm.Parameters.AddWithValue("@emailId", emailId);
                    sqlComm.Parameters.AddWithValue("@password", password);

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
        
        public string GetToken(string userId)
        {
            return JwtTokenGenerator.GenerateToken(userId);
        }

        [HttpPost]
        public IActionResult UserRegistration(RegistrationModel objRegistrationModel)
        {
            string errorMsg = "";
            DataSet ds = new DataSet();
            bool result = InsertUserRegistrationData(objRegistrationModel.fullName, objRegistrationModel.emailId, objRegistrationModel.password, ref ds, ref errorMsg);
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
                objReturnValue.message = "user registered successfully.";
                objReturnValue.retData = "";
            }
            return new JsonResult(objReturnValue);
        }
        private bool InsertUserRegistrationData(string fullName, string emailId, string password, ref DataSet ds, ref string errorMsg)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand sqlComm = new SqlCommand("proc_UserRegistration", conn);
                    sqlComm.Parameters.AddWithValue("@fullName", fullName);
                    sqlComm.Parameters.AddWithValue("@emailId", emailId);
                    sqlComm.Parameters.AddWithValue("@password", password);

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
