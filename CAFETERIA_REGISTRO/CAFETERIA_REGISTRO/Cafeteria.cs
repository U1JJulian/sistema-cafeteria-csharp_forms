using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CAFETERIA_REGISTRO
{
    [Serializable]
    class Cafeteria
    {
        //Cafe
        private int _intCafe;
        public int Cafe
        {
            get { return _intCafe; }
            set { _intCafe = value; }
        }
        private double _dblPrecioCafe;
        public double PrecioCafe
        {
            get { return _dblPrecioCafe; }
            set { _dblPrecioCafe = value; }
        }
        //Chocolate caliente
        private int _intChocolateCaliente;
        public int ChocolateCaliente
        {
            get { return _intChocolateCaliente; }
            set { _intChocolateCaliente = value; }
        }
        private double _dblPrecioChocolateCaliente;
        public double PrecioChocolateCaliente
        {
            get { return _dblPrecioChocolateCaliente; }
            set { _dblPrecioChocolateCaliente = value; }
        }
        //Cafe helado
        private int _intCafeHelado;
        public int CafeHelado
        {
            get { return _intCafeHelado; }
            set { _intCafeHelado = value; }
        }
        private double _dblPrecioCafeHelado;
        public double PrecioCafeHelado
        {
            get { return _dblPrecioCafeHelado; }
            set { _dblPrecioCafeHelado = value; }
        }
        //Chip
        private int _intChip;
        public int Chip
        {
            get { return _intChip; }
            set { _intChip = value; }
        }
        private double _dblPrecioChip;
        public double PrecioChip
        {
            get { return _dblPrecioChip; }
            set { _dblPrecioChip = value;}
        }
        public Cafeteria()
        {
            _dblPrecioCafe = 75.50;
            _dblPrecioCafeHelado = 55.67;
            _dblPrecioChip = 88.90;
            _dblPrecioChocolateCaliente = 90.50;
        }
        //METODOS
        public double CalcularPrecioCafe(int x)
        {
            double _dblTotal = 0;
            _dblTotal = PrecioCafe * x;
            return _dblTotal;
        }
        public double CalcularPrecioChocolateCaliente(int x)
        {
            double _dblTotal = 0;
            _dblTotal = PrecioChocolateCaliente * x;
            return _dblTotal;
        }
        public double CalcularPrecioCafeHelado(int x)
        {
            double _dblTotal = 0;
            _dblTotal = PrecioCafeHelado * x;
            return _dblTotal;
        }
        public double CalcularPrecioChip(int x)
        {
            double _dblTotal = 0;
            _dblTotal = PrecioChip * x;
            return _dblTotal;
        }

        private DateTime _dtmHoraIngreso;
        public DateTime HoraIngreso
        {
            get { return _dtmHoraIngreso; }
            set { _dtmHoraIngreso = value; }
        }
    }
}
