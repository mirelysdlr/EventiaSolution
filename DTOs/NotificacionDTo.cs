using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventiaSolution.Domain.Entities
{
    public class NotificacionDTo
    {
            public int Id { get; set; }
            public int UsuarioId { get; set; }
            public int EventoId { get; set; }
            public string Mensaje { get; set; }
            public DateTime Fecha { get; set; }
            public bool Leida { get; set; }

            public UsuarioDTo Usuario { get; set; }
            public EventoDTo Evento { get; set; }
        

    }
}
