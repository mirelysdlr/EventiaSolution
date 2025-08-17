using System;
using System.Collections.Generic;

namespace EventiaSolution.Domain.Entities;

    public class Partida
    {
        public int Id { get; set; }
        public int EventoId { get; set; }
        public string Descripcion { get; set; }
        public decimal Presupuesto { get; set; }
        public decimal GastoActual { get; set; }
    }


