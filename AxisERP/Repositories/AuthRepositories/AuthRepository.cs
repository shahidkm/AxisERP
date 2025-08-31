using AxisERP.Data;
using AxisERP.Models;
using Microsoft.EntityFrameworkCore;

namespace AxisERP.Repositories.AuthRepositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;

        public AuthRepository(AppDbContext appDbContext)
        {
            _context = appDbContext;
        }

        public async Task<string> UserRegister(User user)
        {
            try
            {
                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();
                return "User registered successfully";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public async Task<bool> VerifyEmail(string email)
        {
            try
            {
                return await _context.Users.AnyAsync(u => u.Email == email);
            }
            catch
            {
                return true;
            }
        }

        public async Task<User> VerifyUser(string email)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<int> ForgetPasswordOtp(string otp, string email)
        {
            

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email);
            Console.WriteLine(user);
            if (user == null)
                return 0;

            user.ForgetPasswordOtp = otp;
            user.ForgetPasswordOtpCreatedDate = DateTime.UtcNow.AddMinutes(5);

            await _context.SaveChangesAsync();
            return 1;
        }

        public async Task<bool> VerifyForgetPasswordOtp(string otp, Guid userId)
        {
            bool verified=await _context.Users.AnyAsync(u=>u.UserId == userId && u.ForgetPasswordOtp==otp && u.ForgetPasswordOtpCreatedDate>= DateTime.UtcNow);
            return verified;
        }

        public async Task<bool> ChangePassword(string password,Guid userId)
        {
            User user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            user.Password= password;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
