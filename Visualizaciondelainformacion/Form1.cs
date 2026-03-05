using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using Microsoft.VisualBasic.FileIO;
using System.IO;

namespace Visualizaciondelainformacion
{
    public partial class Form1 : Form
    {
        private BindingList<Jugador> jugadores = new BindingList<Jugador>();


        private System.Drawing.Color ColorFromIndex(int index)
        {

            double hue = (index * 37) % 360;
            double saturation = 0.6;
            double lightness = 0.55;
            return HslToRgb(hue, saturation, lightness);
        }

        private System.Drawing.Color HslToRgb(double h, double s, double l)
        {
            h = h / 360.0;
            double r = 0, g = 0, b = 0;
            if (s == 0)
            {
                r = g = b = l;
            }
            else
            {
                Func<double, double, double, double> hue2rgb = (p, q, t) =>
                {
                    if (t < 0) t += 1;
                    if (t > 1) t -= 1;
                    if (t < 1.0 / 6) return p + (q - p) * 6 * t;
                    if (t < 1.0 / 2) return q;
                    if (t < 2.0 / 3) return p + (q - p) * (2.0 / 3 - t) * 6;
                    return p;
                };
                double q = l < 0.5 ? l * (1 + s) : l + s - l * s;
                double p = 2 * l - q;
                r = hue2rgb(p, q, h + 1.0 / 3);
                g = hue2rgb(p, q, h);
                b = hue2rgb(p, q, h - 1.0 / 3);
            }
            return System.Drawing.Color.FromArgb(
                (int)Math.Round(r * 255),
                (int)Math.Round(g * 255),
                (int)Math.Round(b * 255));
        }

        private void MostrarLeyenda(List<(string label, int count)> items)
        {
            if (flowLegend == null)
                return;
            flowLegend.SuspendLayout();
            flowLegend.Controls.Clear();
            flowLegend.AutoSize = true;
            flowLegend.AutoSizeMode = AutoSizeMode.GrowAndShrink;

            int total = items.Sum(x => x.count);
            if (items.Count == 0)
            {
                flowLegend.ResumeLayout();
                return;
            }

            int cols = items.Count > 30 ? 4 : (items.Count > 15 ? 3 : (items.Count > 8 ? 2 : 1));
            int rows = (int)Math.Ceiling(items.Count / (double)cols);

            var table = new TableLayoutPanel
            {
                ColumnCount = cols,
                RowCount = rows,
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Margin = new Padding(6),
                Padding = new Padding(0)
            };

            for (int c = 0; c < cols; c++)
                table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / cols));
            for (int r = 0; r < rows; r++)
                table.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            int idx = 0;
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (idx >= items.Count) break;
                    var it = items[idx];

                    var itemFlow = new FlowLayoutPanel
                    {
                        AutoSize = true,
                        FlowDirection = FlowDirection.LeftToRight,
                        WrapContents = false,
                        Margin = new Padding(3)
                    };

                    var colorPanel = new Panel
                    {
                        Size = new System.Drawing.Size(18, 14),
                        BackColor = ColorFromIndex(idx),
                        Margin = new Padding(3, 6, 6, 3)
                    };

                    var lbl = new Label
                    {
                        AutoSize = true,
                        Text = total > 0 ? $"{it.label} ({it.count}) - {((double)it.count / total):P1}" : $"{it.label} ({it.count})",
                        Margin = new Padding(0, 3, 12, 3)
                    };

