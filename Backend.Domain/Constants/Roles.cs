namespace Backend.Domain.Constants;

public static class Roles
{
    public const string Admin = "Admin";
    public const string Staff = "Staff";
    public const string Customer = "Customer";

    public static string[] All => [Admin, Staff, Customer];
}
