using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BucketSortDemo
{
    public partial class MainForm : Form
    {
        private readonly Random _rnd = new Random();
        private const int NDemo = 20;

        private static readonly string[] Palabras =
        {
            "manzana", "Zorro", "casa", "Árbol", "perro", "gato", "luna", "sol", "mesa", "naranja",
            "Beta", "alfa", "gamma", "delta", "pera", "uva", "kiwi", "limón", "banco", "cielo",
            "tierra", "fuego", "agua", "viento", "queso", "yogur", "avión", "bola", "carro", "dado"
        };

        public MainForm()
        {
            InitializeComponent();

            foreach (var c in new[] { colN, colBucket, colArray, colCubetas, colUsadas, colMayor, colOps })
                c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            cboClaves.SelectedIndex = 0;
            cboTipo.SelectedIndex = 0;   // dispara GenerarAleatorio()
        }

        private KeyMode ModoActual => cboClaves.SelectedIndex == 1 ? KeyMode.Integer : KeyMode.Uniform;

        // ------------------------------------------------------------
        // Eventos
        // ------------------------------------------------------------
        private void cboTipo_SelectedIndexChanged(object sender, EventArgs e) => GenerarAleatorio();
        private void cboClaves_SelectedIndexChanged(object sender, EventArgs e) => ActualizarFormula();
        private void btnOrdenar_Click(object sender, EventArgs e) => Ordenar();
        private void btnAleatorio_Click(object sender, EventArgs e) => GenerarAleatorio();

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtEntrada.Clear();
            txtSalida.Clear();
            txtCubetas.Clear();
            lblInfo.Text = "";
            lblCasoInfo.Text = "";
        }

        // Casos de ejemplo (pocos datos: se ven las cubetas)
        private void btnMejor_Click(object sender, EventArgs e) => CasoEjemplo(Caso.Mejor);
        private void btnPromedio_Click(object sender, EventArgs e) => CasoEjemplo(Caso.Promedio);
        private void btnPeor_Click(object sender, EventArgs e) => CasoEjemplo(Caso.Peor);

        // Mediciones (muchos datos)
        private async void btnMedMejor_Click(object sender, EventArgs e) => await MedirAsync(Caso.Mejor);
        private async void btnMedProm_Click(object sender, EventArgs e) => await MedirAsync(Caso.Promedio);
        private async void btnMedPeor_Click(object sender, EventArgs e) => await MedirAsync(Caso.Peor);
        private async void btnMedTodos_Click(object sender, EventArgs e) =>
            await MedirAsync(Caso.Mejor, Caso.Promedio, Caso.Peor);

        private void btnLimpiarMed_Click(object sender, EventArgs e) => gridMed.Rows.Clear();

        // ------------------------------------------------------------
        // Textos descriptivos
        // ------------------------------------------------------------
        private void ActualizarFormula()
        {
            lblFormula.Text = ModoActual == KeyMode.Uniform
                ? "Claves uniformes: se crean n cubetas y el índice es  (x − min) / (max − min) × (n − 1).  " +
                  "Ideal si los datos están repartidos de forma pareja."
                : "Claves enteras: una cubeta por cada valor entero y el índice es  ⌊x⌋ − ⌊min⌋  " +
                  "(cubetas = ⌊max⌋ − ⌊min⌋ + 1).  Ideal si el rango de valores es pequeño.";
        }

        private string Describir(Caso caso)
        {
            int tipo = cboTipo.SelectedIndex;

            if (ModoActual == KeyMode.Uniform)
            {
                switch (caso)
                {
                    case Caso.Mejor:
                        return "MEJOR CASO: los datos están repartidos de forma pareja, cubetas de ~1 elemento → O(n).";
                    case Caso.Promedio:
                        return "CASO PROMEDIO: datos aleatorios; las cubetas quedan pequeñas → casi O(n).";
                    default:
                        return "PEOR CASO: datos concentrados más un valor atípico muy lejano; casi todo cae en " +
                               "UNA sola cubeta → O(n log n) (el costo de ordenar esa cubeta).";
                }
            }

            switch (caso)
            {
                case Caso.Mejor:
                    return tipo == 2
                        ? "MEJOR CASO: las iniciales están repartidas parejo entre las letras; cubetas de tamaño similar."
                        : "MEJOR CASO: el rango de valores es parecido a n; cubetas de ~1 elemento → O(n).";
                case Caso.Promedio:
                    return tipo == 2
                        ? "CASO PROMEDIO: las iniciales están sesgadas hacia las primeras letras; cubetas desiguales."
                        : "CASO PROMEDIO: rango moderado (≈ 2n); pocos elementos por cubeta.";
                default:
                    if (tipo == 0)
                        return "PEOR CASO: rango enorme (hasta 2,000,000 de claves) con pocos datos; " +
                               "millones de cubetas vacías → O(n + rango).";
                    if (tipo == 1)
                        return "PEOR CASO: todos los decimales tienen la misma parte entera; " +
                               "todo cae en UNA sola cubeta → O(n log n).";
                    return "PEOR CASO: casi todas las palabras empiezan con la misma letra; " +
                           "casi todo cae en UNA sola cubeta → O(n log n).";
            }
        }

        // ------------------------------------------------------------
        // Datos de ejemplo
        // ------------------------------------------------------------
        private void GenerarAleatorio()
        {
            DetenerAnim();
            ActualizarFormula();
            lblCasoInfo.Text = "";
            int cnt = (int)nudCantidad.Value;
            var items = new List<string>(cnt);

            switch (cboTipo.SelectedIndex)
            {
                case 0:
                    for (int i = 0; i < cnt; i++) items.Add(_rnd.Next(-cnt, 2 * cnt + 1).ToString());
                    break;
                case 1:
                    for (int i = 0; i < cnt; i++)
                        items.Add(Math.Round(_rnd.NextDouble() * (3.0 * cnt) - cnt, 2).ToString(CultureInfo.InvariantCulture));
                    break;
                default:
                    if (cnt <= Palabras.Length)
                        for (int i = 0; i < cnt; i++) items.Add(Palabras[_rnd.Next(Palabras.Length)]);
                    else
                        items.AddRange(Generador.Palabras(cnt, Caso.Mejor, _rnd));
                    break;
            }

            txtEntrada.Text = string.Join(", ", items);
            txtSalida.Clear();
            txtCubetas.Clear();
            lblInfo.Text = "";
        }

        private void CasoEjemplo(Caso caso)
        {
            KeyMode modo = ModoActual;
            string texto;

            switch (cboTipo.SelectedIndex)
            {
                case 0:
                    texto = string.Join(", ", Generador.Enteros(NDemo, caso, modo, _rnd));
                    break;
                case 1:
                    texto = string.Join(", ", Generador.Decimales(NDemo, caso, modo, _rnd)
                        .Select(x => Math.Round(x, 3).ToString(CultureInfo.InvariantCulture)));
                    break;
                default:
                    texto = string.Join(", ", Generador.Palabras(NDemo, caso, _rnd));
                    break;
            }

            txtEntrada.Text = texto;
            Ordenar();
            lblCasoInfo.Text = Describir(caso);
        }

        // ------------------------------------------------------------
        // Ordenamiento con visualización de cubetas
        // ------------------------------------------------------------
        private void Ordenar()
        {
            bool desc = rbDesc.Checked;
            KeyMode modo = ModoActual;
            string texto = txtEntrada.Text;

            try
            {
                switch (cboTipo.SelectedIndex)
                {
                    case 0: // Enteros
                        Ejecutar(Separar(texto).Select(ParseEntero).ToArray(),
                                 x => (double)x, Comparer<long>.Default,
                                 x => x.ToString(), n => $"Clave {n}", desc, modo);
                        break;

                    case 1: // Decimales
                        Ejecutar(Separar(texto).Select(ParseDecimal).ToArray(),
                                 x => x, Comparer<double>.Default,
                                 x => x.ToString(CultureInfo.InvariantCulture),
                                 n => $"[{n}, {n + 1})", desc, modo);
                        break;

                    default: // Palabras
                        Ejecutar(Separar(texto).ToArray(),
                                 modo == KeyMode.Uniform
                                     ? (Func<string, double>)KeyHelpers.WordKey
                                     : KeyHelpers.WordFirstCharKey,
                                 StringComparer.OrdinalIgnoreCase,
                                 x => x, n => $"Inicial '{(char)n}'", desc, modo);
                        break;
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Rango demasiado grande", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Ejecutar<T>(T[] datos, Func<T, double> key, IComparer<T> comparer,
                                 Func<T, string> fmt, Func<long, string> etiquetaEntera,
                                 bool desc, KeyMode modo)
        {
            var sorter = new BucketSorter<T>();
            var sw = Stopwatch.StartNew();
            SortResult<T> r = sorter.Sort(datos, key, comparer, desc, modo, etiquetaEntera);
            sw.Stop();

            txtSalida.Text = string.Join(", ", datos.Select(fmt));

            var sb = new StringBuilder();
            foreach (var b in r.Buckets)
                sb.AppendLine($"{b.Label,-22}: [ {string.Join(", ", b.Items.Select(fmt))} ]");
            txtCubetas.Text = sb.ToString();

            lblInfo.Text = $"{datos.Length} elementos | " +
                           $"{(modo == KeyMode.Uniform ? "claves uniformes" : "claves enteras")} | " +
                           $"{r.TotalBuckets:N0} cubetas ({r.UsedBuckets:N0} con datos, la mayor tiene {r.LargestBucket:N0}) | " +
                           $"≈ {r.Cost:N0} operaciones | " +
                           $"{(desc ? "descendente" : "ascendente")} | " +
                           $"{sw.Elapsed.TotalMilliseconds:F4} ms";
        }

        // ------------------------------------------------------------
        // Mediciones con muchos datos (se ejecutan en segundo plano)
        // ------------------------------------------------------------
        private void SetOcupado(bool ocupado)
        {
            top.Enabled = !ocupado;
            panelCasos.Enabled = !ocupado;
            panelMedicion.Enabled = !ocupado;
            panelAnim.Enabled = !ocupado;
            UseWaitCursor = ocupado;
        }

        private async Task MedirAsync(params Caso[] casos)
        {
            int n = (int)nudN.Value;
            int tipo = cboTipo.SelectedIndex;
            KeyMode modo = ModoActual;
            bool desc = rbDesc.Checked;

            SetOcupado(true);
            try
            {
                foreach (Caso caso in casos)
                {
                    lblCasoInfo.Text = Describir(caso);
                    lblInfo.Text = $"Generando y midiendo el caso {caso.ToString().ToLower()} con {n:N0} datos...";

                    Medicion m = await Task.Run(() => Medir(tipo, modo, caso, n, desc));
                    AgregarFila(m);
                }

                lblInfo.Text = "Medición terminada. Tiempo = mejor de varias corridas con los buffers ya reservados " +
                               "(sin contar reserva de memoria ni calentamiento). " +
                               "\"Operaciones\" es una estimación teórica: n + cubetas + Σ len·log₂(len).";
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Rango demasiado grande", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (OutOfMemoryException)
            {
                MessageBox.Show("No hay memoria suficiente para este N. Prueba con un valor menor.",
                                "Memoria insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error en la medición", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                SetOcupado(false);
            }
        }

        private void AgregarFila(Medicion m)
        {
            int idx = gridMed.Rows.Add(m.Datos, m.Claves, m.Caso, m.N.ToString("N0"), m.Orden,
                                       m.BucketMs.ToString("N3"), m.ArrayMs.ToString("N3"),
                                       m.TotalCubetas.ToString("N0"), m.CubetasUsadas.ToString("N0"),
                                       m.CubetaMayor.ToString("N0"), m.Operaciones.ToString("N0"),
                                       m.Correcto ? "Sí" : "NO");

            Color fondo = m.Caso == "Mejor" ? Color.Honeydew
                        : m.Caso == "Peor" ? Color.MistyRose
                        : Color.LemonChiffon;
            gridMed.Rows[idx].DefaultCellStyle.BackColor = fondo;
            gridMed.FirstDisplayedScrollingRowIndex = idx;
        }

        // Se ejecuta fuera del hilo de la interfaz: no toca controles.
        private static Medicion Medir(int tipo, KeyMode modo, Caso caso, int n, bool desc)
        {
            var rnd = new Random();

            switch (tipo)
            {
                case 0:
                    return MedirDatos("Enteros", Generador.Enteros(n, caso, modo, rnd),
                                      x => (double)x, Comparer<long>.Default, modo, caso, desc);
                case 1:
                    return MedirDatos("Decimales", Generador.Decimales(n, caso, modo, rnd),
                                      x => x, Comparer<double>.Default, modo, caso, desc);
                default:
                    return MedirDatos("Palabras", Generador.Palabras(n, caso, rnd),
                                      modo == KeyMode.Uniform
                                          ? (Func<string, double>)KeyHelpers.WordKey
                                          : KeyHelpers.WordFirstCharKey,
                                      StringComparer.OrdinalIgnoreCase, modo, caso, desc);
            }
        }

        private static Medicion MedirDatos<T>(string nombre, T[] original, Func<T, double> key,
                                              IComparer<T> cmp, KeyMode modo, Caso caso, bool desc)
        {
            int n = original.Length;
            var sorter = new BucketSorter<T>();   // se reutiliza: sus buffers se reservan en el calentamiento

            // Calentamiento (no se mide): JIT + reserva de buffers con el tamaño real
            int calentamientos = n <= 100_000 ? 3 : 1;
            for (int w = 0; w < calentamientos; w++)
            {
                sorter.Sort((T[])original.Clone(), key, cmp, desc, modo, null, false);
                Array.Sort((T[])original.Clone(), cmp);
            }

            int repeticiones = n <= 100_000 ? 10 : n <= 500_000 ? 5 : 3;
            double mejorBucket = double.MaxValue, mejorArray = double.MaxValue;
            SortResult<T> res = null;
            T[] ordenado = null, referencia = null;

            for (int r = 0; r < repeticiones; r++)
            {
                // Las copias y la limpieza de memoria quedan FUERA del cronómetro
                T[] copiaB = (T[])original.Clone();
                T[] copiaA = (T[])original.Clone();
                GC.Collect();
                GC.WaitForPendingFinalizers();

                var sw = Stopwatch.StartNew();
                res = sorter.Sort(copiaB, key, cmp, desc, modo, null, false);
                sw.Stop();
                mejorBucket = Math.Min(mejorBucket, sw.Elapsed.TotalMilliseconds);

                sw.Restart();
                Array.Sort(copiaA, cmp);
                sw.Stop();
                mejorArray = Math.Min(mejorArray, sw.Elapsed.TotalMilliseconds);

                ordenado = copiaB;
                referencia = copiaA;
            }

            return new Medicion
            {
                Datos = nombre,
                Claves = modo == KeyMode.Uniform ? "Uniformes" : "Enteras",
                Caso = caso == Caso.Mejor ? "Mejor" : caso == Caso.Peor ? "Peor" : "Promedio",
                Orden = desc ? "Desc" : "Asc",
                N = n,
                BucketMs = mejorBucket,
                ArrayMs = mejorArray,
                TotalCubetas = res.TotalBuckets,
                CubetasUsadas = res.UsedBuckets,
                CubetaMayor = res.LargestBucket,
                Operaciones = res.Cost,
                Correcto = Coinciden(ordenado, referencia, cmp, desc)
            };
        }

        /// <summary>Compara el resultado de Bucket Sort con el de Array.Sort (invertido si es descendente).</summary>
        private static bool Coinciden<T>(T[] obtenido, T[] referenciaAsc, IComparer<T> cmp, bool desc)
        {
            int n = obtenido.Length;
            for (int i = 0; i < n; i++)
            {
                T esperado = desc ? referenciaAsc[n - 1 - i] : referenciaAsc[i];
                if (cmp.Compare(obtenido[i], esperado) != 0) return false;
            }
            return true;
        }

        // ------------------------------------------------------------
        // Animación paso a paso
        // ------------------------------------------------------------
        private const int MaxAnim = 200;
        // Duración de cada paso (ms) para velocidades 1..10
        private static readonly int[] DuracionMs = { 2000, 1200, 800, 500, 300, 180, 100, 50, 20, 8 };

        private AnimPlan _plan;
        private int _paso;
        private double _avance;

        private void btnAnimar_Click(object sender, EventArgs e) => Animar();

        private void btnPausa_Click(object sender, EventArgs e)
        {
            if (_plan == null) return;
            if (timerAnim.Enabled)
            {
                timerAnim.Stop();
                btnPausa.Text = "Continuar";
            }
            else if (_paso < _plan.Steps.Count)
            {
                timerAnim.Start();
                btnPausa.Text = "Pausa";
            }
        }

        private void btnPaso_Click(object sender, EventArgs e)
        {
            if (_plan == null) return;
            timerAnim.Stop();
            btnPausa.Text = "Continuar";
            _avance = 0;
            if (_paso < _plan.Steps.Count) _paso++;
            if (_paso >= _plan.Steps.Count) FinAnim(); else MostrarPaso();
        }

        private void btnDetener_Click(object sender, EventArgs e) => DetenerAnim();

        private void trkVel_ValueChanged(object sender, EventArgs e) =>
            lblVelVal.Text = $"{trkVel.Value} / 10";

        private void timerAnim_Tick(object sender, EventArgs e)
        {
            if (_plan == null) { timerAnim.Stop(); return; }

            _avance += timerAnim.Interval / (double)DuracionMs[trkVel.Value - 1];
            int total = _plan.Steps.Count;
            while (_avance >= 1 && _paso < total)
            {
                _paso++;
                _avance -= 1;
            }

            if (_paso >= total) FinAnim(); else MostrarPaso();
        }

        private void MostrarPaso()
        {
            viz.Step = _paso;
            viz.Progress = _avance;
            lblPaso.Text = $"Paso {_paso + 1} de {_plan.Steps.Count}: {_plan.Steps[_paso].Text}";
            viz.Invalidate();
        }

        private void FinAnim()
        {
            timerAnim.Stop();
            _paso = _plan.Steps.Count;
            _avance = 0;
            viz.Step = _paso;
            viz.Progress = 0;
            viz.Invalidate();
            lblPaso.Text = $"Listo: los {_plan.N} datos quedaron ordenados.";
            txtSalida.Text = _plan.Result;
            btnPausa.Text = "Pausa";
        }

        private void DetenerAnim()
        {
            timerAnim.Stop();
            _plan = null;
            viz.Plan = null;
            viz.Invalidate();
            lblPaso.Text = "";
            btnPausa.Text = "Pausa";
        }

        private bool HayCupo(int n)
        {
            if (n == 0)
            {
                MessageBox.Show("No hay datos para animar.", "Animación", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            if (n > MaxAnim)
            {
                MessageBox.Show($"Para animar se permiten hasta {MaxAnim} datos (hay {n:N0}). " +
                                "Baja la cantidad aleatoria, o usa «Ordenar» para ordenar sin animación.",
                                "Demasiados datos para animar", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            return true;
        }

        private void Animar()
        {
            DetenerAnim();
            bool desc = rbDesc.Checked;
            KeyMode modo = ModoActual;
            string texto = txtEntrada.Text;

            try
            {
                AnimPlan plan;
                switch (cboTipo.SelectedIndex)
                {
                    case 0:
                    {
                        long[] d = Separar(texto).Select(ParseEntero).ToArray();
                        if (!HayCupo(d.Length)) return;
                        plan = AnimBuilder.Build(d, x => (double)x, Comparer<long>.Default,
                                                 x => x.ToString(), desc, modo);
                        break;
                    }
                    case 1:
                    {
                        double[] d = Separar(texto).Select(ParseDecimal).ToArray();
                        if (!HayCupo(d.Length)) return;
                        plan = AnimBuilder.Build(d, x => x, Comparer<double>.Default,
                                                 x => x.ToString(CultureInfo.InvariantCulture), desc, modo);
                        break;
                    }
                    default:
                    {
                        string[] d = Separar(texto).ToArray();
                        if (!HayCupo(d.Length)) return;
                        plan = AnimBuilder.Build(d,
                                                 modo == KeyMode.Uniform
                                                     ? (Func<string, double>)KeyHelpers.WordKey
                                                     : KeyHelpers.WordFirstCharKey,
                                                 StringComparer.OrdinalIgnoreCase, x => x, desc, modo);
                        break;
                    }
                }

                _plan = plan;
                _paso = 0;
                _avance = 0;
                viz.Plan = plan;
                viz.Step = 0;
                viz.Progress = 0;
                btnPausa.Text = "Pausa";
                MostrarPaso();
                timerAnim.Start();
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Dato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Rango demasiado grande", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // ------------------------------------------------------------
        // Lectura de datos
        // ------------------------------------------------------------
        private static IEnumerable<string> Separar(string texto) =>
            texto.Split(new[] { ',', ';', ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);

        private static long ParseEntero(string s)
        {
            if (!long.TryParse(s, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long v))
                throw new FormatException($"\"{s}\" no es un entero válido.");
            return v;
        }

        private static double ParseDecimal(string s)
        {
            if (!double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out double v)
                || double.IsNaN(v) || double.IsInfinity(v))
                throw new FormatException($"\"{s}\" no es un decimal válido (usa punto, ej. 3.14).");
            return v;
        }
    }
}
