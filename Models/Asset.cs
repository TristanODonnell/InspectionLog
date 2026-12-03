using System.ComponentModel.DataAnnotations;

namespace InspectionLog.Models;

public class Asset
{
    public int Id { get; set; }
    
    [Required, StringLength(60) ]
    public string Name { get; set; } = "";
    
    [Required]
    public string Type { get; set; } = "";      // Bridge, Pump, Substation

    [StringLength(100)] 
    public string? Location { get; set; }

    [DataType(DataType.Date), Display(Name = "Last inspected")]
    public DateTime LastInspected { get; set; } = DateTime.Today;
    
    [Required, StringLength(2000)] 
    public string Notes { get; set; } = "";
    
    // filled in by LLM, so nullable 
    public string? Status { get; set; }         // OK, MONITOR, or URGENT 
    public string? Summary { get; set; }
    public DateTime? SummarizedAt { get; set; }



}