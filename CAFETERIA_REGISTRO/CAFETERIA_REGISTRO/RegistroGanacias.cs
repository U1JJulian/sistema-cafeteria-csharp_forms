using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO; // Para el uso de archivos
using System.Runtime.Serialization.Formatters.Binary;  // Para el uso de la serialización
using System.Media;

using iTextSharp.text;
using iTextSharp.text.pdf;
using iTextSharp.tool.xml;

namespace CAFETERIA_REGISTRO
{
    public partial class RegistroGanacias : Form
    {
        ArchivoSecuencialSerealizadoBinario<Cafeteria> miArchivo = new ArchivoSecuencialSerealizadoBinario<Cafeteria>("C:\\Datos\\Registro_de_pedidos_ANTEIKU.dat");
        double _dblTotalGanacias = 0;
        static string strRuta = "\\Datos";

        public RegistroGanacias()
        {
            InitializeComponent();
            VerificarCarpeta();
        }
        private void VerificarCarpeta()
        {
            // Si no existe la carpeta de la ruta
            if (!System.IO.Directory.Exists(strRuta))
            {
                // Crear la carpeta
                System.IO.Directory.CreateDirectory(strRuta);
                MessageBox.Show("Se ha creado la carpeta " + strRuta);
            }
            // Si no existe el archivo Registro_de_pedidos_ANTEIKU.dat
            if (!System.IO.File.Exists(strRuta + "\\Registro_de_pedidos_ANTEIKU.dat"))
            {
                // Se crea el archivo Registro_de_pedidos_ANTEIKU.dat
                System.IO.StreamWriter miArchivoBat = new System.IO.StreamWriter(strRuta + "\\Registro_de_pedidos_ANTEIKU.dat");
                miArchivoBat.Close();
                MessageBox.Show("Se ha creado el archivo");
            }
            
        }
        private void RegistroGanacias_Load(object sender, EventArgs e)
        {
            dtgDatos.Columns.Add("Fecha", "Fecha");
            dtgDatos.Columns.Add("Hora", "Hora");
            dtgDatos.Columns.Add("Orden del pedido", "Orden del pedido");
            dtgDatos.Columns.Add("Cantidad", "Cantidad");
            dtgDatos.Columns.Add("Precio a pagar", "Precio a pagar");
   
            // No permitir agregar ni eliminar renglones
            dtgDatos.AllowUserToAddRows = false;
            dtgDatos.AllowUserToDeleteRows = false;
            // Autoajustar el ancho de las columnas
            dtgDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            // Seleccionar un renglón completo al hacer click
            dtgDatos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            // No se permite seleccionar varios renglones
            dtgDatos.MultiSelect = false;
            // Modo de solo lectura
            dtgDatos.ReadOnly = true;
            MostrarDatos();
        }
        private void MostrarDatos()
        {

            Cafeteria miCafeteria = new Cafeteria();
            dtgDatos.Rows.Clear(); // Limpia el dataGridView
            try
            {
                miArchivo.AbrirEnModoLectura(); // Abrir el archivo para leer
                while (!miArchivo.FinArchivo)
                { // Mientras NO alcance el fin del archivo
                    miCafeteria = miArchivo.LeerObjeto(); // Lee un objeto del archivo

                    if (miCafeteria.CalcularPrecioCafe(miCafeteria.Cafe) != 0)
                    {
                        _dblTotalGanacias += miCafeteria.CalcularPrecioCafe(miCafeteria.Cafe);
                        dtgDatos.Rows.Add(miCafeteria.HoraIngreso.ToString("dd/MM/yyyy"), miCafeteria.HoraIngreso.ToLongTimeString(),"Cafe",miCafeteria.Cafe,miCafeteria.CalcularPrecioCafe(miCafeteria.Cafe).ToString("C"));
                    }
                    if(miCafeteria.CalcularPrecioChocolateCaliente(miCafeteria.ChocolateCaliente) != 0)
                    {
                        _dblTotalGanacias += miCafeteria.CalcularPrecioChocolateCaliente(miCafeteria.ChocolateCaliente);
                        dtgDatos.Rows.Add(miCafeteria.HoraIngreso.ToString("dd/MM/yyyy"),miCafeteria.HoraIngreso.ToLongTimeString(),"Chocolate caliente",miCafeteria.ChocolateCaliente,miCafeteria.CalcularPrecioChocolateCaliente(miCafeteria.ChocolateCaliente).ToString("C"));
                    }
                    if(miCafeteria.CalcularPrecioCafeHelado(miCafeteria.CafeHelado) != 0)
                    {
                        _dblTotalGanacias += miCafeteria.CalcularPrecioCafeHelado(miCafeteria.CafeHelado);
                        dtgDatos.Rows.Add(miCafeteria.HoraIngreso.ToString("dd/MM/yyyy"),miCafeteria.HoraIngreso.ToLongTimeString(),"Cafe Helado", miCafeteria.CafeHelado, miCafeteria.CalcularPrecioCafeHelado(miCafeteria.CafeHelado).ToString("C"));
                    }
                    if(miCafeteria.CalcularPrecioChip(miCafeteria.Chip) != 0)
                    {
                        _dblTotalGanacias += miCafeteria.CalcularPrecioChip(miCafeteria.Chip);
                        dtgDatos.Rows.Add(miCafeteria.HoraIngreso.ToString("dd/MM/yyyy"),miCafeteria.HoraIngreso.ToLongTimeString(),"Chip",miCafeteria.Chip,miCafeteria.CalcularPrecioChip(miCafeteria.Chip).ToString("C"));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                miArchivo.Cerrar();
                lblGanaciasTotales.Text = "$" + _dblTotalGanacias;
            }
        }

        private void btnCrearPDF_Click(object sender, EventArgs e)
        {
            SaveFileDialog guardar = new SaveFileDialog();
            guardar.FileName = "REPORTE_REGISTRO_PEDIDOS_GANACIAS_ANTEIKU_COFFEE_" + DateTime.Now.ToString("ddMMyyyy") + ".pdf";


            //CREAR ARCHIVO PDF EN HTML 
            string paginahtml_texto = Properties.Resources.plantillaRegistro.ToString();
            
            paginahtml_texto = paginahtml_texto.Replace("@FECHA", DateTime.Now.ToString("dd/MM/yyyy"));
            paginahtml_texto = paginahtml_texto.Replace("@HORA", DateTime.Now.ToLongTimeString());

            String fila = string.Empty;


            foreach (DataGridViewRow row in dtgDatos.Rows)
            {
                fila += "<tr>";
                fila += "<td>" + row.Cells["Fecha"].Value.ToString() + "</td>";
                fila += "<td>" + row.Cells["Hora"].Value.ToString() + "</td>";
                fila += "<td>" + row.Cells["Orden del pedido"].Value.ToString() + "</td>";
                fila += "<td>" + row.Cells["Cantidad"].Value.ToString() + "</td>";
                fila += "<td>" + row.Cells["Precio a pagar"].Value.ToString() + "</td>";
                fila += "</tr>";
            }


            paginahtml_texto = paginahtml_texto.Replace("@FILAS", fila);
            paginahtml_texto = paginahtml_texto.Replace("@TOTAL", _dblTotalGanacias.ToString("C"));
            //GENERAR ARCHIVO PDF
            if (guardar.ShowDialog() == DialogResult.OK)
            {
                //GUARDARLO EN UN ARCHIVO DE MEMORIA
                using (FileStream stream = new FileStream(guardar.FileName, FileMode.Create))
                {
                    //CREAR ARCHIVO PDF
                    Document pdfDoc = new Document(PageSize.A4, 30, 30, 30, 30);
                    //CADA CAMBIO QUE SE HACE LO GUARDA EN EL ARCHIVO DE MEMORIA
                    PdfWriter writer = PdfWriter.GetInstance(pdfDoc, stream);
                    //ABRIR PDF
                    pdfDoc.Open();

                    //LO QUE LE VOY A PONER AL PDF
                    pdfDoc.Add(new Phrase(""));

                    //AGREGAR IMAGEN
                    iTextSharp.text.Image img = iTextSharp.text.Image.GetInstance(Properties.Resources.LOGO, System.Drawing.Imaging.ImageFormat.Png);
                    //DEFINIR EL ANCHO
                    //120 ANCHO x
                    //50 ALTURA y
                    img.ScaleToFit(90, 50);
                    img.Alignment = iTextSharp.text.Image.UNDERLYING;
                    //(x,y)
                    img.SetAbsolutePosition(pdfDoc.LeftMargin + 35, pdfDoc.Top - 90);
                    pdfDoc.Add(img);


                    //LEER ESTA ESTRUCTURA HTML
                    using (StringReader sr = new StringReader(paginahtml_texto))
                    {
                        //LEER AL PDF
                        XMLWorkerHelper.GetInstance().ParseXHtml(writer, pdfDoc, sr);

                    }


                    //CERRAR PDF
                    pdfDoc.Close();
                    //ARCHIVO DE MEMORIA CERRAR
                    stream.Close();
                    MessageBox.Show("Se creo el pdf con el registro actual!", "Operacion exitosa");
                }
            }
        }
    }
}
