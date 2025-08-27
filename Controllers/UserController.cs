using DemoCRUD_Practice.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;

namespace DemoCRUD_Practice.Controllers
{
    public class UserController : Controller
    {
        private IConfiguration configuration;

        #region Configuration
        public UserController(IConfiguration configuration)
        {
            this.configuration = configuration;
        }
        #endregion

        #region GetData
        public DataTable getData(String SP,int? ID = 0)
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("myConnection1")))
            {
                conn.Open();
                using (SqlCommand cmd = conn.CreateCommand())
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandText = SP;
                    if (ID != null && ID > 0)
                    {
                        cmd.Parameters.AddWithValue("UserID", ID);
                    }

                    SqlDataReader reader = cmd.ExecuteReader();
                    dt.Load(reader);
                }
            }
            return dt;
        }
        #endregion

        #region UserList
        public IActionResult UserList()
        {
            DataTable list = getData("PR_User_SelectAll");

            List<UserModel> ulist = new List<UserModel>();

            foreach (DataRow dr in list.Rows) { 
                UserModel umodel = new UserModel();
                umodel.UserID = Convert.ToInt32(dr["UserID"]);
                umodel.UserName = dr["UserName"].ToString();
                umodel.MobileNo = dr["MobileNo"].ToString();
                umodel.Gender = dr["Gender"].ToString();
                var selectedHobbies = dr["Hobbies"].ToString().Split(" ").Select(h => h.Trim()).ToList();
                umodel.Hobbies = new List<HobbyOption>
                    {
                        new HobbyOption{Name = "Music" , IsSelected =selectedHobbies.Contains("Music")},
                        new HobbyOption{Name = "Cricket" , IsSelected =selectedHobbies.Contains("Cricket")},
                        new HobbyOption{Name = "Football" , IsSelected =selectedHobbies.Contains("Football")},
                        new HobbyOption{Name = "Gym" , IsSelected =selectedHobbies.Contains("Gym")}
                    };
                umodel.BirthDate = Convert.ToDateTime(dr["BirthDate"]);
                umodel.CustomerID = Convert.ToInt32(dr["CustomerID"]);
                umodel.CustomerName = dr["CustomerName"].ToString();
                ulist.Add(umodel);
            }
            return View(ulist);
        }
        #endregion

        #region AddEdit
        public ActionResult AddEdit(int? ID = 0)
        {
            DataTable t1 = getData("PR_Customer_SelectAll");

            List<CustomerDropDown> clist = new List<CustomerDropDown>();
            foreach(DataRow t in t1.Rows)
            {
                CustomerDropDown c = new CustomerDropDown();
                c.CustomerID = Convert.ToInt32(t["CustomerID"]);
                c.Name = t["Name"].ToString();
                clist.Add(c);
            }

            if(ID != null && ID > 0)
            {
                DataTable dt = getData("PR_User_Select_By_ID", ID);

                UserModel userModel = new UserModel();

                foreach (DataRow dr in dt.Rows) {
                    userModel.UserID = Convert.ToInt32(dr["UserID"]);
                    userModel.UserName = dr["Name"].ToString();
                    userModel.MobileNo = dr["MobileNo"].ToString();
                    userModel.Gender = dr["Gender"].ToString();
                    var selectedHobbies = dr["Hobbies"].ToString().Split(" ").Select(h => h.Trim()).ToList();

                    userModel.Hobbies = new List<HobbyOption>
                    {
                        new HobbyOption{Name = "Music" , IsSelected =selectedHobbies.Contains("Music")},
                        new HobbyOption{Name = "Cricket" , IsSelected =selectedHobbies.Contains("Cricket")},
                        new HobbyOption{Name = "Football" , IsSelected =selectedHobbies.Contains("Football")},
                        new HobbyOption{Name = "Gym" , IsSelected =selectedHobbies.Contains("Gym")}
                    };
                    userModel.BirthDate = Convert.ToDateTime(dr["BirthDate"]);
                    userModel.CustomerID = Convert.ToInt32(dr["CustomerID"]);
                }

                return View(userModel);
            }

            ViewBag.CustomerList = clist;
            return View(new UserModel());
        }
        #endregion

        #region UserSave
        public ActionResult UserSave(UserModel umodel)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    using (SqlConnection conn = new SqlConnection(configuration.GetConnectionString("myConnection1")))
                    {
                        conn.Open();
                        using (SqlCommand cmd = conn.CreateCommand())
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            if (umodel.UserID != null && umodel.UserID > 0)
                            {
                                cmd.CommandText = "PR_User_Update";
                                cmd.Parameters.AddWithValue("UserID", umodel.UserID);
                            }
                            else
                            {
                                cmd.CommandText = "PR_User_Insert";
                            }

                            cmd.Parameters.AddWithValue("Name", umodel.UserName);
                            cmd.Parameters.AddWithValue("MobileNo", umodel.MobileNo);
                            cmd.Parameters.AddWithValue("Gender", umodel.Gender);
                            cmd.Parameters.AddWithValue("CustomerID", umodel.CustomerID);
                            cmd.Parameters.AddWithValue("BirthDate", umodel.BirthDate);
                            cmd.Parameters.AddWithValue("Hobbies",
                                string.Join(",", umodel.Hobbies.Where(h => h.IsSelected).Select(h => h.Name)));

                            int reflected = cmd.ExecuteNonQuery();

                            if (reflected > 0)
                            {
                                TempData["Message"] = "Add OR Edit Successfull";
                            }

                            return RedirectToAction("UserList");
                        }
                    }
                }
                return View("AddEdit", umodel);
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
            }
            return View("AddEdit", umodel);
        }
        #endregion
    }
}
