namespace CentroTerapeutico
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            using (var ctx = new Data.CentroContext())
            {
                AppConfig.Cargar(ctx);
            }

            Application.Run(new FormPanorama());
        }
    }
}
