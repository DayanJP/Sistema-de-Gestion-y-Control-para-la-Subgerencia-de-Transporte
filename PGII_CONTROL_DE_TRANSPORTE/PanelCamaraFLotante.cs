using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Face;
using Emgu.CV.Structure;
using clsNegocio;
using clsEntidad;
using System.IO;
using System.Diagnostics;

namespace PGII_CONTROL_DE_TRANSPORTE
{
    public partial class PanelCamaraFlotante : UserControl
    {
        private VideoCapture _captura;
        private CascadeClassifier _detector;
        private LBPHFaceRecognizer _reconocedor;
        private readonly clsFotoFacial_CN _logicaFacial = new clsFotoFacial_CN();
        private bool _camaraActiva = false;
        private bool _disposed = false;

        // Propiedades configurables
        public int CameraIndex { get; set; } = 0;
        public double RecognitionThreshold { get; set; } = 80;
        public int FrameWidth { get; set; } = 368;
        public int FrameHeight { get; set; } = 419;

        // Eventos públicos para comunicación con el formulario padre
        public event EventHandler ReconocimientoExitoso;
        public event EventHandler<string> ErrorOcurrido;
        public event EventHandler CamaraIniciada;
        public event EventHandler CamaraDetenida;

        private Label lblEstadoCamara;
        public PanelCamaraFlotante()
        {
            InitializeComponent();
            _reconocedor = new LBPHFaceRecognizer(1, 8, 8, 8, 100);
            InitializeDetector();


            if (lblEstadoCamara == null)
            {
                lblEstadoCamara = new Label
                {
                    AutoSize = false,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Dock = DockStyle.Top,
                    Height = 30,
                    ForeColor = Color.Red,
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    Text = ""
                };
                this.Controls.Add(lblEstadoCamara);
                lblEstadoCamara.BringToFront();
            }
        }

        public void IniciarCamara()
        {
            if (_camaraActiva) return;

            try
            {
                _captura = new VideoCapture(CameraIndex);
                if (!_captura.IsOpened)
                {
                    MostrarMensajeEstado("No hay cámara conectada o disponible.");
                    _captura.Dispose();
                    _captura = null;
                    _camaraActiva = false;
                    return;
                }

                _captura.SetCaptureProperty(Emgu.CV.CvEnum.CapProp.FrameWidth, FrameWidth);
                _captura.SetCaptureProperty(Emgu.CV.CvEnum.CapProp.FrameHeight, FrameHeight);
                _captura.ImageGrabbed += ProcesarFrame;
                _captura.Start();
                _camaraActiva = true;
                LimpiarMensajeEstado();
                OnCamaraIniciada();
            }
            catch (Exception ex)
            {
                _camaraActiva = false;
                MostrarMensajeEstado("No hay cámara conectada o disponible.");
                OnErrorOcurrido($"Error al iniciar la cámara: {ex.Message}");
            }
        }
        public void DetenerCamara()
        {
            try
            {
                if (!_camaraActiva) return;

                _captura?.Stop();
                _captura?.Dispose();
                _captura = null;
                _camaraActiva = false;

                // Limpiar imagen y mostrar mensaje
                ClearPictureBox();
                MostrarMensajeEstado("Cámara detenida.");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Error al detener cámara: {ex.Message}");
            }
        }

        private void MostrarMensajeEstado(string mensaje)
        {
            if (lblEstadoCamara == null) return;
            this.InvokeIfRequired(() =>
            {
                lblEstadoCamara.Text = mensaje;
                lblEstadoCamara.Visible = true;
            });
        }

