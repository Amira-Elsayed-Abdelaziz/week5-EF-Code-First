namespace week5_EF_Code_First.Models
{
    public class Department
    {
        public int Id { set; get; }
        public string Name { set; get; } = string.Empty;
        public string Location { set; get; } = string.Empty;
        public virtual ICollection<Employee> Employees { set; get; }
    }
}
