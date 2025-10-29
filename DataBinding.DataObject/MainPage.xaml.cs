using DataBinding.DataObject.Models;
namespace DataBinding.DataObject;

public partial class MainPage : ContentPage
{

	private Contador _conteo;
	public MainPage()
	{
		InitializeComponent();
		//_conteo lleva el control de la aplicación
		_conteo = new Contador();
		BindingContext = _conteo;
		//ActualizarVista(); //Sincronizamos
	}

	private void OnAumentarConteo(object sender, EventArgs e)
	{
		this._conteo.Conteo++;
		//ActualizarVista(); //Sincronizamos
	}

	private void OnReiniciarConteo(object sender, EventArgs e)
	{
		this._conteo.Conteo = 0;
		//ActualizarVista(); //Sincronizamos
	}

	//Método encargado de actualizar la interfaz de usuario
	private void ActualizarVista()
	{
		ConteoLabel.Text = _conteo.Conteo.ToString();
	}

}

