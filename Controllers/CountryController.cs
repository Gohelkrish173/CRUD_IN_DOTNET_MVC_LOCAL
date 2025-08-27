using DemoCRUD_Practice.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DemoCRUD_Practice.Controllers
{
    public class CountryController : Controller
    {
        private IConfiguration configuration;

        #region Configuration
        public CountryController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        #endregion

        #region GetData
        public DataTable getData(String SP,int? id = 0)
        {
            SqlConnection conn = new SqlConnection(configuration.GetConnectionString("myConnection"));
            conn.Open();

            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = SP;
            if(id != null && id != 0)
            {
                cmd.Parameters.AddWithValue("CountryID", id);
            }

            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dt = new DataTable();

            dt.Load(reader);

            return dt;
        }
        #endregion

        #region CountryList
        [HttpGet]
        public IActionResult CountryList()
        {

            DataTable list = getData("PR_LOC_Country_SelectAll");

            List<CountryModel> country = new List<CountryModel>();

            foreach (DataRow row in list.Rows) {
                CountryModel cm = new CountryModel();
                cm.CountryID = Convert.ToInt32(row["CountryID"]);
                cm.CountryName = row["CountryName"].ToString();
                cm.CountryCode = row["CountryCode"].ToString();
                country.Add(cm);
            }

            return View(country);
        }
        #endregion

        #region Delete
        //[HttpDelete]
        public ActionResult Delete(int ID) {
            try
            {
                SqlConnection conn = new SqlConnection(configuration.GetConnectionString("myConnection"));
                conn.Open();

                SqlCommand cmd = conn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "PR_LOC_Country_Delete";
                cmd.Parameters.AddWithValue("CountryID", ID);

                int reflected = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                TempData["Message"] = e.Message;
                Console.WriteLine(e);
            }

            return RedirectToAction("CountryList");

        }
        #endregion

        #region AddEdit
        public ActionResult AddEdit(int? ID = 0)
        {
            if(ID != null && ID != 0)
            {
                DataTable dt = getData("PR_LOC_Country_SelectByPK", ID);

                CountryModel cm = new CountryModel();

                foreach (DataRow row in dt.Rows) {
                    cm.CountryID = Convert.ToInt32(row["CountryID"]);
                    cm.CountryName = row["CountryName"].ToString();
                    cm.CountryCode = row["CountryCode"].ToString();
                }

                return View(cm);
            }

            return View(new CountryModel());
        }
        #endregion

        #region CountrySave
        public ActionResult CountrySave(CountryModel country)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    SqlConnection conn = new SqlConnection(configuration.GetConnectionString("myConnection"));
                    conn.Open();

                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.StoredProcedure;
                    
                    if(country.CountryID > 0)
                    {
                        cmd.CommandText = "PR_LOC_Country_Update";
                        cmd.Parameters.AddWithValue("CountryID", country.CountryID);
                    }
                    else
                    {
                        cmd.CommandText = "PR_LOC_Country_Insert";
                    }

                    cmd.Parameters.AddWithValue("CountryName", country.CountryName);
                    cmd.Parameters.AddWithValue("CountryCode", country.CountryCode);

                    int reflected = cmd.ExecuteNonQuery();

                    if (reflected > 0)
                    {
                        TempData["Message"] = "Country Add Successfully.";
                    }

                    return RedirectToAction("CountryList");
                }
            }
            catch (Exception e)
            {
                TempData["Message"] = e.Message;
            }
            return View("AddEdit", country);
        }
        #endregion
    }
}
