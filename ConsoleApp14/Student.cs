using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleNetP51
{



    public class Student : IComparable<Student>
    {
        public readonly int id;
        private string? lastName;
        internal string? group;
        int[] marks = [];
        public DateTime birthday;
        protected string? LastName
        {
            get { return lastName; }
            set
            {
                lastName = IsName(value) ? value : "NULL";
            }

        }  // prop слово з великої літери, без пробілів, лише букви та - '


        public string? firstName;    // prop слово з великої літери, без пробілів, лише букви та - '
        protected string? FirstName
        {
            get { return firstName; }
            set
            {
                firstName = IsName(value) ? value : "NULL";
            }

        }

        public double AvgMarks => marks.Length > 0 ? marks.Average() : 0;
        public void AddMark(int mark)
        {
            if (mark < 0 || mark > 100) return;
            Array.Resize(ref marks, marks.Length + 1);
            marks[marks.Length - 1] = mark;
        }
        public void SetMark(object? sender, int mark)
        {
            if (sender is Teacher t)
            {
                Console.WriteLine($"{t.Name} ставить оцінку {mark} студенту {LastName} {FirstName}");
                AddMark(mark);
            }
        }
        public void SetMark(object? sender, EventArgs e)
        {
            if (sender is TeacherSubject t && e is SubjectEventArgs subject)
            {
                Console.WriteLine($"{t.Name} ставить оцінку {subject.Mark} з предмету {subject.Subject} студенту {LastName} {FirstName}");
                AddMark(subject.Mark);
            }
        }

        bool IsName(string? name)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            if (name.ToUpper()[0] != name[0]) return false;
            foreach (var b in name)
                if (!char.IsLetter(b) && b != '-' && b != '\'')
                    return false;
            return true;
        }
        public Student(int id, string lName, string fName, string gr, DateTime date)
        {
            this.id = id;
            LastName = lName.Trim();
            FirstName = fName.Trim();
            group = gr;
            birthday = date;
        }

        public Student(string lName, string fName, string gr)
             : this(new Random().Next(100000, 1000000), lName, fName, gr, DateTime.Today)
        {
        }
        public Student() : this("no name", "null", "")
        {
        }
        public int GetAge
        {
            get
            {
                int age = DateTime.Today.Year - birthday.Year;
                return age - (birthday > DateTime.Today.AddYears(-age) ? 1 : 0);
            }

        }

        public override string ToString()
        {
            return $"|{id:d6}|{LastName,15}|{firstName,15}|{group,5}|{birthday:d} ({GetAge,2})|{AvgMarks,6:N2}|";
        }
        public void Print()
        {
            Console.WriteLine($"Прийшов студент |{lastName}|");
        }
        public int CompareTo(Student? student)
        {
            if (student == null) return 1;
            int res = String.Compare(LastName, student.LastName);
            if (res == 0)
                return String.Compare(FirstName, student.FirstName);
            return res;
            // A  B  < > ==
        }
    }
}