        private void LimpiarMensajeEstado()
        {
            if (lblEstadoCamara == null) return;
            this.InvokeIfRequired(() =>
            {
                lblEstadoCamara.Text = "";
                lblEstadoCamara.Visible = false;
            });
        }
        private void InitializeDetector()
        {

            try
            {
                string rutaXML = Path.Combine(Application.StartupPath, "Recursos", "haarcascade_frontalface_default.xml");
                if (!File.Exists(rutaXML))
                {
                    throw new FileNotFoundException($"No se encontró el archivo Haar Cascade en: {rutaXML}");
                }
                _detector = new CascadeClassifier(rutaXML);
                EntrenarReconocedorDesdeBD();
            }
            catch (Exception ex)
            {
                OnErrorOcurrido($"Error al inicializar el detector: {ex.Message}");
            }
        }



        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (!DesignMode)
            {
                IniciarCamara();
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (_disposed) return;

            if (disposing)
            {
                // Liberar recursos administrados
                DetenerCamara();
                _reconocedor?.Dispose();
                _detector?.Dispose();

                if (pictureBox1.Image != null)
                {
                    var img = pictureBox1.Image;
                    pictureBox1.Image = null;
                    img.Dispose();
                }

                // Liberar componentes generados por el diseñador
                if (components != null)
                {
                    components.Dispose();
                }
            }

            // Liberar recursos no administrados
            // (agrega aquí si tienes recursos no administrados)

            _disposed = true;
            base.Dispose(disposing);
        }
        public bool CamaraActiva()
        {
            return _camaraActiva;
        }


        private void ClearPictureBox()
        {
            this.InvokeIfRequired(() =>
            {
                if (pictureBox1.Image != null)
                {
                    var oldImage = pictureBox1.Image;
                    pictureBox1.Image = null;
                    oldImage.Dispose();
                }
            });
        }

        private void ProcesarFrame(object sender, EventArgs e)
        {
            if (!_camaraActiva || DesignMode || _disposed) return;

            try
            {
                using (var frame = new Mat())
                {
                    if (!_captura.Retrieve(frame)) return;

                    using (var imagenColor = frame.ToImage<Bgr, byte>())
                    using (var imagenGris = imagenColor.Convert<Gray, byte>())
                    {
                        ProcessFaces(imagenColor, imagenGris);
                        UpdatePictureBox(imagenColor);
                    }
                }
            }
            catch (ObjectDisposedException)
            {
                _camaraActiva = false;
            }
            catch (Exception ex)
            {
                this.InvokeIfRequired(() => OnErrorOcurrido($"Error en frame: {ex.Message}"));
            }
        }

