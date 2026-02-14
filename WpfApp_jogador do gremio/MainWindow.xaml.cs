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
            if (Txt_Cvv.Text.Length > 100 && Txt_Cvv.Text.Length < 200)
            {

            }
        }

        private void verificar_Click(object sender, RoutedEventArgs e)
        {
            {
                int numero;

                if (!int.TryParse(Txt_Cvv.Text, out numero))
                {
                    MessageBox.Show("CVV inválido. Digite apenas números.");
                    return;
                }

                if (numero > 0 && numero < 201)
                {
                    WindowCV CV = new WindowCV();
                    CV.Show();
                }
                else if (numero > 200 && numero < 501)
                {
                    WindowEdenilson Super = new WindowEdenilson();
                    Super.Show();
                }
                else if (numero > 500 && numero < 1000)
                {
                    WindowCristaldo vagabundo = new WindowCristaldo();
                    vagabundo.Show();
                }
                else
                {
                    MessageBox.Show("CVV fora do intervalo permitido.");
                }
            }
        }
        // Bloqueia letras e simbolos. valida tanto o numero do cartão quanto o cvv.
        private void SomenteNumeros(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text, 0);
        }
        

        //Aceita só 01/25, 12/30, etc evita datas invalidas.
        private void DataValidade(object sender, TextCompositionEventArgs e)
        {
            TextBox tb = sender as TextBox;
            string texto = tb.Text.Insert(tb.SelectionStart, e.Text);

            e.Handled = !System.Text.RegularExpressions.Regex
                .IsMatch(texto, @"^(0[1-9]|1[0-2])\/\d{0,2}$");
        }
        //Valida se tem letras no textbox, aceita acentos, não aceita numeros.
        private void SomenteLetras(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !System.Text.RegularExpressions.Regex
        .IsMatch(e.Text, @"^[a-zA-ZÀ-ú\s]+$");
        }

    }

}
