using EduFlow.Web.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.ComponentModel.DataAnnotations;
namespace EduFlow.Web.Controllers;
public class AccountController(SignInManager<ApplicationUser> signIn,UserManager<ApplicationUser> users) : Controller
{
 [HttpGet] public IActionResult Login(string? returnUrl=null){ViewBag.ReturnUrl=returnUrl;return View();}
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Login(LoginInput input,string? returnUrl=null){
  if(!ModelState.IsValid)return View(input);var user=await users.FindByEmailAsync(input.Email);
  if(user is null||!user.IsActive){ModelState.AddModelError("","Thông tin đăng nhập không hợp lệ hoặc tài khoản đã khóa.");return View(input);}
  var result=await signIn.PasswordSignInAsync(user,input.Password,input.RememberMe,true);
  if(result.Succeeded)return LocalRedirect(Url.IsLocalUrl(returnUrl)?returnUrl!:"/");
  ModelState.AddModelError("","Đăng nhập thất bại. Kiểm tra thông tin hoặc thử lại sau.");return View(input);
 }
 [HttpGet] public IActionResult Register()=>View();
 [HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Register(RegisterInput input){
  if(!ModelState.IsValid)return View(input);var user=new ApplicationUser{UserName=input.Email,Email=input.Email,FullName=input.FullName};
  var result=await users.CreateAsync(user,input.Password);
  if(result.Succeeded){await users.AddToRoleAsync(user,"Student");await signIn.SignInAsync(user,false);return RedirectToAction("Index","Home");}
  foreach(var e in result.Errors)ModelState.AddModelError("",e.Description);return View(input);
 }
 [Authorize,HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Logout(){await signIn.SignOutAsync();return RedirectToAction("Index","Home");}
 [Authorize,HttpGet] public async Task<IActionResult> Profile(){var u=await users.GetUserAsync(User);return u is null?NotFound():View(new ProfileInput{FullName=u.FullName,Email=u.Email??""});}
 [Authorize,HttpPost,ValidateAntiForgeryToken] public async Task<IActionResult> Profile(ProfileInput input){
  if(!ModelState.IsValid)return View(input);var u=await users.GetUserAsync(User);if(u is null)return NotFound();u.FullName=input.FullName;
  var r=await users.UpdateAsync(u);if(!r.Succeeded){foreach(var e in r.Errors)ModelState.AddModelError("",e.Description);return View(input);}
  TempData["Toast"]="Đã cập nhật hồ sơ.";return RedirectToAction(nameof(Profile));
 }
 public IActionResult AccessDenied()=>View();
 public sealed class LoginInput{[Required,EmailAddress]public string Email{get;set;}="";[Required,DataType(DataType.Password)]public string Password{get;set;}="";public bool RememberMe{get;set;}}
 public sealed class RegisterInput{[Required,StringLength(120)]public string FullName{get;set;}="";[Required,EmailAddress]public string Email{get;set;}="";[Required,MinLength(10),DataType(DataType.Password)]public string Password{get;set;}="";[Compare(nameof(Password))]public string ConfirmPassword{get;set;}="";}
 public sealed class ProfileInput{[Required,StringLength(120)]public string FullName{get;set;}="";[EmailAddress]public string Email{get;set;}="";}
}