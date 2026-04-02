using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using GeophysicalSEP.Models;

namespace GeophysicalSEP.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString;

        public DatabaseService()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["GeophysicalDB"].ConnectionString;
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
            catch
            {
                return false;
            }
        }

        // ПРОЕКТЫ
        public List<Project> GetProjects()
        {
            List<Project> projects = new List<Project>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT project_id, contract_id, name, location, manager, start_date, end_date FROM Projects ORDER BY start_date DESC";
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
            return projects;
        }

        public Project GetProject(int projectId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT project_id, contract_id, name, location, manager, start_date, end_date FROM Projects WHERE project_id = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", projectId);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Project p = new Project();
                            p.ProjectId = reader.GetInt32(0);
                            p.ContractId = reader.GetInt32(1);
                            p.Name = reader.GetString(2);
                            p.Location = reader.IsDBNull(3) ? "" : reader.GetString(3);
                            p.Manager = reader.IsDBNull(4) ? "" : reader.GetString(4);
                            p.StartDate = reader.IsDBNull(5) ? (DateTime?)null : reader.GetDateTime(5);
                            p.EndDate = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6);
                            return p;
                        }
                    }
                }
            }
            return null;
        }

        public int AddProject(Project project)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Projects (contract_id, name, location, manager, start_date, end_date) 
                                 VALUES (@contractId, @name, @location, @manager, @startDate, @endDate);
                                 SELECT SCOPE_IDENTITY();";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@contractId", project.ContractId);
                    cmd.Parameters.AddWithValue("@name", project.Name);
                    cmd.Parameters.AddWithValue("@location", (object)project.Location ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@manager", (object)project.Manager ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@startDate", (object)project.StartDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@endDate", (object)project.EndDate ?? DBNull.Value);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void UpdateProject(Project project)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"UPDATE Projects SET contract_id=@contractId, name=@name, location=@location, 
                                 manager=@manager, start_date=@startDate, end_date=@endDate WHERE project_id=@id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", project.ProjectId);
                    cmd.Parameters.AddWithValue("@contractId", project.ContractId);
                    cmd.Parameters.AddWithValue("@name", project.Name);
                    cmd.Parameters.AddWithValue("@location", (object)project.Location ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@manager", (object)project.Manager ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@startDate", (object)project.StartDate ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@endDate", (object)project.EndDate ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteProject(int projectId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Projects WHERE project_id = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", projectId);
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
                string query = "SELECT area_id, project_id, name, description FROM Areas WHERE project_id = @projectId ORDER BY name";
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
                string query = "SELECT profile_id, area_id, profile_name, profile_type FROM Profiles WHERE area_id = @areaId ORDER BY profile_name";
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
                string query = "SELECT picket_id, profile_id, picket_number, x, y, z, distance_from_start FROM Pickets WHERE profile_id = @profileId ORDER BY distance_from_start";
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
                            p.DistanceFromStart = reader.IsDBNull(6) ? (decimal?)null : reader.GetDecimal(6);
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
                string query = @"SELECT m.measurement_id, m.picket_id, m.employee_id, m.setup_type,
                                   m.ab_distance, m.mn_distance, m.current_i, m.voltage_delta_u,
                                   m.resistance_ro_k, m.measurement_time, m.notes, e.full_name as employee_name
                                 FROM Measurements m
                                 LEFT JOIN Employees e ON m.employee_id = e.employee_id
                                 WHERE m.picket_id = @picketId ORDER BY m.measurement_time DESC";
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

        public int AddMeasurement(Measurement measurement)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"INSERT INTO Measurements (picket_id, employee_id, generator_id, meter_id, setup_type,
                                   ab_distance, mn_distance, coefficient_k, current_i, voltage_delta_u, measurement_time, notes)
                                 VALUES (@picketId, @employeeId, @generatorId, @meterId, @setupType,
                                   @abDistance, @mnDistance, @coefficientK, @currentI, @voltageDeltaU, @measurementTime, @notes);
                                 SELECT SCOPE_IDENTITY();";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@picketId", measurement.PicketId);
                    cmd.Parameters.AddWithValue("@employeeId", measurement.EmployeeId);
                    cmd.Parameters.AddWithValue("@generatorId", (object)measurement.GeneratorId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@meterId", (object)measurement.MeterId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@setupType", (object)measurement.SetupType ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@abDistance", (object)measurement.AbDistance ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@mnDistance", (object)measurement.MnDistance ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@coefficientK", (object)measurement.CoefficientK ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@currentI", (object)measurement.CurrentI ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@voltageDeltaU", (object)measurement.VoltageDeltaU ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@measurementTime", measurement.MeasurementTime);
                    cmd.Parameters.AddWithValue("@notes", (object)measurement.Notes ?? DBNull.Value);
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        public void UpdateMeasurement(Measurement measurement)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"UPDATE Measurements SET employee_id=@employeeId, generator_id=@generatorId, meter_id=@meterId,
                                   setup_type=@setupType, ab_distance=@abDistance, mn_distance=@mnDistance,
                                   coefficient_k=@coefficientK, current_i=@currentI, voltage_delta_u=@voltageDeltaU,
                                   measurement_time=@measurementTime, notes=@notes WHERE measurement_id=@id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", measurement.MeasurementId);
                    cmd.Parameters.AddWithValue("@employeeId", measurement.EmployeeId);
                    cmd.Parameters.AddWithValue("@generatorId", (object)measurement.GeneratorId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@meterId", (object)measurement.MeterId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@setupType", (object)measurement.SetupType ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@abDistance", (object)measurement.AbDistance ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@mnDistance", (object)measurement.MnDistance ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@coefficientK", (object)measurement.CoefficientK ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@currentI", (object)measurement.CurrentI ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@voltageDeltaU", (object)measurement.VoltageDeltaU ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@measurementTime", measurement.MeasurementTime);
                    cmd.Parameters.AddWithValue("@notes", (object)measurement.Notes ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void DeleteMeasurement(int measurementId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Measurements WHERE measurement_id = @id";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", measurementId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        // СПРАВОЧНИКИ
        public List<Employee> GetEmployees()
        {
            List<Employee> employees = new List<Employee>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT employee_id, full_name, position, phone, email FROM Employees ORDER BY full_name";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Employee e = new Employee();
                        e.EmployeeId = reader.GetInt32(0);
                        e.FullName = reader.GetString(1);
                        e.Position = reader.IsDBNull(2) ? "" : reader.GetString(2);
                        e.Phone = reader.IsDBNull(3) ? "" : reader.GetString(3);
                        e.Email = reader.IsDBNull(4) ? "" : reader.GetString(4);
                        employees.Add(e);
                    }
                }
            }
            return employees;
        }

        public List<Equipment> GetEquipmentByType(string typeName)
        {
            List<Equipment> equipment = new List<Equipment>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT e.equipment_id, e.equipment_type_id, e.model, e.serial_number, e.manufacturer, et.type_name
                                 FROM Equipment e JOIN Equipment_Types et ON e.equipment_type_id = et.type_id
                                 WHERE et.type_name = @typeName ORDER BY e.model";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@typeName", typeName);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Equipment eq = new Equipment();
                            eq.EquipmentId = reader.GetInt32(0);
                            eq.EquipmentTypeId = reader.GetInt32(1);
                            eq.Model = reader.IsDBNull(2) ? "" : reader.GetString(2);
                            eq.SerialNumber = reader.IsDBNull(3) ? "" : reader.GetString(3);
                            eq.Manufacturer = reader.IsDBNull(4) ? "" : reader.GetString(4);
                            eq.TypeName = reader.IsDBNull(5) ? "" : reader.GetString(5);
                            equipment.Add(eq);
                        }
                    }
                }
            }
            return equipment;
        }

        public List<Contract> GetContracts()
        {
            List<Contract> contracts = new List<Contract>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT c.contract_id, c.customer_id, c.contract_number, c.contract_date, c.contract_name, cust.name
                                 FROM Contracts c JOIN Customers cust ON c.customer_id = cust.customer_id ORDER BY c.contract_date DESC";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Contract c = new Contract();
                        c.ContractId = reader.GetInt32(0);
                        c.CustomerId = reader.GetInt32(1);
                        c.ContractNumber = reader.GetString(2);
                        c.ContractDate = reader.GetDateTime(3);
                        c.ContractName = reader.IsDBNull(4) ? "" : reader.GetString(4);
                        c.CustomerName = reader.IsDBNull(5) ? "" : reader.GetString(5);
                        contracts.Add(c);
                    }
                }
            }
            return contracts;
        }

        public List<Customer> GetCustomers()
        {
            List<Customer> customers = new List<Customer>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = "SELECT customer_id, name, contact_person, phone, email FROM Customers ORDER BY name";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Customer c = new Customer();
                        c.CustomerId = reader.GetInt32(0);
                        c.Name = reader.GetString(1);
                        c.ContactPerson = reader.IsDBNull(2) ? "" : reader.GetString(2);
                        c.Phone = reader.IsDBNull(3) ? "" : reader.GetString(3);
                        c.Email = reader.IsDBNull(4) ? "" : reader.GetString(4);
                        customers.Add(c);
                    }
                }
            }
            return customers;
        }

        // ПОЛЬЗОВАТЕЛИ
        public User GetUser(string username, string passwordHash)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string query = @"SELECT u.user_id, u.employee_id, u.username, u.role, u.is_active, e.full_name
                                 FROM Users u LEFT JOIN Employees e ON u.employee_id = e.employee_id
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