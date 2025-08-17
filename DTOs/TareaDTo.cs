using System;
using System.Collections.Generic;

namespace EventiaSolution.Domain.Entities;

public class TareaDTo
    {
        public int Id { get; set; }
        public int EventoId { get; set; }
        public string Titulo { get; set; }
        public DateTime? FechaLimite { get; set; }
        public bool Completada { get; set; }
    }

