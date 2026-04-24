using Microsoft.Reporting.WinForms;

namespace ProductosReportApp;

static class Program
{
    [STAThread]
    static void Main()
    {
        // 1. Validar el RDLC antes de abrir la ventana
        string rdlcPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ReporteProductos.rdlc");
        Console.WriteLine("RDLC path: " + rdlcPath);
        Console.WriteLine("Exists: " + File.Exists(rdlcPath));

        if (File.Exists(rdlcPath))
        {
            Console.WriteLine("Size: " + new FileInfo(rdlcPath).Length + " bytes");
            try
            {
                var lr = new LocalReport();
                lr.ReportPath = rdlcPath;
                var pars = lr.GetParameters();
                Console.WriteLine("RDLC OK! Parameters: " + pars.Count);
                foreach (var p in pars)
                    Console.WriteLine("  Param: " + p.Name);
            }
            catch (Exception ex)
            {
                Console.WriteLine("RDLC ERROR: " + ex.Message);
                if (ex.InnerException != null)
                    Console.WriteLine("INNER: " + ex.InnerException.Message);
                if (ex.InnerException?.InnerException != null)
                    Console.WriteLine("INNER2: " + ex.InnerException.InnerException.Message);
                
                MessageBox.Show("Error RDLC: " + ex.Message 
                    + (ex.InnerException != null ? "\nInner: " + ex.InnerException.Message : "")
                    + (ex.InnerException?.InnerException != null ? "\nInner2: " + ex.InnerException.InnerException.Message : ""),
                    "Debug RDLC");
                return;
            }
        }
        else
        {
            MessageBox.Show("No se encuentra: " + rdlcPath);
            return;
        }

        ApplicationConfiguration.Initialize();
        Application.Run(new Form1());
    }    
}