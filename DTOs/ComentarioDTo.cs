using System;
using System.Collections.Generic;

namespace EventiaSolution.Domain.Entities;

public class ComentarioDTo
    {
        public int Id { get; set; }
        public int EventoId { get; set; }
        public string Texto { get; set; }
        public DateTime CreatedAt { get; set; }
    }
