using System;
using System.Collections.Generic;
using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using core.Models;
using core.Services;

namespace core.Controllers;

[ApiController]
[Route("[controller]")]
public class LoginController : ControllerBase
{
    public LoginController() { }

    [HttpPost]
    public ActionResult<String> Login(User User)
    {
        var dt = DateTime.Now;

        if (User.Username != "test"
        || User.Password != $"t{dt.Year}#{dt.Day}!")
        {
            return Unauthorized();
        }

        var claims = new List<Claim>
        {
            new Claim("id", "11235813"),
        };

        var token = NutTokenService.GetToken(claims);

        return new OkObjectResult(NutTokenService.WriteToken(token));
    }
}