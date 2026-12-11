using System;
using System.Windows.Forms;

namespace ConsultaDNIRUC
{
    internal class Program
    {
        private static Validaciones.Validaciones _validaciones;

        [STAThread]
        static void Main(string[] args)
        {
            _validaciones = new Validaciones.Validaciones();
            Application.Run();
        }
    }
}
