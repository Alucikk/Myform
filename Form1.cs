namespace Myform1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            dgvStudents.ReadOnly = true;
            dgvStudents.AllowUserToAddRows = false;
            this.LoadStudentsData();
        }
        private void LoadStudentsData()
        {
            List<Student> students = new List<Student>
            {
                new Student { Id = 1, FirstName = "Алла", LastName = "Науменко", DateOfBirth = new DateTime(2007, 04, 25) },
                new Student { Id = 2, FirstName = "Катерина", LastName = "Вознюк", DateOfBirth = new DateTime(2008, 05, 27) },
                new Student { Id = 3, FirstName = "Дмитро", LastName = "Мулик", DateOfBirth = new DateTime(2007, 10, 26) },
                new Student { Id = 4, FirstName = "Владислав", LastName = "Величко", DateOfBirth = new DateTime(2008, 02, 15) },
                new Student { Id = 5, FirstName = "Владислав", LastName = "Устимчук", DateOfBirth = new DateTime(2008, 10, 06) }
            };
            dgvStudents.DataSource = students;
        }
        public class Student
        {
            public int Id { get; set; }
            public string FirstName { get; set; }
            public string LastName { get; set; }
            public DateTime DateOfBirth { get; set; }
        }

    }
}