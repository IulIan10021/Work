namespace BlazorApp1.Models;
using System.ComponentModel.DataAnnotations.Schema;

public class Worker
{
    public int Id { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string Idnp { get; set; } = "";
    
    [Column("HourlyRate")]
    public decimal HourlyRate { get; set; }

    public bool IsActive { get; set; } = true;
    
    public string PinHash { get; set; } = "";
   
    
}