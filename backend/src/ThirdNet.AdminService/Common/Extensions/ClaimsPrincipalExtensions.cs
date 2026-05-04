using System;
using System.Net;
using System.Security.Claims;
using ThirdNet.Core.AspNetCore;

namespace ThirdNet.Admin.Common.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static long GetUserId(this ClaimsPrincipal user)
        {
            var claim = user.FindFirst("user_id");
            if (claim == null) throw new WebApiException(HttpStatusCode.Unauthorized, "未登录");
            return long.Parse(claim.Value);
        }

        public static string GetUserName(this ClaimsPrincipal user)
        {
            return user.FindFirst("user_name")?.Value ?? "";
        }
    }
}
