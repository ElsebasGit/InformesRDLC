using Microsoft.Reporting.WinForms;
using System.Data;
using System.Text;

namespace ProductosReportApp;

public partial class Form1 : Form
{
    private Microsoft.Reporting.WinForms.ReportViewer _reportViewer = null!;
    private ComboBox _cbCategorias = null!;
    private Button _btnActualizar = null!;

    public Form1()
    {
        InitializeComponent();
        InitializeCustomControls();
        DatabaseInitializer.Initialize();
        CargarCategorias();
        
        // Cargar reporte al iniciar
        this.Load += (s, e) => CargarReporte();
    }

    private void InitializeCustomControls()
    {
        this.Text = "Informes de Productos RDLC - .NET 9";
        this.Size = new Size(1100, 850);
        this.StartPosition = FormStartPosition.CenterScreen;

        Panel pnlControls = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.FromArgb(230, 230, 235) };
        
        Label lbl = new Label { Text = "Filtrar por Categoría:", Location = new Point(25, 25), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };
        _cbCategorias = new ComboBox { Location = new Point(180, 23), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10) };
        
        _btnActualizar = new Button { Text = "Generar Informe", Location = new Point(430, 20), Width = 150, Height = 35, BackColor = Color.SteelBlue, ForeColor = Color.White, Font = new Font("Segoe UI", 10, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
        _btnActualizar.Click += (s, e) => CargarReporte();

        var btnPDF = new Button { Text = "Exportar PDF", Location = new Point(600, 20), Width = 120, Height = 35, BackColor = Color.FromArgb(192, 57, 43), ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
        btnPDF.Click += (s, e) => ExportarPDF();

        var btnCSV = new Button { Text = "Exportar CSV", Location = new Point(730, 20), Width = 120, Height = 35, BackColor = Color.FromArgb(41, 128, 185), ForeColor = Color.White, Font = new Font("Segoe UI", 9, FontStyle.Bold), FlatStyle = FlatStyle.Flat };
        btnCSV.Click += (s, e) => ExportarCSV();

        pnlControls.Controls.Add(lbl);
        pnlControls.Controls.Add(_cbCategorias);
        pnlControls.Controls.Add(_btnActualizar);
        pnlControls.Controls.Add(btnPDF);
        pnlControls.Controls.Add(btnCSV);

        _reportViewer = new Microsoft.Reporting.WinForms.ReportViewer 
        { 
            Dock = DockStyle.Fill,
            ProcessingMode = ProcessingMode.Local
        };

        this.Controls.Add(_reportViewer);
        this.Controls.Add(pnlControls);
    }

    private void CargarCategorias()
    {
        var categorias = DatabaseInitializer.GetCategorias();
        _cbCategorias.DataSource = categorias;
    }

    private void CargarReporte()
    {
        try 
        {
            string categoria = _cbCategorias.SelectedItem?.ToString() ?? "Todas";
            string rdlcPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ReporteProductos.rdlc");

            if (!File.Exists(rdlcPath))
            {
                MessageBox.Show("Archivo no encontrado en: " + rdlcPath);
                return;
            }

            // LIMPIAR
            _reportViewer.LocalReport.DataSources.Clear();
            
            // ASIGNAR RUTA (Esto especifica el origen de la definición del informe)
            _reportViewer.LocalReport.ReportPath = rdlcPath;

            // CARGAR DATOS
            var datos = DatabaseInitializer.GetProductos(categoria == "Todas" ? null : categoria);
            
            // EL NOMBRE DEL DATA SOURCE DEBE COINCIDIR EXACTAMENTE CON EL DEL RDLC
            _reportViewer.LocalReport.DataSources.Add(new ReportDataSource("DataSetProductos", datos));

            // ASIGNAR PARAMETROS
            var p = new ReportParameter("ParamCategoria", categoria);
            _reportViewer.LocalReport.SetParameters(new[] { p });

            // REFRESCAR
            _reportViewer.RefreshReport();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Error: " + ex.Message + (ex.InnerException != null ? "\nInner: " + ex.InnerException.Message : ""));
        }
    }

    private void ExportarPDF()
    {
        try
        {
            var sfd = new SaveFileDialog { Filter = "PDF (*.pdf)|*.pdf", FileName = "InformeProductos.pdf" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                byte[] bytes = _reportViewer.LocalReport.Render("PDF");
                File.WriteAllBytes(sfd.FileName, bytes);
                MessageBox.Show("PDF exportado correctamente a:\n" + sfd.FileName, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex) { MessageBox.Show("Error al exportar PDF: " + ex.Message); }
    }

    private void ExportarCSV()
    {
        try
        {
            string categoria = _cbCategorias.SelectedItem?.ToString() ?? "Todas";
            var datos = DatabaseInitializer.GetProductos(categoria == "Todas" ? null : categoria);

            var sfd = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = "InformeProductos.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var sb = new StringBuilder();
                sb.AppendLine("Nombre;Precio;Categoria;Stock");
                foreach (var p in datos)
                {
                    sb.AppendLine($"{p.Nombre};{p.Precio:F2};{p.Categoria};{p.Stock}");
                }
                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("CSV exportado correctamente a:\n" + sfd.FileName, "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        catch (Exception ex) { MessageBox.Show("Error al exportar CSV: " + ex.Message); }
    }
}
