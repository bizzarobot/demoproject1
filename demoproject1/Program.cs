namespace demoproject1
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
            try
            {
                DbSetup.EnsureCreated();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not set up the database.\n\n" + ex.Message, "Setup error");
                return;
            }

            Application.Run(new LoginForm());
        }
    }
}