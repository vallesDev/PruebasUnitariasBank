using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JugadorApp
{
    public class Jugador
    {
        private string _nombre;
        private int _vida;
        private double _oro;
        private bool _npc;
        private int _resistencia;


        public string Nombre
        {
            get { return _nombre; }
            set { _nombre = value; }

        }

        public int Vida
        {
            get { return _vida; }
            set { _vida = value; }
        }

        public double Oro
        {
            get { return _oro; }
            set { _oro = value; }
        }

        public bool Npc
        {
            get { return _npc; }
            set { _npc = value; }
        }

        public int Resistencia
        {
            get { return _resistencia; }
            set { _resistencia = value; }
        }

        public Jugador()
        {
            _nombre = "";
            _vida = 0;
            _oro = 0;
            _npc = false;
            _resistencia = 0;
        }

        public Jugador(string nombre)
        {
            if (nombre == null)
            {
                throw new NullReferenceException("El nombre no puede ser null");
            }
            _nombre = nombre;
            _vida = 100;
            _oro = 0;
            _npc = false;
            _resistencia = 50;
        }

        

        public void CambiarNombre(string nuevoNombre)
        {
            if (nuevoNombre == null)
            {
                throw new NullReferenceException("El nombre no puede ser null");
            }
            Nombre = nuevoNombre;
        }

        public void AnyadirOro(double cantidad)
        {
            Oro = Oro + cantidad;
        }

        public void QuitarOro(double cantidad)
        {
            if (cantidad > Oro)
            {
                throw new ArgumentOutOfRangeException("cantidad", "No tienes suficiente oro");
            }
            Oro = Oro - cantidad;
        }

        public void QuitarVida(int cantidad)
        {
            Vida = Vida - cantidad;
            if (Vida < 0) Vida = 0;
        }

        public void AsignarNPC()
        {
            Npc = true;
        }

        public void DesasignarNPC()
        {
            Npc = false;
        }

        public void AnyadirResistencia()
        {
            if (Npc)
            {
                throw new Exception("Error de resistencia, este personaje es un npc");
            }
            Resistencia = Resistencia + 10;
        }

        public void QuitarResistencia()
        {
            if (Resistencia <= 0)
            {
                throw new ArgumentOutOfRangeException("resistencia", "La resistencia no puede bajar de 0");
            }
            Resistencia = Resistencia - 10;
        }
    }
}
