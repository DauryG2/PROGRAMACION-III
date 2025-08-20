namespace PROGRAMACION_III
{
    partial class CalcCalificaciones
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbExamen = new Label();
            lbTF = new Label();
            lbPlataforma = new Label();
            lbAV = new Label();
            txtPlataforma = new TextBox();
            txtExamen = new TextBox();
            txtAV = new TextBox();
            txtTF = new TextBox();
            btnCalcular = new Button();
            txtLiteral = new TextBox();
            txtResultado = new TextBox();
            txtNota = new TextBox();
            lbResultado = new Label();
            lbLiteral = new Label();
            lbNota = new Label();
            SuspendLayout();
            // 
            // lbExamen
            // 
            lbExamen.AutoSize = true;
            lbExamen.Location = new Point(142, 122);
            lbExamen.Name = "lbExamen";
            lbExamen.Size = new Size(49, 15);
            lbExamen.TabIndex = 0;
            lbExamen.Text = "Examen";
            // 
            // lbTF
            // 
            lbTF.AutoSize = true;
            lbTF.Location = new Point(142, 64);
            lbTF.Name = "lbTF";
            lbTF.Size = new Size(73, 15);
            lbTF.TabIndex = 1;
            lbTF.Text = "Trabajo Final";
            // 
            // lbPlataforma
            // 
            lbPlataforma.AutoSize = true;
            lbPlataforma.Location = new Point(142, 33);
            lbPlataforma.Name = "lbPlataforma";
            lbPlataforma.Size = new Size(65, 15);
            lbPlataforma.TabIndex = 2;
            lbPlataforma.Text = "Plataforma";
            // 
            // lbAV
            // 
            lbAV.AutoSize = true;
            lbAV.Location = new Point(142, 93);
            lbAV.Name = "lbAV";
            lbAV.Size = new Size(106, 15);
            lbAV.TabIndex = 3;
            lbAV.Text = "Actitudes y valores";
            // 
            // txtPlataforma
            // 
            txtPlataforma.Cursor = Cursors.IBeam;
            txtPlataforma.Location = new Point(36, 28);
            txtPlataforma.Name = "txtPlataforma";
            txtPlataforma.Size = new Size(100, 23);
            txtPlataforma.TabIndex = 1;
            txtPlataforma.TextAlign = HorizontalAlignment.Center;
            // 
            // txtExamen
            // 
            txtExamen.Cursor = Cursors.IBeam;
            txtExamen.Location = new Point(36, 117);
            txtExamen.Name = "txtExamen";
            txtExamen.Size = new Size(100, 23);
            txtExamen.TabIndex = 4;
            txtExamen.TextAlign = HorizontalAlignment.Center;
            // 
            // txtAV
            // 
            txtAV.Cursor = Cursors.IBeam;
            txtAV.Location = new Point(36, 88);
            txtAV.Name = "txtAV";
            txtAV.Size = new Size(100, 23);
            txtAV.TabIndex = 3;
            txtAV.TextAlign = HorizontalAlignment.Center;
            // 
            // txtTF
            // 
            txtTF.Cursor = Cursors.IBeam;
            txtTF.Location = new Point(36, 59);
            txtTF.Name = "txtTF";
            txtTF.Size = new Size(100, 23);
            txtTF.TabIndex = 2;
            txtTF.TextAlign = HorizontalAlignment.Center;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = SystemColors.Control;
            btnCalcular.Cursor = Cursors.Hand;
            btnCalcular.Font = new Font("Tw Cen MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalcular.ForeColor = Color.Red;
            btnCalcular.Location = new Point(288, 28);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(116, 112);
            btnCalcular.TabIndex = 8;
            btnCalcular.Text = "CALCULAR";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // txtLiteral
            // 
            txtLiteral.Cursor = Cursors.IBeam;
            txtLiteral.Location = new Point(36, 199);
            txtLiteral.Name = "txtLiteral";
            txtLiteral.Size = new Size(100, 23);
            txtLiteral.TabIndex = 6;
            txtLiteral.TextAlign = HorizontalAlignment.Center;
            // 
            // txtResultado
            // 
            txtResultado.Cursor = Cursors.IBeam;
            txtResultado.Location = new Point(36, 170);
            txtResultado.Name = "txtResultado";
            txtResultado.Size = new Size(100, 23);
            txtResultado.TabIndex = 5;
            txtResultado.TextAlign = HorizontalAlignment.Center;
            // 
            // txtNota
            // 
            txtNota.Cursor = Cursors.IBeam;
            txtNota.Location = new Point(36, 228);
            txtNota.Name = "txtNota";
            txtNota.Size = new Size(100, 23);
            txtNota.TabIndex = 7;
            txtNota.TextAlign = HorizontalAlignment.Center;
            // 
            // lbResultado
            // 
            lbResultado.AutoSize = true;
            lbResultado.Location = new Point(150, 175);
            lbResultado.Name = "lbResultado";
            lbResultado.Size = new Size(59, 15);
            lbResultado.TabIndex = 12;
            lbResultado.Text = "Resultado";
            // 
            // lbLiteral
            // 
            lbLiteral.AutoSize = true;
            lbLiteral.Location = new Point(150, 204);
            lbLiteral.Name = "lbLiteral";
            lbLiteral.Size = new Size(39, 15);
            lbLiteral.TabIndex = 13;
            lbLiteral.Text = "Literal";
            // 
            // lbNota
            // 
            lbNota.AutoSize = true;
            lbNota.Location = new Point(150, 233);
            lbNota.Name = "lbNota";
            lbNota.Size = new Size(69, 15);
            lbNota.TabIndex = 14;
            lbNota.Text = "Calificación";
            // 
            // CalcCalificaciones
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(444, 290);
            Controls.Add(lbNota);
            Controls.Add(lbLiteral);
            Controls.Add(lbResultado);
            Controls.Add(txtNota);
            Controls.Add(txtResultado);
            Controls.Add(txtLiteral);
            Controls.Add(btnCalcular);
            Controls.Add(txtTF);
            Controls.Add(txtAV);
            Controls.Add(txtExamen);
            Controls.Add(txtPlataforma);
            Controls.Add(lbAV);
            Controls.Add(lbPlataforma);
            Controls.Add(lbTF);
            Controls.Add(lbExamen);
            Name = "CalcCalificaciones";
            Text = "Calculadora de Calificaciones";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbExamen;
        private Label lbTF;
        private Label lbPlataforma;
        private Label lbAV;
        private TextBox txtPlataforma;
        private TextBox txtExamen;
        private TextBox txtAV;
        private TextBox txtTF;
        private Button btnCalcular;
        private TextBox txtLiteral;
        private TextBox txtResultado;
        private TextBox txtNota;
        private Label lbResultado;
        private Label lbLiteral;
        private Label lbNota;
    }
}