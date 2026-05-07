using System;
using System.ComponentModel.DataAnnotations;

namespace Cutbitfarm.Models
{
    public class Video
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Judul video wajib diisi.")]
        [StringLength(200)]
        public string Title { get; set; }

        [StringLength(1000)]
        public string Description { get; set; }

        [Required(ErrorMessage = "URL Embed wajib diisi.")]
        [StringLength(500)]
        public string EmbedUrl { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