                    itemFlow.Controls.Add(colorPanel);
                    itemFlow.Controls.Add(lbl);
                    table.Controls.Add(itemFlow, c, r);
                    idx++;
                }
            }

            flowLegend.Controls.Add(table);
            flowLegend.ResumeLayout();
        }

        public Form1()
        {
            InitializeComponent();
            // usar las columnas definidas en el diseñador
            // (InitializeComponent ya establece AutoGenerateColumns = false)
            dataGridView1.DataSource = jugadores;
            Text = "Sistema de Análisis de Jugadores";
        }




        private void CargarCsvYMostrar()
        {
            using OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*",
                Title = "Seleccionar archivo steam.csv",
                CheckFileExists = true,
                Multiselect = false
            };

            if (ofd.ShowDialog() != DialogResult.OK)
                return;



            try
            {
                var lista = LeerCsvComoJugadores(ofd.FileName);
                jugadores = new BindingList<Jugador>(lista);
                dataGridView1.DataSource = jugadores;

                ActualizarIndicadores();
                // Mostrar una gráfica por defecto después de cargar los datos
                GenerarGraficaBarrasTopVentas();
                MessageBox.Show($"Se cargaron {jugadores.Count} registros.", "Carga completa", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar CSV: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<Jugador> LeerCsvComoJugadores(string path)
        {
            List<Jugador> resultado = new List<Jugador>();

            using TextFieldParser parser = new TextFieldParser(path)
            {
                TextFieldType = FieldType.Delimited
            };
            parser.SetDelimiters(",");

            if (parser.EndOfData)
                return resultado;

            string[] headers = parser.ReadFields();
            if (headers == null)
                return resultado;

            int idxNombre = BuscarIndice(headers, "name", "nombre", "player", "title");
            int idxEquipo = BuscarIndice(headers, "team", "equipo", "club");
            int idxPosicion = BuscarIndice(headers, "position", "posicion", "pos");
            int idxValor = BuscarIndice(headers, "value", "valor", "price", "precio");
            int idxPrecioMax = BuscarIndice(headers, "max_value", "max_price", "precio_maximo", "peak_value", "max_valor");
            int idxNacionalidad = BuscarIndice(headers, "nationality", "nacionalidad", "country");
            int idxDebut = BuscarIndice(headers, "debut_date", "debut", "year", "ano", "año");
            int idxGoles = BuscarIndice(headers, "goals", "goles", "goals_scored");
            int idxPartidos = BuscarIndice(headers, "matches", "partidos", "appearances", "apps", "owners", "estimated_owners");

            while (!parser.EndOfData)
            {
                string[] fields = parser.ReadFields() ?? Array.Empty<string>();

                try
                {
                    Jugador j = new Jugador
                    {
                        Nombre = ObtenerCampo(fields, idxNombre),
                        Nacionalidad = ObtenerCampo(fields, idxNacionalidad),
                        Equipo = ObtenerCampo(fields, idxEquipo),
                        Posicion = NormalizarPosicion(ObtenerCampo(fields, idxPosicion)),
                        PrecioMercado = ParsearDecimalSeguro(ObtenerCampo(fields, idxValor)),
                        PrecioMaximo = ParsearDecimalSeguro(ObtenerCampo(fields, idxPrecioMax)),
                        Valor = ParsearDecimalSeguro(ObtenerCampo(fields, idxValor)),
                        AnoDebut = ParsearAnoDesdeCampo(ObtenerCampo(fields, idxDebut)),
                        Goles = ParsearIntSeguro(ObtenerCampo(fields, idxGoles)),
                        Partidos = ParsearLongSeguro(ObtenerCampo(fields, idxPartidos))
                    };

                    resultado.Add(j);
                }
                catch
                {
                    continue;
                }
            }

            return resultado;
        }

        private int BuscarIndice(string[] headers, params string[] posiblesNombres)
        {
            for (int i = 0; i < headers.Length; i++)
            {
                string h = headers[i]?.Trim().ToLowerInvariant() ?? "";
                foreach (var nombre in posiblesNombres)
                {
                    if (string.IsNullOrWhiteSpace(nombre)) continue;
                    if (h == nombre.ToLowerInvariant() || h.Contains(nombre.ToLowerInvariant()))
                        return i;
                }
            }
            return -1;
        }

        private string ObtenerCampo(string[] fields, int idx)
        {
            if (idx < 0 || idx >= fields.Length)
                return string.Empty;
            return fields[idx]?.Trim() ?? string.Empty;
        }

        private string NormalizarGenero(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return "Desconocido";
            var sep = raw.Contains(";") ? ';' : (raw.Contains(",") ? ',' : '|');
            var first = raw.Split(sep)[0];
            return first.Trim();
        }

        private string NormalizarPosicion(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return "Desconocido";
            var sep = raw.Contains(";") ? ';' : (raw.Contains(",") ? ',' : '|');
            var first = raw.Split(sep)[0];
            return first.Trim();
        }

        private decimal ParsearDecimalSeguro(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0m;
            s = s.Replace("$", "").Replace("€", "").Trim();
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v))
                return v;
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out v))
                return v;
            return 0m;
        }

        private int ParsearIntSeguro(string s)
        {
            if (int.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out var v))
                return v;
            if (int.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out v))
                return v;
            return 0;
        }

        private long ParsearLongSeguro(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;

            string cleaned = new string(s.Where(c => char.IsDigit(c)).ToArray());
            if (long.TryParse(cleaned, out var v))
                return v;
            return 0;
        }

        private int ParsearAnoDesdeCampo(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return 0;

            foreach (var token in s.Split(new[] { ' ', '/', '-', ',', '.' }, StringSplitOptions.RemoveEmptyEntries).Reverse())
            {
                if (token.Length == 4 && int.TryParse(token, out int y) && y > 1900 && y <= DateTime.Now.Year)
                    return y;
            }

            if (DateTime.TryParse(s, out DateTime dt))
                return dt.Year;
            return 0;
        }

        private void PrepararChart(string titulo)
        {
            if (chart1 == null)
            {
                chart1 = new Chart();
                chart1.Dock = DockStyle.Fill;
                if (panelInferior != null && !panelInferior.Controls.Contains(chart1))
                    panelInferior.Controls.Add(chart1);
            }

            chart1.Series.Clear();
            chart1.Titles.Clear();
            chart1.ChartAreas.Clear();
            chart1.Legends.Clear();

            chart1.Titles.Add(titulo);
            var area = new ChartArea("Area1");
            area.AxisX.Interval = 1;
            area.AxisX.LabelStyle.Angle = -45;
            chart1.ChartAreas.Add(area);
        }

        private void GenerarGraficaBarrasTopVentas()
        {
            try
            {
                if (!jugadores.Any())
                {
                    MessageBox.Show("Cargue primero los datos.", "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                // Top por Precio de Mercado
                PrepararChart("Top 10 - Jugadores por Precio de Mercado");
                var data = jugadores.OrderByDescending(j => j.PrecioMercado).Where(j => j.PrecioMercado > 0).Take(10).ToList();
                var s = new Series("PrecioMercado")
                {
                    ChartType = SeriesChartType.Column,
                    IsValueShownAsLabel = true,
                    LabelFormat = "C0"
                };
                foreach (var j in data)
                {
                    int ix = s.Points.AddXY(j.Nombre, (double)j.PrecioMercado);
                    s.Points[ix].ToolTip = $"{j.Nombre} - {j.Nacionalidad}: {j.PrecioMercado:C0}";
                }
                chart1.Series.Add(s);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar gráfica (Top PrecioMercado): {ex.Message}\n{ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void GenerarGraficaBarrasTopResenas()
        {
            try
            {
                if (!jugadores.Any())
                {
                    MessageBox.Show("Cargue primero los datos.", "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Top equipos por precio medio de mercado
                PrepararChart("Top 10 - Equipos por Precio de Mercado (promedio)");
                var data = jugadores.GroupBy(j => string.IsNullOrWhiteSpace(j.Equipo) ? "Desconocido" : j.Equipo)
                                     .Select(g => new { Equipo = g.Key, AvgPrecio = g.Average(x => (double)x.PrecioMercado) })
                                     .OrderByDescending(x => x.AvgPrecio)
                                     .Take(10)
                                     .ToList();

                var s = new Series("PrecioMedioEquipo")
                {
                    ChartType = SeriesChartType.Column,
                    IsValueShownAsLabel = true,
                    LabelFormat = "C0"
                };
                foreach (var e in data)
                {
                    int ix = s.Points.AddXY(e.Equipo, e.AvgPrecio);
                    s.Points[ix].ToolTip = $"{e.Equipo}: {e.AvgPrecio:C0}";
                }
                chart1.Series.Add(s);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar gráfica (Top equipos por precio): {ex.Message}\n{ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void GenerarGraficaPastelGenero()
        {
            try
            {
                if (!jugadores.Any())
                {
                    MessageBox.Show("Cargue primero los datos.", "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Distribución por nacionalidad
                PrepararChart("Distribución por Nacionalidad");
                var grupos = jugadores.GroupBy(j => string.IsNullOrWhiteSpace(j.Nacionalidad) ? "Desconocido" : j.Nacionalidad)
                                   .Select(g => new { Nacionalidad = g.Key, Count = g.Count() })
                                   .OrderByDescending(x => x.Count)
                                   .ToList();

                var s = new Series("Nacionalidades")
                {
                    ChartType = SeriesChartType.Pie,
                    IsValueShownAsLabel = false,
                    LabelFormat = "#PERCENT{P1}"
                };
                foreach (var g in grupos)
                {
                    var dp = new DataPoint();
                    dp.YValues = new double[] { g.Count };
                    dp.LegendText = g.Nacionalidad;
                    dp.Label = $"{g.Nacionalidad} ({g.Count}) - #PERCENT{{P1}}";
                    s.Points.Add(dp);
                }

                chart1.Series.Add(s);
                chart1.Legends.Clear();
                chart1.Legends.Add(new Legend("L") { Docking = Docking.Bottom });

                // Mostrar leyenda detallada fuera del gráfico
                MostrarLeyenda(grupos.Select(x => (label: x.Nacionalidad, count: x.Count)).ToList());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar gráfica (Nacionalidades): {ex.Message}\n{ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void GenerarGraficaPastelFreeVsPaid()
        {
            try
            {
                if (!jugadores.Any())
                {
                    MessageBox.Show("Cargue primero los datos.", "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Comparativa PrecioMercado vs PrecioMaximo para los top 10 jugadores por PrecioMercado
                PrepararChart("Precio Mercado vs Precio Máximo (Top 10)");
                var top = jugadores.OrderByDescending(j => j.PrecioMercado).Take(10).ToList();

                var s1 = new Series("PrecioMercado") { ChartType = SeriesChartType.Column, IsValueShownAsLabel = true, LabelFormat = "C0" };
                var s2 = new Series("PrecioMaximo") { ChartType = SeriesChartType.Column, IsValueShownAsLabel = true, LabelFormat = "C0" };

                foreach (var j in top)
                {
                    int ix1 = s1.Points.AddXY(j.Nombre, (double)j.PrecioMercado);
                    s1.Points[ix1].ToolTip = $"{j.Nombre} - Precio mercado: {j.PrecioMercado:C0}";
                    int ix2 = s2.Points.AddXY(j.Nombre, (double)j.PrecioMaximo);
                    s2.Points[ix2].ToolTip = $"{j.Nombre} - Precio máximo: {j.PrecioMaximo:C0}";
                }

                chart1.Series.Add(s1);
                chart1.Series.Add(s2);
                chart1.Legends.Clear();
                chart1.Legends.Add(new Legend("L") { Docking = Docking.Bottom });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar gráfica (Precio comparativo): {ex.Message}\n{ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerarGraficaLineJuegosPorAno()
        {
            try
            {
                if (!jugadores.Any())
                {
                    MessageBox.Show("Cargue primero los datos.", "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Top 10 por Precio Máximo
                PrepararChart("Top 10 - Jugadores por Precio Máximo");
                var data = jugadores.OrderByDescending(j => j.PrecioMaximo).Where(j => j.PrecioMaximo > 0).Take(10).ToList();

                var s = new Series("PrecioMaximo")
                {
                    ChartType = SeriesChartType.Column,
                    IsValueShownAsLabel = true,
                    LabelFormat = "C0"
                };

                foreach (var j in data)
                {
                    int ix = s.Points.AddXY(j.Nombre, (double)j.PrecioMaximo);
                    s.Points[ix].ToolTip = $"{j.Nombre} - {j.Equipo}: {j.PrecioMaximo:C0}";
                }

                chart1.Series.Add(s);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar gráfica (Top Precio Máximo): {ex.Message}\n{ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GenerarGraficaLinePrecioPromedioPorAno()
        {
            try
            {
                if (!jugadores.Any())
                {
                    MessageBox.Show("Cargue primero los datos.", "Sin datos", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                PrepararChart("Precio mercado promedio por año");
                var data = jugadores.Where(j => j.AnoDebut > 0)
                                 .GroupBy(j => j.AnoDebut)
                                 .Select(g => new { Ano = g.Key, AvgPrecio = g.Average(x => (double)x.PrecioMercado) })
                                 .OrderBy(x => x.Ano)
                                 .ToList();

                var s = new Series("PrecioPromedio")
                {
                    ChartType = SeriesChartType.Line,
                    BorderWidth = 2,
                    XValueType = ChartValueType.Int32,
                    IsValueShownAsLabel = true
                };
                foreach (var p in data)
                {
                    s.Points.AddXY(p.Ano, Math.Round(p.AvgPrecio, 2));
                }
                if (chart1.ChartAreas.Count > 0)
                    chart1.ChartAreas[0].AxisX.Interval = 1;
                chart1.Series.Add(s);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al generar gráfica (Valor promedio por año): {ex.Message}\n{ex}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarIndicadores()
        {


            var topJugador = jugadores.OrderByDescending(j => j.Partidos).FirstOrDefault();
            var topEquipo = jugadores.GroupBy(j => string.IsNullOrWhiteSpace(j.Equipo) ? "Desconocido" : j.Equipo)
                                     .Select(g => new { Equipo = g.Key, Goles = g.Sum(x => x.Goles) })
                                     .OrderByDescending(x => x.Goles)
                                     .FirstOrDefault();
            var topPosicion = jugadores.GroupBy(j => string.IsNullOrWhiteSpace(j.Posicion) ? "Desconocido" : j.Posicion)
                                  .OrderByDescending(g => g.Count())
                                  .FirstOrDefault()?.Key ?? "Desconocido";
            var topAno = jugadores.Where(j => j.AnoDebut > 0)
                                  .GroupBy(j => j.AnoDebut)
                                  .OrderByDescending(g => g.Count())
                                  .FirstOrDefault()?.Key ?? 0;
        }

         

        private void btnCargar_Click_1(object sender, EventArgs e)
        {
            CargarCsvYMostrar();
        }

        private void btnBarras_Click_1(object sender, EventArgs e)
        {
            GenerarGraficaBarrasTopVentas();
        }

        private void btnLineJuegosAno_Click_1(object sender, EventArgs e)
        {
            GenerarGraficaLineJuegosPorAno();
        }

        private void btnPastelFree_Click_1(object sender, EventArgs e)
        {
            GenerarGraficaPastelFreeVsPaid();
        }

        private void btnBarrasRes_Click_1(object sender, EventArgs e)
        {
            GenerarGraficaBarrasTopResenas();
        }

        private void btnPastelGenero_Click_1(object sender, EventArgs e)
        {
            GenerarGraficaPastelGenero();
        }

        private void btnLinePrecioAno_Click_1(object sender, EventArgs e)
        {
            GenerarGraficaLinePrecioPromedioPorAno();
        }
    }
}

