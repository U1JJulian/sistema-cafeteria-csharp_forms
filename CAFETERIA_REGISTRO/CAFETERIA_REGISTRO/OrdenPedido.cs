using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

using System.Drawing.Printing;

namespace CAFETERIA_REGISTRO
{
    public partial class OrdenPedido : Form
    {
        ArchivoSecuencialSerealizadoBinario<Cafeteria> miArchivo = new ArchivoSecuencialSerealizadoBinario<Cafeteria>("C:\\Datos\\Registro_de_pedidos_ANTEIKU.dat");
        //que no muestre la impresora, que el usuario seleccione
        private PrintDocument documentoImprimir = null;
        private Font fuente = null;
        int _intCafe = 0;
        int _intChocolateCaliente = 0;
        int _intCafeHelado = 0;
        int _intChip = 0;
        double _dblTotalAPagar = 0;
        DateTime _dtmFecha;
        public OrdenPedido()
        {
            InitializeComponent();
        }

        private void OrdenPedido_Load(object sender, EventArgs e)
        {
            //Mostrar impresoras disponibles
            foreach (string impresora in PrinterSettings.InstalledPrinters)
            {
                comboBox1.Items.Add(impresora);
            }
        }

        private void btnIngresarOrden_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "")
            {
                MessageBox.Show("Favor de seleccionar la direccion de la impresora");
                return;
            }
            else
            {
                Cafeteria miPedido = new Cafeteria();
                miPedido.Cafe = (int)numericCafe.Value;
                miPedido.ChocolateCaliente = (int)numericChocolateCaliente.Value;
                miPedido.CafeHelado = (int)numericCafeHelado.Value;
                miPedido.Chip = (int)numericChip.Value;

                _intCafe = miPedido.Cafe;
                _intChocolateCaliente = miPedido.ChocolateCaliente;
                _intCafeHelado = miPedido.CafeHelado;
                _intChip = miPedido.Chip;


                DialogResult Opcion;
                Opcion = MessageBox.Show("\n ¿Esta seguro de realizar esta orden? \n\n Verificar orden: \n \n Cantidad cafe: " + miPedido.Cafe + "\n Cantidad chocolate caliente: " + miPedido.ChocolateCaliente + "\n Cantidad cafe helado: " + miPedido.CafeHelado + "\n Cantidad chip: " + miPedido.Chip, "Confirmacion", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (Opcion == DialogResult.OK)
                {
                    miPedido.HoraIngreso = DateTime.Now;
                    _dtmFecha = DateTime.Now;
                    miArchivo.AbrirEnModoEscritura(); // Abrir el archivo para escribir
                    miArchivo.GrabarObjeto(miPedido); // Grabar el objeto
                    miArchivo.Cerrar();
                    this.Imprimir(miPedido);
                }
                else
                {
                    return;
                }
            }
        }

        private void Imprimir(Cafeteria miOrden)
        {
            
            documentoImprimir = new PrintDocument();
            fuente = new Font("Arial", 8);

            documentoImprimir.PrinterSettings.PrinterName = comboBox1.Text;
            documentoImprimir.PrintPage += DocumentoImprimir_PrintPage;

            documentoImprimir.Print();
            MessageBox.Show("Ticket impreso!");
        }

