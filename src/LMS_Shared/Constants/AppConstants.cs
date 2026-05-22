namespace LMS_Shared.Constants;

/// <summary>
/// Application constants
/// </summary>
public static class AppConstants
{
    public const string DefaultCulture = "en-US";
    public const int MaxPageSize = 100;
    public const int DefaultPageSize = 10;
    public const int PasswordMinLength = 8;
    public const int OTPLength = 6;
    public const int OTPExpirationMinutes = 5;
    public const int RefreshTokenExpirationDays = 7;
    public const int JWTExpirationMinutes = 15;
}

public static class CacheKeys
{
    public const string UserCache = "user_{0}";
    public const string RoleCache = "role_{0}";
    public const string PermissionCache = "permission_{0}";
    public const string InstitutionCache = "institution_{0}";
}
