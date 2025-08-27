using DemoCRUD_Practice.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace DemoCRUD_Practice.Controllers
{
    public class StateController : Controller
    {
        private IConfiguration configuration;

        #region Configuration
        public StateController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        #endregion

        #region GetData
        public DataTable getData(String SP, int? id = 0)
        {
            SqlConnection conn = new SqlConnection(configuration.GetConnectionString("myConnection"));
            conn.Open();

            SqlCommand cmd = conn.CreateCommand();
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandText = SP;
            if (id != null && id != 0)
            {
                cmd.Parameters.AddWithValue("StateID", id);
            }

            SqlDataReader reader = cmd.ExecuteReader();
            DataTable dt = new DataTable();

            dt.Load(reader);

            return dt;
        }
        #endregion

        #region StateList
        public IActionResult StateList()
        {
            DataTable list = getData("PR_LOC_State_SelectAll");

            List<StateModel> State = new List<StateModel>();

            foreach (DataRow row in list.Rows)
            {
                StateModel cm = new StateModel();
                cm.StateID = Convert.ToInt32(row["StateID"]);
                cm.CountryID = Convert.ToInt32(row["CountryID"]);
                cm.StateName = row["StateName"].ToString();
                cm.StateCode = row["StateCode"].ToString();
                State.Add(cm);
            }

            return View(State);
        }
        #endregion

        #region Delete
        public ActionResult Delete(int ID)
        {
            try
            {
                SqlConnection conn = new SqlConnection(configuration.GetConnectionString("myConnection"));
                conn.Open();

                SqlCommand cmd = conn.CreateCommand();
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = "PR_LOC_State_Delete";
                cmd.Parameters.AddWithValue("StateID", ID);

                int reflected = cmd.ExecuteNonQuery();
            }
            catch (Exception e)
            {
                TempData["Message"] = e.Message;
                Console.WriteLine(e);
            }

            return RedirectToAction("StateList");
        }
        #endregion

        #region AddEdit
        public ActionResult AddEdit(int? ID = 0)
        {
            DataTable dt2 = getData("PR_LOC_Country_SelectAll");

            List<CountryDropDownModel> CDD = new List<CountryDropDownModel>();

            foreach (DataRow row in dt2.Rows)
            {
                CountryDropDownModel cdd = new CountryDropDownModel();
                cdd.CountryID = Convert.ToInt32(row["CountryID"]);
                cdd.CountryName = row["CountryName"].ToString();
                CDD.Add(cdd);
            }

            ViewBag.CountryList = CDD;

            if (ID != null && ID != 0)
            {
                DataTable dt = getData("PR_LOC_State_SelectByPK", ID);

                StateModel cm = new StateModel();

                foreach (DataRow row in dt.Rows)
                {
                    cm.StateID = Convert.ToInt32(row["StateID"]);
                    cm.CountryID = Convert.ToInt32(row["CountryID"]);
                    cm.StateName = row["StateName"].ToString();
                    cm.StateCode = row["StateCode"].ToString();
                }

                return View(cm);
            }

            return View(new StateModel());
        }
        #endregion

        #region StateSave
        public ActionResult StateSave(StateModel state)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    SqlConnection conn = new SqlConnection(configuration.GetConnectionString("myConnection"));
                    conn.Open();

                    SqlCommand cmd = conn.CreateCommand();
                    cmd.CommandType = CommandType.StoredProcedure;

                    if (state.StateID > 0)
                    {
                        cmd.CommandText = "PR_LOC_State_Update";
                        cmd.Parameters.AddWithValue("StateID", state.StateID);
                    }
                    else
                    {
                        cmd.CommandText = "PR_LOC_State_Insert";
                    }
                    cmd.Parameters.AddWithValue("CountryID", state.CountryID);
                    cmd.Parameters.AddWithValue("StateName", state.StateName);
                    cmd.Parameters.AddWithValue("StateCode", state.StateCode);

                    int reflected = cmd.ExecuteNonQuery();

                    if (reflected > 0)
                    {
                        TempData["Message"] = "State Add Successfully.";
                    }

                    return RedirectToAction("StateList");
                }
            }
            catch (Exception e)
            {
                TempData["Message"] = e.Message;
            }
            return View("AddEdit", state);
        }
        #endregion
    }
}
