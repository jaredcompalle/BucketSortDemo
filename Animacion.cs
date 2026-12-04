using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace BucketSortDemo
{
    public enum StepKind { Scan, Info, Place, Sort, Output }

    /// <summary>Un paso de la animación (una operación del algoritmo).</summary>
    public class AnimStep
    {
        public StepKind Kind;
        public int Item = -1;    // índice del dato original (Scan, Place, Output)
        public int Bucket = -1;  // cubeta involucrada (Place, Sort, Output)
        public int Pos = -1;     // casilla de tmp (Place) o de la salida (Output)
        public int[] Order;      // orden de los datos de la cubeta después de ordenarla (Sort)
        public string Text;      // descripción del paso
    }

    /// <summary>Lista de pasos ya calculada, lista para reproducirse.</summary>
    public class AnimPlan
    {
        public string[] Items;
        public int N { get { return Items.Length; } }
        public int TotalBuckets;
        public int[] Columns;                                   // cubetas que se dibujan
        public Dictionary<int, int> ColPos = new Dictionary<int, int>();
        public int MaxBucketLen;
        public List<AnimStep> Steps = new List<AnimStep>();
        public string Result;
    }

    /// <summary>
    /// Recorre el mismo algoritmo que BucketSorter (mismas fórmulas de índice) pero en vez de
    /// ordenar solo, registra cada operación para poder dibujarla paso a paso.
    /// </summary>
    public static class AnimBuilder
    {
        private static string F(double v) => v.ToString("G6", CultureInfo.InvariantCulture);

        public static AnimPlan Build<T>(T[] data, Func<T, double> key, IComparer<T> comparer,
                                        Func<T, string> fmt, bool desc, KeyMode mode)
        {
            int n = data.Length;
            var plan = new AnimPlan { Items = data.Select(fmt).ToArray() };
            double[] keys = data.Select(key).ToArray();

            // 1. Clave de cada dato, mínimo y máximo
            double min = double.MaxValue, max = double.MinValue;
            for (int i = 0; i < n; i++)
            {
                if (keys[i] < min) min = keys[i];
                if (keys[i] > max) max = keys[i];
                plan.Steps.Add(new AnimStep
                {
                    Kind = StepKind.Scan, Item = i,
                    Text = $"Dato {plan.Items[i]}: clave = {F(keys[i])} → min = {F(min)} · max = {F(max)}"
                });
            }

            // 2. Cantidad de cubetas
            int bucketCount;
            long minInt = 0;
            double range = max - min;
            string cuenta;
            if (mode == KeyMode.Uniform)
            {
                bucketCount = (min == max) ? 1 : n;
                cuenta = $"Cantidad de cubetas = n = {bucketCount}";
            }
            else
            {
                double minF = Math.Floor(min), maxF = Math.Floor(max);
                double size = maxF - minF + 1;
                if (size > Config.MaxBuckets)
                    throw new InvalidOperationException(
                        $"El rango de claves enteras necesita {size:N0} cubetas (máximo {Config.MaxBuckets:N0}). " +
                        "Usa claves uniformes para este conjunto de datos.");
                bucketCount = (int)size;
                minInt = (long)minF;
                cuenta = $"Cantidad de cubetas = ⌊{F(max)}⌋ − ⌊{F(min)}⌋ + 1 = {bucketCount}";
            }
            plan.TotalBuckets = bucketCount;
            plan.Steps.Add(new AnimStep { Kind = StepKind.Info, Text = cuenta });

            // 3. Índice de cada dato, conteo y posiciones iniciales
            int[] idx = new int[n];
            int[] start = new int[bucketCount + 1];
            for (int i = 0; i < n; i++)
            {
                int b;
                if (mode == KeyMode.Uniform)
                    b = (min == max) ? 0 : (int)((keys[i] - min) / range * (n - 1));
                else
                    b = (int)((long)Math.Floor(keys[i]) - minInt);
                if (b < 0) b = 0;
                if (b > bucketCount - 1) b = bucketCount - 1;
                idx[i] = b;
                start[b + 1]++;
            }
            for (int b = 0; b < bucketCount; b++) start[b + 1] += start[b];
            plan.Steps.Add(new AnimStep
            {
                Kind = StepKind.Info,
                Text = "Se cuenta cuántos datos van a cada cubeta y se calcula la posición inicial de cada una (inicio)"
            });

            // 4. Colocar cada dato en su cubeta, uno por uno
            int[] pos = new int[bucketCount];
            Array.Copy(start, pos, bucketCount);
            var contents = new Dictionary<int, List<int>>();
            for (int i = 0; i < n; i++)
            {
                int b = idx[i];
                int p = pos[b]++;
                string formula;
                if (mode == KeyMode.Uniform)
                    formula = (min == max) ? "todas las claves son iguales"
                            : $"⌊({F(keys[i])} − {F(min)}) / {F(range)} × {n - 1}⌋";
                else
                    formula = $"⌊{F(keys[i])}⌋ − ⌊{F(min)}⌋";

                plan.Steps.Add(new AnimStep
                {
                    Kind = StepKind.Place, Item = i, Bucket = b, Pos = p,
                    Text = $"Dato {plan.Items[i]}: idx = {formula} = {b} → cubeta {b}, casilla tmp[{p}]"
                });
                if (!contents.TryGetValue(b, out var lst)) contents[b] = lst = new List<int>();
                lst.Add(i);
            }

            var usedAsc = contents.Keys.OrderBy(b => b).ToList();
            plan.MaxBucketLen = contents.Values.Max(l => l.Count);

            // 5. Ordenar cada cubeta que tenga más de un dato
            plan.Steps.Add(new AnimStep
            {
                Kind = StepKind.Info,
                Text = "Cada cubeta con más de un dato se ordena con Array.Sort; las de un solo dato se omiten"
            });
            foreach (int b in usedAsc)
            {
                var l = contents[b];
                if (l.Count < 2) continue;
                int[] order = l.OrderBy(k => data[k], comparer).ToArray();
                plan.Steps.Add(new AnimStep
                {
                    Kind = StepKind.Sort, Bucket = b, Order = order,
                    Text = $"Array.Sort a la cubeta {b} ({l.Count} datos): " +
                           string.Join(", ", l.Select(k => plan.Items[k])) + " → " +
                           string.Join(", ", order.Select(k => plan.Items[k]))
                });
                contents[b] = order.ToList();
            }

            // 6. Unir las cubetas en orden (al revés si es descendente)
            plan.Steps.Add(new AnimStep
            {
                Kind = StepKind.Info,
                Text = desc ? "Unir: se recorren las cubetas de la última a la primera y cada una de atrás hacia adelante"
                            : "Unir: se recorren las cubetas de la primera a la última"
            });
            var final = new List<int>();
            var outOrder = desc ? Enumerable.Reverse(usedAsc).ToList() : usedAsc;
            int j = 0;
            foreach (int b in outOrder)
            {
                IEnumerable<int> items = desc ? Enumerable.Reverse(contents[b]) : contents[b];
                foreach (int it in items)
                {
                    plan.Steps.Add(new AnimStep
                    {
                        Kind = StepKind.Output, Item = it, Bucket = b, Pos = j,
                        Text = $"Unir: {plan.Items[it]} de la cubeta {b} → salida[{j}]"
                    });
                    final.Add(it);
                    j++;
                }
            }
            plan.Result = string.Join(", ", final.Select(i => plan.Items[i]));

            // Columnas a dibujar: todas si son pocas; si no, solo las que reciben datos
            plan.Columns = bucketCount <= 40 ? Enumerable.Range(0, bucketCount).ToArray() : usedAsc.ToArray();
            for (int c = 0; c < plan.Columns.Length; c++) plan.ColPos[plan.Columns[c]] = c;

            return plan;
        }
    }

    /// <summary>Panel que dibuja el estado de la animación: datos, cubetas y salida.</summary>
    public class VizPanel : Panel
    {
        public AnimPlan Plan;
        public int Step;          // pasos ya terminados
        public double Progress;   // avance (0..1) del paso en curso

        private static readonly Font FCell = new Font("Segoe UI", 9f);
        private static readonly Font FSmall = new Font("Segoe UI", 8f);
        private static readonly Font FLabel = new Font("Segoe UI", 9f, FontStyle.Bold);
        private static readonly StringFormat Centro = new StringFormat
        {
            Alignment = StringAlignment.Center,
            LineAlignment = StringAlignment.Center,
            Trimming = StringTrimming.EllipsisCharacter,
            FormatFlags = StringFormatFlags.NoWrap
        };

        public VizPanel()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
        }

        private static void Celda(Graphics g, RectangleF r, string t, Color fill, Color border)
        {
            using (var b = new SolidBrush(fill)) g.FillRectangle(b, r);
            using (var p = new Pen(border)) g.DrawRectangle(p, r.X, r.Y, r.Width, r.Height);
            if (t != null && r.Width >= 24 && r.Height >= 14)
                g.DrawString(t, FCell, Brushes.Black, r, Centro);
        }

        private static RectangleF Lerp(RectangleF a, RectangleF b, float t)
        {
            return new RectangleF(a.X + (b.X - a.X) * t, a.Y + (b.Y - a.Y) * t,
                                  a.Width + (b.Width - a.Width) * t, a.Height + (b.Height - a.Height) * t);
        }

        private static void Aplicar(AnimStep st, bool[] placed, ref int scanned,
                                    Dictionary<int, List<int>> cont, int[] outItems)
        {
            switch (st.Kind)
            {
                case StepKind.Scan:
                    scanned = st.Item + 1;
                    break;
                case StepKind.Place:
                    placed[st.Item] = true;
                    if (!cont.TryGetValue(st.Bucket, out var l)) cont[st.Bucket] = l = new List<int>();
                    l.Add(st.Item);
                    break;
                case StepKind.Sort:
                    cont[st.Bucket] = st.Order.ToList();
                    break;
                case StepKind.Output:
                    cont[st.Bucket].Remove(st.Item);
                    outItems[st.Pos] = st.Item;
                    break;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            if (Plan == null)
            {
                g.DrawString("Pulsa «Animar» para ver cómo se ordenan los datos paso a paso.",
                             new Font("Segoe UI", 11f), Brushes.Gray, 16, Height / 2f - 10);
                return;
            }

            int n = Plan.N;
            var steps = Plan.Steps;

            // Estado: se reproducen los pasos ya terminados
            var placed = new bool[n];
            int scanned = 0;
            var cont = new Dictionary<int, List<int>>();
            var outItems = new int[n];
            for (int i = 0; i < n; i++) outItems[i] = -1;
            int upto = Math.Min(Step, steps.Count);
            for (int s = 0; s < upto; s++) Aplicar(steps[s], placed, ref scanned, cont, outItems);

            AnimStep cur = Step < steps.Count ? steps[Step] : null;
            if (cur != null && cur.Kind == StepKind.Sort && Progress >= 0.5)
                cont[cur.Bucket] = cur.Order.ToList();
            float t = (float)(Progress * Progress * (3 - 2 * Progress));

            // Geometría
            const float M = 12f;
            float W = Math.Max(50f, Width - 2 * M);
            float cw = Math.Min(64f, W / n);
            const float ch = 30f;
            float yIn = 24f;
            float yOut = Height - ch - 8f;
            float bTop = yIn + ch + 26f;
            float bBottom = yOut - 24f;
            int cols = Plan.Columns.Length;
            float colW = W / cols;
            float itemH = Math.Max(5f, Math.Min(26f, (bBottom - bTop - 18f) / Math.Max(1, Plan.MaxBucketLen)));

            Func<int, RectangleF> inRect = i => new RectangleF(M + i * cw, yIn, cw - 2, ch);
            Func<int, RectangleF> outRect = j => new RectangleF(M + j * cw, yOut, cw - 2, ch);
            Func<int, RectangleF> colRect = c => new RectangleF(M + c * colW, bTop, colW - 2, bBottom - bTop);
            Func<RectangleF, int, RectangleF> slot = (rc, k) =>
                new RectangleF(rc.X + 2, rc.Bottom - 16 - (k + 1) * itemH, rc.Width - 4, itemH - 1);

            // Rótulos
            g.DrawString("Datos", FLabel, Brushes.Black, M, 4);
            bool todas = cols == Plan.TotalBuckets;
            g.DrawString($"Cubetas ({Plan.TotalBuckets:N0} en total" +
                         (todas ? ")" : "; se dibujan solo las que reciben datos)"),
                         FLabel, Brushes.Black, M, yIn + ch + 6);
            g.DrawString("Salida", FLabel, Brushes.Black, M, yOut - 20);

            // Cubetas y su contenido
            bool ordenando = cur != null && cur.Kind == StepKind.Sort;
            for (int c = 0; c < cols; c++)
            {
                int b = Plan.Columns[c];
                RectangleF rc = colRect(c);
                bool hot = cur != null && cur.Bucket == b &&
                           (cur.Kind == StepKind.Place || cur.Kind == StepKind.Sort || cur.Kind == StepKind.Output);
                Celda(g, rc, null, hot ? Color.FromArgb(255, 244, 214) : Color.FromArgb(244, 246, 249),
                      hot ? Color.Orange : Color.LightGray);
                if (colW >= 18)
                    g.DrawString(b.ToString(), FSmall, Brushes.DimGray,
                                 new RectangleF(rc.X, rc.Bottom - 15, rc.Width, 15), Centro);

                if (!cont.TryGetValue(b, out var lst)) continue;
                for (int k = 0; k < lst.Count; k++)
                {
                    int it = lst[k];
                    if (cur != null && cur.Kind == StepKind.Output && cur.Item == it) continue; // va volando
                    bool sorting = ordenando && cur.Bucket == b;
                    Celda(g, slot(rc, k), Plan.Items[it],
                          sorting ? Color.FromArgb(255, 216, 184) : Color.FromArgb(207, 233, 229),
                          Color.FromArgb(15, 118, 110));
                }
            }

            // Fila de datos
            for (int i = 0; i < n; i++)
            {
                Color fill = placed[i] ? Color.Gainsboro
                           : i < scanned ? Color.FromArgb(255, 249, 196)
                           : Color.FromArgb(221, 235, 255);
                if (cur != null && cur.Kind == StepKind.Scan && cur.Item == i) fill = Color.Gold;
                if (cur != null && cur.Kind == StepKind.Place && cur.Item == i) fill = Color.Gainsboro;
                Celda(g, inRect(i), Plan.Items[i], fill, Color.SteelBlue);
            }

            // Fila de salida
            for (int j = 0; j < n; j++)
            {
                bool lleno = outItems[j] >= 0;
                Celda(g, outRect(j), lleno ? Plan.Items[outItems[j]] : null,
                      lleno ? Color.FromArgb(200, 240, 200) : Color.White,
                      lleno ? Color.SeaGreen : Color.LightGray);
            }

            // Dato en vuelo
            if (cur != null && cur.Kind == StepKind.Place)
            {
                RectangleF rc = colRect(Plan.ColPos[cur.Bucket]);
                int k = cont.TryGetValue(cur.Bucket, out var l) ? l.Count : 0;
                Celda(g, Lerp(inRect(cur.Item), slot(rc, k), t), Plan.Items[cur.Item], Color.Orange, Color.DarkOrange);
            }
            else if (cur != null && cur.Kind == StepKind.Output)
            {
                RectangleF rc = colRect(Plan.ColPos[cur.Bucket]);
                int k = Math.Max(0, cont[cur.Bucket].IndexOf(cur.Item));
                Celda(g, Lerp(slot(rc, k), outRect(cur.Pos), t), Plan.Items[cur.Item], Color.Orange, Color.DarkOrange);
            }
        }
    }
}
