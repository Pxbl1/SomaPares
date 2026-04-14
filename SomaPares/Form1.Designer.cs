namespace SomaPares
{
    partial class Form1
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
            lblNum = new Label();
            txtNum = new TextBox();
            btnLimpar = new Button();
            btnCalcular = new Button();
            lblSoma = new Label();
            txtSoma = new TextBox();
            SuspendLayout();
            // 
            // lblNum
            // 
            lblNum.AutoSize = true;
            lblNum.Location = new Point(82, 64);
            lblNum.Name = "lblNum";
            lblNum.Size = new Size(63, 20);
            lblNum.TabIndex = 0;
            lblNum.Text = "Número";
            lblNum.Click += lblNum_Click;
            // 
            // txtNum
            // 
            txtNum.Location = new Point(164, 64);
            txtNum.Name = "txtNum";
            txtNum.Size = new Size(125, 27);
            txtNum.TabIndex = 1;
            // 
            // btnLimpar
            // 
            btnLimpar.Location = new Point(128, 134);
            btnLimpar.Name = "btnLimpar";
            btnLimpar.Size = new Size(94, 29);
            btnLimpar.TabIndex = 2;
            btnLimpar.Text = "Limpar";
            btnLimpar.UseVisualStyleBackColor = true;
            btnLimpar.Click += btnLimpar_Click;
            // 
            // btnCalcular
            // 
            btnCalcular.Location = new Point(273, 134);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(94, 29);
            btnCalcular.TabIndex = 3;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = true;
            btnCalcular.Click += btnCalcular_Click;
            // 
            // lblSoma
            // 
            lblSoma.AutoSize = true;
            lblSoma.Location = new Point(82, 213);
            lblSoma.Name = "lblSoma";
            lblSoma.Size = new Size(47, 20);
            lblSoma.TabIndex = 4;
            lblSoma.Text = "Soma";
            // 
            // txtSoma
            // 
            txtSoma.Location = new Point(164, 210);
            txtSoma.Name = "txtSoma";
            txtSoma.Size = new Size(125, 27);
            txtSoma.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txtSoma);
            Controls.Add(lblSoma);
            Controls.Add(btnCalcular);
            Controls.Add(btnLimpar);
            Controls.Add(txtNum);
            Controls.Add(lblNum);
            Name = "Form1";
            Text = "Soma Pares";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNum;
        private TextBox txtNum;
        private Button btnLimpar;
        private Button btnCalcular;
        private Label lblSoma;
        private TextBox txtSoma;
    }
}
