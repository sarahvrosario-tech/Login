using System.Windows;

namespace Login;

/// <summary>
///     Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
//Inicio Main
{
    private const string USUARIO_PADRAO = "admin";
    private const string SENHA_PADRAO = "admin";


    public MainWindow()
    {
        InitializeComponent();
    }

    private void ButtonLogin(object sender, RoutedEventArgs e)
    {
        // inicio BotaoLogin
        var usuarioDigitado = tbUsuario.Text;
        var senhaDigitada = tbSenha.Text;
        
        if (string.IsNullOrWhiteSpace(usuarioDigitado) || string.IsNullOrWhiteSpace(senhaDigitada))
        {
            MessageBox.Show("Usuario e senha precisam ser informaods", "Informaçao pendente");
            return;
        }
            
        if (usuarioDigitado!= USUARIO_PADRAO || senhaDigitada != SENHA_PADRAO)
        { //False
            MessageBox.Show("O usuario e/ou senha  estao errado", "Erro");
            return;
        }
        
        MessageBox.Show("Boas vindas,Admin");
        var novaJanela = new Painel();
        novaJanela.Show();
    } // Fim BotaoLogin

    private void ButtonCadrasto(object sender, RoutedEventArgs e)
    {
        var novaJanela = new Cadastro(); // Aqui ele constroi a janela  na memoria RAM
        novaJanela.Show();// Envie s janela ao monitor
    }
}//Fim Main
