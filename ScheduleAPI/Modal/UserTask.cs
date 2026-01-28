using System.ComponentModel.DataAnnotations;

namespace ScheduleAPI.Modal
{
    public class UsersTasks
    {
        public int IdUser { get; set; }
        public int IdTask { get; set; }

        public User User { get; set; }
        public TaskItem Task { get; set; }
    }
}
