using Negocio.Enum;
using Negocio.Exceptions;
using Negocio.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Negocio.Entidades
{
    public class Recurrente : Pago, IValidable
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "La fecha desde del pago es obligatoria.")]
        [Column("Fecha Desde")]
        public DateTime FechaDesde { get; set; }
        [Required(ErrorMessage = "La fecha hasta del pago es obligatoria.")]
        [Column("Fecha Hasta")]
        public DateTime FechaHasta { get; set; }
        public Recurrente() : base() { }
        public Recurrente(MetodoPago metodoPago, TipoGasto tipoGasto, Usuario usuario, string descripcion,
                          double montoPago, DateTime fechaDesde, DateTime fechaHasta, string discriminator) : base(metodoPago, tipoGasto, usuario, descripcion, montoPago, discriminator)
        {

            this.FechaDesde = fechaDesde;
            this.FechaHasta = fechaHasta;
        }
        public void Validar()
        {
            base.Validar();

            if (this.FechaDesde == DateTime.MinValue || this.FechaHasta == DateTime.MinValue)
            {
                throw new PagoException("La fecha desde y la fecha hasta del pago son obligatorias.");
            }
            if (this.FechaDesde > this.FechaHasta)
            {
                throw new PagoException("La fecha desde no puede ser mayor a la fecha hasta.");
            }
        }

        public override double CalcularSaldoPendiente()
        {
            if (DateTime.Today >= FechaHasta)
                return 0;

            int mesesTotales = ((FechaHasta.Year - FechaDesde.Year) * 12) + (FechaHasta.Month - FechaDesde.Month);

            int mesesTranscurridos = ((DateTime.Today.Year - FechaDesde.Year) * 12) + (DateTime.Today.Month - FechaDesde.Month);

            int mesesRestantes;

            if (mesesTranscurridos >= mesesTotales)
            {
                mesesRestantes = 0;
            }
            else
            {
                mesesRestantes = mesesTotales - mesesTranscurridos;
            }
                

            return mesesRestantes * this.MontoPago;
        }


    }


}

