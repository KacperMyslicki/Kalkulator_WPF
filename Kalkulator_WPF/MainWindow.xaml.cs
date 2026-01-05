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

namespace kalkulator_wpf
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
            string liczba = "";
            string w = "";
            int dzialanie = 0;

            //działania

            private void dod_Click(object sender, RoutedEventArgs e)
            {
                w = liczba;
                dzialanie = 1;
                liczba = "";
            }

            private void ode_Click(object sender, RoutedEventArgs e)
            {
                w = liczba;
                dzialanie = 2;
                liczba = "";
            }

            private void raz_Click(object sender, RoutedEventArgs e)
            {
                w = liczba;
                dzialanie = 3;
                liczba = "";
            }

            private void pod_Click(object sender, RoutedEventArgs e)
            {
                w = liczba;
                dzialanie = 4;
                liczba = "";
            }

            private void sqrt_Click(object sender, RoutedEventArgs e)
            {
                w = liczba;
                dzialanie = 5;
                liczba = "";
            }

            private void pow_Click(object sender, RoutedEventArgs e)
            {
                w = liczba;
                dzialanie = 6;
                liczba = "";
            }

            //cyfry

            private void one_Click(object sender, RoutedEventArgs e) { 
                liczba += "1"; wynik.Content = liczba; 
            }
            private void two_Click(object sender, RoutedEventArgs e) { 
                liczba += "2"; wynik.Content = liczba; 
            }
            private void three_Click(object sender, RoutedEventArgs e) { 
                liczba += "3"; wynik.Content = liczba; 
            }
            private void four_Click(object sender, RoutedEventArgs e) { 
                liczba += "4"; wynik.Content = liczba; 
            }
            private void five_Click(object sender, RoutedEventArgs e) { 
                liczba += "5"; wynik.Content = liczba; 
            }
            private void six_Click(object sender, RoutedEventArgs e) { 
                liczba += "6"; wynik.Content = liczba; 
            }
            private void seven_Click(object sender, RoutedEventArgs e) { 
                liczba += "7"; wynik.Content = liczba; 
            }
            private void ejt_Click(object sender, RoutedEventArgs e) { 
                liczba += "8"; wynik.Content = liczba; 
            }
            private void nine_Click(object sender, RoutedEventArgs e) { 
                liczba += "9"; wynik.Content = liczba; 
            }
            private void zero_Click(object sender, RoutedEventArgs e) { 
                liczba += "0"; wynik.Content = liczba; 
            }

            private void kropka_Click(object sender, RoutedEventArgs e)
            {
                if (!liczba.Contains("."))
                    liczba += ".";
                wynik.Content = liczba;
            }

            //czyszczenie i wykonywanie działań

            private void C_Click(object sender, RoutedEventArgs e)
            {
                liczba = "";
                w = "";
                dzialanie = 0;
                wynik.Content = "0";
            }

            private void dzialaj_Click(object sender, RoutedEventArgs e)
            {
                if (!double.TryParse(w, out double liczba1) ||
                    !double.TryParse(liczba, out double liczba2))
                {
                    wynik.Content = "Błąd";
                    return;
                }

                double w1 = 0;

                switch (dzialanie)
                {
                    case 1: w1 = liczba1 + liczba2; break;
                    case 2: w1 = liczba1 - liczba2; break;
                    case 3: w1 = liczba1 * liczba2; break;

                    case 4:
                        if (liczba2 == 0)
                        {
                            MessageBox.Show("Nie można dzielić przez 0");
                            return;
                        }
                        w1 = liczba1 / liczba2;
                        break;

                    case 5:
                        if (liczba1 < 0)
                        {
                            MessageBox.Show("Pierwiastek z liczby ujemnej jest niedozwolony");
                            return;
                        }
                        w1 = Math.Sqrt(liczba1);
                        break;

                    case 6:
                        w1 = Math.Pow(liczba1, 2);
                        break;
                }

                wynik.Content = w1.ToString();
                liczba = w1.ToString();
                w = "";
                dzialanie = 0;
            }
}
}