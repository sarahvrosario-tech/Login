using System.Windows;
using System.Windows.Media.Imaging;

namespace Login;

public partial class Painel : Window
{
    private int tempoMaximo = 30;
    public Painel()
    {
        InitializeComponent();
    }

    private void BotaoBuscarImagem(object sender, RoutedEventArgs e)
    {
        var nomeEstudante = tbEstudantname.Text;

        //Estrutura Switch-case
        switch (nomeEstudante)
        {
            case "sarah veiga":

                imagemAluna.Source = CriarImagem("https://doogspet.com/wp-content/uploads/freepik_edit-11-1.jpg");
                break;
            case "sarah":
                imagemAluna.Source = CriarImagem("https://doogspet.com/wp-content/uploads/freepik_edit-11-1.jpg");
                break;
            case "yatra":
                imagemAluna.Source =
                    CriarImagem("https://blog-static.petlove.com.br/wp-content/uploads/2020/01/gato-laranja.jpg");
                break;
            case "rebeca":
                imagemAluna.Source =
                    CriarImagem(
                        "https://ichef.bbci.co.uk/ace/ws/640/cpsprodpb/11F73/production/_120878537_4cfca0d7-2b27-474f-93b7-4c31269c5cdf.jpg.webp");
                break;
            case "maria fernanda":

                imagemAluna.Source =
                    CriarImagem(
                        "https://www.petlove.com.br/images/breeds/193446/profile/original/pinscher-p.jpg?1532539343");
                break;
            case "laura":

                imagemAluna.Source =
                    CriarImagem(
                        " https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQ6ci8QNCdp7NeO8yB_q08ksH_FyXX4xaKoaA&s");
                break;
            case "isabella":

                imagemAluna.Source =
                    CriarImagem(
                        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSqsWWaHhzslzIfR1o2g2rvshoefz4eu3Jixg&s");
                break;
            case "adrielly":

                imagemAluna.Source =
                    CriarImagem(
                        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcSWwzV54yZ6lFsOWuMhihre3CmvtUNY4HtuUg&s");
                break;
            case "rebecca":

                imagemAluna.Source =
                    CriarImagem(
                        "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcS51NXWQqF1JZkH3cwDwAv1csDDC00RadosGA&s");
                break;
            case "joyce":

                imagemAluna.Source =
                    CriarImagem(
                        "https://www.sonypictures.com.br/sites/brazil/files/styles/max_375_x_390/public/2022-03/BG_ESPETACULAR%20HOMEM-ARANHA.JPG?itok=NqAr_io-");
                break;

            default:
                imagemAluna.Source = CriarImagem("pack://application:,,,/Images/padrao.png");
                break;
        }
    }

    private static BitmapImage CriarImagem(string url)
    {
        var imagemBitmap = new BitmapImage();
        imagemBitmap.BeginInit();
        imagemBitmap.UriSource = new Uri(url);
        imagemBitmap.EndInit();
        return imagemBitmap;
    }

    private async void  GerenciarContagemRegressiva()
    {
        int contador = 0;
        while (contador < tempoMaximo)
        {
            await Task.Delay(1000);
            contador++;
            displayTemporizador.Text=$"Contagem Regressiva: {tempoMaximo - contador}s";
        }
        this.Close();
        
    }

    private async  void QuandoJanelaAbrir(object sender, RoutedEventArgs e)
    {
         GerenciarContagemRegressiva(); 
    }
    
}