using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EventiaSolution.Domain.Entities
{
    public class MesaDTo
    {
        public int Id { get; set; }
        public int EventoId { get; set; }
        public string Nombre { get; set; }
        public int Capacidad { get; set; }

        public EventoDTo Evento { get; set; }
        public ICollection<InvitadoMesa> InvitadosAsignados { get; set; }
    }

    public class InvitadoMesa
    {
        public int Id { get; set; }
        public int MesaId { get; set; }
        public int InvitadoId { get; set; }

        public MesaDTo Mesa { get; set; }
        public InvitadoDTo Invitado { get; set; }
    }

}
