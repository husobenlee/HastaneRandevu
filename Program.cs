namespace HastaneRandevu
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Veri.OrnekVerileriYukle();
            Application.Run(new AnaForm());
        }
    }
}
