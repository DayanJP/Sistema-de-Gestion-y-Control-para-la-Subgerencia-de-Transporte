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
    public partial class FrmReconocerFacial : Form
    {
        private VideoCapture captura;
        private CascadeClassifier detector;
        private LBPHFaceRecognizer reconocedor;

        private clsFotoFacial_CN logicaFacial = new clsFotoFacial_CN();

        private bool camaraActiva = false;
        private bool accesoConcedido = false;

        public FrmReconocerFacial()
        {
            InitializeComponent();

            string rutaXML = Path.Combine(Application.StartupPath, "Recursos", "haarcascade_frontalface_default.xml");
            detector = new CascadeClassifier(rutaXML);

            EntrenarReconocedorDesdeBD();
        }

        private void FrmReconocerFacial_Load(object sender, EventArgs e)
        {
            try
            {
                captura = new VideoCapture();
                captura.ImageGrabbed += ProcesarFrame;
                captura.Start();
                camaraActiva = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al iniciar la cámara: " + ex.Message);
            }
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

                    if (reconocedor != null)
                    {
                        Image<Gray, byte> rostroRecortado = imagenGris.Copy(rostro).Resize(100, 100, Emgu.CV.CvEnum.Inter.Cubic);
                        var resultado = reconocedor.Predict(rostroRecortado.Mat);

                        if (resultado.Label != -1 && resultado.Distance < 80)
                        {
                            // Esto debe hacerse en el hilo de la UI
                            this.Invoke(new Action(() =>
                            {
                                // Guardar sesión
                                var usuario = new clsUsuario_CN().ObtenerUsuarioPorId(resultado.Label);
                                if (usuario != null)
                                {
                                    clsSesion.iduser = usuario.id_User;
                                    clsSesion.IdInspector = usuario.id_inspector;
                                    clsSesion.Usuario = usuario.Usuario;
                                    clsSesion.Password = usuario.Password;
                                    clsSesion.Correo = usuario.Correo;
                                    clsSesion.Cargo = usuario.Cargo;
                                    clsSesion.Estado = usuario.Estado;
                                    clsSesion.VigenciaLicencia = usuario.VigenciaLicencia;

                                    FrmMenusPrincipal frm = new FrmMenusPrincipal();
                                    this.Hide();
                                    frm.ShowDialog();
                                    this.Close(); // cerrar formulario si es necesario
                                }
                                else
                                {
                                    MessageBox.Show("Usuario no encontrado en la base de datos.");
                                }
                            }));
                            break; // salta después de reconocimiento exitoso
                        }
                    }
                }

                // Mostrar imagen en PictureBox, también necesita el hilo de UI
                pictureBox1.Invoke(new Action(() =>
                {
                    pictureBox1.Image = imagenColor.ToBitmap();
                }));
            }
            catch (Exception ex)
            {
                this.Invoke(new Action(() =>
                {
                    MessageBox.Show("Error en frame: " + ex.Message);
                }));
            }
        }

        private void EntrenarReconocedorDesdeBD()
        {
            try
            {
                var fotosBD = logicaFacial.ObtenerFotos(); // Debe devolver List<Tuple<int, byte[]>>

                if (fotosBD == null || fotosBD.Count == 0)
                {
                    MessageBox.Show("No hay imágenes en la base de datos para entrenar.");
                    return;
                }

                var imagenesEntrenamiento = new List<Image<Gray, byte>>();
                var etiquetas = new List<int>();

                foreach (var fotoData in fotosBD)
                {
                    int idUsuario = fotoData.Item1;
                    byte[] fotoBytes = fotoData.Item2;

                    using (MemoryStream ms = new MemoryStream(fotoBytes))
                    {
                        Bitmap bmp = new Bitmap(ms);
                        Image<Gray, byte> imgGray = BitmapAImageGray(bmp);
                        imagenesEntrenamiento.Add(imgGray);
                        etiquetas.Add(idUsuario);
                    }
                }

                reconocedor = new LBPHFaceRecognizer(1, 8, 8, 8, 100);
                reconocedor.Train(imagenesEntrenamiento.Select(img => img.Mat).ToArray(), etiquetas.ToArray());

                MessageBox.Show("Modelo entrenado correctamente con imágenes de la base de datos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error entrenando modelo: " + ex.Message);
            }
        }

        private Image<Gray, byte> BitmapAImageGray(Bitmap bmp)
        {
            Image<Gray, byte> imgGray = new Image<Gray, byte>(bmp.Width, bmp.Height);

            for (int y = 0; y < bmp.Height; y++)
            {
                for (int x = 0; x < bmp.Width; x++)
                {
                    Color pixel = bmp.GetPixel(x, y);
                    byte gris = (byte)((pixel.R + pixel.G + pixel.B) / 3);
                    imgGray.Data[y, x, 0] = gris;
                }
            }

            return imgGray;
        }

        private void FrmReconocerFacial_FormClosing(object sender, FormClosingEventArgs e)
        {
            camaraActiva = false;
            captura?.Stop();
            captura?.Dispose();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            FrmAcceso frm = new FrmAcceso();
            this.Hide();
            frm.ShowDialog();
        }
    }
}
