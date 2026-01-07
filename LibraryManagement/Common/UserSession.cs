namespace LibraryManagement.Common
{
    public static class UserSession
    {
        public static int PersonId { get; set; }
        public static string FullName { get; set; }
        public static string Email { get; set; }
        public static string Role { get; set; }

        public static void Set(int personId, string fullName, string email, string role)
        {
            PersonId = personId;
            FullName = fullName;
            Email = email;
            Role = role;
        }

        public static void Clear()
        {
            PersonId = 0;
            FullName = string.Empty;
            Email = string.Empty;
            Role = string.Empty;
        }
    }
}
