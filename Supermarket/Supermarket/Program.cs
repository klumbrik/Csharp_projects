using Supermarket;
using Supermarket.Data;
using SupermarketManagement.Data;

namespace SupermarketManagement;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        try
        {
            ApplicationConfiguration.Initialize();

            DbInitializer.Initialize(); // если есть

            Application.Run(new MainForm());
        }
        catch (Exception ex)
        {
            File.WriteAllText("crash.txt", ex.ToString());
            MessageBox.Show(ex.ToString(), "CRASH");
        }
    }
}