using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConversorTemperatura
{
    public static class ConversorTemperatura
    {
        //Celsius = Fahrenheit
        public static double CelsiusAFahrenheit(double celsius) => (celsius * 9 / 5) + 32;
        public static double FahrenheitACelsius(double fahrenheit) => (fahrenheit - 32) * 5 / 9;

        //Celsius = Kelvin
        public static double CelsiusAKelvin(double celsius) => celsius + 273.15;
        public static double KelvinACelsius(double kelvin) => kelvin - 273.15;

        //Fahrenheit = Kelvin
        public static double FahrenheitAKelvin(double fahrenheit) => (fahrenheit - 32) * 5 / 9 + 273.15;
        public static double KelvinAFarenheit(double kelvin) => (kelvin - 273.15) * 9 / 5 + 32;
    }
}
