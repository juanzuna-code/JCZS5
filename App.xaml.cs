using JCZS5.Repositories;
using JCZS5.Utils;
using Microsoft.Extensions.DependencyInjection;
using JCZS5.V

namespace JCZS5
{
    public partial class App : Application
    {
        public static PersonaRepository PersonaRepo {get; set; }
        public App(PersonaRepository repo)
        {
            InitializeComponent();
            PersonaRepo = repo;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Vista.vPersona());
        }
    }
}