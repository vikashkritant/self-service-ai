using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace self_service_portal.Workload.Entities;


public class Approval
{
    [Key]
    public Guid ApprovalId { get; set; } = Guid.NewGuid();

    [ForeignKey(nameof(Request))]
    public int RequestId { get; set; }

    public Request? Request { get; set; }

    public DateTime ApprovalDate { get; set; } = DateTime.UtcNow;

    [MaxLength(50)]
    public string ApprovedBy { get; set; } = string.Empty;
}
