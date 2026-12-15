using SecurityApp.Services;
using SecurityApp.UI;

var department = new SecurityDepartment();
TestData.Fill(department);

var menu = new ConsoleMenu(department);
menu.Run();
