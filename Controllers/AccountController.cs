using AccountSoftware.Data;
using AccountSoftware.ViewModels;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace AccountSoftware.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Login Page
        [AllowAnonymous]
        public IActionResult Login(string returnUrl = null)
        {
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction("Index", "Dashboard");
            }

            var model = new LoginViewModel
            {
                ReturnUrl = returnUrl
            };
            return View(model);
        }

        // POST: Login Process
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            // Debug ModelState
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState)
                {
                    Console.WriteLine($"Key: {error.Key}, Errors: {string.Join(", ", error.Value.Errors.Select(e => e.ErrorMessage))}");
                }
            }

            // ReturnUrl validation ignore করো
            if (ModelState.ContainsKey("ReturnUrl"))
            {
                ModelState.Remove("ReturnUrl");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    Console.WriteLine($"Attempting login for username: {model.Username}");

                    var user = await _context.Users
                        .FirstOrDefaultAsync(u => u.Username == model.Username && u.IsActive);

                    if (user != null)
                    {
                        Console.WriteLine($"User found: {user.Username}");

                        if (BCrypt.Net.BCrypt.Verify(model.Password, user.Password))
                        {
                            Console.WriteLine("Password verified successfully");

                            // Update last login time
                            user.LastLoginAt = DateTime.Now;
                            await _context.SaveChangesAsync();

                            // Create claims for the user
                            var claims = new List<Claim>
                            {
                                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                                new Claim(ClaimTypes.Name, user.Username),
                                new Claim("FullName", user.FullName),
                                new Claim(ClaimTypes.Email, user.Email ?? ""),
                                new Claim(ClaimTypes.Role, user.Role)
                            };

                            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

                            var authProperties = new AuthenticationProperties
                            {
                                IsPersistent = model.RememberMe,
                                ExpiresUtc = model.RememberMe ? DateTimeOffset.UtcNow.AddDays(30) : DateTimeOffset.UtcNow.AddHours(8)
                            };

                            // Sign in the user
                            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal, authProperties);

                            Console.WriteLine("User signed in successfully");

                            // Redirect logic
                            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                            {
                                Console.WriteLine($"Redirecting to ReturnUrl: {model.ReturnUrl}");
                                return Redirect(model.ReturnUrl);
                            }

                            Console.WriteLine("Redirecting to Dashboard");
                            return RedirectToAction("Index", "Dashboard");
                        }
                        else
                        {
                            Console.WriteLine("Password verification failed");
                        }
                    }
                    else
                    {
                        Console.WriteLine("User not found or inactive");
                    }

                    ModelState.AddModelError("", "Invalid username or password");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Login error: {ex.Message}");
                    Console.WriteLine($"Stack trace: {ex.StackTrace}");
                    ModelState.AddModelError("", "An error occurred during login. Please try again.");
                }
            }
            else
            {
                Console.WriteLine("ModelState is invalid");
            }

            return View(model);
        }

        // Test action - temporary for debugging
        [AllowAnonymous]
        public async Task<IActionResult> TestConnection()
        {
            try
            {
                var userCount = await _context.Users.CountAsync();
                var users = await _context.Users.ToListAsync();

                var result = new
                {
                    UserCount = userCount,
                    Users = users.Select(u => new { u.Id, u.Username, u.FullName, u.IsActive })
                };

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new { Error = ex.Message });
            }
        }

        // Logout
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // Access Denied
        [AllowAnonymous]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}