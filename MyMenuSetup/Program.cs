using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace MyMenuSetup
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
           // Application.Run(new Form1(@"c:\Test\MyMenu.xml"));
            //Application.Run(new KeyboardInputForm.Form2());
        }
    }
}
