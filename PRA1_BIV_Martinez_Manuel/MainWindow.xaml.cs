using System;
using System.Diagnostics;
using System.Speech.Recognition;
using System.Speech.Synthesis;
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
using static PRA1_BIV_Martinez_Manuel.VentanaDictado;


namespace PRA1_BIV_Martinez_Manuel
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        SpeechRecognitionEngine reconocedor;
        SpeechSynthesizer sintetizador;
        private Random generadorAleatorio = new Random();

        private VentanaDictado ventanaDictado;
        private bool modoDictadoActivo = false;

        bool escuchando = false;
        public MainWindow()
        {

            InitializeComponent();

            Login login = new Login();
            bool? resultado = login.ShowDialog();

            if (resultado == true)
            {
                Application.Current.Shutdown();
                return;
            }

            sintetizador = new SpeechSynthesizer();
            sintetizador.SetOutputToDefaultAudioDevice();

            InicializarReconocimiento();
        }

        private void InicializarReconocimiento()
        {
            try
            {
                reconocedor = new SpeechRecognitionEngine(new System.Globalization.CultureInfo("es-ES"));

                Choices comandos = new Choices();
                comandos.Add(new string[]
                {
                                    "hola",
                                    "qué hora es",
                                    "cerrar programa",
                                    "cómo te llamas",
                                    "abrir bloc de notas",
                                    "abrir calculadora",
                                    "abrir navegador",
                                    "abrir explorador",
                                    "abrir paint",
                                    "abrir cmd",
                                    "abrir word",
                                    "abrir excel",
                                    "Adios",
                                    "salir",
                                    "abrir correos",
                                    "cuentame un chiste",
                                    "juguemos piedra papel tijeras",
                                    "juguemos al parpadeo",
                                      "modo dictado",
                                     "cerrar dictado",
                                     "buscar"

                });

                GrammarBuilder gb = new GrammarBuilder();
                gb.Append(comandos);

                Grammar gramatica = new Grammar(gb);



                reconocedor.LoadGrammar(gramatica);
                reconocedor.SetInputToDefaultAudioDevice();

                reconocedor.SpeechRecognized += Reconocedor_SpeechRecognized;
                reconocedor.LoadGrammar(new DictationGrammar());
            }
            catch
            {
                MessageBox.Show("No se pudo iniciar reconocimiento de voz");
            }
        }



        public void BuscarEnNavegador(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return;

            // Codifica el texto para que funcione en una URL
            string consulta = Uri.EscapeDataString(texto);

            // URL de búsqueda en Google
            string url = $"https://www.google.com/search?q={consulta}";

            // Abre el navegador predeterminado
            ProcessStartInfo psi = new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            };

            Process.Start(psi);
        }
        private void BtnEscuchar_Click(object sender, RoutedEventArgs e)
        {
            if (!escuchando)
            {
                reconocedor.RecognizeAsync(RecognizeMode.Multiple);
                imgBoton.Source = new BitmapImage(new Uri("pack://application:,,,/Recursos/monoescucha.jpg"));
                btnEscuchar.Content = "⏹ Detener";
                escuchando = true;
            }
            else
            {
                reconocedor.RecognizeAsyncStop();
                imgBoton.Source = new BitmapImage(new Uri("pack://application:,,,/Recursos/monoespera.jpeg"));
                btnEscuchar.Content = "🎤 Iniciar";
                escuchando = false;
            }
        }

        private void Reconocedor_SpeechRecognized(object sender, SpeechRecognizedEventArgs e)
        {
            string texto = e.Result.Text.ToLower();

            Dispatcher.Invoke(() =>
            {
                // Mostrar lo que escuchó
                txtReconocido.Text = "Escuché: " + texto;

                // Si está en modo dictado
                if (modoDictadoActivo && texto != "cerrar dictado")
                {
                    ventanaDictado?.AgregarTexto(texto);
                    return;
                }
                //Si la palabra empieza por buscar, abriera el navegador sobre ese tema
                if (texto.StartsWith("buscar"))
                {
                    string busqueda = texto.Replace("buscar", "").Trim();
                    BuscarEnNavegador(busqueda);
                }
                else
                {


                    // Procesar comandos normales
                    ProcesarComando(texto);
                }
            });
        }

        private void ProcesarComando(string comando)
        {
            switch (comando)
            {
                case "hola":
                    Hablar("Hola, estoy listo para ayudarte humano.");
                    break;

                case "qué hora es":
                    Hablar("Son las " + DateTime.Now.ToShortTimeString());
                    break;

                case "cómo te llamas":
                    Hablar("Soy tu asistente virtual mono personal.");
                    break;

                case "cerrar programa":
                    Hablar("Cerrando el programa.");
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        Application.Current.Shutdown();
                    });
                    break;
                case "abrir bloc de notas":
                    Hablar("Abriendo bloc de notas");
                    Process.Start("notepad.exe");
                    break;


                case "abrir calculadora":
                    Hablar("Abriendo calculadora");
                    Process.Start("calc.exe");
                    break;

                case "juguemos piedra papel tijeras":
                    Hablar("EMPIEZO");
                    Hablar("3");
                    Hablar("2");
                    Hablar("1");

                    eleccion();

                    break;

                case "abrir explorador":
                    Hablar("Abriendo explorador de archivos");

                    Process.Start("explorer.exe");
                    break;

                case "abrir paint":
                    Hablar("Abriendo Paint");
                    Process.Start("mspaint.exe");
                    break;

                case "juguemos al parpadeo":
                    Hablar("Te advierto que no he perdido nunca");
                    juegoxaml juego = new juegoxaml();
                    bool? resultado = juego.ShowDialog();
                    break;

                case "abrir cmd":
                    AbrirPrograma("cmd.exe", "consola");
                    break;

                case "abrir navegador":
                    AbrirPrograma("https://www.google.com", "navegador");
                    break;
                case "abrir correos":
                    AbrirPrograma("https://www.gmail.com", "navegador");
                    break;

                case "abrir word":
                    AbrirPrograma(
                        "WINWORD.EXE",
                        "Word");
                    break;

                case "abrir excel":
                    AbrirPrograma(
                        "EXCEL.EXE",
                        "Excel");
                    break;
                case "adios":
                    Hablar("¡Nos vemos!");
                    Application.Current.Shutdown();
                    break;
                case "cuentame un chiste":

                    DecirChisteAleatorio();

                    break;

                case "salir":
                    Hablar("¡Nos vemos!");

                    Application.Current.Shutdown();
                    break;
                case "modo dictado":
                    ActivarModoDictado();
                    break;


                case "cerrar dictado":
                    CerrarModoDictado();
                    break;

                default:
                    Hablar("No entendí el comando.");
                    break;
            }
        }
        private void DecirChisteAleatorio()
        {
            string[] chistes =
            {
        "¿Por qué los robots no tienen amigos? Porque son todos circuitos cerrados.",
        "¿Cuál es el café más peligroso del mundo? El ex-preso.",
        "¿Qué hace una abeja en el gimnasio? Zum-ba.",
        "¿Por qué el libro de matemáticas estaba triste? Porque tenía muchos problemas.",
        "¿Qué le dice un bit al otro? Nos vemos en el bus.",
        "¿Qué le regalas a un niño sin brazos por Navidad? Nada, no podría abrirlo de todos modos."
    };

            int indice = generadorAleatorio.Next(chistes.Length);
            Hablar(chistes[indice]);
        }

        private void eleccion()
        {
            string[] elecciones =
                    {
                "PIEDRA",
                "PAPEL",
                "TIJERAS",

            };

            int indice = generadorAleatorio.Next(elecciones.Length);
            Hablar(elecciones[indice]);
        }

        private void Hablar(string texto)
        {

            sintetizador.SpeakAsync(texto);
        }
        private void AbrirPrograma(string ruta, string nombre)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = ruta,
                    // Usamos ShellExcute en true para poder usar el shell de windows
                    UseShellExecute = true
                });

                Hablar("Abriendo " + nombre);
            }
            catch (Exception ex)
            {
                Hablar("No pude abrir " + nombre);
                MessageBox.Show(ex.Message);
            }
        }
        private void ActivarModoDictado()
        {
            if (ventanaDictado == null)
            {
                ventanaDictado = new VentanaDictado();
                ventanaDictado.Show();
                modoDictadoActivo = true;
                Hablar("Modo dictado activado");
            }
        }

        private void CerrarModoDictado()
        {
            if (ventanaDictado != null)
            {
                ventanaDictado.Close();
                ventanaDictado = null;
                modoDictadoActivo = false;
                Hablar("Modo dictado desactivado");
            }
        }


    }
}