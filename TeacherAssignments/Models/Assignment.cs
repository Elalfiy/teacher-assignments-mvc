namespace TryWeb.Models
{
   
    public class Assignment
    {
        public int AssignmentID { get; set; }

        public int TeacherID { get; set; }
        public int SubjectID { get; set; }

        public Teacher Teacher { get; set; }
        public Subject Subject { get; set; }
        public DateTime AssignedDate { get; set; }
    }


}
