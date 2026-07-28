using BCrypt.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Crypto.Generators;
using WebApplication11.Data;
using WebApplication11.Models;
using WebApplication11.Services;

namespace WebApplication11.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;
        private readonly CloudinaryService _cloudinaryService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            ApplicationDbContext context,
            EmailService emailService,
            CloudinaryService cloudinaryService,
            ILogger<AccountController> logger)
        {
            _context = context;
            _emailService = emailService;
            _cloudinaryService = cloudinaryService;
            _logger = logger;
        }

        #region Registration

        [HttpGet]
        public IActionResult Register()
        {
            if (IsUserLoggedIn()) return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(ApplicationUser model, IFormFile? imageFile)
        {
            if (!ModelState.IsValid) return View(model);

            if (await _context.Users.AnyAsync(u => u.Email.ToLower() == model.Email.ToLower()))
            {
                ModelState.AddModelError("Email", "Email already registered.");
                return View(model);
            }

            if (imageFile != null && imageFile.Length > 0)
            {
                try
                {
                    model.ImageUrl = await _cloudinaryService.UploadImageAsync(imageFile);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Image upload failed");
                    ModelState.AddModelError("", "Failed to upload image.");
                    return View(model);
                }
            }

            model.Password = BCrypt.Net.BCrypt.HashPassword(model.Password);
            model.VerifyStatus = false;
            model.VerifyCode = new Random().Next(100000, 999999);
            model.VerifyCodeExpDate = DateTime.UtcNow.AddMinutes(15);
            model.UserRole = "user"; // default role

            _context.Users.Add(model);
            await _context.SaveChangesAsync();

            try
            {
                _emailService.SendVerificationEmail(model.Email, model.VerifyCode.Value);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Verification email failed");
            }

            TempData["UserEmail"] = model.Email;
            return RedirectToAction("VerifyUser");
        }

        #endregion

        #region Login / Logout

        [HttpGet]
        public IActionResult Login()
        {
            if (IsUserLoggedIn()) return RedirectToAction("Index", "Home");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ModelState.AddModelError("", "Email and password required");
                return View();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.Password))
            {
                ModelState.AddModelError("", "Invalid credentials");
                return View();
            }

            if (user.VerifyStatus != true)
            {
                TempData["UserEmail"] = user.Email;
                return RedirectToAction("VerifyUser");
            }

            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserRole", user.UserRole ?? "user");
            HttpContext.Session.SetString("UserImageUrl", user.ImageUrl ?? "");

            if (user.UserRole?.ToLower() == "admin")
                return RedirectToAction("Dashboard", "Admin");
            else if (user.UserRole?.ToLower() == "staff")
                return RedirectToAction("Dashboard", "Staff");
            else
                return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            TempData["SuccessMessage"] = "Logged out successfully.";
            return RedirectToAction("Login");
        }

        #endregion

        #region Email Verification

        [HttpGet]
        public IActionResult VerifyUser()
        {
            var email = TempData["UserEmail"]?.ToString();
            if (string.IsNullOrEmpty(email)) return RedirectToAction("Register");

            ViewBag.Email = email;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> VerifyUser(string email, int verificationCode)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
            if (user == null) return RedirectToAction("Register");

            if (user.VerifyCode != verificationCode)
            {
                ModelState.AddModelError("", "Invalid verification code");
                ViewBag.Email = email;
                return View();
            }

            if (user.VerifyCodeExpDate < DateTime.UtcNow)
            {
                ModelState.AddModelError("", "Code expired");
                ViewBag.Email = email;
                return View();
            }

            user.VerifyStatus = true;
            user.VerifyCode = null;
            user.VerifyCodeExpDate = null;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Email verified. Please login.";
            return RedirectToAction("Login");
        }

        #endregion

        #region Forgot / Reset Password

        [HttpGet]
        public IActionResult ForgotPassword() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                ModelState.AddModelError("", "Email is required.");
                return View();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
            if (user == null)
            {
                TempData["InfoMessage"] = "If email exists, reset code sent.";
                return RedirectToAction("Login");
            }

            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            string resetCode = new string(Enumerable.Repeat(chars, 8)
                .Select(s => s[new Random().Next(s.Length)]).ToArray());

            user.ForgotCode = resetCode;
            user.ForgotCodeExp = DateTime.UtcNow.AddMinutes(30);
            await _context.SaveChangesAsync();

            try
            {
                _emailService.SendPasswordResetEmail(user.Email, resetCode);
                TempData["SuccessMessage"] = "Reset code sent to your email.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Reset email failed");
                TempData["ErrorMessage"] = "Failed to send reset code.";
                return View();
            }

            TempData["UserEmail"] = user.Email;
            return RedirectToAction("ResetCode");
        }

        [HttpGet]
        public IActionResult ResetCode()
        {
            var email = TempData["UserEmail"]?.ToString();
            if (string.IsNullOrEmpty(email)) return RedirectToAction("ForgotPassword");
            ViewBag.Email = email;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetCode(string email, string resetCode)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
            if (user == null) return RedirectToAction("ForgotPassword");

            if (user.ForgotCode != resetCode || user.ForgotCodeExp < DateTime.UtcNow)
            {
                ModelState.AddModelError("", "Invalid or expired reset code.");
                ViewBag.Email = email;
                return View();
            }

            TempData["UserEmail"] = user.Email;
            TempData["ResetCode"] = resetCode;
            return RedirectToAction("ResetPassword");
        }

        [HttpGet]
        public IActionResult ResetPassword()
        {
            var email = TempData["UserEmail"]?.ToString();
            var resetCode = TempData["ResetCode"]?.ToString();
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(resetCode))
                return RedirectToAction("ResetCode");

            ViewBag.Email = email;
            ViewBag.ResetCode = resetCode;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(string email, string resetCode, string newPassword, string confirmPassword)
        {
            if (newPassword != confirmPassword)
            {
                ModelState.AddModelError("", "Passwords do not match");
                ViewBag.Email = email;
                ViewBag.ResetCode = resetCode;
                return View();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
            if (user == null || user.ForgotCode != resetCode || user.ForgotCodeExp < DateTime.UtcNow)
            {
                ModelState.AddModelError("", "Invalid request");
                ViewBag.Email = email;
                ViewBag.ResetCode = resetCode;
                return View();
            }

            user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
            user.ForgotCode = null;
            user.ForgotCodeExp = null;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Password reset successfully.";
            return RedirectToAction("Login");
        }

        #endregion

        #region Profile

        [HttpGet]
        public async Task<IActionResult> Profile()
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Login");

            int userId = int.Parse(HttpContext.Session.GetString("UserId")!);
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ApplicationUser model, IFormFile? imageFile)
        {
            if (!IsUserLoggedIn()) return RedirectToAction("Login");

            ModelState.Remove("Password");
            ModelState.Remove("ConfirmedPassword");

            if (!ModelState.IsValid) return View(model);

            int userId = int.Parse(HttpContext.Session.GetString("UserId")!);
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            user.Name = model.Name;
            user.Phone = model.Phone;

            if (imageFile != null && imageFile.Length > 0)
            {
                try
                {
                    user.ImageUrl = await _cloudinaryService.UploadImageAsync(imageFile);
                    HttpContext.Session.SetString("UserImageUrl", user.ImageUrl);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Profile image upload failed");
                    ModelState.AddModelError("", "Failed to upload image");
                    return View(user);
                }
            }

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            HttpContext.Session.SetString("UserName", user.Name);
            TempData["SuccessMessage"] = "Profile updated successfully";
            return View(user);
        }

        #endregion

        #region Helper
        private bool IsUserLoggedIn() => !string.IsNullOrEmpty(HttpContext.Session.GetString("UserId"));
        #endregion
    }
}