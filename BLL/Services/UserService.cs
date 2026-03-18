using System;
using System.Collections.Generic;
using GroceryStore.DAL.Repositories;
using GroceryStore.DTO;
using System.Security.Cryptography;
using System.Text;

namespace GroceryStore.BLL.Services
{
    public class UserService
    {
        private UserRepository _repo;

        public UserService()
        {
            _repo = new UserRepository();
        }

        public List<User> GetAllUsers()
        {
            return _repo.GetAllUsers();
        }

        public List<Role> GetRoles()
        {
            return _repo.GetRoles();
        }

        public bool AddUser(User user, string plainTextPassword)
        {
            if (string.IsNullOrWhiteSpace(user.Username)) throw new Exception("Tên đăng nhập không đựơc để trống.");
            if (string.IsNullOrWhiteSpace(plainTextPassword)) throw new Exception("Mật khẩu không được để trống.");
            if (string.IsNullOrWhiteSpace(user.FullName)) throw new Exception("Họ tên không được để trống.");
            
            user.PasswordHash = HashPassword(plainTextPassword);
            return _repo.InsertUser(user);
        }

        public bool UpdateUser(User user)
        {
            if (user.Id <= 0) throw new Exception("User ID không hợp lệ.");
            if (string.IsNullOrWhiteSpace(user.FullName)) throw new Exception("Họ tên không được để trống.");
            return _repo.UpdateUser(user);
        }

        public bool SetUserStatus(int id, bool isActive)
        {
            if (id == 1 && !isActive) throw new Exception("Không thể vô hiệu hóa tài khoản admin hệ thống (ID = 1).");
            return _repo.SetUserStatus(id, isActive);
        }

        public bool ResetPassword(int id, string newPassword)
        {
            if (string.IsNullOrWhiteSpace(newPassword)) throw new Exception("Mật khẩu không được để trống.");
            return _repo.ResetPassword(id, HashPassword(newPassword));
        }

        private string HashPassword(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("X2"));
                }
                return sb.ToString().ToLower();
            }
        }
    }
}
