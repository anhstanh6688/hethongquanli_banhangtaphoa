using System;
using System.Data;
using GroceryStore.DTO;
using GroceryStore.DAL.Helper;
using MySql.Data.MySqlClient;

namespace GroceryStore.DAL.Repositories
{
    public class UserRepository
    {
        public User Login(string username, string passwordHash)
        {
            string query = "SELECT * FROM users WHERE username = @username AND password_hash = @password LIMIT 1";
            MySqlParameter[] parameters = {
                new MySqlParameter("@username", username),
                new MySqlParameter("@password", passwordHash)
            };

            DataTable dt = DbHelper.ExecuteQuery(query, parameters);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new User
                {
                    Id = Convert.ToInt32(row["id"]),
                    Username = row["username"].ToString(),
                    PasswordHash = row["password_hash"].ToString(),
                    FullName = row["full_name"].ToString(),
                    RoleId = Convert.ToInt32(row["role_id"]),
                    IsActive = Convert.ToBoolean(row["is_active"])
                };
            }
            return null;
        }

        public Role GetRoleById(int roleId)
        {
            string query = "SELECT * FROM roles WHERE id = @roleId";
            MySqlParameter[] parameters = {
                new MySqlParameter("@roleId", roleId)
            };

            DataTable dt = DbHelper.ExecuteQuery(query, parameters);
            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Role
                {
                    Id = Convert.ToInt32(row["id"]),
                    RoleName = row["role_name"].ToString(),
                    Description = row["description"].ToString()
                };
            }
            return null;
        }

        public List<Role> GetRoles()
        {
            List<Role> list = new List<Role>();
            string query = "SELECT * FROM roles";
            DataTable dt = DbHelper.ExecuteQuery(query);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Role
                {
                    Id = Convert.ToInt32(row["id"]),
                    RoleName = row["role_name"].ToString(),
                    Description = row["description"].ToString()
                });
            }
            return list;
        }

        public List<User> GetAllUsers()
        {
            List<User> list = new List<User>();
            string query = @"
                SELECT u.*, r.role_name 
                FROM users u 
                LEFT JOIN roles r ON u.role_id = r.id";
            DataTable dt = DbHelper.ExecuteQuery(query);
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new User
                {
                    Id = Convert.ToInt32(row["id"]),
                    Username = row["username"].ToString(),
                    FullName = row["full_name"].ToString(),
                    RoleId = Convert.ToInt32(row["role_id"]),
                    // Store role name in a dynamic way or ignore, but here just use standard map
                    IsActive = Convert.ToBoolean(row["is_active"])
                });
            }
            return list;
        }

        public bool InsertUser(User user)
        {
            string query = @"
                INSERT INTO users (username, password_hash, full_name, role_id, is_active)
                VALUES (@user, @pass, @name, @role, 1)";
            MySqlParameter[] parameters = {
                new MySqlParameter("@user", user.Username),
                new MySqlParameter("@pass", user.PasswordHash),
                new MySqlParameter("@name", user.FullName),
                new MySqlParameter("@role", user.RoleId)
            };
            return DbHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool UpdateUser(User user)
        {
            string query = @"
                UPDATE users SET full_name = @name, role_id = @role
                WHERE id = @id";
            MySqlParameter[] parameters = {
                new MySqlParameter("@id", user.Id),
                new MySqlParameter("@name", user.FullName),
                new MySqlParameter("@role", user.RoleId)
            };
            return DbHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool SetUserStatus(int id, bool isActive)
        {
            string query = "UPDATE users SET is_active = @active WHERE id = @id";
            MySqlParameter[] parameters = {
                new MySqlParameter("@id", id),
                new MySqlParameter("@active", isActive ? 1 : 0)
            };
            return DbHelper.ExecuteNonQuery(query, parameters) > 0;
        }

        public bool ResetPassword(int id, string targetPasswordHash)
        {
            string query = "UPDATE users SET password_hash = @pass WHERE id = @id";
            MySqlParameter[] parameters = {
                new MySqlParameter("@id", id),
                new MySqlParameter("@pass", targetPasswordHash)
            };
            return DbHelper.ExecuteNonQuery(query, parameters) > 0;
        }
    }
}
