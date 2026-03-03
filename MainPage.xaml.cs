namespace MauiAppIMC
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void Button_Clicked(object sender, EventArgs e)
        {
            double txt_altura = Convert.ToDouble(altura.Text);
            double txt_peso = Convert.ToDouble(peso.Text);
            string msg = "";

            double resultado = txt_peso / (txt_altura * txt_altura);

            if (resultado < 18.5)
            {
                msg = "Baixo Peso";
            }else if(resultado >= 18.5 && resultado <= 24.99)
            {
                msg = "Normal";
            } else if(resultado >= 25 && resultado <= 29.99)
            {
                msg = "Sobrepeso";
            }
            else
            {
                msg = "Obesidade";
            }
            
            DisplayAlertAsync("Resultado: ", "O resultado é: " + resultado.ToString("F2") + "\n" + "Sua classificação é: " + msg, "OK");

        }
    }
}
