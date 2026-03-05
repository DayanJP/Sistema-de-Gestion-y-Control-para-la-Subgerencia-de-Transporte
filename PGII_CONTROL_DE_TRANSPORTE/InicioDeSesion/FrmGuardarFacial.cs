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

namespace PGII_CONTROL_DE_TRANSPORTE
{
    public partial class FrmGuardarFacial : Form
    {
        private Timer timerCaptura = new Timer();
        private bool fotoCapturada = false;

        private VideoCapture captura;
        private CascadeClassifier detector;
        private bool camaraActiva = false;

        private LBPHFaceRecognizer reconocedor;
        private List<Image<Gray, byte>> imagenesEntrenamiento = new List<Image<Gray, byte>>();
        private List<int> etiquetas = new List<int>();
        private Dictionary<int, string> nombres = new Dictionary<int, string>();



        private List<int> listaIDs = new List<int>();
        private string rutaPersonasIDs = Path.Combine(Application.StartupPath, "Rostros", "personas.txt");

        private int ultimoIDDetectado = -1;

        private clsFotoFacial_CN logicaFacial = new clsFotoFacial_CN();

        public FrmGuardarFacial()
        {
            InitializeComponent();
            string rutaXML = Path.Combine(Application.StartupPath, "Recursos", "haarcascade_frontalface_default.xml");
            detector = new CascadeClassifier(rutaXML);

            timerCaptura.Interval = 5000;
            timerCaptura.Tick += Timer_Tick;
        }

        private void FrmGuardarFacial_Load(object sender, EventArgs e)
        {
           

            AsegurarEstructuraInicial();

            try
            {
                captura = new VideoCapture();
                captura.ImageGrabbed += ProcesarFrame;
                captura.Start();
                camaraActiva = true;

                lblAyuda.Text = "Por favor, mantén tu rostro en el centro. Captura en 5 segundos...";
                timerCaptura.Start();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar la cámara: " + ex.Message);
            }
        }

        private void AsegurarEstructuraInicial()
        {
            string carpeta = Path.Combine(Application.StartupPath, "Rostros");
            if (!Directory.Exists(carpeta))
                Directory.CreateDirectory(carpeta);

            if (!File.Exists(rutaPersonasIDs))
                File.WriteAllText(rutaPersonasIDs, "");
        }

        private void ProcesarFrame(object sender, EventArgs e)
        {
            if (!camaraActiva) return;

            try
            {
                Mat frame = new Mat();
                captura.Retrieve(frame);
                Image<Bgr, byte> imagenColor = frame.ToImage<Bgr, byte>();
                Image<Gray, byte> imagenGris = imagenColor.Convert<Gray, byte>();

                Rectangle[] rostros = detector.DetectMultiScale(imagenGris, 1.1, 10, Size.Empty);

                foreach (Rectangle rostro in rostros)
                {
                    imagenColor.Draw(rostro, new Bgr(Color.Red), 2);

                    if (reconocedor != null && imagenesEntrenamiento.Count > 0)
                    {
                        Image<Gray, byte> rostroRecortado = imagenGris.Copy(rostro).Resize(100, 100, Emgu.CV.CvEnum.Inter.Cubic);
                        var resultado = reconocedor.Predict(rostroRecortado.Mat);

                        string texto = "Desconocido";

                        if (resultado.Label != -1 && resultado.Distance < 80)
                        {
                            texto = $"ID {resultado.Label}";

                            if (ultimoIDDetectado != resultado.Label)
                            {
                                ultimoIDDetectado = resultado.Label;
                                MessageBox.Show($"Rostro identificado con ID: {resultado.Label}");
                            }
                        }
                        else
                        {
                            ultimoIDDetectado = -1;
                        }

                        imagenColor.Draw(texto, new Point(rostro.X - 2, rostro.Y - 2),
                            Emgu.CV.CvEnum.FontFace.HersheyComplex, 1.0, new Bgr(Color.Lime));
                    }
                }

                pictureBox1.Image = imagenColor.ToBitmap();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error en frame: " + ex.Message);
            }
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            timerCaptura.Stop();
            lblAyuda.Text = "Procesando rostro...";
            CapturarYGuardarRostro();
        }

