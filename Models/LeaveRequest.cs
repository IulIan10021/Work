    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;

    namespace BlazorApp1.Models
    {
        public class LeaveRequest
        {
            [Key]
            public int Id { get; set; }

            // legatura cu Worker
            public int WorkerId { get; set; }

            [ForeignKey(nameof(WorkerId))]
            public Worker? Worker { get; set; }

            // tip cerere (Concediu, Medical etc)
           

            // Pending / Approved / Rejected
            public string Status { get; set; } = "Pending";

            // data crearii cererii
            public DateTime CreatedAt { get; set; }

            // perioada concediului
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }

            // motiv
            public string? Reason { get; set; }

            // unele cereri au o data unica
            
            public string? Type { get; set; }
            public string? Details { get; set; }
            public DateTime? Date { get; set; }   // recomandat să o lași ca să nu mai ai iar eroare DB
            
        }
    }



