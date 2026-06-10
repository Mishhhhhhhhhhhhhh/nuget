using System.Data.SqlClient;

namespace StroiMaterialy.Classes
{
    /// <summary>
    /// Класс для управления подключением к базе данных.
    /// Строка подключения задаётся ОДИН РАЗ здесь и используется во всём проекте.
    /// </summary>
    public static class DbConnection
    {
        // ▼ ИЗМЕНИ ЭТУ СТРОКУ: замени "." на имя своего сервера из SSMS
        // Пример: "Server=DESKTOP-ABC\\SQLEXPRESS;Database=StroiMaterialy;Trusted_Connection=True;"
        private static readonly string _connectionString =
            "Server=.\\SQLEXPRESS;Database=StroiMaterialy;Trusted_Connection=True;";

        /// <summary>
        /// Возвращает открытое соединение с базой данных.
        /// Всегда используй внутри using(){} — соединение закроется автоматически.
        /// </summary>
        public static SqlConnection GetConnection()
        {
            var connection = new SqlConnection(_connectionString);
            connection.Open();
            return connection;
        }
    }
}
