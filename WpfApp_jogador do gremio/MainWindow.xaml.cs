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
                    if (numero > -100 && numero < 1)
                    {
                        WindowBolsonaro mito = new WindowBolsonaro();
                        mito.Show();
                    }
                }

                if (int.TryParse(CVV.Text, out numero))
                {
                    if (numero > 001 && numero < 011)
                    {
                        WindowCV CV = new WindowCV();
                        CV.Show();
                    }
                }

                if (int.TryParse(CVV.Text, out numero))
                {
                    if (numero > 011 && numero < 100)
                    {
                        WindowRonaldinho ronaldinho = new WindowRonaldinho();
                        ronaldinho.Show();
                    }
                }

                if (int.TryParse(CVV.Text, out numero))
                {
                    if (numero > 100 && numero < 200)
                    {
                        WindowCR7 CR7 = new WindowCR7();
                        CR7.Show();
                    }
                }

                if (int.TryParse(CVV.Text, out numero))
                {
                    if (numero > 200 && numero < 300)
                    {
                        WindowEdenilson Super = new WindowEdenilson();
                        Super.Show();
                    }
                }
                if (int.TryParse(CVV.Text, out numero))
                {
                    if (numero > 300 && numero < 400)
                    {
                        WindowSul MitoSul = new WindowSul();
                        MitoSul.Show();
                    }
                }
                if (int.TryParse(CVV.Text, out numero))
                {
                    if (numero > 400 && numero < 500)
                    {
                        WindowNeymar Neymar = new WindowNeymar();
                        Neymar.Show();
                    }
                }

                if (int.TryParse(CVV.Text, out numero))
                {
                    if (numero > 500 && numero < 600)
                    {
                        WindowCristaldo vagabundo = new WindowCristaldo();
                        vagabundo.Show();
                    }
                }
                if (int.TryParse(CVV.Text, out numero))
                {
                    if (numero > 600 && numero < 700)
                    {
                        WindowFenomeno fenomeno = new WindowFenomeno();
                        fenomeno.Show();
                    }
                }
                if (int.TryParse(CVV.Text, out numero))
                {
                    if (numero > 700 && numero < 800)
                    {
                        WindowDino Acre = new WindowDino();
                        Acre.Show();
                    }
                }
                if (int.TryParse(CVV.Text, out numero))
                {
                    if (numero > 800 && numero < 999)
                    {
                        WindowSoares Vampiro = new WindowSoares();
                        Vampiro.Show();
                    }
                }
                //Texto
            }
        }
    }
}
