using System;
using System.Collections.Generic;

namespace MiniProjectManagementSystem.Database.Entities;

public partial class TaskAttachment
{
    public int Id { get; set; }

    public int TaskId { get; set; }

    public string? FileName { get; set; }

    public string? FilePath { get; set; }

    public int UploadedUserId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public bool IsDelete { get; set; }

    public virtual Task Task { get; set; } = null!;

    public virtual User UploadedUser { get; set; } = null!;
}