        private void ProcessFaces(Image<Bgr, byte> imagenColor, Image<Gray, byte> imagenGris)
        {
            var rostros = _detector.DetectMultiScale(imagenGris, 1.1, 10, Size.Empty);

            if (!ModeloListo())
            {
                this.InvokeIfRequired(() =>
                    OnErrorOcurrido("Modelo no está listo. Entrena con rostros primero."));
                return;
            }

            foreach (var rostro in rostros)
            {
                imagenColor.Draw(rostro, new Bgr(Color.Red), 2);

                using (var rostroRecortado = imagenGris.Copy(rostro).Resize(100, 100, Emgu.CV.CvEnum.Inter.Cubic))
                {
                    try
                    {
                        var resultado = _reconocedor.Predict(rostroRecortado.Mat);
                        if (resultado.Label != -1 && resultado.Distance < RecognitionThreshold)
                        {
                            this.InvokeIfRequired(() => HandleSuccessfulRecognition(resultado.Label));
                            break;
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Error en reconocimiento: {ex.Message}");
                    }
                }
            }
        }

        public bool ModeloListo()
        {
            if (_reconocedor == null)
                return false;

            try
            {
                // Intenta crear una predicción de prueba
                using (var testImage = new Mat(100, 100, Emgu.CV.CvEnum.DepthType.Cv8U, 1))
                {
                    testImage.SetTo(new MCvScalar(0));
                    var prediction = _reconocedor.Predict(testImage);
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        private void HandleSuccessfulRecognition(int userId)
        {
            var usuario = new clsUsuario_CN().ObtenerUsuarioPorId(userId);
            if (usuario != null)
            {
                EstablecerSesionUsuario(usuario);
                OnReconocimientoExitoso();
            }
        }

        private void UpdatePictureBox(Image<Bgr, byte> imagenColor)
        {
            this.InvokeIfRequired(() =>
            {
                var oldImage = pictureBox1.Image;
                pictureBox1.Image = imagenColor.ToBitmap();
                oldImage?.Dispose();
            });
        }

        private void EstablecerSesionUsuario(clsUsuario_CE usuario)
        {
            clsSesion.iduser = usuario.id_User;
            clsSesion.IdInspector = usuario.id_inspector;
            clsSesion.Usuario = usuario.Usuario;
            clsSesion.Password = usuario.Password;
            clsSesion.Correo = usuario.Correo;
            clsSesion.Cargo = usuario.Cargo;
            clsSesion.Estado = usuario.Estado;
            clsSesion.VigenciaLicencia = usuario.VigenciaLicencia;
        }

        private void EntrenarReconocedorDesdeBD()
        {
            try
            {
                var fotosBD = _logicaFacial.ObtenerFotos();

                if (fotosBD == null || fotosBD.Count == 0)
                {
                    Debug.WriteLine("No hay imágenes para entrenar en la BD");
                    return;
                }

                var mats = new List<Mat>();
                var labels = new List<int>();

                foreach (var fotoData in fotosBD)
                {
                    try
                    {
                        using (var ms = new MemoryStream(fotoData.Item2))
                        {
                            Mat mat = new Mat();
                            CvInvoke.Imdecode(ms.ToArray(), Emgu.CV.CvEnum.ImreadModes.Grayscale, mat);

                            if (!mat.IsEmpty)
                            {
                                // Redimensionar directamente en el Mat
                                Mat resized = new Mat();
                                CvInvoke.Resize(mat, resized, new Size(100, 100));
                                mats.Add(resized);
                                labels.Add(fotoData.Item1);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine($"Error procesando imagen ID {fotoData.Item1}: {ex.Message}");
                    }
                }

                if (mats.Count == 0)
                {
                    Debug.WriteLine("No se pudieron cargar imágenes válidas");
                    return;
                }

                // Liberar el reconocedor anterior si existe
                _reconocedor?.Dispose();

                // Crear y entrenar nuevo reconocedor
                _reconocedor = new LBPHFaceRecognizer(
                    radius: 1,
                    neighbors: 8,
                    gridX: 8,
                    gridY: 8,
                    threshold: 100);

                _reconocedor.Train(mats.ToArray(), labels.ToArray());

                Debug.WriteLine($"Modelo entrenado con {mats.Count} imágenes");

                // Liberar los Mats después del entrenamiento
                foreach (var mat in mats)
                {
                    mat.Dispose();
                }
            }
            catch (Exception ex)
            {
                OnErrorOcurrido($"Error crítico al entrenar: {ex.Message}");
            }
        }

        private Image<Gray, byte> ConvertBitmapToGrayImage(Bitmap bmp)
        {
            var imgGray = new Image<Gray, byte>(bmp.Width, bmp.Height);

            for (int y = 0; y < bmp.Height; y++)
            {
                for (int x = 0; x < bmp.Width; x++)
                {
                    Color pixel = bmp.GetPixel(x, y);
                    byte gris = (byte)((pixel.R * 0.299 + pixel.G * 0.587 + pixel.B * 0.114));
                    imgGray.Data[y, x, 0] = gris;
                }
            }

            return imgGray;
        }

        protected virtual void OnReconocimientoExitoso()
        {
            this.Invoke((MethodInvoker)delegate {
                ReconocimientoExitoso?.Invoke(this, EventArgs.Empty);
                this.Hide(); // Oculta el panel después de reconocer
            });
        }

        protected virtual void OnErrorOcurrido(string mensaje)
        {
            ErrorOcurrido?.Invoke(this, mensaje);
        }

        protected virtual void OnCamaraIniciada()
        {
            CamaraIniciada?.Invoke(this, EventArgs.Empty);
        }

        protected virtual void OnCamaraDetenida()
        {
            CamaraDetenida?.Invoke(this, EventArgs.Empty);
        }

        private void pnliniciogrupo_Paint(object sender, PaintEventArgs e)
        {

        }
    }

    public static class ControlExtensions
    {
        public static void InvokeIfRequired(this Control control, Action action)
        {
            if (control.InvokeRequired)
            {
                control.Invoke(action);
            }
            else
            {
                action();
            }
        }
    }
}
