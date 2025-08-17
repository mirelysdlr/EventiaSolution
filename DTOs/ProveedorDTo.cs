using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventiaSolution.Domain.Entities
{
    public class ProveedorDTo
    {
        public int Id { get; set; }
        public int EventoId { get; set; }
        public string Nombre { get; set; }
        public string Servicio { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public decimal Costo { get; set; }

        public EventoDTo Evento { get; set; }
    }


}
