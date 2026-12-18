using System.ComponentModel.DataAnnotations.Schema;

namespace Model
{
    public interface IDomainObject
    {
        int Id { get; set; }
    }

    public class Film : IDomainObject
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public double Duration { get; set; }
        public double Grade { get; set; }
    }
}