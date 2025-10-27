namespace ModbusClientCS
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
            Properties.Settings.Default.TransactionId = 0;
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }
}