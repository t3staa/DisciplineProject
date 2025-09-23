using DisciplineProject.Dto.Vinculo;
using DisciplineProject.Models;

namespace DisciplineProject.Dto.Task
{
    public class UpdateTaskDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public UserBondDto User { get; set; }
        public bool Is_completed { get; set; }
        public DateTime Date { get; set; }
    }
}
