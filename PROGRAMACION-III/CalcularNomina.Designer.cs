namespace PROGRAMACION_III
{
    partial class CalcularNomina
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtAfp = new Label();
            txtArs = new Label();
            txtIrs = new Label();
            txtTotalDes = new Label();
            txtSueldoNeto = new Label();
            boxAfp = new TextBox();
            boxArs = new TextBox();
            boxIsr = new TextBox();
            boxSueldoNeto = new TextBox();
            boxTotalDes = new TextBox();
            btnCalcular = new Button();
            boxSueldoBruto = new TextBox();
            txtSueldoBruto = new Label();
            SuspendLayout();
            // 
            // txtAfp
            // 
            txtAfp.AutoSize = true;
            txtAfp.Location = new Point(142, 41);
            txtAfp.Name = "txtAfp";
            txtAfp.Size = new Size(26, 15);
            txtAfp.TabIndex = 1;
            txtAfp.Text = "Afp";
            // 
            // txtArs
            // 
            txtArs.AutoSize = true;
            txtArs.Location = new Point(142, 70);
            txtArs.Name = "txtArs";
            txtArs.Size = new Size(24, 15);
            txtArs.TabIndex = 2;
            txtArs.Text = "Ars";
            // 
            // txtIrs
            // 
            txtIrs.AutoSize = true;
            txtIrs.Location = new Point(142, 99);
            txtIrs.Name = "txtIrs";
            txtIrs.Size = new Size(19, 15);
            txtIrs.TabIndex = 3;
            txtIrs.Text = "Isr";
            // 
            // txtTotalDes
            // 
            txtTotalDes.AutoSize = true;
            txtTotalDes.Location = new Point(142, 129);
            txtTotalDes.Name = "txtTotalDes";
            txtTotalDes.Size = new Size(91, 15);
            txtTotalDes.TabIndex = 4;
            txtTotalDes.Text = "Descuento Total";
            // 
            // txtSueldoNeto
            // 
            txtSueldoNeto.AutoSize = true;
            txtSueldoNeto.Location = new Point(142, 158);
            txtSueldoNeto.Name = "txtSueldoNeto";
            txtSueldoNeto.Size = new Size(72, 15);
            txtSueldoNeto.TabIndex = 5;
            txtSueldoNeto.Text = "Sueldo Neto";
            // 
            // boxAfp
            // 
            boxAfp.Location = new Point(37, 37);
            boxAfp.Name = "boxAfp";
            boxAfp.Size = new Size(100, 23);
            boxAfp.TabIndex = 6;
            // 
            // boxArs
            // 
            boxArs.Location = new Point(37, 66);
            boxArs.Name = "boxArs";
            boxArs.Size = new Size(100, 23);
            boxArs.TabIndex = 7;
            // 
            // boxIsr
            // 
            boxIsr.Location = new Point(37, 95);
            boxIsr.Name = "boxIsr";
            boxIsr.Size = new Size(100, 23);
            boxIsr.TabIndex = 8;
            // 
            // boxSueldoNeto
            // 
            boxSueldoNeto.Location = new Point(37, 153);
            boxSueldoNeto.Name = "boxSueldoNeto";
            boxSueldoNeto.Size = new Size(100, 23);
            boxSueldoNeto.TabIndex = 10;
            // 
            // boxTotalDes
            // 
            boxTotalDes.Location = new Point(37, 124);
            boxTotalDes.Name = "boxTotalDes";
            boxTotalDes.Size = new Size(100, 23);
            boxTotalDes.TabIndex = 9;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = SystemColors.Control;
            btnCalcular.Font = new Font("Tw Cen MT", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCalcular.ForeColor = Color.Red;
            btnCalcular.Location = new Point(252, 87);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(116, 89);
            btnCalcular.TabIndex = 11;
            btnCalcular.Text = "CALCULAR";
            btnCalcular.UseVisualStyleBackColor = false;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // boxSueldoBruto
            // 
            boxSueldoBruto.Location = new Point(252, 58);
            boxSueldoBruto.Name = "boxSueldoBruto";
            boxSueldoBruto.Size = new Size(116, 23);
            boxSueldoBruto.TabIndex = 12;
            // 
            // txtSueldoBruto
            // 
            txtSueldoBruto.AutoSize = true;
            txtSueldoBruto.Location = new Point(252, 37);
            txtSueldoBruto.Name = "txtSueldoBruto";
            txtSueldoBruto.Size = new Size(75, 15);
            txtSueldoBruto.TabIndex = 13;
            txtSueldoBruto.Text = "Sueldo Bruto";
            // 
            // CalcularNomina
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(416, 229);
            Controls.Add(txtSueldoBruto);
            Controls.Add(boxSueldoBruto);
            Controls.Add(btnCalcular);
            Controls.Add(boxSueldoNeto);
            Controls.Add(boxTotalDes);
            Controls.Add(boxIsr);
            Controls.Add(boxArs);
            Controls.Add(boxAfp);
            Controls.Add(txtSueldoNeto);
            Controls.Add(txtTotalDes);
            Controls.Add(txtIrs);
            Controls.Add(txtArs);
            Controls.Add(txtAfp);
            Name = "CalcularNomina";
            Text = "Calculadora de Nomina";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label txtAfp;
        private Label txtArs;
        private Label txtIrs;
        private Label txtTotalDes;
        private Label txtSueldoNeto;
        private TextBox boxAfp;
        private TextBox boxArs;
        private TextBox boxIsr;
        private TextBox boxSueldoNeto;
        private TextBox boxTotalDes;
        private Button btnCalcular;
        private TextBox boxSueldoBruto;
        private Label txtSueldoBruto;
    }
}
