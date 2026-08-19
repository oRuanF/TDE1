namespace Bhaskara
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void btCalcular_Clicked(object sender, EventArgs e)
        {
            double a = Convert.ToDouble(A.Text);
            double b = Convert.ToDouble(B.Text);
            double c = Convert.ToDouble(C.Text);

            if (a == 0)
            {
                lbResultado.Text = "O valor de A não pode ser zero.";
                lbDelta.Text = "Não calculado.";
                return;
            }
            double delta = Math.Pow(b, 2) - (4 * a * c);
            lbDelta.Text = $"{delta:F2}";

            if (delta < 0)
            {
                lbResultado.Text = "A equação não possui raízes reais.";
            }
            else if (delta == 0)
            {
                double x = -b / (2 * a);

                lbResultado.Text = $"X = {x:F2}";
            }
            else
            {
                double x1 = (-b + Math.Sqrt(delta)) / (2 * a);
                double x2 = (-b - Math.Sqrt(delta)) / (2 * a);

                lbResultado.Text = $"X1 = {x1:F2}\nX2 = {x2:F2}";
            }
        }
    }
}