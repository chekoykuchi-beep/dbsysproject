using PawsAndPulseMedicalCare.Forms;

namespace PawsAndPulseMedicalCare;

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new LoginForm());
    }
}