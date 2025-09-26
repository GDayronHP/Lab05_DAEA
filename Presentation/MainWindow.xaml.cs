using Business;
using DataAccess;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Presentation
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ClienteBL bl = new ClienteBL();

        public MainWindow()
        {
            InitializeComponent();
            CargarDatos();
        }

        private void CargarDatos()
        {
            dgClientes.ItemsSource = bl.Listar();
        }

        private void BtnAgregar_Click(object sender, RoutedEventArgs e)
        {
            var c = ObtenerCliente();
            bl.Insertar(c);
            CargarDatos();
        }

        private void BtnActualizar_Click(object sender, RoutedEventArgs e)
        {
            var c = ObtenerCliente();
            bl.Actualizar(c);
            CargarDatos();
        }

        private void BtnEliminar_Click(object sender, RoutedEventArgs e)
        {
            if (dgClientes.SelectedItem is Cliente c)
            {
                bl.Eliminar(c.IdCliente);
                CargarDatos();
            }
        }

        private void BtnRefrescar_Click(object sender, RoutedEventArgs e)
        {
            CargarDatos();
        }

        private Cliente ObtenerCliente()
        {
            return new Cliente
            {
                IdCliente = txtId.Text,
                NombreCompañia = txtNombreCompania.Text,
                NombreContacto = txtNombreContacto.Text,
                CargoContacto = txtCargoContacto.Text,
                Direccion = txtDireccion.Text,
                Ciudad = txtCiudad.Text,
                Region = txtRegion.Text,
                CodPostal = txtCodPostal.Text,
                Pais = txtPais.Text,
                Telefono = txtTelefono.Text,
                Fax = txtFax.Text
            };
        }

        private void dgClientes_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (dgClientes.SelectedItem is Cliente c)
            {
                txtId.Text = c.IdCliente;
                txtNombreCompania.Text = c.NombreCompañia;
                txtNombreContacto.Text = c.NombreContacto;
                txtCargoContacto.Text = c.CargoContacto;
                txtDireccion.Text = c.Direccion;
                txtCiudad.Text = c.Ciudad;
                txtRegion.Text = c.Region;
                txtCodPostal.Text = c.CodPostal;
                txtPais.Text = c.Pais;
                txtTelefono.Text = c.Telefono;
                txtFax.Text = c.Fax;
            }
        }

        private void BtnBuscar_Click(object sender, RoutedEventArgs e)
        {
            string filtro = txtBuscar.Text.Trim();
            if (!string.IsNullOrEmpty(filtro))
            {
                dgClientes.ItemsSource = bl.Buscar(filtro);
            }
            else
            {
                MessageBox.Show("Ingrese un criterio de búsqueda.", "Aviso", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}