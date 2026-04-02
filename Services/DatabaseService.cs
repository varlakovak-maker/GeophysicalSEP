using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.IO;
using GeophysicalSEP.Models;

namespace GeophysicalSEP.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService()
        {
            // Способ 1: Прямое указание строки подключения (самый надежный)
            _connectionString = @"Server=DBSRV\ag2025;Database=VarlakovAK 2307e1 lab26.3;Integrated Security=True;";

            // Способ 2: Чтение из App.config (раскомментируйте если работает)
            // try
            // {
            //     _connectionString = ConfigurationManager.ConnectionStrings["GeophysicalDB"].ConnectionString;
            // }
            // catch
            // {
            //     // Если не работает - используем прямую строку
            //     _connectionString = @"Server=DBSRV\ag2025;Database=VarlakovAK 2307e1 lab26.3;Integrated Security=True;";
            // }
        }

        public bool TestConnection()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Ошибка подключения: " + ex.Message);
                return false;
            }
        }

        // ПРОЕКТЫ
        public List<Project> GetProjects()
        {
            List<Project> projects = new List<Project>();

            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT project_id, contract_id, name, location, manager, start_date, end_date 
                        FROM Projects 
                        ORDER BY start_date DESC";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Project p = new Project();
                            p.ProjectId = reader.GetInt32(0);
                            p.ContractId = reader.GetInt32(1);
                            p.Name = reader.GetString(2);
                            p.Location = reader.IsDBNull(3) ? "" : reader.GetString(3);
                            p.Manager = reader.IsDBNull(4) ? "" : reader.GetString(4);
                            p.StartDate = reader.IsDBNull(5) ? (DateTime?)null : reader.GetDateTime(5);
                            p.EndDate = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6);
                            projects.Add(p);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("GetProjects ошибка: " + ex.Message);
            }

            return projects;
        }

        public void DeleteProject(int projectId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Projects WHERE project_id = @projectId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@projectId", projectId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ПЛОЩАДИ
        public List<Area> GetAreas(int projectId)
        {
            List<Area> areas = new List<Area>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT area_id, project_id, name, description 
                    FROM Areas 
                    WHERE project_id = @projectId 
                    ORDER BY name";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@projectId", projectId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Area a = new Area();
                            a.AreaId = reader.GetInt32(0);
                            a.ProjectId = reader.GetInt32(1);
                            a.Name = reader.GetString(2);
                            a.Description = reader.IsDBNull(3) ? "" : reader.GetString(3);
                            areas.Add(a);
                        }
                    }
                }
            }
            return areas;
        }

        // ПРОФИЛИ
        public List<Profile> GetProfiles(int areaId)
        {
            List<Profile> profiles = new List<Profile>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT profile_id, area_id, profile_name, profile_type 
                    FROM Profiles 
                    WHERE area_id = @areaId 
                    ORDER BY profile_name";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@areaId", areaId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Profile p = new Profile();
                            p.ProfileId = reader.GetInt32(0);
                            p.AreaId = reader.GetInt32(1);
                            p.ProfileName = reader.GetString(2);
                            p.ProfileType = reader.IsDBNull(3) ? "профиль" : reader.GetString(3);
                            profiles.Add(p);
                        }
                    }
                }
            }
            return profiles;
        }

        // ПИКЕТЫ
        public List<Picket> GetPickets(int profileId)
        {
            List<Picket> pickets = new List<Picket>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT picket_id, profile_id, picket_number, x, y, z 
                    FROM Pickets 
                    WHERE profile_id = @profileId 
                    ORDER BY distance_from_start";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@profileId", profileId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Picket p = new Picket();
                            p.PicketId = reader.GetInt32(0);
                            p.ProfileId = reader.GetInt32(1);
                            p.PicketNumber = reader.GetString(2);
                            p.X = reader.GetDecimal(3);
                            p.Y = reader.GetDecimal(4);
                            p.Z = reader.IsDBNull(5) ? (decimal?)null : reader.GetDecimal(5);
                            pickets.Add(p);
                        }
                    }
                }
            }
            return pickets;
        }

        // ИЗМЕРЕНИЯ
        public List<Measurement> GetMeasurements(int picketId)
        {
            List<Measurement> measurements = new List<Measurement>();

            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT m.measurement_id, m.picket_id, m.employee_id, m.setup_type,
                           m.ab_distance, m.mn_distance, m.current_i, m.voltage_delta_u,
                           m.resistance_ro_k, m.measurement_time, m.notes,
                           e.full_name as employee_name
                    FROM Measurements m
                    LEFT JOIN Employees e ON m.employee_id = e.employee_id
                    WHERE m.picket_id = @picketId 
                    ORDER BY m.measurement_time DESC";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@picketId", picketId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Measurement m = new Measurement();
                            m.MeasurementId = reader.GetInt32(0);
                            m.PicketId = reader.GetInt32(1);
                            m.EmployeeId = reader.GetInt32(2);
                            m.SetupType = reader.IsDBNull(3) ? "" : reader.GetString(3);
                            m.AbDistance = reader.IsDBNull(4) ? (decimal?)null : reader.GetDecimal(4);
                            m.MnDistance = reader.IsDBNull(5) ? (decimal?)null : reader.GetDecimal(5);
                            m.CurrentI = reader.IsDBNull(6) ? (decimal?)null : reader.GetDecimal(6);
                            m.VoltageDeltaU = reader.IsDBNull(7) ? (decimal?)null : reader.GetDecimal(7);
                            m.ResistanceRoK = reader.IsDBNull(8) ? (decimal?)null : reader.GetDecimal(8);
                            m.MeasurementTime = reader.GetDateTime(9);
                            m.Notes = reader.IsDBNull(10) ? "" : reader.GetString(10);
                            m.EmployeeName = reader.IsDBNull(11) ? "" : reader.GetString(11);
                            measurements.Add(m);
                        }
                    }
                }
            }
            return measurements;
        }

        public void DeleteMeasurement(int measurementId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Measurements WHERE measurement_id = @measurementId";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@measurementId", measurementId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // ПОЛЬЗОВАТЕЛИ
        public User GetUser(string username, string passwordHash)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"
                    SELECT u.user_id, u.employee_id, u.username, u.role, u.is_active,
                           e.full_name
                    FROM Users u
                    LEFT JOIN Employees e ON u.employee_id = e.employee_id
                    WHERE u.username = @username AND u.password_hash = @passwordHash AND u.is_active = 1";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@username", username);
                    cmd.Parameters.AddWithValue("@passwordHash", passwordHash);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            User u = new User();
                            u.UserId = reader.GetInt32(0);
                            u.EmployeeId = reader.GetInt32(1);
                            u.Username = reader.GetString(2);
                            u.Role = reader.GetString(3);
                            u.IsActive = reader.GetBoolean(4);
                            u.EmployeeName = reader.IsDBNull(5) ? "" : reader.GetString(5);
                            return u;
                        }
                    }
                }
            }
            return null;
        }
    }
}