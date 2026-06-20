using Bookify.Helpers;
using Bookify.Models;
using Bookify.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Bookify.Controllers
{
    public class AccountController : Controller
    {
        private readonly BookifyDbContext _context;

        private readonly PasswordHasher<object> _hasher = new();

        private readonly IWebHostEnvironment _env;

        public AccountController(
            BookifyDbContext context,
            IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // =====================================================
        // LOGIN PAGE
        // =====================================================

        public IActionResult Login()
        {
            return View();
        }

        // =====================================================
        // REGISTER PAGE
        // =====================================================

        public IActionResult Register()
        {
            return View();
        }

        // =====================================================
        // REGISTER
        // =====================================================

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // =========================================
            // CUSTOMER REGISTER
            // =========================================

            if (model.Role == "Customer")
            {
                bool emailExists = _context.Users
                    .Any(u => u.Email == model.Email);

                if (emailExists)
                {
                    ModelState.AddModelError(
                        "",
                        "Email already exists.");

                    return View(model);
                }

                var user = new User
                {
                    FullName = model.FullName,

                    Email = model.Email,

                    PasswordHash = _hasher.HashPassword(
                        null,
                        model.Password),

                    CreatedAt = DateTime.Now
                };

                _context.Users.Add(user);

                _context.SaveChanges();

                TempData["Success"] =
                    "Registration successful.";

                return RedirectToAction("Login");
            }

            // =========================================
            // BUSINESS REGISTER
            // =========================================

            else if (model.Role == "Business")
            {
                bool emailExists = _context.Businesses
                    .Any(b => b.Email == model.Email);

                if (emailExists)
                {
                    ModelState.AddModelError(
                        "",
                        "Email already exists.");

                    return View(model);
                }

                var business = new Business
                {
                    Name = model.FullName,

                    Email = model.Email,

                    PasswordHash = _hasher.HashPassword(
                        null,
                        model.Password),

                    CreatedAt = DateTime.Now,

                    IsPublic = false,

                    ProfileCompleted = false,

                    IsApproved = true
                };

                _context.Businesses.Add(business);

                _context.SaveChanges();

                // AUTO LOGIN BUSINESS
                await SignInUser(
                    business.BusinessId.ToString(),
                    business.Name,
                    "Business");

                // GO TO EDIT PROFILE ONLY AFTER REGISTER
                return RedirectToAction(
                    "EditProfile",
                    "Account");
            }

            ModelState.AddModelError(
                "",
                "Please select a role.");

            return View(model);
        }

        // =====================================================
        // LOGIN
        // =====================================================

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // =========================================
            // CUSTOMER LOGIN
            // =========================================

            if (model.Role == "Customer")
            {
                var user = _context.Users
                    .FirstOrDefault(u =>
                        u.Email == model.Email);

                if (user != null)
                {
                    var result =
                        _hasher.VerifyHashedPassword(
                            null,
                            user.PasswordHash,
                            model.Password);

                    if (result ==
                        PasswordVerificationResult.Success)
                    {
                        await SignInUser(
                            user.UserId.ToString(),
                            user.FullName,
                            "Customer");

                        return RedirectToAction(
                            "Index",
                            "Home");
                    }
                }
            }

            // =========================================
            // BUSINESS LOGIN
            // =========================================

            else if (model.Role == "Business")
            {
                var business = _context.Businesses
                    .FirstOrDefault(b =>
                        b.Email == model.Email);

                if (business != null)
                {
                    var result =
                        _hasher.VerifyHashedPassword(
                            null,
                            business.PasswordHash,
                            model.Password);

                    if (result ==
                        PasswordVerificationResult.Success)
                    {
                        await SignInUser(
                            business.BusinessId.ToString(),
                            business.Name,
                            "Business");

                        // ALWAYS GO TO DASHBOARD
                        return RedirectToAction(
                            "Dashboard",
                            "Business");
                    }
                }
            }

            ViewBag.Error = "Invalid login details.";

            return View(model);
        }

        // =====================================================
        // PROFILE PAGE
        // =====================================================

        [Authorize]
        public IActionResult Profile()
        {
            int id = int.Parse(
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier));

            // =========================================
            // BUSINESS
            // =========================================

            if (User.IsInRole("Business"))
            {
                var business = _context.Businesses
                    .FirstOrDefault(b =>
                        b.BusinessId == id);

                if (business == null)
                    return NotFound();

                return View(business);
            }

            // =========================================
            // CUSTOMER
            // =========================================

            var user = _context.Users
                .FirstOrDefault(u =>
                    u.UserId == id);

            if (user == null)
                return NotFound();

            return View(user);
        }

        // =====================================================
        // EDIT PROFILE GET
        // =====================================================

        [Authorize]
        public IActionResult EditProfile()
        {
            int id = int.Parse(
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier));

            // =========================================
            // BUSINESS
            // =========================================

            if (User.IsInRole("Business"))
            {
                var business = _context.Businesses
                    .FirstOrDefault(b =>
                        b.BusinessId == id);

                if (business == null)
                    return NotFound();

                var model =
                    new EditProfileViewModel
                    {
                        FullName = business.Name,

                        Email = business.Email,

                        PhoneNumber =
                            business.PhoneNumber,

                        Location =
                            business.Location,

                        Description =
                            business.Description,

                        ExistingImage =
                            business.ProfileImage
                    };

                return View(model);
            }

            // =========================================
            // CUSTOMER
            // =========================================

            var user = _context.Users
                .FirstOrDefault(u =>
                    u.UserId == id);

            if (user == null)
                return NotFound();

            var userModel =
                new EditProfileViewModel
                {
                    FullName = user.FullName,

                    Email = user.Email,

                    PhoneNumber =
                        user.PhoneNumber,

                    Location =
                        user.Location,

                    Description =
                        user.Description,

                    ExistingImage =
                        user.ProfileImage
                };

            return View(userModel);
        }

        // =====================================================
        // EDIT PROFILE POST
        // =====================================================

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> EditProfile(
            EditProfileViewModel model)
        {
            int id = int.Parse(
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier));

            // =========================================
            // IMAGE UPLOAD
            // =========================================
            var (isValid, error) =
                FileUploadHelper.Validate(model.ProfileImage);

            if (model.ProfileImage != null && !isValid)
            {
                ModelState.AddModelError("", error!);
                return View(model);
            }

            string? imagePath =
                await FileUploadHelper.UploadImageAsync(
                    model.ProfileImage,
                    _env);

            // =========================================
            // BUSINESS
            // =========================================

            if (User.IsInRole("Business"))
            {
                var business =
                    _context.Businesses
                    .FirstOrDefault(b =>
                        b.BusinessId == id);

                if (business == null)
                    return NotFound();

                business.Name =
                    model.FullName;

                business.Email =
                    model.Email;

                business.PhoneNumber =
                    model.PhoneNumber;

                business.Location =
                    model.Location;

                business.Description =
                    model.Description;

                if (imagePath != null)
                {
                    business.ProfileImage =
                        imagePath;

                    business.Thumbnail =
                        imagePath;
                }

                bool profileComplete =
                    !string.IsNullOrWhiteSpace(
                        business.Name)
                    &&
                    !string.IsNullOrWhiteSpace(
                        business.Description)
                    &&
                    !string.IsNullOrWhiteSpace(
                        business.Location)
                    &&
                    !string.IsNullOrWhiteSpace(
                        business.PhoneNumber)
                    &&
                    !string.IsNullOrWhiteSpace(
                        business.ProfileImage);

                business.ProfileCompleted =
                    profileComplete;

                _context.SaveChanges();

                TempData["Success"] =
                    "Profile updated successfully.";

                return RedirectToAction(
                    "Profile");
            }

            // =========================================
            // CUSTOMER
            // =========================================

            var user = _context.Users
                .FirstOrDefault(u =>
                    u.UserId == id);

            if (user == null)
                return NotFound();

            user.FullName =
                model.FullName;

            user.Email =
                model.Email;

            user.PhoneNumber =
                model.PhoneNumber;

            user.Location =
                model.Location;

            user.Description =
                model.Description;

            if (imagePath != null)
            {
                user.ProfileImage =
                    imagePath;
            }

            _context.SaveChanges();

            TempData["Success"] =
                "Profile updated successfully.";

            return RedirectToAction(
                "Profile");
        }

        // =====================================================
        // PUBLISH BUSINESS
        // =====================================================

        [HttpPost]
        [Authorize(Roles = "Business")]
        public IActionResult PublishBusiness()
        {
            int businessId = GetBusinessId();

            var business = _context.Businesses
                .FirstOrDefault(b =>
                    b.BusinessId == businessId);

            if (business == null)
                return NotFound();

            bool profileComplete =
                !string.IsNullOrWhiteSpace(
                    business.Name)
                &&
                !string.IsNullOrWhiteSpace(
                    business.Description)
                &&
                !string.IsNullOrWhiteSpace(
                    business.Location)
                &&
                !string.IsNullOrWhiteSpace(
                    business.PhoneNumber)
                &&
                !string.IsNullOrWhiteSpace(
                    business.ProfileImage);

            if (!profileComplete)
            {
                TempData["Error"] =
                    "Complete your profile before publishing.";

                return RedirectToAction(
                    "EditProfile",
                    "Account");
            }

            bool hasServices =
                _context.Services.Any(s =>
                    s.BusinessId == businessId);

            if (!hasServices)
            {
                TempData["Error"] =
                    "Add at least one service before publishing.";

                return RedirectToAction(
                    "Dashboard",
                    "Business");
            }

            business.ProfileCompleted =
                true;

            business.IsPublic =
                true;

            _context.SaveChanges();

            TempData["Success"] =
                "Business is now live.";

            return RedirectToAction(
                "Dashboard",
                "Business");
        }

        // =====================================================
        // HIDE BUSINESS
        // =====================================================

        [HttpPost]
        [Authorize(Roles = "Business")]
        public IActionResult HideBusiness()
        {
            int businessId = GetBusinessId();

            var business = _context.Businesses
                .FirstOrDefault(b =>
                    b.BusinessId == businessId);

            if (business == null)
                return NotFound();

            business.IsPublic = false;

            _context.SaveChanges();

            TempData["Success"] =
                "Business hidden successfully.";

            return RedirectToAction(
                "Dashboard",
                "Business");
        }

        // =====================================================
        // LOGOUT
        // =====================================================

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync();

            return RedirectToAction(
                "Login");
        }

        // =====================================================
        // SIGN IN HELPER
        // =====================================================

        private async Task SignInUser(
            string id,
            string name,
            string role)
        {
            var claims =
                new List<Claim>
                {
                    new Claim(
                        ClaimTypes.NameIdentifier,
                        id),

                    new Claim(
                        ClaimTypes.Name,
                        name),

                    new Claim(
                        ClaimTypes.Role,
                        role)
                };

            var identity =
                new ClaimsIdentity(
                    claims,
                    CookieAuthenticationDefaults
                        .AuthenticationScheme);

            var principal =
                new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults
                    .AuthenticationScheme,
                principal);
        }

        // =====================================================
        // GET BUSINESS ID
        // =====================================================

        private int GetBusinessId()
        {
            return int.Parse(
                User.FindFirstValue(
                    ClaimTypes.NameIdentifier));
        }
    }
}