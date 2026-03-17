namespace CQMMvc.Services
{
    public class CommonVariables
    {
        private static IHttpContextAccessor _httpContextAccessor;

        static CommonVariables()
        {
            _httpContextAccessor = new HttpContextAccessor();
        }

        public static string? Token()
        {
            string? Token = null;

         
            if (_httpContextAccessor.HttpContext?.Session.GetString("JWTToken") != null)
            {
          
                Token = _httpContextAccessor.HttpContext.Session.GetString("JWTToken");
            }

            return Token;
        }

        public static string? UserName()
        {
            string? UserName = null;

            
            if (_httpContextAccessor.HttpContext?.Session.GetString("UserName") != null)
            {
              UserName = _httpContextAccessor.HttpContext.Session.GetString("UserName");
            }

            return UserName;
        }

        public static string? UserRole()
        {
            string? UserRole = null; 
            if (_httpContextAccessor.HttpContext?.Session.GetString("UserRole") != null)
            {
               UserRole = _httpContextAccessor.HttpContext.Session.GetString("UserRole");
            }

            return UserRole;
        }
    }
}
