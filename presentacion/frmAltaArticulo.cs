using dominio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using negocio;
using static System.Net.Mime.MediaTypeNames;
using System.Configuration;
using System.IO;


namespace presentacion
{
    public partial class frmAltaArticulo : Form

    {
        private Articulo articulos = null;
        private OpenFileDialog archivo = null;


        public frmAltaArticulo()
        {
            InitializeComponent();
        }

        public frmAltaArticulo(Articulo articulos)
        {
            InitializeComponent();
            this.articulos = articulos;
            Text = "Modificar Articulo";
        }




        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {


            ArticuloNegocio negocio = new ArticuloNegocio();



            try
            {
                if (articulos == null)
                    articulos = new Articulo();

                articulos.Codigo = txtCodigo.Text;
                articulos.Nombre = txtNombre.Text;
                articulos.Descripcion = txtDescripcion.Text;
                //articulos.ImagenUrl = txtImagenUrl.Text;
                articulos.Precio = decimal.Parse(txtPrecio.Text);
                articulos.Categoria = (Categoria)cboCategoria.SelectedItem;
                articulos.Marca = (Marca)cboMarca.SelectedItem;

                if (articulos.Id != 0)
                {
                    negocio.modificar(articulos);
                    MessageBox.Show("Modificado exitosamente");

                }
                else
                {
                    negocio.agregar(articulos);
                    MessageBox.Show("Agregado exitosamente");

                }

                //if (archivo != null && !(txtImagenUrl.Text.ToUpper().Contains("HTTP")))
                //    File.Copy(archivo.FileName, ConfigurationManager.AppSettings["images-folder"] + archivo.SafeFileName);



                Close();



            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }
        }

        private void frmAltaArticulos_Load(object sender, EventArgs e)
        {
            MarcaNegocio marcasNegocio = new MarcaNegocio();
            cboMarca.ValueMember = "Id";
            cboMarca.DisplayMember = "Descripcion";
            CategoriaNegocio categoriasNegocio = new CategoriaNegocio();
            cboCategoria.ValueMember = "Id";
            cboCategoria.DisplayMember = "Descripcion";






            try
            {
                cboCategoria.DataSource = categoriasNegocio.listar();


                cboMarca.DataSource = marcasNegocio.listar();



                if (articulos != null)
                {
                    txtCodigo.Text = articulos.Codigo;
                    txtNombre.Text = articulos.Nombre;
                    txtDescripcion.Text = articulos.Descripcion;
                    //txtImagenUrl.Text = articulos.ImagenUrl;
                    //cargarImagen(articulos.ImagenUrl);
                    txtPrecio.Text = articulos.Precio.ToString();
                    cboCategoria.SelectedValue = articulos.Categoria.Id;
                    cboMarca.SelectedValue = articulos.Marca.Id;
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.ToString());
            }


        }


        //private void txtImagenUrl_Leave(object sender, EventArgs e)
        //{
        //    cargarImagen(txtImagenUrl.Text);
        //}

        //private void cargarImagen(string imagen)
        //{
        //    try
        //    {
        //        pbxArticulo.Load(imagen);
        //    }
        //    catch (Exception ex)
        //    {

        //        pbxArticulo.Load("https://commercial.bunn.com/img/image-not-available.png");

        //    }
        //}



        //private void btnAgregarImagen_Click(object sender, EventArgs e)
        //{
        //    archivo = new OpenFileDialog();
        //    archivo.Filter = "jpg|*.jpg|png|*.png";
        //    if (archivo.ShowDialog() == DialogResult.OK)
        //    {
        //        txtImagenUrl.Text = archivo.FileName;
        //        cargarImagen(archivo.FileName);


        //    }

        //}


    }
}