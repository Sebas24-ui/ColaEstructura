using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColaEstructura
{
    class Producto
    {
        public String codigo;
        public String nombre;
        public int cantidad;
        public double precio;
        public int minimo;
        public Producto(String codigo, String nombre, int cantidad, double precio, int minimo)
        {
            this.codigo = codigo;
            this.nombre = nombre;
            this.cantidad = cantidad;
            this.precio = precio;
            this.minimo = minimo;
        }
        public string Codigo
        {
            get { return codigo; }
            set { codigo = value; }
        }

        public string Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }
        public int Cantidad
        {
            get { return cantidad; }
            set { cantidad = value; }
        }
        public double Precio
        {
            get { return precio; }
            set { precio = value; }
        }
        public int Minimo
        {
            get { return minimo; }
            set { minimo = value; }
        }
    }
}
