using System.Drawing;

namespace StroiMaterialy.Classes
{
    /// <summary>
    /// Цвета и стиль приложения согласно Руководству по стилю.
    /// Меняй цвета только здесь — они применятся везде.
    /// </summary>
    public static class AppStyle
    {
        public static readonly Color PrimaryBackground   = Color.White;                          // #FFFFFF
        public static readonly Color SecondaryBackground = ColorTranslator.FromHtml("#DAA520"); // Дополнительный фон
        public static readonly Color AccentColor         = ColorTranslator.FromHtml("#B8860B"); // Акцент (кнопки)
        public static readonly Color DiscountHighlight   = ColorTranslator.FromHtml("#F4A460"); // Скидка > 12%
        public static readonly Color OutOfStockColor     = Color.LightBlue;                     // Нет на складе
        public static readonly Color TextLight           = Color.White;
        public static readonly Color TextDark            = Color.Black;

        public const string FontFamily = "Calibri";
        public const float  FontSize   = 10f;
    }
}
