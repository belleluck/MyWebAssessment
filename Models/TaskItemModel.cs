using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyWebAssessment.Models
{
    public class TaskItemModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [ForeignKey("Project")]
        public int ProjectId { get; set; }

        public ProjectModel? Project { get; set; }
    }
}
