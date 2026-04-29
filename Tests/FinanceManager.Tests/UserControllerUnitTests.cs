using FinanceManager2._0.Controllers;
using FinanceManager2._0.Models;
using FinanceManager2._0.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace FinanceManager.Tests;

public class UserControllerUnitTests
{
    private static Mock<UserManager<ApplicationUser>> MockUserManager()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        return new Mock<UserManager<ApplicationUser>>(
            store.Object, null!, null!, null!, null!, null!, null!, null!, null!);
    }

    private static Mock<RoleManager<IdentityRole>> MockRoleManager()
    {
        var store = new Mock<IRoleStore<IdentityRole>>();
        return new Mock<RoleManager<IdentityRole>>(
            store.Object, null!, null!, null!, null!);
    }

    private static Mock<SignInManager<ApplicationUser>> MockSignInManager(UserManager<ApplicationUser> userManager)
    {
        return new Mock<SignInManager<ApplicationUser>>(
            userManager,
            Mock.Of<IHttpContextAccessor>(),
            Mock.Of<IUserClaimsPrincipalFactory<ApplicationUser>>(),
            Mock.Of<IOptions<IdentityOptions>>(),
            Mock.Of<ILogger<SignInManager<ApplicationUser>>>(),
            Mock.Of<IAuthenticationSchemeProvider>(),
            Mock.Of<IUserConfirmation<ApplicationUser>>());
    }

    [Fact]
    public async Task Login_WithValidCredentials_RedirectsToTransactions()
    {
        var userManager = MockUserManager();
        var signInManager = MockSignInManager(userManager.Object);
        var roleManager = MockRoleManager();

        signInManager
            .Setup(s => s.PasswordSignInAsync("admin@example.com", "Admin123", false, false))
            .ReturnsAsync(Microsoft.AspNetCore.Identity.SignInResult.Success);

        var controller = new UserController(userManager.Object, signInManager.Object, roleManager.Object);
        var result = await controller.Login(new LoginViewModel { Email = "admin@example.com", Password = "Admin123" }) as RedirectToActionResult;

        Assert.NotNull(result);
        Assert.Equal("Index", result!.ActionName);
        Assert.Equal("Transactions", result.ControllerName);
    }

    [Fact]
    public async Task Register_WhenIdentitySucceeds_RedirectsToTransactions()
    {
        var userManager = MockUserManager();
        var signInManager = MockSignInManager(userManager.Object);
        var roleManager = MockRoleManager();

        roleManager.Setup(r => r.RoleExistsAsync("User")).ReturnsAsync(true);
        userManager.Setup(u => u.CreateAsync(It.IsAny<ApplicationUser>(), "Test123"))
            .ReturnsAsync(IdentityResult.Success);
        userManager.Setup(u => u.AddToRoleAsync(It.IsAny<ApplicationUser>(), "User"))
            .ReturnsAsync(IdentityResult.Success);
        signInManager.Setup(s => s.SignInAsync(It.IsAny<ApplicationUser>(), false, null))
            .Returns(Task.CompletedTask);

        var controller = new UserController(userManager.Object, signInManager.Object, roleManager.Object);
        var result = await controller.Register(new RegisterViewModel
        {
            Email = "new@example.com",
            Password = "Test123",
            ConfirmPassword = "Test123"
        }) as RedirectToActionResult;

        Assert.NotNull(result);
        Assert.Equal("Index", result!.ActionName);
        Assert.Equal("Transactions", result.ControllerName);
    }
}
