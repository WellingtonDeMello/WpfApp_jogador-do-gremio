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

namespace WpfApp_jogador_do_gremio
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CVV_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (CVV.Text.Length > 100 && CVV.Text.Length < 200)
            {

            }
        }

        private void verificar_Click(object sender, RoutedEventArgs e)
        {
            {
                int numero;

                if (int.TryParse(CVV.Text, out numero))
                {
                    if (numero > 001 && numero < 200)
                    {
                        WindowCV CV = new WindowCV();
                        CV.Show();
                    }
                }

                if (int.TryParse(CVV.Text, out numero))
                {
                    if (numero > 201 && numero < 500)
                    {
                        WindowEdenilson Super = new WindowEdenilson();
                        Super.Show();
                    }
                }

                if (int.TryParse(CVV.Text, out numero))
                {
                    if (numero > 501 && numero < 999)
                    {
                        WindowCristaldo vagabundo = new WindowCristaldo();
                        vagabundo.Show();
                    }
                }

            }
        }
    }
}
