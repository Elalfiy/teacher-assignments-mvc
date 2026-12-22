namespace TryWeb.Models
{
    public class Subject
    {
        public int SubjectID { get; set; }
        public string Name { get; set; }
        public int Grade { get; set; }
        public double Duration { get; set; }

        public  ICollection<Assignment> Assignments { get; set; }



    }

}
