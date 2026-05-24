namespace HolaAndroid
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        

        public MainPage()
        {
            InitializeComponent();
        }

       

        private void Reiniciar(object? sender, EventArgs e) 
        {
            count = 0;
           

        }

        private void OnCalcularClick(object? sender, EventArgs e) 
        {
            try 
            {
                int num1 = Convert.ToInt32(Numero1.Text);
                int num2 = Convert.ToInt32(Numero2.Text);

                int result = num1 + num2;

                Resultado.Text = "Resultado: "+result.ToString();
            }
            catch (FormatException a)
            {
                Resultado.Text = "Error, Ingrese solo Numeros Enteros"; 
            }
           
        }
    }
}
