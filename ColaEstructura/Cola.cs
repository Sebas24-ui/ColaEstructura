using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ColaEstructura
{
    class Cola
    {
        private Object[] V;
        private int tam;
        private int numElementos;
        private int inicio;
        private int fin;
        public Cola(int tamaño)
        {
            this.tam = tamaño;
            this.V = new Object[this.tam];
            this.inicio = 0;
            this.fin = 0;
        }
        public bool Vacia()
        {
            if (this.numElementos == 0)
            {
                return true;

            }
            else
            {
                return false;
            }

        }
        public bool Llena()
        {
            if (this.numElementos == this.tam)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public void Agregar(Object elemento)
        {
            if (!Llena())
            {
                this.V[this.fin++] = elemento;
                
                this.numElementos++;
                if (this.fin==this.tam )
                {
                    this.fin = 0;
                }
               
            }
            
        }
        public Object Quitar()
        {
            Object aux = null;
            if (!Vacia())
            {
                aux = this.V[this.inicio];
                this.inicio++;
                this.numElementos--;
                if (this.inicio == this.tam)
                {
                    this.inicio = 0;
                }
            }
            return aux;
        }
        public int NumElementos()
        {
            return this.numElementos;
        }   
        public String Reporte()
        {
            String resultado = "";
            for (int i = 0; i < this.numElementos; i++)
            {
                Producto p = (Producto)V[i];
                resultado += "Código: " + p.Codigo + ", Nombre: " + p.Nombre + "\n"+ ", Cantidad: " + p.Cantidad + ", Precio: " + p.Precio + "\n" + ", Mínimo: " + p.Minimo + "\n";
            }
            return resultado;

        }
    }
}
