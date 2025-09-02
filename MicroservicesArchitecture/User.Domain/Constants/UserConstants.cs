namespace User.Domain.Constants
{
    public static class UserConstants
    {
        public static class Roles
        {
            public const string Admin = "Admin";
            public const string User = "User";
        }

        public static class Policies
        {
            public const string RequireAdminRole = "RequireAdminRole";
            public const string RequireUserRole = "RequireUserRole";
        }

        public static class ValidationMessages
        {
            public const string EmailRequired = "Email is required";
            public const string EmailInvalid = "Email format is invalid";
            public const string EmailAlreadyExists = "Email already exists";
            public const string UsernameRequired = "Username is required";
            public const string UsernameAlreadyExists = "Username already exists";
            public const string PasswordRequired = "Password is required";
            public const string FirstNameRequired = "First name is required";
            public const string LastNameRequired = "Last name is required";
            public const string InvalidCredentials = "Invalid username or password";
            public const string AccountLocked = "Account is locked due to multiple failed login attempts";
            public const string AccountInactive = "Account is inactive";
        }
    }
}
