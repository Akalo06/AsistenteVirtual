using Emgu.CV;
using Emgu.CV.Face;
using Emgu.CV.Structure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static System.Net.Mime.MediaTypeNames;

namespace PRA1_BIV_Martinez_Manuel
{
    /// <summary>
    /// Lógica de interacción para Login.xaml
    /// </summary>



    public partial class Login : Window
    {
        VideoCapture camara;
        CascadeClassifier detectorRostro;
        LBPHFaceRecognizer reconocedor;

        bool accesoCorrecto = false;

        List<Image<Gray, byte>> imagenesEntrenamiento = new List<Image<Gray, byte>>();
        List<int> etiquetas = new List<int>();

        public Login()
        {
            InitializeComponent();

            this.Closing += VentanaCerrando;

            detectorRostro = new CascadeClassifier("Recursos/haarcascade_frontalface_default.xml");
            reconocedor = new LBPHFaceRecognizer(1, 8, 8, 8, 100);
            CargarCarasEntrenamiento();
            ListarCamaras();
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
        }

        // ============================
        // DETENER CAMARA
        // ============================
        private void DetenerCamara(object sender, RoutedEventArgs e)
        {
            try
            {
                if (camara != null)
                {
                    camara.ImageGrabbed -= ProcesarFrame;
                    camara.Stop();
                    camara.Dispose();
                    camara = null;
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

            if (frame.IsEmpty) return;

            var imagenColor = frame.ToImage<Bgr, byte>();
            var imagenGris = imagenColor.Convert<Gray, byte>();

            var rostros = detectorRostro.DetectMultiScale(imagenGris, 1.2, 5);

            foreach (var rostro in rostros)
            {
                imagenColor.Draw(rostro, new Bgr(0, 255, 0), 2);

                var rostroRecortado = imagenGris.Copy(rostro)
                    .Resize(100, 100, Emgu.CV.CvEnum.Inter.Cubic);

                if (etiquetas.Count > 0)
                {
                    var resultado = reconocedor.Predict(rostroRecortado.Mat);

                    if (resultado.Label == 1 && resultado.Distance < 80)
                    {
                        imagenColor.Draw("ACCESO PERMITIDO",
                            rostro.Location,
                            Emgu.CV.CvEnum.FontFace.HersheySimplex,
                            1,
                            new Bgr(0, 255, 0));

                        accesoCorrecto = true;

                        Dispatcher.Invoke(() =>
                        {
                            DetenerCamara(null, null);
                            MessageBox.Show("LOGIN CORRECTO");
                            this.Close();

                        });

                        return;
                    }
                    else
                    {
                        imagenColor.Draw("DESCONOCIDO",
                            rostro.Location,
                            Emgu.CV.CvEnum.FontFace.HersheySimplex,
                            1,
                            new Bgr(0, 0, 255));
                    }
                }
            }

            Dispatcher.Invoke(() =>
            {
                imgCamara.Source = ConvertirBitmap(frame);
            });

            imagenColor.Dispose();
            frame.Dispose();
        }

        // ============================
        // REGISTRAR CARA
        // ============================
        private void RegistrarCara(object sender, RoutedEventArgs e)
        {
            if (camara == null)
            {
                MessageBox.Show("Primero inicia la cámara");
                return;
            }

            Mat frame = camara.QueryFrame();
            if (frame == null) return;

            var imgColor = frame.ToImage<Bgr, byte>();
            var imgGris = imgColor.Convert<Gray, byte>();

            var rostros = detectorRostro.DetectMultiScale(imgGris, 1.2, 5);

            foreach (var rostro in rostros)
            {
                var rostroImg = imgGris.Copy(rostro)
                    .Resize(100, 100, Emgu.CV.CvEnum.Inter.Cubic);

                // Agregar a lista para entrenamiento
                imagenesEntrenamiento.Add(rostroImg);
                etiquetas.Add(1);

                // Guardar la imagen en la carpeta Recursos/Rostros
                string carpeta = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Recursos", "Rostros");
                if (!Directory.Exists(carpeta))
                    Directory.CreateDirectory(carpeta);

                string archivo = System.IO.Path.Combine(carpeta, $"rostro_{DateTime.Now.Ticks}.jpg");
                rostroImg.Save(archivo); // Guarda como JPG

                // Entrenar reconocedor
                var mats = imagenesEntrenamiento.Select(i => i.Mat).ToArray();
                reconocedor.Train(mats, etiquetas.ToArray());

                MessageBox.Show($"Cara registrada y guardada en {archivo}");
                break;
            }
        }

        private void CargarCarasEntrenamiento()
        {   // Cargar la imagen en la carpeta Recursos/Rostros
            string carpeta = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Recursos", "Rostros");

            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            var archivos = Directory.GetFiles(carpeta, "*.jpg");

            imagenesEntrenamiento.Clear();
            etiquetas.Clear();

            int etiqueta = 1; // Cambia si tienes varios usuarios

            foreach (var archivo in archivos)
            {
                Image<Gray, byte> img = new Image<Gray, byte>(archivo);
                imagenesEntrenamiento.Add(img);
                etiquetas.Add(etiqueta);
            }

            if (imagenesEntrenamiento.Count > 0)
            {
                var mats = imagenesEntrenamiento.Select(i => i.Mat).ToArray();
                reconocedor.Train(mats, etiquetas.ToArray());
                MessageBox.Show($"Se cargaron {imagenesEntrenamiento.Count} caras desde Recursos/Rostros.");
            }
            else
            {
                MessageBox.Show("No hay caras guardadas en Recursos/Rostros.");
            }
        }

        // ============================
        // CERRAR VENTANA
        // ============================
        private void VentanaCerrando(object sender, CancelEventArgs e)
        {
            DetenerCamara(null, null);

            if (!accesoCorrecto)
                System.Windows.Application.Current.Shutdown();
        }

        protected override void OnClosed(EventArgs e)
        {
            DetenerCamara(null, null);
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


