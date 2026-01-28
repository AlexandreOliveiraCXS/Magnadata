using System.ComponentModel.DataAnnotations;

namespace ScheduleAPI.Modal
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "O título é obrigatório")]
        public string title { get; set; }

        [Required(ErrorMessage = "A data de criação é obrigatória")]
        [Range(0.1, double.MaxValue, ErrorMessage = "A data de criação deve ser maior que 0")]
        public float dateCreate { get; set; }

        public float? dateCheck { get; set; }
        public ICollection<UsersTasks> UsersTasks { get; set; } = new List<UsersTasks>();
    }
}
