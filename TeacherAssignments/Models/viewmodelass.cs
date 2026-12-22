namespace TryWeb.Models
{
    public class viewmodelass
    {
        public int AssignmentID { get; set; }

        public int TeacherID { get; set; }
        public int SubjectID { get; set; }


        public ICollection<Teacher>? Teacher { get; set; }
        public ICollection<Subject>?Subject { get; set; }

        public DateTime AssignedDate { get; set; }



    }
}
