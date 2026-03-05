using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Face;
using Emgu.CV.Structure;
using clsNegocio;
using clsEntidad;
using System.Diagnostics;
using Emgu.CV.CvEnum;

namespace PGII_CONTROL_DE_TRANSPORTE
{
    public partial class PanelCrearReconocimiento : UserControl
    {
        private VideoCapture _captura;
        private CascadeClassifier _detector;
        private bool _camaraActiva = false;
        private LBPHFaceRecognizer _reconocedor;
        private clsFotoFacial_CN _logicaFacial = new clsFotoFacial_CN();
        private int _ultimoIDDetectado = -1;
        private string _rutaPersonasIDs;
        private List<int> _listaIDs = new List<int>();

        private Timer _timerCaptura = new Timer();
        private bool _fotoCapturada = false;

        public PanelCrearReconocimiento()
        {
            InitializeComponent();
            ConfigurarDetector();
            AsegurarEstructuraInicial();
        }

        private void ConfigurarDetector()
        {
            string rutaXML = Path.Combine(Application.StartupPath, "Recursos", "haarcascade_frontalface_default.xml");
            if (!File.Exists(rutaXML))
                throw new FileNotFoundException("Archivo Haar Cascade no encontrado: " + rutaXML);

            _detector = new CascadeClassifier(rutaXML);
        }

        private void AsegurarEstructuraInicial()
        {
            string carpeta = Path.Combine(Application.StartupPath, "Rostros");
            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            _rutaPersonasIDs = Path.Combine(carpeta, "personas.txt");
            if (!File.Exists(_rutaPersonasIDs))
                File.WriteAllText(_rutaPersonasIDs, "");
        }

        public void IniciarCamara()
        {
            if (_camaraActiva) return;

            try
            {
                for (int i = 0; i < 3; i++)
                {
                    _captura = new VideoCapture(i);
                    System.Threading.Thread.Sleep(300);

                    if (_captura.IsOpened)
                    {
                        _captura.ImageGrabbed += ProcesarFrame;
                        _captura.Start();
                        _camaraActiva = true;

                        for (int j = 0; j < 5; j++)
                        {
                            if (_captura.Grab()) break;
                            System.Threading.Thread.Sleep(50);
                        }

                        lblAyuda.Text = "Por favor, mantén tu rostro en el centro. Captura en 5 segundos...";
                        _timerCaptura.Interval = 5000;
                        _timerCaptura.Tick += TimerCaptura_Tick;
                        _timerCaptura.Start();

                        return;
                    }

                    _captura?.Dispose();
                    _captura = null;
                }

                MessageBox.Show("No se pudo abrir ninguna cámara.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar cámara: " + ex.Message);
                _camaraActiva = false;
            }
        }

        public void DetenerCamara()
        {
            if (!_camaraActiva) return;

            _captura?.Stop();
            _captura?.Dispose();
            _captura = null;
            _camaraActiva = false;

            if (pictureBox1.Image != null)
            {
                var img = pictureBox1.Image;
                pictureBox1.Image = null;
                img.Dispose();
            }
        }

