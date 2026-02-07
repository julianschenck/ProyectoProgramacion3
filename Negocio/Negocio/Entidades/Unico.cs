using Negocio.Enum;
using Negocio.Exceptions;
using Negocio.Interfaces;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Negocio.Entidades
{
    public class Unico : Pago, IValidable
    {
        public int Id { get; set; }
        [Column("Fecha del Pago")]
        [Required(ErrorMessage = "La fecha del pago es obligatoria.")]
        public DateTime FechaPago { get; set; }
        [Required(ErrorMessage = "El número del recibo es obligatorio.")]
        public int NroRecibo { get; set; }
        public Unico() : base() { }
        public Unico(MetodoPago metodoPago, TipoGasto tipoGasto, Usuario usuario, string descripcion,
                          double montoPago, DateTime fechaPago, int nroRecibo, string discriminator) : base(metodoPago, tipoGasto, usuario, descripcion, montoPago, discriminator)
        {
            this.FechaPago = fechaPago;
            this.NroRecibo = nroRecibo;

        }

        public void Validar()
        {
            base.Validar();
            if (this.FechaPago == DateTime.MinValue || this.NroRecibo <= 0)
            {
                throw new PagoException("La fecha del pago y el número de recibo son obligatorios.");
            }
            
        }

        public override double CalcularSaldoPendiente()
        {
            return 0;
        }
    }
}
