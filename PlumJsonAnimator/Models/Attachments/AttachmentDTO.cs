using PlumJsonAnimator.Models.AppEntities;
using PlumJsonAnimator.Models.Resources;

namespace PlumJsonAnimator.Models.Attachments;

public class AttachmentDTO
{
    public required string Name { get; set; }
    public AttachmentData? AttachmentData { get; set; }
    public Res? Res { get; set; }
    public Project? CurrentProject { get; set; }
}
