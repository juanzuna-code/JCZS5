using JCZS5.Utils;

namespace JCZS5.view;

public partial class vPersona : ContentPage
{
	public vPersona()
	{
		InitializeComponent();
	}

    private void btnAgregar_Clicked(object sender, EventArgs e)
    {
        lblStatus.Text = "";
         App.PersonaRepo.AddNewPerson(txtName.Text);
        lblStatus.Text = App.PersonaRepo.Status;
    }

    private void btnlistar_Clicked(object sender, EventArgs e)
    {
        lblStatus.Text = "";
         List<Persona> people = App.PersonaRepo.GetAllPersons();

    }
}