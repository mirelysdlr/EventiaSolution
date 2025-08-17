using System;
using System.Collections.Generic;

namespace EventiaSolution.Domain.Entities;

public class Invitado
    {
        public int Id { get; set; }
        public int EventoId { get; set; }
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string? Correo { get; set; }
        public string? Relacion { get; set; }
        public bool Confirmado { get; set; } // Nuevo

        public Evento Evento { get; set; }
    
}

