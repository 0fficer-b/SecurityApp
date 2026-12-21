using SecurityApp.Services;
using SecurityApp.UI;

namespace SecurityApp;

internal static class Program
{
    [STAThread]   
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Файл с данными лежит рядом с программой
        string dataPath = Path.Combine(AppContext.BaseDirectory, "data.json");
        SecurityDepartment department;
        try
        {
            if (File.Exists(dataPath))
            {
                department = DataStorage.Load(dataPath);
            }
            else
            {
                // Первый запуск: файла ещё нет, берём тестовые данные
                department = new SecurityDepartment();
                TestData.Fill(department);
            }
        }
        catch (Exception ex)
        {
            // Не запускаемся, чтобы не затереть файл пользователя
            UiHelper.ShowError($"Не удалось прочитать файл {dataPath}: {ex.Message}");
            return;
        }

        Application.Run(new MainForm(department, dataPath));
    }
}
