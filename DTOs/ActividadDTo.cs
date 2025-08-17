using System;
using System.Collections.Generic;

namespace EventiaSolution.Domain.Entities;

public class ActividadDTo
    {
        public int Id { get; set; }
        public int EventoId { get; set; }
        public TimeSpan Hora { get; set; }
        public string Descripcion { get; set; }
    }

