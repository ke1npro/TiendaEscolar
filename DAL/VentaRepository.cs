using Entity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class VentaRepository
    {
        List<Venta> ListaVentas;

        String ruta = "Ventas.txt";


        public string Eliminar(Venta venta)
        {
            StreamWriter escritor = new StreamWriter(ruta);
            List<Venta> listaVentas = ObtenerTodas();

            try
            {
                ListaVentas.Remove(venta);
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
