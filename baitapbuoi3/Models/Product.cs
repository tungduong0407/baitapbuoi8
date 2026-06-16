using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentManagement.Models
{
    public class Product
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Tên sản phẩm không được để trống")]
        [StringLength(200)]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Giá phải lớn hơn 0")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Giá phải lớn hơn 0")]
        public decimal Price { get; set; }

        [StringLength(100)]
        public string? Category { get; set; }

        public string? ImagePath { get; set; }

        public string? ImagePaths { get; set; }

        [NotMapped]
        public IReadOnlyList<string> Images
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(ImagePaths))
                {
                    return ImagePaths
                        .Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .ToList();
                }

                return string.IsNullOrWhiteSpace(ImagePath)
                    ? Array.Empty<string>()
                    : new[] { ImagePath };
            }
        }
    }
}
