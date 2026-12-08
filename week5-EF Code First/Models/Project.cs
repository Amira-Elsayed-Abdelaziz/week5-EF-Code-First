namespace week5_EF_Code_First.Models
{
    public class Project
    {
        public int Id { set; get; }
        public string Title { set; get; }
        public string Description { set; get; }
        public DateTime StartDate { set; get; }
        public virtual ICollection<EmployeeProject> EmployeeProjects { get; set; }

    }
}
