
namespace CAFETERIA_REGISTRO
{
    partial class RegistroGanacias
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegistroGanacias));
            this.dtgDatos = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.lblGanaciasTotales = new System.Windows.Forms.Label();
            this.btnCrearPDF = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dtgDatos)).BeginInit();
            this.SuspendLayout();
            // 
            // dtgDatos
            // 
            this.dtgDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgDatos.Location = new System.Drawing.Point(28, 39);
            this.dtgDatos.Name = "dtgDatos";
            this.dtgDatos.Size = new System.Drawing.Size(520, 194);
            this.dtgDatos.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Lime;
            this.label1.Font = new System.Drawing.Font("Yu Gothic UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(416, 236);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 13);
            this.label1.TabIndex = 1;
            this.label1.Text = "Total:";
            // 
            // lblGanaciasTotales
            // 
            this.lblGanaciasTotales.AutoSize = true;
            this.lblGanaciasTotales.BackColor = System.Drawing.Color.Lime;
            this.lblGanaciasTotales.Font = new System.Drawing.Font("Yu Gothic UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGanaciasTotales.Location = new System.Drawing.Point(457, 236);
            this.lblGanaciasTotales.Name = "lblGanaciasTotales";
            this.lblGanaciasTotales.Size = new System.Drawing.Size(22, 13);
            this.lblGanaciasTotales.TabIndex = 2;
            this.lblGanaciasTotales.Text = "???";
            // 
            // btnCrearPDF
            // 
            this.btnCrearPDF.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnCrearPDF.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnCrearPDF.BackgroundImage")));
            this.btnCrearPDF.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnCrearPDF.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnCrearPDF.Font = new System.Drawing.Font("Yu Gothic UI", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCrearPDF.ForeColor = System.Drawing.Color.Lime;
            this.btnCrearPDF.Location = new System.Drawing.Point(28, 269);
            this.btnCrearPDF.Name = "btnCrearPDF";
            this.btnCrearPDF.Size = new System.Drawing.Size(163, 61);
            this.btnCrearPDF.TabIndex = 3;
            this.btnCrearPDF.Text = "Crear PDF (Registro de pedidos y ganancias)";
            this.btnCrearPDF.UseVisualStyleBackColor = false;
            this.btnCrearPDF.Click += new System.EventHandler(this.btnCrearPDF_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Yu Gothic UI", 11.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label8.Location = new System.Drawing.Point(12, 9);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(169, 20);
            this.label8.TabIndex = 42;
            this.label8.Text = "REGISTRO DE PEDIDOS:";
            // 
            // RegistroGanacias
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Green;
            this.ClientSize = new System.Drawing.Size(587, 366);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnCrearPDF);
            this.Controls.Add(this.lblGanaciasTotales);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtgDatos);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "RegistroGanacias";
            this.Text = "RegistroGanacias";
            this.Load += new System.EventHandler(this.RegistroGanacias_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dtgDatos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dtgDatos;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblGanaciasTotales;
        private System.Windows.Forms.Button btnCrearPDF;
        private System.Windows.Forms.Label label8;
    }
}