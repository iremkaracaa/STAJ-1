using System;
using System.Collections.Generic;
namespace STAJ1.Models; public partial class Reference
{
    public int Id { get; set; }
    public string Type { get; set; } = null!;
    public string Subtype { get; set; } = null!;
    public int Delete { get; set; }
}