        private void DocumentoImprimir_PrintPage(object sender, PrintPageEventArgs e)
        {
   

            Bitmap imagen = new Bitmap(Properties.Resources.LOGOS);
            Cafeteria miOrdenPedido = new Cafeteria();

            e.Graphics.DrawImage(imagen, 95, 1, 51, 51);

            string _strTexto = "";
            int _intContadorLineas = 0;
            float posY = 0;
            float posX = 18;

            _strTexto = "--------------ANTEIKU COFFEE--------------";
            posY = 50 + (_intContadorLineas * fuente.GetHeight(e.Graphics));
            e.Graphics.DrawString(_strTexto, fuente, Brushes.Black, posX, posY);
            _intContadorLineas+=2;

            _strTexto = "------DIRECCION: 20th Ward District------";
            posY = 50 + (_intContadorLineas * fuente.GetHeight(e.Graphics));
            e.Graphics.DrawString(_strTexto, fuente, Brushes.Black, posX, posY);
            _intContadorLineas+=2;

            _strTexto = "***********************************************";
            posY = 50 + (_intContadorLineas * fuente.GetHeight(e.Graphics));
            e.Graphics.DrawString(_strTexto, fuente, Brushes.Black, posX, posY);
            _intContadorLineas+=2;

            _strTexto = "Orden del pedido    Cantidad     Precio";
            posY = 50 + (_intContadorLineas * fuente.GetHeight(e.Graphics));
            e.Graphics.DrawString(_strTexto, fuente, Brushes.Black, posX, posY);
            _intContadorLineas+=2;

            if (miOrdenPedido.CalcularPrecioCafe(_intCafe) != 0)
            {
                _strTexto = "Café------------------------- "+_intCafe+ " --- "+miOrdenPedido.CalcularPrecioCafe(_intCafe).ToString("C");
                posY = 50 + (_intContadorLineas * fuente.GetHeight(e.Graphics));
                e.Graphics.DrawString(_strTexto, fuente, Brushes.Black, posX, posY);
                _intContadorLineas+=2;
            }
            if (miOrdenPedido.CalcularPrecioChocolateCaliente(_intChocolateCaliente) != 0)
            {
                _strTexto = "Chocolate caliente------ " + _intChocolateCaliente + " --- " + miOrdenPedido.CalcularPrecioChocolateCaliente(_intChocolateCaliente).ToString("C");
                posY = 50 + (_intContadorLineas * fuente.GetHeight(e.Graphics));
                e.Graphics.DrawString(_strTexto, fuente, Brushes.Black, posX, posY);
                _intContadorLineas+=2;
            }
            if (miOrdenPedido.CalcularPrecioCafeHelado(_intCafeHelado) != 0)
            {
                _strTexto = "Café Helado-------------- " + _intCafeHelado + " --- " + miOrdenPedido.CalcularPrecioCafeHelado(_intCafeHelado).ToString("C");
                posY = 50 + (_intContadorLineas * fuente.GetHeight(e.Graphics));
                e.Graphics.DrawString(_strTexto, fuente, Brushes.Black, posX, posY);
                _intContadorLineas+=2;
            }
            if (miOrdenPedido.CalcularPrecioChip(_intChip) != 0)
            {
                _strTexto = "Chip------------------------- " + _intChip + " --- " + miOrdenPedido.CalcularPrecioChip(_intChip).ToString("C");
                posY = 50 + (_intContadorLineas * fuente.GetHeight(e.Graphics));
                e.Graphics.DrawString(_strTexto, fuente, Brushes.Black, posX, posY);
                _intContadorLineas+=2;
            }
            _dblTotalAPagar = miOrdenPedido.CalcularPrecioCafe(_intCafe) + miOrdenPedido.CalcularPrecioChocolateCaliente(_intChocolateCaliente) + miOrdenPedido.CalcularPrecioCafeHelado(_intCafeHelado) + miOrdenPedido.CalcularPrecioChip(_intChip);
            _strTexto = "Total a pagar: " +_dblTotalAPagar.ToString("C") ;
            posY = 50 + (_intContadorLineas * fuente.GetHeight(e.Graphics));
            e.Graphics.DrawString(_strTexto, fuente, Brushes.Black, posX, posY);
            _intContadorLineas+=2;

            _strTexto = "Efectivo MXN: ???";
            posY = 50 + (_intContadorLineas * fuente.GetHeight(e.Graphics));
            e.Graphics.DrawString(_strTexto, fuente, Brushes.Black, posX, posY);
            _intContadorLineas+=2;

            _strTexto = "Cambio Efectivo: ???";
            posY = 50 + (_intContadorLineas * fuente.GetHeight(e.Graphics));
            e.Graphics.DrawString(_strTexto, fuente, Brushes.Black, posX, posY);
            _intContadorLineas+=2;

            _strTexto = "***********************************************";
            posY = 50 + (_intContadorLineas * fuente.GetHeight(e.Graphics));
            e.Graphics.DrawString(_strTexto, fuente, Brushes.Black, posX, posY);
            _intContadorLineas+=2;

            _strTexto = "Fecha: " +_dtmFecha.ToString("dd/MM/yyyy");
            posY = 50 + (_intContadorLineas * fuente.GetHeight(e.Graphics));
            e.Graphics.DrawString(_strTexto, fuente, Brushes.Black, posX, posY);
            _intContadorLineas+=2;

            _strTexto = "Hora: "+_dtmFecha.ToLongTimeString();
            posY = 50 + (_intContadorLineas * fuente.GetHeight(e.Graphics));
            e.Graphics.DrawString(_strTexto, fuente, Brushes.Black, posX, posY);
            _intContadorLineas+=4;

            _strTexto = "       GRACIAS POR SU COMPRA <3 ";
            posY = 50 + (_intContadorLineas * fuente.GetHeight(e.Graphics));
            e.Graphics.DrawString(_strTexto, fuente, Brushes.Black, posX, posY);
            _intContadorLineas+=2;
        }
    }
}
