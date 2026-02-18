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
using System.IO;

namespace LabirintusGUI
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            for (int i = 5; i < 20; i++)
            {
                cbSorokszama.Items.Add(i);
                cbOszlopokszama.Items.Add(i);
            }
            for (int i = 1; i < 16; i++)
            {
                cbAllomanyindexe.Items.Add(i);
            }
            cbSorokszama.SelectedItem = 12;
            cbOszlopokszama.SelectedItem = 12;
            cbAllomanyindexe.SelectedItem = 3;
        }

        private void btnLetrehoz_Click(object sender, RoutedEventArgs e)
        {
            for (int i = 0; i < MyLab.Children.Count;)
            {
                if (MyLab.Children[i] is CheckBox)
                {
                    MyLab.Children.Remove(MyLab.Children[i] as CheckBox);
                }
                else
                {
                    i++;
                }
            }
            int sorokSzama = (int)cbSorokszama.SelectedItem;
            int oszlopokSzama = (int)cbOszlopokszama.SelectedItem;
            for (int r = 0; r < sorokSzama; r++)
            {
                for (int c = 0; c < oszlopokSzama; c++)
                {
                    CheckBox aktualisCheckbox = new CheckBox();
                    aktualisCheckbox.Margin = new Thickness(20 + c * 15, 90 + r * 15, 0, 0);
                    if (r == 0 || r == sorokSzama - 1 || c == 0 || c == oszlopokSzama - 1)
                    {
                        aktualisCheckbox.IsChecked = true;
                        aktualisCheckbox.IsEnabled = false;
                    }
                    if (r == 1 && c == 0 || c == oszlopokSzama - 1 && r == sorokSzama - 2)
                    {
                        aktualisCheckbox.IsChecked = false;

                    }


                    MyLab.Children.Add(aktualisCheckbox);
                }
            }




        }

        private void btnMentes_Click(object sender, RoutedEventArgs e)
        {
            List<string> labirintus = new List<string>();
            int allomanyIndexe = (int)cbAllomanyindexe.SelectedItem;
            int sorokSzama = (int)cbSorokszama.SelectedItem;
            int oszlopokSzama = (int)cbOszlopokszama.SelectedItem;
            string sor = "";
            int sz = 0;
            foreach (var item in MyLab.Children)
            {
                if (item is CheckBox)
                {
                    CheckBox aktualisCB = (CheckBox)item;
                    sor += (bool)aktualisCB.IsChecked ? "X" : "";
                    sz++;
                }
                if (sz == oszlopokSzama)
                {
                    labirintus.Add(sor);
                    sor = "";
                    sz = 0;
                }

            }
            try
            {
                File.WriteAllLines($"Lab{allomanyIndexe}.txt", labirintus);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);    
            }
        }
    }
}