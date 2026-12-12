using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TodoListMVC.Models
{
    [Table("TodoItem")]
    public partial class TodoItem
    {
        public TodoItem()
        {
            SubTasks = new HashSet<SubTask>();
        }

        [Key]
        [Display(Name = "Mã công việc")]
        public int TodoId { get; set; }

        [Display(Name = "Danh sách")]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Vui lòng nhập tên công việc")]
        [StringLength(200, ErrorMessage = "Tên công việc tối đa 200 ký tự")]
        [Display(Name = "Tên công việc")]
        public string Title { get; set; }

        [Display(Name = "Ghi chú")]
        public string Description { get; set; }

        // Hạn hoàn thành (không bắt buộc)
        [Display(Name = "Hạn hoàn thành")]
        public DateTime? DueDate { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Mức ưu tiên")]
        public string Priority { get; set; }

        [Required]
        [StringLength(20)]
        [Display(Name = "Trạng thái")]
        public string Status { get; set; }

        [Display(Name = "Ngày tạo")]
        public DateTime CreatedDate { get; set; }

        [Display(Name = "Ngày hoàn thành")]
        public DateTime? CompletedDate { get; set; }

        // Hằng ngày / Hằng tuần / Hằng tháng (gói Pro), null = không lặp lại
        [StringLength(20)]
        [Display(Name = "Lặp lại")]
        public string RepeatType { get; set; }

        // Công việc thuộc về một danh sách (khóa ngoại CategoryId)
        [ForeignKey("CategoryId")]
        public virtual Category Category { get; set; }

        // Một công việc có nhiều việc con
        public virtual ICollection<SubTask> SubTasks { get; set; }

        [NotMapped]
        public bool IsOverdue
        {
            get { return Status != TodoStatus.Done && DueDate.HasValue && DueDate.Value < DateTime.Now; }
        }

        [NotMapped]
        public bool IsDone
        {
            get { return Status == TodoStatus.Done; }
        }
    }
}
