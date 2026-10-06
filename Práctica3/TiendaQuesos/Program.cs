using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using TiendaQuesos.models;

namespace TiendaQuesos
{
    static class Program
    {
        public static List<Queso> Tienda=new List<Queso>(50);
        public static Queue<Queso> Almacen=new Queue<Queso>();
        public const int LIMITSHOP= 3;
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmTienda());
        }
    }
}
