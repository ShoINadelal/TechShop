namespace TechShop.Security;

/// <summary>
/// Названия ролей предметной области и готовые наборы ролей для атрибутов авторизации.
/// </summary>
public static class AppRoles
{
    /// <summary>
    /// Роль администратора с полным доступом к системе.
    /// </summary>
    public const string Admin = "Администратор";

    /// <summary>
    /// Роль менеджера: управление каталогом, категориями, заказами и отзывами.
    /// </summary>
    public const string Manager = "Менеджер";

    /// <summary>
    /// Роль клиента, назначаемая при самостоятельной регистрации.
    /// </summary>
    public const string Client = "Клиент";

    /// <summary>
    /// Роль курьера: просмотр заказов.
    /// </summary>
    public const string Courier = "Курьер";

    /// <summary>
    /// Роль бухгалтера: просмотр заказов и оплат.
    /// </summary>
    public const string Accountant = "Бухгалтер";

    /// <summary>
    /// Набор ролей «Администратор,Менеджер» для управления каталогом и заказами.
    /// </summary>
    public const string AdminOrManager = Admin + "," + Manager;

    /// <summary>
    /// Набор всех ролей сотрудников, имеющих доступ к разделу заказов.
    /// </summary>
    public const string Staff = Admin + "," + Manager + "," + Courier + "," + Accountant;
}