        private void ProcesarFrame(object sender, EventArgs e)
        {
            if (!_camaraActiva || DesignMode || _captura == null) return;

            try
            {
                using (var frame = new Mat())
                {
                    if (!_captura.Retrieve(frame) || frame.IsEmpty)
                        return;

                    using (var imagenColor = frame.ToImage<Bgr, byte>())
                    {
                        using (var imagenGris = imagenColor.Convert<Gray, byte>())
                        {
                            var rostros = _detector.DetectMultiScale(imagenGris, 1.1, 10, Size.Empty);
                            foreach (var rostro in rostros)
                            {
                                imagenColor.Draw(rostro, new Bgr(Color.Red), 2);
                            }
                        }

                        this.Invoke((MethodInvoker)delegate
                        {
                            try
                            {
                                var oldImage = pictureBox1.Image;
                                pictureBox1.Image = imagenColor.ToBitmap();
                                oldImage?.Dispose();
                                pictureBox1.Refresh();
                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine($"Error PictureBox: {ex.Message}");
                            }
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error ProcesarFrame: {ex.Message}");
            }
        }

        private void TimerCaptura_Tick(object sender, EventArgs e)
        {
            _timerCaptura.Stop();
            lblAyuda.Text = "Procesando rostro...";
            CapturarYGuardarRostro();
        }

        private void CapturarYGuardarRostro()
        {
            if (_fotoCapturada) return;

            if (clsSesion.iduser == 0)
            {
                MessageBox.Show("No hay usuario logueado.");
                return;
            }

            using (var frame = new Mat())
            {
                if (!_captura.Retrieve(frame)) return;

                using (var imgColor = frame.ToImage<Bgr, byte>())
                using (var imgGris = imgColor.Convert<Gray, byte>())
                {
                    var rostros = _detector.DetectMultiScale(imgGris, 1.1, 10, Size.Empty);

                    if (rostros.Length == 0)
                    {
                        lblAyuda.Text = "No se detectó rostro. Intenta nuevamente.";
                        _timerCaptura.Start(); // Reintento
                        return;
                    }

                    CargarIDs();
                    int nuevoID = _listaIDs.Count > 0 ? _listaIDs.Max() + 1 : 1;
                    _listaIDs.Add(nuevoID);
                    GuardarIDs();

                    foreach (var r in rostros)
                    {
                        using (var rostro = imgGris.Copy(r).Resize(100, 100, Inter.Cubic))
                        {
                            string carpeta = Path.Combine(Application.StartupPath, "Rostros");
                            string ruta = Path.Combine(carpeta, $"{nuevoID}_{DateTime.Now.Ticks}.jpg");
                            rostro.Save(ruta);

                            using (MemoryStream ms = new MemoryStream())
                            {
                                rostro.ToBitmap().Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                                byte[] bytes = ms.ToArray();

                                try
                                {
                                    int idUsuario = clsSesion.iduser;
                                    _logicaFacial.GuardarFoto(idUsuario, bytes);
                                    lblAyuda.Text = $"✅ Foto guardada para IDUsuario: {idUsuario}";
                                    _fotoCapturada = true;
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show("Error al guardar rostro: " + ex.Message);
                                }
                            }
                        }

                        break;
                    }
                }
            }
        }

        private void CargarIDs()
        {
            _listaIDs.Clear();
            if (!File.Exists(_rutaPersonasIDs)) return;

            var lineas = File.ReadAllLines(_rutaPersonasIDs);
            foreach (var linea in lineas)
            {
                if (int.TryParse(linea, out int id))
                    _listaIDs.Add(id);
            }
        }

        private void GuardarIDs()
        {
            File.WriteAllLines(_rutaPersonasIDs, _listaIDs.ConvertAll(i => i.ToString()));
        }

        private void btnEntrenar_Click(object sender, EventArgs e)
        {
            EntrenarReconocedor();
            MessageBox.Show("Entrenamiento finalizado.");
        }

        private void EntrenarReconocedor()
        {
            var imagenes = new List<Image<Gray, byte>>();
            var etiquetas = new List<int>();

            string rutaRostros = Path.Combine(Application.StartupPath, "Rostros");
            if (!Directory.Exists(rutaRostros))
            {
                MessageBox.Show("No existe la carpeta 'Rostros'.");
                return;
            }

            string[] archivos = Directory.GetFiles(rutaRostros, "*.jpg");

            foreach (var archivo in archivos)
            {
                try
                {
                    var img = new Image<Gray, byte>(archivo);
                    imagenes.Add(img);

                    string[] partes = Path.GetFileNameWithoutExtension(archivo).Split('_');
                    if (int.TryParse(partes[0], out int id))
                        etiquetas.Add(id);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error con archivo {archivo}: {ex.Message}");
                }
            }

            if (imagenes.Count == 0)
            {
                MessageBox.Show("No hay imágenes para entrenar.");
                return;
            }

            _reconocedor?.Dispose();
            _reconocedor = new LBPHFaceRecognizer(1, 8, 8, 8, 100);
            _reconocedor.Train(imagenes.Select(i => i.Mat).ToArray(), etiquetas.ToArray());
        }

        private void pnliniciogrupo_Paint(object sender, PaintEventArgs e)
        {
            // (opcional) pintar fondo o bordes
        }
    }
}
