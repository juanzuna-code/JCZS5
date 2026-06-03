using JCZS5.Repositories;
using JCZS5.Utils;
using Microsoft.Extensions.DependencyInjection;

namespace JCZS5
{
    public partial class App : Application
    {
        public static PersonRepository PersonaRepo {get; set; }
        public App(PersonRepository repo)
        {
            InitializeComponent();
            PersonaRepo = repo;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Viste.Vpersona());
        }
    }
}