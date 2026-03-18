using GroceryStore.DTO;
using GroceryStore.DAL.Repositories;
using System;
using System.Security.Cryptography;
using System.Text;

namespace GroceryStore.BLL.Services
{
    public class AuthService
    {
        private UserRepository _userRepository;

        // Current logged in user details
        public static User CurrentUser { get; private set; }
        public static Role CurrentRole { get; private set; }

        public AuthService()
        {
            _userRepository = new UserRepository();
        }

        public string HashPasswordMD5(string password)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(password);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    sb.Append(hashBytes[i].ToString("x2"));
                }
                return sb.ToString();
            }
        }

        public bool Login(string username, string password)
        {
            // The prompt says "Mật khẩu lưu dạng hash" and the seed uses e10adc3949ba59abbe56e057f20f883e for '123456'.
            string hash = HashPasswordMD5(password);
            
            User user = _userRepository.Login(username, hash);
            if (user != null && user.IsActive)
            {
                CurrentUser = user;
                CurrentRole = _userRepository.GetRoleById(user.RoleId);
                return true;
            }
            return false;
        }

        public void Logout()
        {
            CurrentUser = null;
            CurrentRole = null;
        }
    }
}
