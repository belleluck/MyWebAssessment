using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyWebAssessment.Models
{
    public class WorkSheetEntryModel
    {
        public int Id { get; set; }

        [DataType(DataType.Date)]
        public DateTime Date { get; set; }

        [DataType(DataType.Time)]
        public TimeSpan TimeIn { get; set; }

        [DataType(DataType.Time)]
        public TimeSpan TimeOut { get; set; }

        [NotMapped]
        public double WorkHours => (TimeOut - TimeIn).TotalHours;

        public int ProjectId { get; set; }
        public int TaskItemId { get; set; }

        public ProjectModel? Project { get; set; }
        public TaskItemModel? TaskItem { get; set; }
    }
}
