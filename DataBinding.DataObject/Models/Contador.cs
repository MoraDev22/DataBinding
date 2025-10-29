using System.ComponentModel;

namespace DataBinding.DataObject.Models;

public class Contador : INotifyPropertyChanged
{
    //Variable de instancia
    private int _contador;

    //Delegado, variable que representa un método, ?(puede ser null)
    public event PropertyChangedEventHandler? PropertyChanged;

    //Método get y set de la variable de instancia _conteo
    public int Conteo
    {
        get => this._contador;

        set
        {
            if (this._contador != value)
            {
                this._contador = value;
                //Se le notifica a la interfaz de usuario que la propiedad cambio
                OnPropertyChanged(nameof(Conteo));//nameof: Nombre de la propiedad
            }
        }
    }

    //Método constructor
    public Contador()
    {
        Conteo = 0;
    }

    //Método encargado de incrementar en uno la variable de instancia
    public void Contar() => Conteo++;

    //Método encargado de inicializar la variable de instancia en 0
    public void Reiniciar() => Conteo = 0;

    //Método que actuará como manejador de eventos
    private void OnPropertyChanged(string propertyName)
    {
        // if (PropertyChanged != null)
        // {
        //     PropertyChanged(
        //         this,
        //         new PropertyChangedEventArgs(propertyName)
        //     );
        // }

        //Otra forma de hacer lo anterior
        //El signo ? verifica que el método tenga un valor diferente a null
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName)
        );
    }
}
