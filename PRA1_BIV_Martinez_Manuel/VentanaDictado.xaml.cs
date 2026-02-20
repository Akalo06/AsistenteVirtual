using System;
using System.Collections.Generic;
using System.Linq;
using System.Speech.Recognition;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static PRA1_BIV_Martinez_Manuel.VentanaDictado;

namespace PRA1_BIV_Martinez_Manuel
{
    /// <summary>
    /// Lógica de interacción para VentanaDictado.xaml
    /// </summary>
    public partial class VentanaDictado : Window
    {

        public VentanaDictado()
        {
            InitializeComponent();
        }

        public void AgregarTexto(string texto)
        {
            txtDictado.AppendText(texto + " ");
            txtDictado.ScrollToEnd();
        }


    }
}

