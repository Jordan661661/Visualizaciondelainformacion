using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace Visualizaciondelainformacion
{
    partial class Form1
    {
        private DataGridView dataGridView1;
        private Chart chart1;
        private Panel panelInferior;
        private FlowLayoutPanel flowLegend;

        /// <summary>
        /// Required method for Designer support
        /// </summary>
        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            panelInferior = new Panel();
            flowLegend = new FlowLayoutPanel();
            btnCargar = new Button();
            btnBarras = new Button();
            btnLineJuegosAno = new Button();
            btnPastelFree = new Button();
            btnBarrasRes = new Button();
            btnPastelGenero = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView1.ColumnHeadersHeight = 34;
            dataGridView1.Location = new Point(408, 18);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(817, 300);
            dataGridView1.TabIndex = 0;
            // 
            // panelInferior
            // 
            panelInferior.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panelInferior.Location = new Point(252, 350);
            panelInferior.Name = "panelInferior";
            panelInferior.Size = new Size(1152, 338);
            panelInferior.TabIndex = 2;
            // 
            // flowLegend
            // 
            flowLegend.Location = new Point(0, 0);
            flowLegend.Name = "flowLegend";
            flowLegend.Size = new Size(200, 100);
            flowLegend.TabIndex = 0;
            // 
            // btnCargar
            // 
            btnCargar.Location = new Point(12, 104);
            btnCargar.Name = "btnCargar";
            btnCargar.Size = new Size(200, 64);
            btnCargar.TabIndex = 7;
            btnCargar.Text = "Cargar CSV";
            btnCargar.Click += btnCargar_Click_1;
            // 
            // btnBarras
            // 
            btnBarras.Location = new Point(12, 186);
            btnBarras.Name = "btnBarras";
            btnBarras.Size = new Size(202, 64);
            btnBarras.TabIndex = 8;
            btnBarras.Text = "Top jugadores por precio";
            btnBarras.Click += btnBarras_Click_1;
            // 
            // btnLineJuegosAno
            // 
            btnLineJuegosAno.Location = new Point(12, 267);
            btnLineJuegosAno.Name = "btnLineJuegosAno";
            btnLineJuegosAno.Size = new Size(200, 64);
            btnLineJuegosAno.TabIndex = 12;
            btnLineJuegosAno.Text = "Top jugadores por precio máximo";
            btnLineJuegosAno.Click += btnLineJuegosAno_Click_1;
            // 
            // btnPastelFree
            // 
            btnPastelFree.Location = new Point(12, 359);
            btnPastelFree.Name = "btnPastelFree";
            btnPastelFree.Size = new Size(200, 64);
            btnPastelFree.TabIndex = 11;
            btnPastelFree.Text = "Precio mercado vs máximo (Top10)";
            btnPastelFree.Click += btnPastelFree_Click_1;
            // 
            // btnBarrasRes
            // 
            btnBarrasRes.Location = new Point(12, 451);
            btnBarrasRes.Name = "btnBarrasRes";
            btnBarrasRes.Size = new Size(200, 64);
            btnBarrasRes.TabIndex = 9;
            btnBarrasRes.Text = "Top equipos por precio (promedio)";
            btnBarrasRes.Click += btnBarrasRes_Click_1;
            // 
            // btnPastelGenero
            // 
            btnPastelGenero.Location = new Point(12, 541);
            btnPastelGenero.Name = "btnPastelGenero";
            btnPastelGenero.Size = new Size(200, 64);
            btnPastelGenero.TabIndex = 10;
            btnPastelGenero.Text = "Distribución por nacionalidad";
            btnPastelGenero.Click += btnPastelGenero_Click_1;
            // 
            // Form1
            // 
            ClientSize = new Size(1493, 700);
            Controls.Add(btnCargar);
            Controls.Add(btnBarras);
            Controls.Add(btnLineJuegosAno);
            Controls.Add(btnPastelFree);
            Controls.Add(btnBarrasRes);
            Controls.Add(btnPastelGenero);
            Controls.Add(dataGridView1);
            Controls.Add(panelInferior);
            Name = "Form1";
            Text = "Sistema de Análisis de Jugadores";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        private Button btnCargar;
        private Button btnBarras;
        private Button btnLineJuegosAno;
        private Button btnPastelFree;
        private Button btnBarrasRes;
        private Button btnPastelGenero;
    }
}
