using Entity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class VentaRepository
    {
        List<Venta> ListaVentas;
        public VentaRepository()
        {
            ListaVentas = ObtenerTodas();
        }

        String ruta = "Ventas.txt";

        public string Agregar(int id,string cliente, float subtotal, float descuento, float total)
        {
            StreamWriter escritor = new StreamWriter(ruta,true);
            try
            {
                escritor.WriteLine($"{id};{cliente};{subtotal};{descuento};{total}");
                escritor.Close();
                return $"Registro {id} añadido exitosamente";
            }
            catch (Exception ex)
            {
                return $"Error al registrar. {ex}";
            }
        }
        public string Eliminar(Venta venta)
        {
            StreamWriter escritor = new StreamWriter(ruta);
            

            try
            {
                ListaVentas.Remove(venta); 
                for(int i = 0;i< ListaVentas.Count; i++)
                {
                    escritor.WriteLine($"{venta.IdVenta};{venta.Cliente};{venta.Subtotal};{venta.Descuento};{venta.Total}");
                }
                escritor.Close();
                return $"Registro eliminado exitosamente";
            }
            catch (Exception ex)
            {
                return $"Hubo un error al eliminar. {ex}";

            }
            

        }


        public List<Venta> ObtenerTodas()
        {
            StreamReader lector = new StreamReader(ruta);
            List<Venta> listaVentas = new List<Venta>();
            try
            {
                while (!lector.EndOfStream)
                {
                    string linea = lector.ReadLine();

                    listaVentas.Add(Mapear(linea));
                }
                lector.Close();
                return listaVentas;

            }
            catch (Exception e)
            {
                return null;
            }


        }

        public int ObtenerIdUltimoElemento()
        {
            int IndiceUltimo= ListaVentas.Count-1;
            int id = ListaVentas[IndiceUltimo].IdVenta;
            return id;
        }

        private Venta Mapear(string linea)
        {
            Venta venta = new Venta();
            var aux = linea.Split(';');

            venta.IdVenta= int.Parse(aux[0]);

            venta.Cliente = aux[1];
            venta.Subtotal = float.Parse(aux[2]);
            venta.Descuento = float.Parse(aux[3]);
            venta.Total = float.Parse(aux[4]);


            return venta;
        }
    }
}
