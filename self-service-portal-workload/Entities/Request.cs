using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace self_service_portal.Workload.Entities;


public class Request
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int RequestId { get; set; }

    [Required]
    [MaxLength(50)]
    public string RequestedBy { get; set; } = string.Empty;

    public DateTime RequestedDate { get; set; } = DateTime.UtcNow;

    [Required]
    public RequestType RequestType { get; set; }

    public DateTime? UpdatedDate { get; set; }

    [MaxLength(50)]
    public string? UpdatedBy { get; set; }

    public ICollection<Approval> Approvals { get; set; } = new List<Approval>();
}
