using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EjercicioLE2
{
    internal class Imagen
    {
        public string Nombre { get; set; } //Propiedad pública que almacenar el nombre de la imagen
        public string Formato { get; set; } //Propiedad pública que almacenar el formato de la imagen
        public string Tamano { get; set; } //Propiedad pública que almacenar el Tamaño de la imagen
        public string Resolucion { get; set; } //Propiedad pública que almacenar la resolucion de la imagen
        //Constructor de la clase imagen
        public Imagen(string nombre, string formato, string tamano, string resolucion)
        {
            Nombre = nombre; //Asigna el valore del atributo Nombre
            Formato = formato; //Asigna el valore del atributo Formato
            Tamano = tamano; //Asigna el valore del atributo Tamano
            Resolucion = resolucion;  //Asigna el valore del atributo Resolucion
        }
    }
}
