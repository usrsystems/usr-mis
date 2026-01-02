using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace USR.Web.Services
{

    public abstract class AttributeAuthorizationHandler<TRequirement, TAttribute> : AuthorizationHandler<TRequirement> where TRequirement : IAuthorizationRequirement where TAttribute : Attribute
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AttributeAuthorizationHandler(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, TRequirement requirement)
        {
            var attributes = new List<PermissionAttribute>();

           
           var action =  _httpContextAccessor.HttpContext.GetEndpoint().Metadata;

          
            var perm = (USR.Web.Services.PermissionAttribute)action.FirstOrDefault(i => i.GetType().FullName == "USR.Web.Services.PermissionAttribute");
            attributes.Add(perm);
            
            return HandleRequirementAsync(context, requirement, attributes);
        }


        protected abstract Task HandleRequirementAsync(AuthorizationHandlerContext context, TRequirement requirement, IEnumerable<PermissionAttribute> attributes);

        private static IEnumerable<TAttribute> GetAttributes(MemberInfo memberInfo)
        {
            return memberInfo.GetCustomAttributes(typeof(TAttribute), false).Cast<TAttribute>();
        }
    }

    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class PermissionAttribute : AuthorizeAttribute
    {
        public string Name { get; }

        public PermissionAttribute(string name) : base("Permission")
        {
            Name = name;
        }
    }

    public class PermissionAuthorizationRequirement : IAuthorizationRequirement
    {
        //Add any custom requirement properties if you have them
    }

    public class PermissionAuthorizationHandler : AttributeAuthorizationHandler<PermissionAuthorizationRequirement, PermissionAttribute>
    {
        public PermissionAuthorizationHandler(IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
        }
        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionAuthorizationRequirement requirement, IEnumerable<PermissionAttribute> attributes)
        {
            if(context.User.Identity.IsAuthenticated==false)
                return;
            foreach (var permissionAttribute in attributes)
            {
                if (!await AuthorizeAsync(context.User, permissionAttribute.Name))
                {
                    return;
                }
            }

            context.Succeed(requirement);
        }

        private Task<bool> AuthorizeAsync(ClaimsPrincipal user, string permission)
        {
            var userProfiles = user.FindFirst("UserProfile").Value;
            if (userProfiles.Contains(permission))
            {
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }

      
    }

    public class DecryptReferenceFilter : IActionFilter
    {
        private readonly IDataProtector _protector;

        public DecryptReferenceFilter(IDataProtectionProvider provider)
        {
            this._protector = provider.CreateProtector("protect_my_query_string");
        }

        void IActionFilter.OnActionExecuting(ActionExecutingContext context)
        {
            object param = context.RouteData.Values["id"].ToString();
            try
            {
                var id = int.Parse(this._protector.Unprotect(param.ToString()));
                context.ActionArguments["id"] = id;
            }
            catch
            {
                context.ActionArguments["id"] = 0;
            }
           
            
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {

        }
    }

    public class DecryptReferenceAttribute : TypeFilterAttribute
    {
        public DecryptReferenceAttribute() :
            base(typeof(DecryptReferenceFilter))
        { }
    }
}