using System.Diagnostics;

namespace DemonIntroAsync
{

    public partial class Form1 : Form
    {
        HttpClient httpClient = new HttpClient();
        public Form1()
        {
            InitializeComponent();
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            pictureBox1.Visible = true;

            var directorioActual = AppDomain.CurrentDomain.BaseDirectory;
            var destinoBaseSecuencial = Path.Combine(directorioActual, @"Imagenes\resultado-secuencial");
            var destinoBaseParalelo = Path.Combine(directorioActual, @"Imagenes\resultado-paralelo");
            PrepararEjecucion(destinoBaseParalelo, destinoBaseSecuencial);

            Console.WriteLine("inicio");
            List<Imagen> imagens = ObtenerImagenes();

            var sw = new Stopwatch();

            sw.Start();

            foreach (var imagen in imagens) 
            {
                await ProcesarImagen(destinoBaseSecuencial, imagen);
            }

            Console.WriteLine("Secuencial - duración en segundos: {0}",
                sw.ElapsedMilliseconds / 1000.0);

            sw.Reset();
            sw.Start();

            var tareasEnumerable = imagens.Select(async imagen =>
            {
                await ProcesarImagen(destinoBaseParalelo, imagen);
            });

            await Task.WhenAll(tareasEnumerable);

            Console.WriteLine("Paralelo - duracion de segundos {0}",
                sw.ElapsedMilliseconds / 1000.0);

            sw .Stop();

          

            pictureBox1.Visible = false;
        }

        private async Task ProcesarImagen(string directorio, Imagen imagen)
        {
            var respuesta = await httpClient.GetAsync(imagen.URL);
            var contenido = await respuesta.Content.ReadAsByteArrayAsync();

            Bitmap bitmap;
            using (var ms = new MemoryStream(contenido))
            {
                bitmap = new Bitmap(ms);
            }

            bitmap.RotateFlip(RotateFlipType.Rotate90FlipNone);
            var destino = Path.Combine(directorio, imagen.Nombre);
            bitmap.Save(destino);
        }

        private static List<Imagen> ObtenerImagenes()
        {
            var imagenes = new List<Imagen>();

            for (int i = 0; i < 3; i++)
            {
                imagenes.Add(
                    new Imagen()
                    {
                        Nombre = $"Pixel 10 pro {i}.png",
                        URL = "https://lh3.googleusercontent.com/tj4SW73b7OsidTNijXYIDwbhufBRp_CO4v1oGbuVMeRtsEdDvyiZFM7tnRyci-j1bEeAe_8Eektt2Aq5_6AL0YkgOX92PmQtAA=s6000-w6000-e365-rw-v0-nu"
                    });
                imagenes.Add(
                new Imagen()
                {
                    Nombre = $"Pixel 10 {i}.png",
                    URL = "https://lh3.googleusercontent.com/d0RQTNwa0bQwQ3SrQFBBmiOX1k1-oWDzGBsFdoGwhC69uT5MGQZVefMBBh4r0oiWJWlPN5eJtgqa1rTuoLuZlKtQ0aUi8LJSBQ=s6000-w6000-e365-rw-v0-nu"
                });
                imagenes.Add(
                     new Imagen()
                     {
                         Nombre = $"Pixel   Pixel 9 pro {i}.png",
                         URL = "https://lh3.googleusercontent.com/1Pdm3gR8T0BQUnlEaH_6sUp0UcyFWKhNopBphkXkqyblgGvws_WweuKHZiKLgm0FkV99DjCUw_3LLDgtREIC4iwoZRJgNPD20go=s6000-w6000-e365-rw-v0-nu"

                     });       
            }

            return imagenes;
        }

        private void BorrarArchivos(string directorio)
        {
            var archivos = Directory.EnumerateFiles(directorio);
            foreach(var archivo in archivos)
            {
                File.Delete(archivo);
            }
        }

        private void PrepararEjecucion(string destinoBaseParalelo,
    string destinoBaseSecuencial)
        {
            if (!Directory.Exists(destinoBaseParalelo))
            {
                Directory.CreateDirectory(destinoBaseParalelo);
            }

            if (!Directory.Exists(destinoBaseSecuencial))
            {
                {
                    Directory.CreateDirectory(destinoBaseSecuencial);
                }

                BorrarArchivos(destinoBaseSecuencial);
                BorrarArchivos(destinoBaseParalelo);
            }

        }

        private async Task <string> ProcesamientoLargo()
        {
            await Task.Delay(3000);
            return "Fabricio";
            
        }

        private async Task RealizarProcesamientoA()
        {
            await Task.Delay(1000);
            Console.WriteLine("Proceso A finalizado");
        }

        private async Task RealizarProcesamientoB()
        {
            await Task.Delay(1000);
            Console.WriteLine("Proceso B finalizado");
        }

        private async Task RealizarProcesamientoC()
        {
            await Task.Delay(1000);
            Console.WriteLine("Proceso C finalizado");
        }
    }
}
