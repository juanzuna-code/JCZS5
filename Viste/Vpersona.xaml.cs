using JCZS5.Modelo;

namespace JCZS5.Viste;

public partial class Vpersona : ContentPage
{
	public Vpersona()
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
        listaPersonas.ItemsSource = people;
    }

    private void btnEliminar_Clicked(object sender, EventArgs e)
    {
        lblStatus.Text = "";
        if (int.TryParse(txtId.Text, out int id))
        {
            App.PersonaRepo.DeletePersonById(id);
            lblStatus.Text = App.PersonaRepo.Status;
        }
        else
        {
            lblStatus.Text = "ID inválido";
        }
    }

    private void btnActualizar_Clicked(object sender, EventArgs e)
    {
        lblStatus.Text = "";
        if (int.TryParse(txtIdActualizar.Text, out int id))
        {
            App.PersonaRepo.UpdatePerson(id, txtNuevoNombre.Text);
            lblStatus.Text = App.PersonaRepo.Status;
            listaPersonas.ItemsSource = App.PersonaRepo.GetAllPersons();
        }
        else
        {
            lblStatus.Text = "Ingresa un ID válido para actualizar";
        }
    }
}