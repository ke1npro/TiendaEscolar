using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL
{
    public class VentaService
    {
        VentaRepository VentaRepo;
        List<Venta> ListaVentas;
        public VentaService() {
            VentaRepo = new VentaRepository();
            ListaVentas = VentaRepo.ObtenerTodas();
        }

        public string Agregar(string cliente, float subtotal)
        {
            int id = VentaRepo.ObtenerIdUltimoElemento()  +  1;
            float PorcentajeDescuento, total, valorADescontar;
            try
            {
                if (subtotal < 30000)
                {
                    PorcentajeDescuento = 0;
                    valorADescontar = 0;
                }
                else
                {
                    if (subtotal <= 70000)
                    {
                        PorcentajeDescuento = 0.05f;
                        valorADescontar = subtotal * PorcentajeDescuento;
                    }
                    else
                    {
                        PorcentajeDescuento = 0.08f;
                        valorADescontar = subtotal * PorcentajeDescuento;
                    }
                }
                total = subtotal - valorADescontar;

                var mensaje = VentaRepo.Agregar(id,cliente,subtotal,PorcentajeDescuento,total);
                return $"Venta numero {id} registrada exitosamente";
            }
            catch (Exception ex)
            {
                return $"Error al registrar {ex}";
            }
            

        }

        public float CalcularIngresoTotal()
        {
            float IngresoTotal = 0;
            for (int i = 0; i < ListaVentas.Count; i++)
            {
                IngresoTotal += ListaVentas[i].Total;
            }
            return IngresoTotal;
        }

    }
}
