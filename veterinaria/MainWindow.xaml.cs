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
using veterinaria.Pantallas;

namespace veterinaria
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
            ///cuando se cargue la ventana, se ejecuta el evento MainWindow_Loaded
            btnNavMascotas.Click += btnNavMascotas_Click;
            btnNavDuenos.Click += btnNavDuenos_Click;
        }
        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                NavegarA(new DuenosPage(), "Administracion de Dueños", btnNavDuenos);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar la ventana principal: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        
        private void NavegarA(Page pagina, string titulo, Button botonActivo)
        {
            txtTituloSeccion.Text = titulo;//Reemplaza el texto del TextBlock txtTituloSeccion con el título de la sección correspondiente.
            frameContenido.Navigate(pagina);//Navega a la página especificada en el Frame frameContenido.
            MarcarBotonActivo(botonActivo);//Marca el botón correspondiente como activo, cambiando su estilo visual.
        }

        private void txtNombre_TextChanged(object sender, TextChangedEventArgs e)
        {
            
        }
        private void CargarMascotas()
        {
            // Implementación para cargar las mascotas en el DataGrid
            
        }

        private void btnNavMascotas_Click(object sender, RoutedEventArgs e)
        {
            NavegarA(new MascotasPage(), "Administración de Mascotas", btnNavMascotas);
        }

        private void btnNavDuenos_Click(object sender, RoutedEventArgs e)
        {
              NavegarA(new DuenosPage(), "Administración de Dueños", btnNavDuenos);
        }
        private void MarcarBotonActivo(Button botonActivo)
        {
            Button[] botones =
            {
        btnNavInicio, btnNavMascotas, btnNavDuenos, btnNavHistorial,
        btnNavVacunas, btnNavMedicinas, btnNavCitas, btnNavVeterinarios, btnNavConfiguracion
    };

            foreach (var btn in botones)
            {
                if (btn == botonActivo)
                {
                    btn.Background = new SolidColorBrush(Color.FromRgb(0x1F, 0x24, 0x29));
                    btn.Foreground = Brushes.White;
                    btn.FontWeight = FontWeights.SemiBold;
                }
                else
                {
                    btn.Background = Brushes.Transparent;
                    btn.Foreground = new SolidColorBrush(Color.FromRgb(0xE5, 0xE7, 0xEB));
                    btn.FontWeight = FontWeights.Normal;
                }
            }
        }
    }
}