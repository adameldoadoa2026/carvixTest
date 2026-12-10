namespace carvixTest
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
            Application.Run(new CarService.TrackingForm(new CarService.Booking { Id = 1, CustomerName = "Test", TotalPrice = 200 }));
        }
    }
}