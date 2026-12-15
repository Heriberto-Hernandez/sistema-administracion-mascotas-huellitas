using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using veterinaria.Datos;

namespace veterinaria.Pantallas
{
    /// <summary>
    /// Lógica de interacción para DuenosPage.xaml
    /// </summary>
    public partial class DuenosPage : Page
    {
        private ObservableCollection<Models.Propietario> _propietarios = new ObservableCollection<Models.Propietario>();
        private Models.Propietario? _propietarioSeleccionado = null;

        public DuenosPage()
        {
            InitializeComponent();
            icDuenos.ItemsSource = _propietarios;
            Loaded += DuenosPage_Loaded;
        }
        private void DuenosPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                cargarPropietarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar los propietarios: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void LimpiarFormulario()
        {
            _propietarioSeleccionado = null;
            txtDuenoNombre.Clear();
            txtDuenoTelefono.Clear();
            txtDuenoEmail.Clear();
            txtDuenoDireccion.Clear();
        }
        private void TarjetaDueno_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is Border border && border.DataContext is Models.Propietario propietario)
            {
                _propietarioSeleccionado = propietario;
                txtDuenoNombre.Text = propietario.nombre;
                txtDuenoTelefono.Text = propietario.telefono;
                txtDuenoEmail.Text = propietario.email;
                txtDuenoDireccion.Text = propietario.direccion;
            }
        }
        private void txtDuenoNombre_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
        private void btnActualizarDueno_Click(object sender, RoutedEventArgs e)
        {
            if (_propietarioSeleccionado == null)
            {
                MessageBox.Show("Selecciona primero un dueño de la lista para actualizarlo.", "Sin selección", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string nombre = txtDuenoNombre.Text.Trim();
            string telefono = txtDuenoTelefono.Text.Trim();
            string email = txtDuenoEmail.Text.Trim();
            string direccion = txtDuenoDireccion.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombre) ||
                string.IsNullOrWhiteSpace(telefono) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(direccion))
            {
                MessageBox.Show("Por favor, complete todos los campos antes de actualizar.", "Campos incompletos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                Datos.PropietarioDAO propietarioDAO = new Datos.PropietarioDAO();
                Models.Propietario propietarioActualizado = new Models.Propietario(_propietarioSeleccionado.idPropietario,
                    nombre,
                    telefono,
                    email,
                    direccion
                );

                propietarioDAO.ActualizarPropietario(propietarioActualizado);
                MessageBox.Show("Propietario actualizado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                LimpiarFormulario();
                cargarPropietarios();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al actualizar el propietario: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnEliminarDueno_Click(object sender, RoutedEventArgs e)
        {
            if (_propietarioSeleccionado == null)
            {
                MessageBox.Show("Selecciona primero un dueño de la lista para eliminarlo.", "Sin selección", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            MessageBoxResult resultado = MessageBox.Show($"¿Estás seguro de que deseas eliminar al propietario '{_propietarioSeleccionado.nombre}'?", "Confirmar eliminación", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (resultado == MessageBoxResult.Yes)
            {
                try
                {
                    Datos.PropietarioDAO propietarioDAO = new Datos.PropietarioDAO();
                    propietarioDAO.EliminarPropietario(_propietarioSeleccionado.idPropietario);
                    MessageBox.Show("Propietario eliminado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    LimpiarFormulario();
                    cargarPropietarios();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar el propietario: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void cargarPropietarios()
        {
            // Implementación para cargar los propietarios en el DataGrid
            Datos.PropietarioDAO propietarioDAO = new Datos.PropietarioDAO();
            List<Models.Propietario> listaPropietarios = propietarioDAO.ListarPropietarios();
            _propietarios.Clear();
            foreach (Models.Propietario propietario in listaPropietarios)
            {
                _propietarios.Add(propietario);
            }
            txtTotalDuenos.Text = $"Total de Dueños: {_propietarios.Count}";
        }
        private void btnGuardarDueno_Click(object sender, RoutedEventArgs e)
        {
            string nombre = txtDuenoNombre.Text;
            string telefono = txtDuenoTelefono.Text;
            string email = txtDuenoEmail.Text;
            string direccion = txtDuenoDireccion.Text;
            // Implementación para agregar un nuevo propietario
            if (string.IsNullOrWhiteSpace(nombre) ||
               string.IsNullOrWhiteSpace(telefono) ||
               string.IsNullOrWhiteSpace(email) ||
               string.IsNullOrWhiteSpace(direccion))
            {
                MessageBox.Show("Por favor, complete todos los campos antes de guardar.", "Campos incompletos", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else
            {
                try
                {
                    Datos.PropietarioDAO propietarioDAO = new Datos.PropietarioDAO();
                    Models.Propietario nuevoPropietario = new Models.Propietario(0, nombre, telefono, email, direccion);
                    propietarioDAO.AgregarPropietario(nuevoPropietario);
                    MessageBox.Show("Propietario agregado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    // Limpiar los campos después de guardar
                    LimpiarFormulario();
                    // Recargar la lista de propietarios
                    cargarPropietarios();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al agregar el propietario: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}

         