        private void CapturarYGuardarRostro()
        {
            if (fotoCapturada) return;
            if (clsEntidad.clsSesion.iduser == 0)
            {
                MessageBox.Show("No hay usuario logueado. Por favor inicia sesión primero.");
                return;
            }



            Mat frame = new Mat();
            captura.Retrieve(frame);
            Image<Bgr, byte> imgColor = frame.ToImage<Bgr, byte>();
            Image<Gray, byte> imgGris = imgColor.Convert<Gray, byte>();

            Rectangle[] rostros = detector.DetectMultiScale(imgGris, 1.1, 10, Size.Empty);

            if (rostros.Length == 0)
            {
                lblAyuda.Text = "No se detectó ningún rostro. Intenta nuevamente.";
                timerCaptura.Start(); // ✅ Esto reinicia el intento después de 5 segundos
                return;
            }

            CargarIDs();
            int nuevoID = listaIDs.Count > 0 ? listaIDs.Max() + 1 : 1;
            listaIDs.Add(nuevoID);
            GuardarIDs();

            foreach (Rectangle r in rostros)
            {
                Image<Gray, byte> rostro = imgGris.Copy(r).Resize(100, 100, Emgu.CV.CvEnum.Inter.Cubic);

                string carpeta = Path.Combine(Application.StartupPath, "Rostros");
                string ruta = Path.Combine(carpeta, $"{nuevoID}_{DateTime.Now.Ticks}.jpg");
                rostro.Save(ruta);

                using (MemoryStream ms = new MemoryStream())
                {
                    rostro.ToBitmap().Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                    byte[] bytes = ms.ToArray();

                    try
                    {
                        int idUsuarioSesion = clsSesion.iduser;
                        logicaFacial.GuardarFoto(idUsuarioSesion, bytes);
                        lblAyuda.Text = $"✅ Foto guardada para IDUsuario: {idUsuarioSesion}";
                        fotoCapturada = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al guardar rostro: " + ex.Message);
                    }
                }

                break;
            }
        }

        private void CargarIDs()
        {
            listaIDs.Clear();
            if (!File.Exists(rutaPersonasIDs)) return;

            var lineas = File.ReadAllLines(rutaPersonasIDs);
            foreach (var linea in lineas)
            {
                if (int.TryParse(linea, out int id))
                    listaIDs.Add(id);
            }
        }

        private void GuardarIDs()
        {
            File.WriteAllLines(rutaPersonasIDs, listaIDs.ConvertAll(i => i.ToString()));
        }

        private void btnIndentificar_Click(object sender, EventArgs e)
        {
            EntrenarReconocedor();
            MessageBox.Show("Entrenamiento finalizado. Reconociendo...");
        }

        private void EntrenarReconocedor()
        {
            imagenesEntrenamiento.Clear();
            etiquetas.Clear();
            nombres.Clear();

            string rutaRostros = Path.Combine(Application.StartupPath, "Rostros");
            if (!Directory.Exists(rutaRostros))
            {
                MessageBox.Show("No existe la carpeta 'Rostros'.");
                return;
            }

            string[] archivos = Directory.GetFiles(rutaRostros, "*.jpg");

            foreach (string archivo in archivos)
            {
                try
                {
                    var rostro = new Image<Gray, byte>(archivo);
                    imagenesEntrenamiento.Add(rostro);

                    string nombreArchivo = Path.GetFileNameWithoutExtension(archivo);
                    string[] partes = nombreArchivo.Split('_');
                    if (int.TryParse(partes[0], out int id))
                    {
                        etiquetas.Add(id);
                        if (!nombres.ContainsKey(id))
                            nombres.Add(id, $"ID {id}");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error con archivo: " + archivo + "\n" + ex.Message);
                }
            }

            if (imagenesEntrenamiento.Count != etiquetas.Count)
            {
                MessageBox.Show("Error: cantidad de imágenes y etiquetas no coincide.");
                return;
            }

            if (imagenesEntrenamiento.Count == 0)
            {
                MessageBox.Show("No hay imágenes para entrenar.");
                return;
            }

            reconocedor = new LBPHFaceRecognizer(1, 8, 8, 8, 100);
            reconocedor.Train(imagenesEntrenamiento.Select(img => img.Mat).ToArray(), etiquetas.ToArray());
        }

        private void btnLimpiarDatos_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("¿Seguro que deseas eliminar todos los rostros y reiniciar los IDs?", "Confirmar", MessageBoxButtons.YesNo);
            if (result == DialogResult.Yes)
            {
                string carpeta = Path.Combine(Application.StartupPath, "Rostros");
                if (Directory.Exists(carpeta))
                {
                    Directory.GetFiles(carpeta, "*.jpg").ToList().ForEach(File.Delete);
                    if (File.Exists(rutaPersonasIDs))
                        File.Delete(rutaPersonasIDs);
                    listaIDs.Clear();
                    MessageBox.Show("Datos eliminados correctamente.");
                }
            }
        }

        private void FrmReconocimientoFacial_FormClosing(object sender, FormClosingEventArgs e)
        {
            camaraActiva = false;
            captura?.Stop();
            captura?.Dispose();
        }

        private void btnEliminarFoto_Click(object sender, EventArgs e)
        {


            int idUsuario = clsSesion.iduser;

            if (idUsuario > 0)
            {
                clsFotoFacial_CN logica = new clsFotoFacial_CN();
                bool resultado = logica.EliminarFotosPorUsuario(idUsuario);

               
                MessageBox.Show("Fotos del usuario eliminadas correctamente.");


                fotoCapturada = false;
                lblAyuda.Text = "Por favor, mantén tu rostro en el centro. Captura en 5 segundos...";
                timerCaptura.Start();

            }
            else
            {
                MessageBox.Show("No hay sesión de usuario activa.");
            }
        }
    }
}
