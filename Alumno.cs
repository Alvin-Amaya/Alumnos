// Alvin Asael Amaya Pineda | 20241930068

using System;
using System.Collections.Generic;
using System.Text;

namespace Alumnos
{
    internal class Alumno
    {
        private String nombre;
        private String apellido;
        private DateTime fechaNacimiento;
        private double nota;

        public Alumno(String nombre, String apellido, DateTime fechaNacimiento, double nota)
        {
            this.nombre = nombre;
            this.apellido = apellido;
            this.fechaNacimiento = fechaNacimiento;
            this.nota = nota;
        }

        public String Nombre
        {
            get { return nombre; }
            set { nombre = value; }
        }

        public String Apellido
        {
            get { return apellido; }
            set { apellido = value; }
        }

        public DateTime FechaNacimiento
        {
            get { return fechaNacimiento; }
            set { fechaNacimiento = value; }
        }

        public double Nota
        {
            get { return nota; }
            set { nota = value; }
        }
    }
}
