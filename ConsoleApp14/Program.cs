using System.Text.RegularExpressions;

namespace ConsoleNetP51
{
    class DoorBell
    {

        //  public delegate void RingHandler(); //Action
        //  public event RingHandler OnRing;
        public event Action? OnRing;

        public void PushButton()
        {

            Console.WriteLine("Хтось прийшов...");
            //if (OnRing != null)
            //     OnRing();
            OnRing?.Invoke(); //виклик події
        }

    }
    class SecuritySystem
    {

        public event EventHandler<string>? AlarmSounded;

        public void TriggerAlarm(string location)
        {

            Console.WriteLine($"Датчик спрацював у: {location}");

            AlarmSounded?.Invoke(this, location);
        }

    }

    class AlarmFunc
    {
        public static void CallPolice(object? sender, string message)
        {
            Console.WriteLine($"Виклик поліції. Локація спрацювання {message}");
        }
        public static void SendSMS(object? sender, string message)
        {
            Console.WriteLine($"Надсилаю повідолення. Увага рух у кімнаті: {message}");
        }

    }


    class Teacher
    {
        public string? Name { get; set; }

        public event EventHandler<int>? Exam;

        public void SetMarkExam(int mark)
        {

            Console.WriteLine($"Подія настала\n Ставимо оцінку {mark}");
            //Exam?.Invoke(this, mark);
            if (Exam != null)
                Exam?.Invoke(this, mark);
            else
                Console.WriteLine($"Жоден студент не хоче здавати екзамен у {Name}");
        }

    }

    class SubjectEventArgs : EventArgs
    {
        public string? Subject { get; set; }
        public int Mark { get; set; }

        public override string ToString() => $"{Subject}: {Mark}";

    }

    class TeacherSubject
    {
        public string? Name { get; set; }

        public event EventHandler<EventArgs>? Exam;

        public void SetMarkExam(EventArgs e)
        {
            Console.WriteLine($"Подія настала\n Ставимо оцінку {e}");
            //Exam?.Invoke(this, mark);
            if (Exam != null)
                Exam?.Invoke(this, e);
            else
                Console.WriteLine($"Жоден студент не хоче здавати екзамен у {Name}");
        }

    }

    class TeacherMax3
    {
        public string? Name { get; set; }

        Action<int>?[] funcs = new Action<int>?[3];
        public event Action<int> Exam
        {
            add
            {
                int i = 0;
                for (; i < funcs.Length; i++)
                    if (funcs[i] == null) { funcs[i] = value; break; }
                if (i == funcs.Length) Console.WriteLine("list is full");

            }
            remove
            {
                int i = 0;
                for (; i < funcs.Length; i++)
                    if (funcs[i] == value) { funcs[i] = null; break; }
                if (i == funcs.Length) Console.WriteLine("func is not in list");
            }
        }

        public void SetMarkExam(int mark)
        {

            Console.WriteLine($"Подія настала\n Ставимо оцінку {mark}");
            //Exam?.Invoke(this, mark);
            for (int i = 0; i < funcs.Length; i++)
            {
                if (funcs[i] != null)
                    funcs[i]?.Invoke(mark);
            }


        }

    }

    internal class Program
    {
        static void Print(Group gr)
        {
            Console.WriteLine(gr.Name);
            Console.WriteLine("---------------------------------------------------------------------");
            foreach (Student stud in gr)
            {
                Console.WriteLine(stud);
            }

            Console.WriteLine("---------------------------------------------------------------------");

        }
        static void Task02()
        {

            DoorBell bell = new DoorBell();
            bell.OnRing += SendMessage;
            bell.OnRing -= SendMessage;
            bell.OnRing -= SendMessage;
            bell.OnRing -= SendMessage;

            var st = new Student(123456, "Ivanenko", "Ivan", "P-51", new DateTime(2000, 05, 20));
            bell.OnRing += st.Print;

            bell.PushButton();
        }

        static void Task03()
        {
            SecuritySystem security = new SecuritySystem();
            security.AlarmSounded += AlarmFunc.CallPolice;
            security.AlarmSounded += AlarmFunc.CallPolice;
            security.AlarmSounded += AlarmFunc.CallPolice;
            security.AlarmSounded += AlarmFunc.CallPolice;
            security.AlarmSounded += AlarmFunc.SendSMS;
            security.AlarmSounded += AlarmFunc.SendSMS;
            security.AlarmSounded += AlarmFunc.SendSMS;

            security.TriggerAlarm("Кухня");
        }


        private static void SendMessage()
        {
            Console.WriteLine("Повідомлення для Івана. Хтось прийшов.");
        }


