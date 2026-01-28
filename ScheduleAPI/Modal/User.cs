using System.ComponentModel.DataAnnotations;

namespace ScheduleAPI.Modal
{
    public class User
    {
        public int Id { get; set; }

        public string email { get; set; }
        public string name { get; set; }

        public ICollection<UsersTasks> UsersTasks { get; set; } = new List<UsersTasks>();

    }
}
