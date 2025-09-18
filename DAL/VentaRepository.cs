using Entity;
using System;
using System.Collections.Generic;
using System.IO;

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
                Venta venta = new Venta(id, cliente, subtotal, descuento, total);
                ListaVentas.Add(venta);
                escritor.WriteLine($"{id};{cliente};{subtotal};{descuento};{total}");
                escritor.Close();
                return $"Registro {id} añadido exitosamente";
            }
            catch (Exception ex)
            {
                escritor.Close();
                return $"Error al registrar. {ex}";
            }
        }
        public string Eliminar(int indice)
        {
            StreamWriter escritor = new StreamWriter(ruta,false);
            

            try
            {
                ListaVentas.RemoveAt(indice);
                foreach(Venta ventaAux in ListaVentas)
                {
                    escritor.WriteLine($"{ventaAux.IdVenta};{ventaAux.Cliente};{ventaAux.Subtotal};{ventaAux.Descuento};{ventaAux.Total}");
                }
                escritor.Close();
                return $"Registro eliminado exitosamente";
            }
            catch (Exception ex)
            {
                escritor.Close();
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
            if (ListaVentas.Count == 0)
            {
                return 0;
            }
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
