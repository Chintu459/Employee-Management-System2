using Employee_Management_System2.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace Employee_Management_System2.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _Config;

        public HomeController(IConfiguration config)
        {
            _Config = config;
        }   

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Register(UserLogin user)
        {
            string photoPath = null;
            if (user.PhotoFile !=null)
            {
                string folder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/UploadImages");
                if(!Directory.Exists(folder))
                    Directory.CreateDirectory(folder);

                string fileName = Guid.NewGuid().ToString() + "_" + user.PhotoFile.FileName;
                string fullPath=Path.Combine(folder,fileName);

                using (var stream = new FileStream(fullPath, FileMode.Create))
                {
                    user.PhotoFile.CopyTo(stream);
                }

                photoPath = "/UploadImages/" + fileName;
            }

            string connectionString = _Config.GetConnectionString("ABCD");

            SqlConnection con = new SqlConnection(connectionString);
            string query = "insert into Users(Username,Password,Role,FirstName,LastName,Gender,Email,Phone,Photo) values(@Username,@Password,@Role,@FirstName,@LastName,@Gender,@Email,@Phone,@Photo)";
            SqlCommand cmd = new SqlCommand(query,con);
            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@Password", user.Password);
            cmd.Parameters.AddWithValue("@Role", user.Role);
            cmd.Parameters.AddWithValue("@FirstName", user.FirstName);
            cmd.Parameters.AddWithValue("@LastName", user.LastName);
            cmd.Parameters.AddWithValue("@Gender", user.Gender);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Phone", user.PhoneNumber);
            cmd.Parameters.AddWithValue("@Photo", photoPath ?? "");
            con.Open();
            int rows = cmd.ExecuteNonQuery();
            if (rows > 0)
            {
                TempData["Message"] = "Registration Successful";
                return RedirectToAction("Login");
            }
            else
            {
                ViewBag.Message = "Something went wrong";
                return View(user);
            }

        }

        public IActionResult ViewProfile()
        {
            string username = HttpContext.Session.GetString("Username");

            if (string.IsNullOrEmpty(username))
            {
                return RedirectToAction("Login");
            }

            UserLogin user = new UserLogin();

            string connectionString = _Config.GetConnectionString("ABCD");
            using SqlConnection con = new SqlConnection(connectionString);
            string query = "SELECT * FROM Users WHERE Username = @Username";
            using SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Username", username);

            con.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                user.Username = reader["Username"].ToString();
                user.FirstName = reader["FirstName"].ToString();
                user.LastName = reader["LastName"].ToString();
                user.Gender = reader["Gender"].ToString();
                user.Email = reader["Email"].ToString();
                user.PhoneNumber = reader["Phone"].ToString();
                user.Role = reader["Role"].ToString();
                user.Photo = reader["Photo"] != DBNull.Value ? reader["Photo"].ToString() : null;
            }

            return View(user);
        }







        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(UserLogin user)
        {
            string connectionString = _Config.GetConnectionString("ABCD");

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                string query = "SELECT COUNT(*) FROM Users WHERE Username = @Username AND Password = @Password AND Role = @Role";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", user.Username);
                cmd.Parameters.AddWithValue("@Password", user.Password);
                cmd.Parameters.AddWithValue("@Role", user.Role);

                con.Open();
                int count = (int)cmd.ExecuteScalar();

                if (count > 0)
                {
                    HttpContext.Session.SetString("User", user.Username);
                    HttpContext.Session.SetString("Role", user.Role);

                    HttpContext.Session.SetString("Username", user.Username);
                    HttpContext.Session.SetString("UserRole", user.Role);
                    if (user.Role == "Admin")
                    {
                        return RedirectToAction("AdminDashboard");
                    }
                    else if (user.Role == "Employee")
                    {
                        return RedirectToAction("EmployeeDashboard");
                    }
                }
                else
                {
                    ViewBag.ShowModal = true;
                }
            }

            return View(user);
        }

        public IActionResult AdminDashboard()
        {
            ViewBag.Username=HttpContext.Session.GetString("User");
            return View();
        }

        public IActionResult EmployeeDashboard()
        {
            string username = HttpContext.Session.GetString("User");
            ViewBag.Username = username;

            UserLogin user = new UserLogin();

            using (SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD")))
            {
                string query = "SELECT FromDate, ToDate, Reason, LeaveStatus FROM Users WHERE Username = @Username";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    user.FromDate = dr["FromDate"] as DateTime?;
                    user.ToDate = dr["ToDate"] as DateTime?;
                    user.Reason = dr["Reason"].ToString();
                    user.LeaveStatus = dr["LeaveStatus"].ToString();
                }
            }

            return View(user);
        }

      public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }


        [HttpGet]
        public IActionResult ApplyLeave()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ApplyLeave(UserLogin leave)
        {
            string Username = HttpContext.Session.GetString("User");

            SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD"));
            string query = "Update Users set FromDate=@FromDate,ToDate=@ToDate,Reason=@Reason,LeaveStatus='Pending' where Username=@Username";
            SqlCommand cmd=new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@FromDate", leave.FromDate);
            cmd.Parameters.AddWithValue("@ToDate", leave.ToDate);
            cmd.Parameters.AddWithValue("@Reason", leave.Reason);
            cmd.Parameters.AddWithValue("@Username", Username);
            con.Open();
            cmd.ExecuteNonQuery();

            TempData["Message"] = "Leave request sent to Admin.";
            return RedirectToAction("EmployeeDashboard");
        }

      
        public IActionResult LeaveRequest()
        {
            List<UserLogin> requests=new List<UserLogin>();

            SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD"));
            string query = "SELECT Username,FromDate,ToDate,Reason from Users where LeaveStatus='Pending'";
            SqlCommand cmd = new SqlCommand(query,con);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                requests.Add(
                    new UserLogin()
                    {
                        Username = dr["Username"].ToString(),
                        FromDate = dr["FromDate"] as DateTime?,
                        ToDate = dr["ToDate"] as DateTime?,
                        Reason = dr["Reason"].ToString()
                    });
            }

            return View(requests);
        }


        public IActionResult UpdateLeaveStatus(string username, string status)
        {
            using (SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD")))
            {
                string query = "UPDATE Users SET LeaveStatus = @Status WHERE Username = @Username";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Username", username);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            return RedirectToAction("Login");
        }


        public IActionResult ViewEmployees(UserLogin user)
        {

            List<UserLogin> users = new List<UserLogin>();

            SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD"));
            string query = "Select Username,FirstName,LastName,Email,Phone,Gender from Users where Role='Employee'";
            SqlCommand cmd = new SqlCommand(query,con);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();
            
            while (dr.Read())
            {
                users.Add(
                    new UserLogin()
                    {
                        Username = dr["Username"].ToString(),
                        FirstName = dr["FirstName"].ToString(),
                        LastName = dr["LastName"].ToString(),
                        Email = dr["Email"].ToString(),
                        PhoneNumber = dr["Phone"].ToString(),
                        Gender = dr["Gender"].ToString()
                    });
            }
            con.Close();
            return View(users);
        }


        [HttpPost]
        public IActionResult EditEmployee(UserLogin user)
        {
            using (SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD")))
            {
                string query = "UPDATE Users SET FirstName=@FirstName, LastName=@LastName, Email=@Email, Phone=@Phone, Gender=@Gender WHERE Username=@Username";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@FirstName", user.FirstName);
                cmd.Parameters.AddWithValue("@LastName", user.LastName);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@Phone", user.PhoneNumber);
                cmd.Parameters.AddWithValue("@Gender", user.Gender);
                cmd.Parameters.AddWithValue("@Username", user.Username);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("ViewEmployees");
        }


        [HttpPost]
        public IActionResult DeleteEmployee(string username)
        {
            using (SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD")))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM Users WHERE Username=@Username", con);
                cmd.Parameters.AddWithValue("@Username", username);
                con.Open();
                cmd.ExecuteNonQuery();
            }
            return RedirectToAction("ViewEmployees");
        }


        public IActionResult AdminViewEmployees(UserLogin user)
        {

            List<UserLogin> users = new List<UserLogin>();

            SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD"));
            string query = "Select Username,FirstName,LastName,Email,Phone,Gender,CurrentSalary from Users where Role='Employee'";
            SqlCommand cmd = new SqlCommand(query, con);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                users.Add(
                    new UserLogin()
                    {
                        Username = dr["Username"].ToString(),
                        FirstName = dr["FirstName"].ToString(),
                        LastName = dr["LastName"].ToString(),
                        Email = dr["Email"].ToString(),
                        PhoneNumber = dr["Phone"].ToString(),
                        Gender = dr["Gender"].ToString(),
                        CurrentSalary = dr["CurrentSalary"] as decimal?
                    });
            }
            con.Close();
            return View(users);
        }

        [HttpGet]
        public IActionResult AssignTask(string username)
        {
            // Pre-fill the username of the selected employee
            UserLogin model = new UserLogin();
            model.Username = username;
            return View(model); // Shows AssignTask.cshtml view
        }

        [HttpPost]
        public IActionResult AssignTask(UserLogin model)
        {
            using (SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD")))
            {
                string query = "UPDATE Users SET Title = @TaskTitle, Description = @TaskDescription, TaskStatus = 'Assigned' WHERE Username = @Username";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", model.Username);
                cmd.Parameters.AddWithValue("@TaskTitle", model.Title);
                cmd.Parameters.AddWithValue("@TaskDescription", model.Description);

                con.Open();
                int rows = cmd.ExecuteNonQuery();
                con.Close();
            }

            TempData["Message"] = "Task Assigned Successfully!";
            return RedirectToAction("ViewEmployees"); // Go back to employee list
        }


        public IActionResult GetTask(string username)
        {
            UserLogin task = new UserLogin();

            using (SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD")))
            {
                string query = "SELECT Title, Description, TaskStatus FROM Users WHERE Username = @Username";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    task.Username = username;
                    task.Title = dr["Title"]?.ToString();
                    task.Description = dr["Description"]?.ToString();
                    task.TaskStatus = dr["TaskStatus"]?.ToString();
                }
            }

            return View(task); // View: GetTask.cshtml
        }

        [HttpGet]
        public IActionResult UpdateSalary(string username)
        {
            return View(new UserLogin { Username = username });
        }

        [HttpPost]
        public IActionResult UpdateSalary(UserLogin model)
        {
            using (SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD")))
            {
                string query = @"
            UPDATE Users 
            SET PreviousSalary = ISNULL(CurrentSalary, 0), 
                CurrentSalary = @CurrentSalary 
            WHERE Username = @Username";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", model.Username);
                cmd.Parameters.AddWithValue("@CurrentSalary", model.CurrentSalary);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["Message"] = "Salary Updated!";
            return RedirectToAction("ViewEmployeesWithSalary");
        }

        public IActionResult ViewSalary()
        {
            string username = HttpContext.Session.GetString("User");
            List<UserLogin> user = new List<UserLogin>();

            using (SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD")))
            {
                string query = @"SELECT Username, FirstName, LastName, Email, Phone, Gender, 
                                PreviousSalary, CurrentSalary 
                         FROM Users 
                         WHERE Username = @Username";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    user.Add(
                        new UserLogin()
                        {
                            Username = dr["Username"].ToString(),
                            FirstName = dr["FirstName"].ToString(),
                            LastName = dr["LastName"].ToString(),
                            Email = dr["Email"].ToString(),
                            PhoneNumber = dr["Phone"].ToString(),
                            Gender = dr["Gender"].ToString(),
                            PreviousSalary = dr["PreviousSalary"] as decimal?,
                            CurrentSalary = dr["CurrentSalary"] as decimal?
                        });
                }
            }

            return View(user); // View: Views/Home/ViewSalary.cshtml
        }


        public IActionResult ViewEmployeesWithSalary()
        {
            List<UserLogin> employees = new List<UserLogin>();
            using (SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD")))
            {
                string query = "SELECT Username, FirstName, LastName, CurrentSalary FROM Users WHERE Role = 'Employee'";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    employees.Add(new UserLogin
                    {
                        Username = dr["Username"].ToString(),
                        FirstName = dr["FirstName"].ToString(),
                        LastName = dr["LastName"].ToString(),
                        CurrentSalary = dr["CurrentSalary"] as decimal?
                    });
                }
            }
            return View(employees);
        }

        [HttpGet]
        public IActionResult AddPaySlip(string username)
        {
            PaySlips slip = new PaySlips
            {
                Username = username
            };
            return View(slip);
        }

        public IActionResult AddPaySlip(PaySlips slip)
        {
            SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD"));
            string Query = "insert into PaySlips(Username,Month,BasicSalary,HRA,Allowances,Deductions) values(@Username,@Month,@BasicSalary,@HRA,@Allowances,@Deductions)";
            SqlCommand cmd = new SqlCommand(Query,con);
            cmd.Parameters.AddWithValue("@Username", slip.Username);
            cmd.Parameters.AddWithValue("@Month", slip.Month);
            cmd.Parameters.AddWithValue("@BasicSalary", slip.BasicSalary);
            cmd.Parameters.AddWithValue("@HRA", slip.HRA);
            cmd.Parameters.AddWithValue("@Allowances", slip.Allowances);
            cmd.Parameters.AddWithValue("@Deductions", slip.Deductions);

            con.Open();
            cmd.ExecuteNonQuery();

            TempData["Message"] = "PaySlip Created Successfully!";
            return RedirectToAction("Login");
        }

        public IActionResult ViewPaySlip()
        {
            string username = HttpContext.Session.GetString("User");
            List<PaySlips> slip=new List<PaySlips>();
            SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD"));

            string Query = "select FirstName,LastName from Users where Username=@Username";
            SqlCommand cmd1 = new SqlCommand(Query,con);
            cmd1.Parameters.AddWithValue("@Username",username);
            con.Open();
            SqlDataReader dr1=cmd1.ExecuteReader();
            if (dr1.Read())
            {
                ViewBag.EmpUsername = dr1["FirstName"] + "" + dr1["LastName"];
            }
            con.Close();
            

            string query = "Select * from PaySlips where Username=@Username ORDER BY CreatedOn DESC";

            SqlCommand cmd = new SqlCommand(query,con);
            cmd.Parameters.AddWithValue("@Username", username);
            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read()) {

                slip.Add(
                    new PaySlips()
                    {

                        Month = dr["Month"].ToString(),
                        BasicSalary = Convert.ToDecimal(dr["BasicSalary"]),
                        HRA = Convert.ToDecimal(dr["HRA"]),
                        Allowances = Convert.ToDecimal(dr["Allowances"]),
                        Deductions = Convert.ToDecimal(dr["Deductions"]),
                        NetSalary = Convert.ToDecimal(dr["NetSalary"]),
                        CreatedOn = Convert.ToDateTime(dr["CreatedOn"])
                    });
            
            }

            return View(slip);

        }


        public IActionResult AddAttendanceList()
        {
            List<UserLogin> employees = new List<UserLogin>();

            using (SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD")))
            {
                string query = "SELECT Username, FirstName, LastName FROM Users WHERE Role = 'Employee'";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    employees.Add(new UserLogin
                    {
                        Username = dr["Username"].ToString(),
                        FirstName = dr["FirstName"].ToString(),
                        LastName = dr["LastName"].ToString()
                    });
                }
            }

            return View(employees);
        }
        //AddAttendance




        [HttpGet]
        public IActionResult AddAttendance(string username)
        {
            if (string.IsNullOrEmpty(username))
            {
                TempData["Error"] = "Username is missing!";
                return RedirectToAction("AddAttendanceList");
            }

            Attendance att = new Attendance
            {
                Username = username,
                Date = DateTime.Today
            };

            using (SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD")))
            {
                string query = "SELECT FirstName, LastName FROM Users WHERE Username = @Username";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    att.FullName = dr["FirstName"] + " " + dr["LastName"];
                }
            }

            return View(att);
        }


        [HttpPost]
        public IActionResult AddAttendance(Attendance model)
        {
            using (SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD")))
            {
                string query = "INSERT INTO Attendance (Username, Date, Status) VALUES (@Username, @Date, @Status)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", model.Username);
                cmd.Parameters.AddWithValue("@Date", model.Date);
                cmd.Parameters.AddWithValue("@Status", model.Status);
                con.Open();
                cmd.ExecuteNonQuery();
            }

            TempData["Message"] = "Attendance added successfully!";
            return RedirectToAction("AddAttendanceList");
        }


        public IActionResult ViewAttendances()
        {
            string username = HttpContext.Session.GetString("User");
            List<Attendance> list = new List<Attendance>();

            using (SqlConnection con = new SqlConnection(_Config.GetConnectionString("ABCD")))
            {
                string query = @"
            SELECT A.Date, A.Status, U.FirstName, U.LastName
            FROM Attendance A
            JOIN Users U ON A.Username = U.Username
            WHERE A.Username = @Username
            ORDER BY A.Date DESC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", username);
                con.Open();

                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new Attendance
                    {
                        Date = Convert.ToDateTime(dr["Date"]),
                        Status = dr["Status"].ToString(),
                        FullName = dr["FirstName"] + " " + dr["LastName"]
                    });
                }
            }

            return View(list);
        }


        

    }
}
