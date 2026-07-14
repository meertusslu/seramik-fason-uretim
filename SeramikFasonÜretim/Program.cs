using System;
using System.Windows.Forms;

namespace SeramikFasonUretim // <--- 'Ü' harfini 'U' yaptık
{
    internal static class Program
    {
        /// <summary>
        /// Uygulamanın ana girdi noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Eğer Form1 hala kırmızı çiziliyse, Form1.cs dosyasındaki 
            // namespace adının da 'SeramikFasonUretim' olduğundan emin ol.
            Application.Run(new Form1());
        }
    }
}