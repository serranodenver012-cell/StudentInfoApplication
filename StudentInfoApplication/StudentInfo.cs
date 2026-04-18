using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentNamespace
{
    public class StudentInfo
    {
        private string studentID;
        private string firstName;
        private string lastName;

        public string StudentID
        {
            get { return this.studentID; }
            set { this.studentID = value; }
        }

        public string FirstName
        {
            get { return this.firstName; }
            set { this.firstName = value; }
        }

        public string LastName
        {
            get { return this.lastName; }
            set { this.lastName = value; }
        }
        public StudentInfo() { }  

        public StudentInfo(string id, string fname, string lname)
        {
            this.StudentID = id;
            this.FirstName = fname;
            this.LastName = lname;
        }
    }
}
