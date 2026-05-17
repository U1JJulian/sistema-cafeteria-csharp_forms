
namespace CAFETERIA_REGISTRO
{
    partial class Menu
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Menu));
            this.panelLogo = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panelPantalla = new System.Windows.Forms.Panel();
            this.panelControl = new System.Windows.Forms.Panel();
            this.btnConsultarRegistro = new System.Windows.Forms.Button();
            this.btnOrdenPedido = new System.Windows.Forms.Button();
            this.panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panelControl.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelLogo
            // 
            this.panelLogo.BackColor = System.Drawing.Color.Black;
            this.panelLogo.Controls.Add(this.label7);
            this.panelLogo.Controls.Add(this.pictureBox1);
            this.panelLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelLogo.Location = new System.Drawing.Point(0, 0);
            this.panelLogo.Name = "panelLogo";
            this.panelLogo.Size = new System.Drawing.Size(745, 104);
            this.panelLogo.TabIndex = 0;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Yu Gothic UI", 26.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Strikeout))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label7.Location = new System.Drawing.Point(184, 27);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(294, 47);
            this.label7.TabIndex = 1;
            this.label7.Text = "ANTEIKU COFFEE";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.BackgroundImage")));
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(158, 104);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panelPantalla
            // 
            this.panelPantalla.BackColor = System.Drawing.Color.Transparent;
            this.panelPantalla.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panelPantalla.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelPantalla.Location = new System.Drawing.Point(158, 104);
            this.panelPantalla.Name = "panelPantalla";
            this.panelPantalla.Size = new System.Drawing.Size(587, 366);
            this.panelPantalla.TabIndex = 1;
            // 
            // panelControl
            // 
            this.panelControl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.panelControl.Controls.Add(this.btnConsultarRegistro);
            this.panelControl.Controls.Add(this.btnOrdenPedido);
            this.panelControl.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelControl.Location = new System.Drawing.Point(0, 104);
            this.panelControl.Name = "panelControl";
            this.panelControl.Size = new System.Drawing.Size(158, 366);
            this.panelControl.TabIndex = 2;
            // 
            // btnConsultarRegistro
            // 
            this.btnConsultarRegistro.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnConsultarRegistro.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnConsultarRegistro.BackgroundImage")));
            this.btnConsultarRegistro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnConsultarRegistro.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnConsultarRegistro.Font = new System.Drawing.Font("Yu Gothic UI", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConsultarRegistro.ForeColor = System.Drawing.Color.Lime;
            this.btnConsultarRegistro.Location = new System.Drawing.Point(0, 219);
            this.btnConsultarRegistro.Name = "btnConsultarRegistro";
            this.btnConsultarRegistro.Size = new System.Drawing.Size(158, 66);
            this.btnConsultarRegistro.TabIndex = 1;
            this.btnConsultarRegistro.Text = "Consultar registro de ganancias";
            this.btnConsultarRegistro.UseVisualStyleBackColor = false;
            this.btnConsultarRegistro.Click += new System.EventHandler(this.btnConsultarRegistro_Click);
            // 
            // btnOrdenPedido
            // 
            this.btnOrdenPedido.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.btnOrdenPedido.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnOrdenPedido.BackgroundImage")));
            this.btnOrdenPedido.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.btnOrdenPedido.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnOrdenPedido.Font = new System.Drawing.Font("Yu Gothic UI", 8.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOrdenPedido.ForeColor = System.Drawing.Color.Lime;
            this.btnOrdenPedido.Location = new System.Drawing.Point(0, 79);
            this.btnOrdenPedido.Name = "btnOrdenPedido";
            this.btnOrdenPedido.Size = new System.Drawing.Size(158, 66);
            this.btnOrdenPedido.TabIndex = 0;
            this.btnOrdenPedido.Text = "Orden de pedidos";
            this.btnOrdenPedido.UseVisualStyleBackColor = false;
            this.btnOrdenPedido.Click += new System.EventHandler(this.btnOrdenPedido_Click);
            // 
            // Menu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(745, 470);
            this.Controls.Add(this.panelPantalla);
            this.Controls.Add(this.panelControl);
            this.Controls.Add(this.panelLogo);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Menu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.Menu_Load);
            this.panelLogo.ResumeLayout(false);
            this.panelLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panelControl.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Panel panelPantalla;
        private System.Windows.Forms.Panel panelControl;
        private System.Windows.Forms.Button btnConsultarRegistro;
        private System.Windows.Forms.Button btnOrdenPedido;
        private System.Windows.Forms.Label label7;
    }
}

