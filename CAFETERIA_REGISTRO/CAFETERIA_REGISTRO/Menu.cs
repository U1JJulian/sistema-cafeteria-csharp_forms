using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CAFETERIA_REGISTRO
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }
        private void AbrirForm(object miForm)
        {
            //SE PREGUNTA SI EXISTE UN CONTENDOR OCUPADO
            if (this.panelPantalla.Controls.Count > 0)
            {
                //SI ES ASI SE ELIMINA O SE LIMPIA
                this.panelPantalla.Controls.RemoveAt(0);
            }
            Form miFH = miForm as Form;
            //INDICAMOS QUE ES UN FORMULARIO SECUNDARIO
            miFH.TopLevel = false;
            //INDICAMOS QUE SE ACOPLE EN TODO EL PANEL
            miFH.Dock = DockStyle.Fill;
            //LO AGREGAMOS AL PANEL
            this.panelPantalla.Controls.Add(miFH);
            this.panelPantalla.Tag = miFH;
            //LO MOSTRAMOS
            miFH.Show();
        }
        private void Menu_Load(object sender, EventArgs e)
        {

        }

        private void btnOrdenPedido_Click(object sender, EventArgs e)
        {
            AbrirForm(new OrdenPedido());
        }

        private void btnConsultarRegistro_Click(object sender, EventArgs e)
        {

            AbrirForm(new RegistroGanacias());
        }
    }
}
