namespace login
{
    partial class Exibir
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
            dgvLogin = new DataGridView();
            label1 = new Label();
            btnVoltar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvLogin).BeginInit();
            SuspendLayout();
            // 
            // dgvLogin
            // 
            dgvLogin.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvLogin.Location = new Point(126, 56);
            dgvLogin.Name = "dgvLogin";
            dgvLogin.Size = new Size(533, 280);
            dgvLogin.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(347, 9);
            label1.Name = "label1";
            label1.Size = new Size(109, 32);
            label1.TabIndex = 1;
            label1.Text = "Usuario:";
            // 
            // btnVoltar
            // 
            btnVoltar.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnVoltar.Location = new Point(347, 354);
            btnVoltar.Name = "btnVoltar";
            btnVoltar.Size = new Size(98, 38);
            btnVoltar.TabIndex = 2;
            btnVoltar.Text = "Voltar";
            btnVoltar.UseVisualStyleBackColor = true;
            btnVoltar.Click += btnVoltar_Click;
            // 
            // Exibir
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnVoltar);
            Controls.Add(label1);
            Controls.Add(dgvLogin);
            Name = "Exibir";
            Text = "Exibir";
            Load += Exibir_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLogin).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private Button btnVoltar;
        private DataGridView dgvLogin;
    }
}