using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace MyWebAssessment.Models {
    public class ProjectModel
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public virtual ICollection<TaskItemModel> Tasks { get; set; }
    }
}