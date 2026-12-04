namespace BucketSortDemo
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.scrollHost = new System.Windows.Forms.Panel();
            this.root = new System.Windows.Forms.TableLayoutPanel();
            this.top = new System.Windows.Forms.FlowLayoutPanel();
            this.lblTipo = new System.Windows.Forms.Label();
            this.cboTipo = new System.Windows.Forms.ComboBox();
            this.lblClaves = new System.Windows.Forms.Label();
            this.cboClaves = new System.Windows.Forms.ComboBox();
            this.grpOrden = new System.Windows.Forms.FlowLayoutPanel();
            this.rbAsc = new System.Windows.Forms.RadioButton();
            this.rbDesc = new System.Windows.Forms.RadioButton();
            this.lblCantidad = new System.Windows.Forms.Label();
            this.nudCantidad = new System.Windows.Forms.NumericUpDown();
            this.btnOrdenar = new System.Windows.Forms.Button();
            this.btnAleatorio = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.panelCasos = new System.Windows.Forms.FlowLayoutPanel();
            this.lblCasos = new System.Windows.Forms.Label();
            this.btnMejor = new System.Windows.Forms.Button();
            this.btnPromedio = new System.Windows.Forms.Button();
            this.btnPeor = new System.Windows.Forms.Button();
            this.panelAnim = new System.Windows.Forms.FlowLayoutPanel();
            this.lblAnim = new System.Windows.Forms.Label();
            this.btnAnimar = new System.Windows.Forms.Button();
            this.btnPausa = new System.Windows.Forms.Button();
            this.btnPaso = new System.Windows.Forms.Button();
            this.btnDetener = new System.Windows.Forms.Button();
            this.lblVel = new System.Windows.Forms.Label();
            this.trkVel = new System.Windows.Forms.TrackBar();
            this.lblVelVal = new System.Windows.Forms.Label();
            this.viz = new BucketSortDemo.VizPanel();
            this.lblPaso = new System.Windows.Forms.Label();
            this.lblFormula = new System.Windows.Forms.Label();
            this.lblCasoInfo = new System.Windows.Forms.Label();
            this.lblEntrada = new System.Windows.Forms.Label();
            this.txtEntrada = new System.Windows.Forms.TextBox();
            this.lblSalida = new System.Windows.Forms.Label();
            this.txtSalida = new System.Windows.Forms.TextBox();
            this.lblCubetas = new System.Windows.Forms.Label();
            this.txtCubetas = new System.Windows.Forms.TextBox();
            this.panelMedicion = new System.Windows.Forms.FlowLayoutPanel();
            this.lblMed = new System.Windows.Forms.Label();
            this.nudN = new System.Windows.Forms.NumericUpDown();
            this.btnMedMejor = new System.Windows.Forms.Button();
            this.btnMedProm = new System.Windows.Forms.Button();
            this.btnMedPeor = new System.Windows.Forms.Button();
            this.btnMedTodos = new System.Windows.Forms.Button();
            this.btnLimpiarMed = new System.Windows.Forms.Button();
            this.lblMediciones = new System.Windows.Forms.Label();
            this.gridMed = new System.Windows.Forms.DataGridView();
            this.colDatos = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colClaves = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCaso = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colN = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOrden = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBucket = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colArray = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCubetas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsadas = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMayor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOps = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOk = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblInfo = new System.Windows.Forms.Label();
            this.timerAnim = new System.Windows.Forms.Timer(this.components);
            this.scrollHost.SuspendLayout();
            this.root.SuspendLayout();
            this.top.SuspendLayout();
            this.grpOrden.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).BeginInit();
            this.panelCasos.SuspendLayout();
            this.panelAnim.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkVel)).BeginInit();
            this.panelMedicion.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudN)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMed)).BeginInit();
            this.SuspendLayout();
            //
            // scrollHost
            //
            this.scrollHost.AutoScroll = true;
            this.scrollHost.Controls.Add(this.root);
            this.scrollHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.scrollHost.Name = "scrollHost";
            this.scrollHost.TabIndex = 0;
            //
            // root
            //
            this.root.AutoSize = true;
            this.root.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.root.ColumnCount = 1;
            this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.Controls.Add(this.top, 0, 0);
            this.root.Controls.Add(this.panelCasos, 0, 1);
            this.root.Controls.Add(this.panelAnim, 0, 2);
            this.root.Controls.Add(this.viz, 0, 3);
            this.root.Controls.Add(this.lblPaso, 0, 4);
            this.root.Controls.Add(this.lblFormula, 0, 5);
            this.root.Controls.Add(this.lblCasoInfo, 0, 6);
            this.root.Controls.Add(this.lblEntrada, 0, 7);
            this.root.Controls.Add(this.txtEntrada, 0, 8);
            this.root.Controls.Add(this.lblSalida, 0, 9);
            this.root.Controls.Add(this.txtSalida, 0, 10);
            this.root.Controls.Add(this.lblCubetas, 0, 11);
            this.root.Controls.Add(this.txtCubetas, 0, 12);
            this.root.Controls.Add(this.panelMedicion, 0, 13);
            this.root.Controls.Add(this.lblMediciones, 0, 14);
            this.root.Controls.Add(this.gridMed, 0, 15);
            this.root.Controls.Add(this.lblInfo, 0, 16);
            this.root.Dock = System.Windows.Forms.DockStyle.Top;
            this.root.Name = "root";
            this.root.Padding = new System.Windows.Forms.Padding(12);
            this.root.RowCount = 17;
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 320F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 90F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 240F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.root.TabIndex = 0;
            //
            // top
            //
            this.top.AutoSize = true;
            this.top.Controls.Add(this.lblTipo);
            this.top.Controls.Add(this.cboTipo);
            this.top.Controls.Add(this.lblClaves);
            this.top.Controls.Add(this.cboClaves);
            this.top.Controls.Add(this.grpOrden);
            this.top.Controls.Add(this.lblCantidad);
            this.top.Controls.Add(this.nudCantidad);
            this.top.Controls.Add(this.btnOrdenar);
            this.top.Controls.Add(this.btnAleatorio);
            this.top.Controls.Add(this.btnLimpiar);
            this.top.Dock = System.Windows.Forms.DockStyle.Fill;
            this.top.Name = "top";
            this.top.TabIndex = 0;
            //
            // lblTipo
            //
            this.lblTipo.AutoSize = true;
            this.lblTipo.Margin = new System.Windows.Forms.Padding(0, 8, 4, 0);
            this.lblTipo.Name = "lblTipo";
            this.lblTipo.Text = "Datos:";
            //
            // cboTipo
            //
            this.cboTipo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTipo.Items.AddRange(new object[] {
            "Enteros",
            "Decimales",
            "Palabras"});
            this.cboTipo.Name = "cboTipo";
            this.cboTipo.Size = new System.Drawing.Size(120, 25);
            this.cboTipo.TabIndex = 0;
            this.cboTipo.SelectedIndexChanged += new System.EventHandler(this.cboTipo_SelectedIndexChanged);
            //
            // lblClaves
            //
            this.lblClaves.AutoSize = true;
            this.lblClaves.Margin = new System.Windows.Forms.Padding(16, 8, 4, 0);
            this.lblClaves.Name = "lblClaves";
            this.lblClaves.Text = "Claves:";
            //
            // cboClaves
            //
            this.cboClaves.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboClaves.Items.AddRange(new object[] {
            "Uniformes (Uniform keys)",
            "Enteras (Integer keys)"});
            this.cboClaves.Name = "cboClaves";
            this.cboClaves.Size = new System.Drawing.Size(200, 25);
            this.cboClaves.TabIndex = 1;
            this.cboClaves.SelectedIndexChanged += new System.EventHandler(this.cboClaves_SelectedIndexChanged);
            //
            // grpOrden
            //
            this.grpOrden.AutoSize = true;
            this.grpOrden.Controls.Add(this.rbAsc);
            this.grpOrden.Controls.Add(this.rbDesc);
            this.grpOrden.Margin = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.grpOrden.Name = "grpOrden";
            this.grpOrden.TabIndex = 2;
            //
            // rbAsc
            //
            this.rbAsc.AutoSize = true;
            this.rbAsc.Checked = true;
            this.rbAsc.Name = "rbAsc";
            this.rbAsc.TabIndex = 0;
            this.rbAsc.TabStop = true;
            this.rbAsc.Text = "Ascendente";
            //
            // rbDesc
            //
            this.rbDesc.AutoSize = true;
            this.rbDesc.Name = "rbDesc";
            this.rbDesc.TabIndex = 1;
            this.rbDesc.Text = "Descendente";
            //
            // lblCantidad
            //
            this.lblCantidad.AutoSize = true;
            this.lblCantidad.Margin = new System.Windows.Forms.Padding(16, 8, 4, 0);
            this.lblCantidad.Name = "lblCantidad";
            this.lblCantidad.Text = "Cantidad aleatoria:";
            //
            // nudCantidad
            //
            this.nudCantidad.Maximum = new decimal(new int[] { 20000, 0, 0, 0 });
            this.nudCantidad.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            this.nudCantidad.Name = "nudCantidad";
            this.nudCantidad.Size = new System.Drawing.Size(90, 25);
            this.nudCantidad.TabIndex = 3;
            this.nudCantidad.ThousandsSeparator = true;
            this.nudCantidad.Value = new decimal(new int[] { 15, 0, 0, 0 });
            //
            // btnOrdenar
            //
            this.btnOrdenar.AutoSize = true;
            this.btnOrdenar.Margin = new System.Windows.Forms.Padding(16, 3, 3, 3);
            this.btnOrdenar.Name = "btnOrdenar";
            this.btnOrdenar.TabIndex = 4;
            this.btnOrdenar.Text = "Ordenar";
            this.btnOrdenar.UseVisualStyleBackColor = true;
            this.btnOrdenar.Click += new System.EventHandler(this.btnOrdenar_Click);
            //
            // btnAleatorio
            //
            this.btnAleatorio.AutoSize = true;
            this.btnAleatorio.Name = "btnAleatorio";
            this.btnAleatorio.TabIndex = 5;
            this.btnAleatorio.Text = "Generar aleatorio";
            this.btnAleatorio.UseVisualStyleBackColor = true;
            this.btnAleatorio.Click += new System.EventHandler(this.btnAleatorio_Click);
            //
            // btnLimpiar
            //
            this.btnLimpiar.AutoSize = true;
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.TabIndex = 6;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = true;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            //
            // panelCasos
            //
            this.panelCasos.AutoSize = true;
            this.panelCasos.Controls.Add(this.lblCasos);
            this.panelCasos.Controls.Add(this.btnMejor);
            this.panelCasos.Controls.Add(this.btnPromedio);
            this.panelCasos.Controls.Add(this.btnPeor);
            this.panelCasos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCasos.Name = "panelCasos";
            this.panelCasos.TabIndex = 1;
            //
            // lblCasos
            //
            this.lblCasos.AutoSize = true;
            this.lblCasos.Margin = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.lblCasos.Name = "lblCasos";
            this.lblCasos.Text = "Casos de ejemplo (20 datos):";
            //
            // btnMejor
            //
            this.btnMejor.AutoSize = true;
            this.btnMejor.BackColor = System.Drawing.Color.Honeydew;
            this.btnMejor.Name = "btnMejor";
            this.btnMejor.TabIndex = 0;
            this.btnMejor.Text = "Mejor caso";
            this.btnMejor.UseVisualStyleBackColor = false;
            this.btnMejor.Click += new System.EventHandler(this.btnMejor_Click);
            //
            // btnPromedio
            //
            this.btnPromedio.AutoSize = true;
            this.btnPromedio.BackColor = System.Drawing.Color.LemonChiffon;
            this.btnPromedio.Name = "btnPromedio";
            this.btnPromedio.TabIndex = 1;
            this.btnPromedio.Text = "Caso promedio";
            this.btnPromedio.UseVisualStyleBackColor = false;
            this.btnPromedio.Click += new System.EventHandler(this.btnPromedio_Click);
            //
            // btnPeor
            //
            this.btnPeor.AutoSize = true;
            this.btnPeor.BackColor = System.Drawing.Color.MistyRose;
            this.btnPeor.Name = "btnPeor";
            this.btnPeor.TabIndex = 2;
            this.btnPeor.Text = "Peor caso";
            this.btnPeor.UseVisualStyleBackColor = false;
            this.btnPeor.Click += new System.EventHandler(this.btnPeor_Click);
            //
            // panelAnim
            //
            this.panelAnim.AutoSize = true;
            this.panelAnim.Controls.Add(this.lblAnim);
            this.panelAnim.Controls.Add(this.btnAnimar);
            this.panelAnim.Controls.Add(this.btnPausa);
            this.panelAnim.Controls.Add(this.btnPaso);
            this.panelAnim.Controls.Add(this.btnDetener);
            this.panelAnim.Controls.Add(this.lblVel);
            this.panelAnim.Controls.Add(this.trkVel);
            this.panelAnim.Controls.Add(this.lblVelVal);
            this.panelAnim.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelAnim.Name = "panelAnim";
            this.panelAnim.TabIndex = 2;
            //
            // lblAnim
            //
            this.lblAnim.AutoSize = true;
            this.lblAnim.Margin = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.lblAnim.Name = "lblAnim";
            this.lblAnim.Text = "Animación:";
            //
            // btnAnimar
            //
            this.btnAnimar.AutoSize = true;
            this.btnAnimar.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnAnimar.Name = "btnAnimar";
            this.btnAnimar.TabIndex = 0;
            this.btnAnimar.Text = "▶ Animar";
            this.btnAnimar.UseVisualStyleBackColor = false;
            this.btnAnimar.Click += new System.EventHandler(this.btnAnimar_Click);
            //
            // btnPausa
            //
            this.btnPausa.AutoSize = true;
            this.btnPausa.Name = "btnPausa";
            this.btnPausa.TabIndex = 1;
            this.btnPausa.Text = "Pausa";
            this.btnPausa.UseVisualStyleBackColor = true;
            this.btnPausa.Click += new System.EventHandler(this.btnPausa_Click);
            //
            // btnPaso
            //
            this.btnPaso.AutoSize = true;
            this.btnPaso.Name = "btnPaso";
            this.btnPaso.TabIndex = 2;
            this.btnPaso.Text = "Paso ▶|";
            this.btnPaso.UseVisualStyleBackColor = true;
            this.btnPaso.Click += new System.EventHandler(this.btnPaso_Click);
            //
            // btnDetener
            //
            this.btnDetener.AutoSize = true;
            this.btnDetener.Name = "btnDetener";
            this.btnDetener.TabIndex = 3;
            this.btnDetener.Text = "■ Detener";
            this.btnDetener.UseVisualStyleBackColor = true;
            this.btnDetener.Click += new System.EventHandler(this.btnDetener_Click);
            //
            // lblVel
            //
            this.lblVel.AutoSize = true;
            this.lblVel.Margin = new System.Windows.Forms.Padding(24, 8, 4, 0);
            this.lblVel.Name = "lblVel";
            this.lblVel.Text = "Velocidad (lenta ← → rápida):";
            //
            // trkVel
            //
            this.trkVel.Maximum = 10;
            this.trkVel.Minimum = 1;
            this.trkVel.Name = "trkVel";
            this.trkVel.Size = new System.Drawing.Size(220, 45);
            this.trkVel.TabIndex = 4;
            this.trkVel.Value = 5;
            this.trkVel.ValueChanged += new System.EventHandler(this.trkVel_ValueChanged);
            //
            // lblVelVal
            //
            this.lblVelVal.AutoSize = true;
            this.lblVelVal.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.lblVelVal.Name = "lblVelVal";
            this.lblVelVal.Text = "5 / 10";
            //
            // viz
            //
            this.viz.BackColor = System.Drawing.Color.White;
            this.viz.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.viz.Dock = System.Windows.Forms.DockStyle.Fill;
            this.viz.Name = "viz";
            this.viz.TabIndex = 3;
            //
            // lblPaso
            //
            this.lblPaso.AutoSize = true;
            this.lblPaso.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPaso.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblPaso.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblPaso.Name = "lblPaso";
            //
            // lblFormula
            //
            this.lblFormula.AutoSize = true;
            this.lblFormula.ForeColor = System.Drawing.Color.SteelBlue;
            this.lblFormula.Margin = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.lblFormula.Name = "lblFormula";
            //
            // lblCasoInfo
            //
            this.lblCasoInfo.AutoSize = true;
            this.lblCasoInfo.ForeColor = System.Drawing.Color.DarkOrange;
            this.lblCasoInfo.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.lblCasoInfo.Name = "lblCasoInfo";
            //
            // lblEntrada
            //
            this.lblEntrada.AutoSize = true;
            this.lblEntrada.Margin = new System.Windows.Forms.Padding(0, 10, 0, 2);
            this.lblEntrada.Name = "lblEntrada";
            this.lblEntrada.Text = "Datos de entrada (separa con comas, espacios o saltos de línea; decimales con punto):";
            //
            // txtEntrada
            //
            this.txtEntrada.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtEntrada.Multiline = true;
            this.txtEntrada.Name = "txtEntrada";
            this.txtEntrada.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtEntrada.TabIndex = 4;
            //
            // lblSalida
            //
            this.lblSalida.AutoSize = true;
            this.lblSalida.Margin = new System.Windows.Forms.Padding(0, 10, 0, 2);
            this.lblSalida.Name = "lblSalida";
            this.lblSalida.Text = "Resultado ordenado:";
            //
            // txtSalida
            //
            this.txtSalida.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtSalida.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtSalida.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Bold);
            this.txtSalida.Multiline = true;
            this.txtSalida.Name = "txtSalida";
            this.txtSalida.ReadOnly = true;
            this.txtSalida.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtSalida.TabIndex = 5;
            //
            // lblCubetas
            //
            this.lblCubetas.AutoSize = true;
            this.lblCubetas.Margin = new System.Windows.Forms.Padding(0, 10, 0, 2);
            this.lblCubetas.Name = "lblCubetas";
            this.lblCubetas.Text = "Cubetas con datos (texto del botón Ordenar):";
            //
            // txtCubetas
            //
            this.txtCubetas.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtCubetas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtCubetas.Font = new System.Drawing.Font("Consolas", 10F);
            this.txtCubetas.Multiline = true;
            this.txtCubetas.Name = "txtCubetas";
            this.txtCubetas.ReadOnly = true;
            this.txtCubetas.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtCubetas.TabIndex = 6;
            //
            // panelMedicion
            //
            this.panelMedicion.AutoSize = true;
            this.panelMedicion.Controls.Add(this.lblMed);
            this.panelMedicion.Controls.Add(this.nudN);
            this.panelMedicion.Controls.Add(this.btnMedMejor);
            this.panelMedicion.Controls.Add(this.btnMedProm);
            this.panelMedicion.Controls.Add(this.btnMedPeor);
            this.panelMedicion.Controls.Add(this.btnMedTodos);
            this.panelMedicion.Controls.Add(this.btnLimpiarMed);
            this.panelMedicion.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelMedicion.Margin = new System.Windows.Forms.Padding(3, 12, 3, 3);
            this.panelMedicion.Name = "panelMedicion";
            this.panelMedicion.TabIndex = 7;
            //
            // lblMed
            //
            this.lblMed.AutoSize = true;
            this.lblMed.Margin = new System.Windows.Forms.Padding(0, 8, 8, 0);
            this.lblMed.Name = "lblMed";
            this.lblMed.Text = "Medición con N =";
            //
            // nudN
            //
            this.nudN.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            this.nudN.Maximum = new decimal(new int[] { 2000000, 0, 0, 0 });
            this.nudN.Minimum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.nudN.Name = "nudN";
            this.nudN.Size = new System.Drawing.Size(110, 25);
            this.nudN.TabIndex = 0;
            this.nudN.ThousandsSeparator = true;
            this.nudN.Value = new decimal(new int[] { 50000, 0, 0, 0 });
            //
            // btnMedMejor
            //
            this.btnMedMejor.AutoSize = true;
            this.btnMedMejor.BackColor = System.Drawing.Color.Honeydew;
            this.btnMedMejor.Margin = new System.Windows.Forms.Padding(12, 3, 3, 3);
            this.btnMedMejor.Name = "btnMedMejor";
            this.btnMedMejor.TabIndex = 1;
            this.btnMedMejor.Text = "Medir mejor";
            this.btnMedMejor.UseVisualStyleBackColor = false;
            this.btnMedMejor.Click += new System.EventHandler(this.btnMedMejor_Click);
            //
            // btnMedProm
            //
            this.btnMedProm.AutoSize = true;
            this.btnMedProm.BackColor = System.Drawing.Color.LemonChiffon;
            this.btnMedProm.Name = "btnMedProm";
            this.btnMedProm.TabIndex = 2;
            this.btnMedProm.Text = "Medir promedio";
            this.btnMedProm.UseVisualStyleBackColor = false;
            this.btnMedProm.Click += new System.EventHandler(this.btnMedProm_Click);
            //
            // btnMedPeor
            //
            this.btnMedPeor.AutoSize = true;
            this.btnMedPeor.BackColor = System.Drawing.Color.MistyRose;
            this.btnMedPeor.Name = "btnMedPeor";
            this.btnMedPeor.TabIndex = 3;
            this.btnMedPeor.Text = "Medir peor";
            this.btnMedPeor.UseVisualStyleBackColor = false;
            this.btnMedPeor.Click += new System.EventHandler(this.btnMedPeor_Click);
            //
            // btnMedTodos
            //
            this.btnMedTodos.AutoSize = true;
            this.btnMedTodos.Name = "btnMedTodos";
            this.btnMedTodos.TabIndex = 4;
            this.btnMedTodos.Text = "Medir los 3 casos";
            this.btnMedTodos.UseVisualStyleBackColor = true;
            this.btnMedTodos.Click += new System.EventHandler(this.btnMedTodos_Click);
            //
            // btnLimpiarMed
            //
            this.btnLimpiarMed.AutoSize = true;
            this.btnLimpiarMed.Name = "btnLimpiarMed";
            this.btnLimpiarMed.TabIndex = 5;
            this.btnLimpiarMed.Text = "Limpiar tabla";
            this.btnLimpiarMed.UseVisualStyleBackColor = true;
            this.btnLimpiarMed.Click += new System.EventHandler(this.btnLimpiarMed_Click);
            //
            // lblMediciones
            //
            this.lblMediciones.AutoSize = true;
            this.lblMediciones.Margin = new System.Windows.Forms.Padding(0, 6, 0, 2);
            this.lblMediciones.Name = "lblMediciones";
            this.lblMediciones.Text = "Mediciones (Bucket Sort vs. Array.Sort del framework; verde = mejor, rojo = peor):";
            //
            // gridMed
            //
            this.gridMed.AllowUserToAddRows = false;
            this.gridMed.AllowUserToDeleteRows = false;
            this.gridMed.AllowUserToResizeRows = false;
            this.gridMed.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridMed.BackgroundColor = System.Drawing.Color.White;
            this.gridMed.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridMed.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colDatos,
            this.colClaves,
            this.colCaso,
            this.colN,
            this.colOrden,
            this.colBucket,
            this.colArray,
            this.colCubetas,
            this.colUsadas,
            this.colMayor,
            this.colOps,
            this.colOk});
            this.gridMed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMed.Name = "gridMed";
            this.gridMed.ReadOnly = true;
            this.gridMed.RowHeadersVisible = false;
            this.gridMed.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gridMed.TabIndex = 8;
            //
            // colDatos
            //
            this.colDatos.HeaderText = "Datos";
            this.colDatos.Name = "colDatos";
            this.colDatos.ReadOnly = true;
            //
            // colClaves
            //
            this.colClaves.HeaderText = "Claves";
            this.colClaves.Name = "colClaves";
            this.colClaves.ReadOnly = true;
            //
            // colCaso
            //
            this.colCaso.HeaderText = "Caso";
            this.colCaso.Name = "colCaso";
            this.colCaso.ReadOnly = true;
            //
            // colN
            //
            this.colN.HeaderText = "N";
            this.colN.Name = "colN";
            this.colN.ReadOnly = true;
            //
            // colOrden
            //
            this.colOrden.HeaderText = "Orden";
            this.colOrden.Name = "colOrden";
            this.colOrden.ReadOnly = true;
            //
            // colBucket
            //
            this.colBucket.HeaderText = "Bucket Sort (ms)";
            this.colBucket.Name = "colBucket";
            this.colBucket.ReadOnly = true;
            //
            // colArray
            //
            this.colArray.HeaderText = "Array.Sort (ms)";
            this.colArray.Name = "colArray";
            this.colArray.ReadOnly = true;
            //
            // colCubetas
            //
            this.colCubetas.HeaderText = "Cubetas";
            this.colCubetas.Name = "colCubetas";
            this.colCubetas.ReadOnly = true;
            //
            // colUsadas
            //
            this.colUsadas.HeaderText = "Con datos";
            this.colUsadas.Name = "colUsadas";
            this.colUsadas.ReadOnly = true;
            //
            // colMayor
            //
            this.colMayor.HeaderText = "Cubeta mayor";
            this.colMayor.Name = "colMayor";
            this.colMayor.ReadOnly = true;
            //
            // colOps
            //
            this.colOps.HeaderText = "Operaciones (est.)";
            this.colOps.Name = "colOps";
            this.colOps.ReadOnly = true;
            //
            // colOk
            //
            this.colOk.HeaderText = "Ordenado";
            this.colOk.Name = "colOk";
            this.colOk.ReadOnly = true;
            //
            // lblInfo
            //
            this.lblInfo.AutoSize = true;
            this.lblInfo.ForeColor = System.Drawing.Color.DimGray;
            this.lblInfo.Margin = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblInfo.Name = "lblInfo";
            //
            // timerAnim
            //
            this.timerAnim.Interval = 20;
            this.timerAnim.Tick += new System.EventHandler(this.timerAnim_Tick);
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1164, 881);
            this.Controls.Add(this.scrollHost);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1050, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Demostración de Bucket Sort - Claves uniformes vs. enteras";
            this.scrollHost.ResumeLayout(false);
            this.scrollHost.PerformLayout();
            this.root.ResumeLayout(false);
            this.root.PerformLayout();
            this.top.ResumeLayout(false);
            this.top.PerformLayout();
            this.grpOrden.ResumeLayout(false);
            this.grpOrden.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudCantidad)).EndInit();
            this.panelCasos.ResumeLayout(false);
            this.panelCasos.PerformLayout();
            this.panelAnim.ResumeLayout(false);
            this.panelAnim.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trkVel)).EndInit();
            this.panelMedicion.ResumeLayout(false);
            this.panelMedicion.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudN)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMed)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel scrollHost;
        private System.Windows.Forms.TableLayoutPanel root;
        private System.Windows.Forms.FlowLayoutPanel top;
        private System.Windows.Forms.FlowLayoutPanel grpOrden;
        private System.Windows.Forms.FlowLayoutPanel panelCasos;
        private System.Windows.Forms.FlowLayoutPanel panelAnim;
        private System.Windows.Forms.FlowLayoutPanel panelMedicion;
        private System.Windows.Forms.Label lblTipo;
        private System.Windows.Forms.Label lblClaves;
        private System.Windows.Forms.Label lblCantidad;
        private System.Windows.Forms.Label lblCasos;
        private System.Windows.Forms.Label lblAnim;
        private System.Windows.Forms.Label lblVel;
        private System.Windows.Forms.Label lblVelVal;
        private System.Windows.Forms.Label lblPaso;
        private System.Windows.Forms.Label lblMed;
        private System.Windows.Forms.Label lblFormula;
        private System.Windows.Forms.Label lblCasoInfo;
        private System.Windows.Forms.Label lblEntrada;
        private System.Windows.Forms.Label lblSalida;
        private System.Windows.Forms.Label lblCubetas;
        private System.Windows.Forms.Label lblMediciones;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.ComboBox cboTipo;
        private System.Windows.Forms.ComboBox cboClaves;
        private System.Windows.Forms.RadioButton rbAsc;
        private System.Windows.Forms.RadioButton rbDesc;
        private System.Windows.Forms.NumericUpDown nudCantidad;
        private System.Windows.Forms.NumericUpDown nudN;
        private System.Windows.Forms.TrackBar trkVel;
        private System.Windows.Forms.Timer timerAnim;
        private BucketSortDemo.VizPanel viz;
        private System.Windows.Forms.Button btnOrdenar;
        private System.Windows.Forms.Button btnAleatorio;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnMejor;
        private System.Windows.Forms.Button btnPromedio;
        private System.Windows.Forms.Button btnPeor;
        private System.Windows.Forms.Button btnAnimar;
        private System.Windows.Forms.Button btnPausa;
        private System.Windows.Forms.Button btnPaso;
        private System.Windows.Forms.Button btnDetener;
        private System.Windows.Forms.Button btnMedMejor;
        private System.Windows.Forms.Button btnMedProm;
        private System.Windows.Forms.Button btnMedPeor;
        private System.Windows.Forms.Button btnMedTodos;
        private System.Windows.Forms.Button btnLimpiarMed;
        private System.Windows.Forms.TextBox txtEntrada;
        private System.Windows.Forms.TextBox txtSalida;
        private System.Windows.Forms.TextBox txtCubetas;
        private System.Windows.Forms.DataGridView gridMed;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDatos;
        private System.Windows.Forms.DataGridViewTextBoxColumn colClaves;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCaso;
        private System.Windows.Forms.DataGridViewTextBoxColumn colN;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOrden;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBucket;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArray;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCubetas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsadas;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMayor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOps;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOk;
    }
}
