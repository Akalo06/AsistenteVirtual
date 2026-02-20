using Emgu.CV;
using Emgu.CV.Face;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Speech.Recognition;
using System.Speech.Synthesis;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace PRA1_BIV_Martinez_Manuel
{
    /// <summary>
    /// Lógica de interacción para juegoxaml.xaml
    /// </summary>
    public partial class juegoxaml : Window
    {
        DispatcherTimer timer;
        int segundos = 0;
        VideoCapture camara;
        CascadeClassifier detectorRostro;
        private CascadeClassifier detectorPestañeo;
        LBPHFaceRecognizer reconocedor;
        SpeechRecognitionEngine reconocedorVoz;
        SpeechSynthesizer sintetizador;
        private CascadeClassifier clasificadorOjos;

        private bool detectando = false;
        private bool pestañeoActivo = false;
        private DateTime ultimoPestañeo = DateTime.MinValue;

        bool accesoCorrecto = false;



        public juegoxaml()
        {
            InitializeComponent();

            this.Closing += VentanaCerrando;

            detectorRostro = new CascadeClassifier("Recursos/haarcascade_frontalface_default.xml");
            detectorPestañeo = new CascadeClassifier("Recursos/haarcascade_eye.xml");

            sintetizador = new SpeechSynthesizer();
            sintetizador.SetOutputToDefaultAudioDevice();
            ListarCamaras();

            timer = new DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(1); // Cada 1 segundo
            timer.Tick += Timer_Tick;
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            segundos++;
            tiempo.Text = segundos.ToString(); // Mostrar en Label
        }
        // ============================
        // LISTAR CAMARAS
        // ============================
        private void ListarCamaras()
        {
            comboCamaras.Items.Clear();

            for (int i = 0; i < 5; i++)
            {
                using (VideoCapture temp = new VideoCapture(i))
                {
                    if (temp.IsOpened)
                        comboCamaras.Items.Add("Cámara " + i);
                }
            }

            if (comboCamaras.Items.Count > 0)
                comboCamaras.SelectedIndex = 0;
        }

        // ============================
        // INICIAR CAMARA
        // ============================
        private void IniciarCamara(object sender, RoutedEventArgs e)
        {
            if (camara != null) return;

            int indice = comboCamaras.SelectedIndex;

            camara = new VideoCapture(indice);
            camara.ImageGrabbed += ProcesarFrame;
            camara.Start();
            timer.Start();
        }

        // ============================
        // DETENER CAMARA
        // ============================
        private void DetenerCamara()
        {
            try
            {
                if (camara != null)
                {
                    camara.ImageGrabbed -= ProcesarFrame;
                    camara.Stop();
                    camara.Dispose();
                    camara = null;
                    timer.Stop();
                }
            }
            catch { }
        }

        // ============================
        // PROCESAR FRAME
        // ============================
        private void ProcesarFrame(object sender, EventArgs e)
        {
            if (camara == null) return;

            Mat frame = new Mat();
            camara.Retrieve(frame);

            var image = frame.ToImage<Bgr, byte>();
            var gray = image.Convert<Gray, byte>();

            var rostros = detectorRostro.DetectMultiScale(gray, 1.1, 6, new System.Drawing.Size(80, 80));

            foreach (var rostro in rostros)
            {
                image.Draw(rostro, new Bgr(System.Drawing.Color.Red), 2);

                var rostroROI = gray.GetSubRect(rostro);
                var ojos = clasificadorOjos.DetectMultiScale(rostroROI, 1.1, 6, new System.Drawing.Size(20, 20));

                foreach (var ojo in ojos)
                {
                    System.Drawing.Rectangle ojoGlobal = new System.Drawing.Rectangle(
                        rostro.X + ojo.X,
                        rostro.Y + ojo.Y,
                        ojo.Width,
                        ojo.Height);

                    image.Draw(ojoGlobal, new Bgr(System.Drawing.Color.Blue), 2);
                }

                detectarPestañeo(ojos.Length);
            }

            Dispatcher.Invoke(() =>
            {
                imgCamara.Source = ConvertirBitmap(frame);
            });

            image.Dispose();
            frame.Dispose();

        }
        private void detectarPestañeo(int cantidadOjos)
        {
            if (cantidadOjos == 1 && !pestañeoActivo)
            {
                if ((DateTime.Now - ultimoPestañeo).TotalSeconds > 1)
                {
                    pestañeoActivo = true;
                    ultimoPestañeo = DateTime.Now;

                    Dispatcher.Invoke(() =>
                    {
                        MessageBox.Show("PESTAÑEO DETECTADO");
                        timer.Stop();
                        Hablar("Perdiste, tu puntuación es de:" + tiempo.Text);
                    });
                }
            }

            if (cantidadOjos >= 2)
            {
                pestañeoActivo = false;
                Dispatcher.Invoke(() =>
                {
                    txtEstado.Text = "";
                });
            }
        }
        private void Hablar(string texto)
        {

            sintetizador.SpeakAsync(texto);
        }

        // ============================
        // CERRAR VENTANA
        // ============================
        private void VentanaCerrando(object sender, CancelEventArgs e)
        {
            DetenerCamara();


        }
        //Se detiene la camara si se cierra la ventana
        protected override void OnClosed(EventArgs e)
        {
            DetenerCamara();
            base.OnClosed(e);
        }

        // ============================
        // CONVERTIR IMAGEN
        // ============================
        private BitmapSource ConvertirBitmap(Mat mat)
        {
            using (var bitmap = mat.ToBitmap())
            {
                var ptr = bitmap.GetHbitmap();

                return System.Windows.Interop.Imaging.CreateBitmapSourceFromHBitmap(
                    ptr,
                    IntPtr.Zero,
                    Int32Rect.Empty,
                    BitmapSizeOptions.FromEmptyOptions());
            }
        }
    }
}

