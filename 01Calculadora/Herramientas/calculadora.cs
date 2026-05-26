using System.Dynamic;
namespace Herramientas{



class Calculadora
{
 //public int dato;//si quiiero que el dato sea privado
    public int Dato1;
    public int Dato2;

    public int Resultado;

    // funcion para obtener el dto
    /*public int GetDato()
        {
            return Dato;
        }
    
    //funcion para mostrar el Dato
    public int SetDato()
        {
            return Dato;
        }*/



    //funcion sumar
    public void Sumar(int Dato1, int Dato2)
        {
            Resultado = Dato1 + Dato2;
            
        }

   public void Restar(int Dato1, int Dato2)
        {
            Resultado = Dato1-Dato2;
            
        }

    public void Multiplicar(int Dato1, int Dato2)
        {
            Resultado = Dato1*Dato2;
            
        }

    public void Dividir(int Dato1, int Dato2)
        {
            Resultado = Dato1/Dato2;
            
        }


}



}

