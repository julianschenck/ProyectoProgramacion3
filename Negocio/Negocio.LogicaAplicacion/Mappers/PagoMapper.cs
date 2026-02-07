using Azure;
using Negocio.Entidades;
using Negocio.LogicaAplicacion.DTOs;

namespace Negocio.LogicaAplicacion.Mappers
{
    public class PagoMapper
    {
        public static PagoDTO ToDto(Pago pago)
        {
            PagoDTO dto = new PagoDTO
            {
                Id = pago.Id,
                MetodoPago = pago.MetodoPago,
                TipoGastoId = pago.TipoGastoId,
                TipoGasto = pago.TipoGasto,
                UsuarioId = pago.UsuarioId,
                Usuario = pago.Usuario,
                Descripcion = pago.Descripcion,
                MontoPago = pago.MontoPago,
                Discriminator = pago.GetType().Name
            };

            if (pago is Recurrente r)
            {
                dto.FechaDesde = r.FechaDesde;
                dto.FechaHasta = r.FechaHasta;
            }
            else if (pago is Unico u)
            {
                dto.FechaPago = u.FechaPago;
                dto.NroRecibo = u.NroRecibo;
            }
            return dto;
        }

        public static Recurrente ToRecurrente(PagoDTO dto)
        {
            return new Recurrente
            {
                Id = dto.Id,
                MetodoPago = dto.MetodoPago,
                TipoGastoId = dto.TipoGastoId,
                TipoGasto = dto.TipoGasto,
                UsuarioId = dto.UsuarioId,
                Usuario = dto.Usuario,
                Descripcion = dto.Descripcion,
                MontoPago = dto.MontoPago,
                FechaDesde = dto.FechaDesde,
                FechaHasta = dto.FechaHasta
            };
        }

        public static Unico ToUnico(PagoDTO dto)
        {
            return new Unico
            {
                Id = dto.Id,
                MetodoPago = dto.MetodoPago,
                TipoGastoId = dto.TipoGastoId,
                TipoGasto = dto.TipoGasto,
                UsuarioId = dto.UsuarioId,
                Usuario = dto.Usuario,
                Descripcion = dto.Descripcion,
                MontoPago = dto.MontoPago,
                FechaPago = dto.FechaPago,
                NroRecibo = dto.NroRecibo,
            };
        }
    }
}
