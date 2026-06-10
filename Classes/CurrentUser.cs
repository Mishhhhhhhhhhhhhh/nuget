namespace StroiMaterialy.Classes
{
    /// <summary>
    /// Хранит данные текущего авторизованного пользователя на время сессии.
    /// Заполняется при входе, очищается при выходе.
    /// </summary>
    public static class CurrentUser
    {
        public static int    UserId   { get; set; }
        public static string FullName { get; set; } = string.Empty;
        public static string Role     { get; set; } = string.Empty;  // "Администратор" / "Менеджер" / "Авторизированный клиент" / "Гость"

        public static bool IsGuest         => Role == "Гость";
        public static bool IsClient        => Role == "Авторизированный клиент";
        public static bool IsManager       => Role == "Менеджер";
        public static bool IsAdmin         => Role == "Администратор";
        public static bool CanSearch       => IsManager || IsAdmin;
        public static bool CanEditProducts => IsAdmin;
        public static bool CanViewOrders   => IsManager || IsAdmin;
        public static bool CanEditOrders   => IsAdmin;

        public static void Clear()
        {
            UserId   = 0;
            FullName = string.Empty;
            Role     = string.Empty;
        }
    }
}