        static void Task04()
        {
            Teacher teacher1 = new Teacher { Name = "Felix" };
            Teacher teacher2 = new Teacher { Name = "Oleg" };

            var st1 = new Student(123456, "Ivanenko", "Ivan", "P-51", new DateTime(2000, 05, 20));
            var st2 = new Student(123456, "Fedorenko", "Fedir", "P-53", new DateTime(2000, 08, 20));
            var st3 = new Student(654321, "Petrenko", "Petro", "P-52", new DateTime(2000, 06, 10));
            var st4 = new Student(654321, "Pitrenko  ", "Pitro", "P-52", new DateTime(2000, 05, 10));
            var st5 = new Student(123456, "Fedorenko", "Fedir", "P-53", new DateTime(2000, 08, 20));

            Console.WriteLine(st1);
            Console.WriteLine(st2);
            Console.WriteLine(st3);
            Console.WriteLine(st4);
            Console.WriteLine(st5);

            teacher1.Exam += st1.SetMark;
            teacher1.Exam += st3.SetMark;
            teacher1.Exam += st5.SetMark;

            teacher1.Exam -= st3.SetMark;
            teacher1.Exam -= st5.SetMark;


            teacher2.Exam += st2.SetMark;
            teacher2.Exam += st4.SetMark;
            teacher2.Exam += st5.SetMark;





            Console.WriteLine("--------------------------------------------------");
            teacher1.SetMarkExam(60);
            Console.WriteLine("--------------------------------------------------");

            teacher2.SetMarkExam(70);


            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine(st1);
            Console.WriteLine(st2);
            Console.WriteLine(st3);
            Console.WriteLine(st4);
            Console.WriteLine(st5);
        }


        static void Task05()
        {
            TeacherSubject teacher1 = new TeacherSubject { Name = "Felix" };
            TeacherSubject teacher2 = new TeacherSubject { Name = "Oleg" };

            var st1 = new Student(123456, "Ivanenko", "Ivan", "P-51", new DateTime(2000, 05, 20));
            var st2 = new Student(123456, "Fedorenko", "Fedir", "P-53", new DateTime(2000, 08, 20));
            var st3 = new Student(654321, "Petrenko", "Petro", "P-52", new DateTime(2000, 06, 10));
            var st4 = new Student(654321, "Pitrenko  ", "Pitro", "P-52", new DateTime(2000, 05, 10));
            var st5 = new Student(123456, "Fedorenko", "Fedir", "P-53", new DateTime(2000, 08, 20));

            Console.WriteLine(st1);
            Console.WriteLine(st2);
            Console.WriteLine(st3);
            Console.WriteLine(st4);
            Console.WriteLine(st5);

            teacher1.Exam += st1.SetMark;
            teacher1.Exam += st3.SetMark;
            teacher1.Exam += st5.SetMark;

            teacher1.Exam -= st3.SetMark;
            teacher1.Exam -= st5.SetMark;


            teacher2.Exam += st2.SetMark;
            teacher2.Exam += st4.SetMark;
            teacher2.Exam += st5.SetMark;





            Console.WriteLine("--------------------------------------------------");
            teacher1.SetMarkExam(new SubjectEventArgs { Subject = "C++", Mark = 89 });
            Console.WriteLine("--------------------------------------------------");

            teacher2.SetMarkExam(new SubjectEventArgs { Subject = "C--", Mark = 69 });


            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine(st1);
            Console.WriteLine(st2);
            Console.WriteLine(st3);
            Console.WriteLine(st4);
            Console.WriteLine(st5);
        }


        static void Task06()
        {
            TeacherMax3 teacher1 = new TeacherMax3 { Name = "Felix" };
            TeacherMax3 teacher2 = new TeacherMax3 { Name = "Oleg" };

            var st1 = new Student(123456, "Ivanenko", "Ivan", "P-51", new DateTime(2000, 05, 20));
            var st2 = new Student(123456, "Fedorenko", "Fedir", "P-53", new DateTime(2000, 08, 20));
            var st3 = new Student(654321, "Petrenko", "Petro", "P-52", new DateTime(2000, 06, 10));
            var st4 = new Student(654321, "Pitrenko  ", "Pitro", "P-52", new DateTime(2000, 05, 10));
            var st5 = new Student(123456, "Fedorenko", "Fedir", "P-53", new DateTime(2000, 08, 20));

            Console.WriteLine(st1);
            Console.WriteLine(st2);
            Console.WriteLine(st3);
            Console.WriteLine(st4);
            Console.WriteLine(st5);

            teacher1.Exam += st1.AddMark;
            teacher1.Exam += st2.AddMark;
            teacher1.Exam += st3.AddMark;
            teacher1.Exam += st4.AddMark;
            teacher1.Exam += st5.AddMark;


            teacher2.Exam += st2.AddMark;
            teacher2.Exam += st3.AddMark;
            teacher2.Exam += SomeFunc; // заборонити, лише студентів дозволити






            Console.WriteLine("--------------------------------------------------");
            teacher1.SetMarkExam(60);
            Console.WriteLine("--------------------------------------------------");

            teacher2.SetMarkExam(70);


            Console.WriteLine("--------------------------------------------------");
            Console.WriteLine(st1);
            Console.WriteLine(st2);
            Console.WriteLine(st3);
            Console.WriteLine(st4);
            Console.WriteLine(st5);
        }

        private static void SomeFunc(int obj)
        {
            Console.WriteLine("Volume  = " + obj);
        }

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.Unicode;
            Task06();
        }



    }
}
