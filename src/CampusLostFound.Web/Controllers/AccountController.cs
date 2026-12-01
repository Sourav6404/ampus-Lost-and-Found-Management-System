using CampusLostFound.Application.DTOs;
using CampusLostFound.Application.Interfaces;
using CampusLostFound.Infrastructure.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CampusLostFound.Web.Controllers;

public class AccountController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;
    private readonly ICollegeVerificationService _verificationService;
    private readonly ICollegeDirectoryRepository _collegeDirRepo;

    public AccountController(
        UserManager<ApplicationUser> userManager,
        SignInManager<ApplicationUser> signInManager,
        ICollegeVerificationService verificationService,
        ICollegeDirectoryRepository collegeDirRepo)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _verificationService = verificationService;
        _collegeDirRepo = collegeDirRepo;
    }

    [HttpGet]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        return View(new RegisterStudentDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterStudentDto model)
    {
        if (model.Password != model.ConfirmPassword)
        {
            ModelState.AddModelError("ConfirmPassword", "Passwords do not match.");
        }

        // 1. Cross-check strictly with College Database
        var verification = await _verificationService.VerifyStudentAsync(
            studentId: model.StudentId,
            fullName: model.FullName,
            fatherName: model.FatherName,
            phoneNumber: model.PhoneNumber
        );

        if (!verification.IsValid)
        {
            ModelState.AddModelError(string.Empty, verification.ErrorMessage);
            return View(model);
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // 2. Create the Identity User
        var user = new ApplicationUser
        {
            UserName = model.StudentId.Trim(),
            Email = model.Email.Trim(),
            FullName = model.FullName.Trim(),
            StudentId = model.StudentId.Trim(),
            FatherName = model.FatherName.Trim(),
            PhoneNumber = model.PhoneNumber.Trim(),
            Department = verification.Department ?? "General Studies",
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, model.Password);
        if (result.Succeeded)
        {
            await _userManager.AddToRoleAsync(user, "Student");
            await _collegeDirRepo.MarkAsRegisteredAsync(model.StudentId.Trim());

            await _signInManager.SignInAsync(user, isPersistent: false);
            TempData["SuccessMessage"] = $"Welcome, {user.FullName}! Your student account with ID {user.StudentId} was successfully verified and registered.";
            return RedirectToAction("Index", "Home");
        }

        foreach (var error in result.Errors)
        {
            ModelState.AddModelError(string.Empty, error.Description);
        }

        return View(model);
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "Home");
        ViewBag.ReturnUrl = returnUrl;
        return View(new LoginDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDto model, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(model);

        var identifier = model.StudentIdOrEmail.Trim();
        var user = await _userManager.FindByNameAsync(identifier) ?? await _userManager.FindByEmailAsync(identifier);

        if (user == null)
        {
            ModelState.AddModelError(string.Empty, "Invalid College ID/Email or password.");
            return View(model);
        }

        var result = await _signInManager.PasswordSignInAsync(user.UserName!, model.Password, model.RememberMe, lockoutOnFailure: false);
        if (result.Succeeded)
        {
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            return RedirectToAction("Index", "Home");
        }

        ModelState.AddModelError(string.Empty, "Invalid credentials. Please verify your Student ID and password.");
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied()
    {
        return View();
    }
}
