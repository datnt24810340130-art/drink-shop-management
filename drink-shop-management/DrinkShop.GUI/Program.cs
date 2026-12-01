using DrinkShop.GUI.Forms.Transactions;

namespace DrinkShop.GUI.Forms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FrmMain());
    }
}
