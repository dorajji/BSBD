namespace BSBD
{
    internal static class Program
    {
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            
            MainForm loginForm = new MainForm();
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                Application.Run(new MenuForm());
            }
        }
    }
}