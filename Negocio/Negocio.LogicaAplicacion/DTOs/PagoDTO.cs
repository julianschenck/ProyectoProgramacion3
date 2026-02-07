using Negocio.Entidades;
using Negocio.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Negocio.LogicaAplicacion.DTOs
{
    public class PagoDTO
    {
        public int Id {  get; set; }
        public MetodoPago MetodoPago { get; set; }
        public int TipoGastoId { get; set; }
        public TipoGasto? TipoGasto { get; set; }
        public int UsuarioId { get; set; }
        public Usuario? Usuario { get; set; }
        public string Descripcion { get; set; }
        public double MontoPago { get; set; }
        public string Discriminator {  get; set; }
        public DateTime FechaDesde { get; set; }
        public DateTime FechaHasta { get; set; }
        public DateTime FechaPago { get; set; }
        public int NroRecibo { get; set; }

    }
}
