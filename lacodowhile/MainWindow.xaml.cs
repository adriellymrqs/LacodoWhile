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

namespace lacodowhile;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        tbNumeroEscolhido.Focus();
    }

    private void ComecarSortear(object sender, RoutedEventArgs e)
    {
        string numeroDigitado = tbNumeroEscolhido.Text;
        int numeroDigitadoCovertido = Convert.ToInt32(numeroDigitado);

        if (numeroDigitadoCovertido < 0 || numeroDigitadoCovertido > 10)
        {
            MessageBox.Show("O número digitado tem que ser entre 0 á 10.", "Error!");
            return;
        }

        int numeroEscolhidoMaquina;
        var sorteador = new Random();
        int contador = 0;

        do
        {
            numeroEscolhidoMaquina = sorteador.Next(0, 11);
            MessageBox.Show(
                $"O usuário escolheu {numeroDigitadoCovertido} e a máquinha escolheu {numeroEscolhidoMaquina}");
            contador++;
        } while (numeroEscolhidoMaquina != numeroDigitadoCovertido);

        MessageBox.Show($"O computador sorteou {contador} vezes");
    }

    private void QuandoEnterPressionado(object sender, KeyEventArgs e)
    {
        if (e.Key== Key.Enter)
        {
            ComecarSortear(sender,e);
            
        }
    }
}