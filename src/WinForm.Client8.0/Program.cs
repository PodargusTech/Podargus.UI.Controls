
namespace WinForm.Client8._0
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //Application.Run(new ModernButtonsDemoForm());
            Application.Run(new AllControlsDemoForm());
            //Application.Run(new PodargusSuite());
            //Application.Run(new ModernExpanderDemoForm());
        }
    }
}
