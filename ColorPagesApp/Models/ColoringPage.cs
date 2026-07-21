using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace ColorPagesApp.Models
{
    public class ColoringPage
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string OriginalPhotoPath { get; set; } = string.Empty;
        public string ProcessedImagePath { get; set; } = string.Empty;
        public string? ColoredImagePath { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public bool IsCompleted { get; set; } = false;
    }
}
