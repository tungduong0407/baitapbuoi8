namespace StudentManagement.Models
{
    public static class AuthUser
    {
        public static readonly Dictionary<string, (string Password, string Role)> Users = new(StringComparer.OrdinalIgnoreCase)
        {
            ["admin"] = ("123", "Admin"),
            ["student"] = ("123", "User")
        };

        public static bool TryValidate(string username, string password, out string role)
        {
            role = string.Empty;
            if (Users.TryGetValue(username, out var user) && user.Password == password)
            {
                role = user.Role;
                return true;
            }
            return false;
        }
    }
}
