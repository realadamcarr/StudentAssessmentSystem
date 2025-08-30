using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentAS
{
    // This is the main entry point class for the Windows Forms application
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// This method is called when the application starts.
        /// </summary>
        [STAThread]  // Single Threaded Apartment - required for Windows Forms
        static void Main()
        {
            // Enable visual styles for modern Windows appearance
            Application.EnableVisualStyles();
            
            // Set text rendering to use GDI+ instead of GDI for better text quality
            Application.SetCompatibleTextRenderingDefault(false);
            
            // Create and run the main form (Form1)
            // This starts the Windows Forms message loop
            Application.Run(new Form1());
        }
    }
}
