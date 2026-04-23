using Duesk.Forms;

namespace Duesk;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        
        // Nimbus-ähnliches Look & Feel für Windows Forms
        Application.Run(new LoginForm());
    }
} 
