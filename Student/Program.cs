// See https://aka.ms/new-console-template for more information

public class Program
{
    public static string[,,] students = {  { { "Rahul", "Raj", "Rajesh", "Rohan" }  , { "Krish", "Karan", "Krishna", "Kavya"} ,                            {"Aman" ,"Amar","Aajay","Arijit"}, {null ,null ,null , null} },

                            
        { { "Bhavya", "Bhavesh", "Bajarang", "Bharat" } , { "Chetan", "Chirag", "Chiman", "Chirayu" } , {"Dev" ,"Dhruv","Darsh","Dinesh" }, {null ,null ,null , null}   } 
                         };
    public static int[,,] marks = {  {{85, 72, 90, 66 }, { 78, 81, 69, 74 }, { 88, 57, 92, 63 },{ 0, 0, 0, 0 }},
                                     {{ 73, 68, 84, 79 },{ 91, 76, 59, 88 },{ 67, 82, 71, 90 },{ 0, 0, 0, 0 }}
                          };
    public static int[,,] markse = {  {{ 72, 69, 85, 73 },{ 95, 72, 56, 84 },{ 68, 89, 70, 93 },{ 0, 0, 0, 0 }},
                                     {{83, 90, 98, 69 }, { 78, 83, 94, 76 }, { 84, 59, 97, 94 },{ 0, 0, 0, 0 }}
                          };

    public static void Main(string[] args)
    {

        do
        {

            AddStu s = new();

            Console.Clear();
            Console.WriteLine("1. List of Students");
            Console.WriteLine("2. Enter student details");
            Console.WriteLine("3. Performance");
            Console.WriteLine("4. Report");
            Console.WriteLine("5. Exit");

            int opt = Convert.ToInt32(Console.ReadLine());

            switch (opt)
            {
                case 1:
                    Console.Clear();
                    Console.WriteLine("1. List of Students");
                    Console.WriteLine("------------------------------------");
                    Console.WriteLine("1. Subject Wise");
                    Console.WriteLine("2. Standard Wise");


                    do
                    {
                        int opt1 = Convert.ToInt32(Console.ReadLine());
                        if (opt1 == 0) { goto leave1; }
                        switch (opt1)
                        {
                            case 1:
                                Console.Clear();
                                Console.WriteLine("1. List of Students");
                                Console.WriteLine("------------------------------------");
                                Console.WriteLine("1. Subject Wise");

                                s.listsub(students);

                                Console.WriteLine("0. Exit");

                                break;
                            case 2:
                                Console.Clear();
                                Console.WriteLine("1. List of Students");
                                Console.WriteLine("------------------------------------");
                                Console.WriteLine("2. Standard Wise");

                                s.liststd(students);

                                Console.WriteLine("0. Exit");

                                break;
                        }
                    } while (true);

                leave1:
                    break;
                case 2:

                    Console.Clear();
                    Console.WriteLine("2. Enter student details");
                    Console.WriteLine("------------------------------------");
                    Console.WriteLine("Enter name of the student");

                    string name1 = Console.ReadLine();
                level2:
                    Console.WriteLine("Enter STD(7-10) to add student ");

                    do
                    {

                        int opt2 = Convert.ToInt32(Console.ReadLine());


                        if (opt2 == 7)
                        {

                            s.addstu(opt2, name1!,students);

                            Console.WriteLine("------------------------------------");
                            Console.WriteLine("Student Added successfully");

                        exit2:

                            Console.WriteLine("0. Exit");
                            int z = Convert.ToInt32(Console.ReadLine());

                            if (z == 0)
                            {
                                goto leve2;
                            }
                            else
                            {

                                goto exit2;
                            }

                        }
                        else if (opt2 == 8)
                        {

                            s.addstu(opt2, name1, students);

                            Console.WriteLine("------------------------------------");
                            Console.WriteLine("Student Added successfully");

                        exit2:

                            Console.WriteLine("0. Exit");
                            int z = Convert.ToInt32(Console.ReadLine());

                            if (z == 0)
                            {
                                goto leve2;
                            }
                            else
                            {

                                goto exit2;
                            }


                        }
                        else if (opt2 == 9)
                        {

                            s.addstu(opt2, name1, students);

                            Console.WriteLine("------------------------------------");
                            Console.WriteLine("Student Added successfully");

                        exit2:

                            Console.WriteLine("0. Exit");
                            int z = Convert.ToInt32(Console.ReadLine());

                            if (z == 0)
                            {
                                goto leve2;
                            }
                            else
                            {

                                goto exit2;
                            }


                        }
                        else if (opt2 == 10)
                        {

                            s.addstu(opt2, name1, students);

                            Console.WriteLine("------------------------------------");
                            Console.WriteLine("Student Added successfully");

                        exit2:

                            Console.WriteLine("0. Exit");
                            int z = Convert.ToInt32(Console.ReadLine());

                            if (z == 0)
                            {
                                goto leve2;
                            }
                            else
                            {

                                goto exit2;
                            }


                        }
                        else
                        {
                            Console.WriteLine("!!!!!!!!!!!!Enter between (7-10) STD!!!!!!!!!!!!!!!");
                            goto level2;
                        }

                    } while (true);
                leve2:

                    break;

                case 3:

                    Console.Clear();
                    Console.WriteLine("3. Performance");
                    Console.WriteLine("------------------------------------");
                    Console.WriteLine("1. Subject Wise");
                    Console.WriteLine("2. Student Wise");

                    do
                    {
                        int opt3 = Convert.ToInt32(Console.ReadLine());
                        if (opt3 == 0) { goto leave3; }
                        switch (opt3)
                        {
                            case 1:
                                Console.Clear();
                                Console.WriteLine("3. Performance");
                                Console.WriteLine("------------------------------------");
                                Console.WriteLine("1. Subject Wise");

                                s.persub(students,marks,markse);

                                Console.WriteLine("0. Exit");

                                break;
                            case 2:
                                Console.Clear();
                                Console.WriteLine("3. Performance");
                                Console.WriteLine("------------------------------------");
                                Console.WriteLine("2. Student Wise");

                                s.perstu(students,marks,markse);

                                Console.WriteLine("0. Exit");

                                break;
                        }
                    } while (true);

                leave3:


                    break;


                case 4:

                    Console.Clear();
                    Console.WriteLine("4. Report");
                    Console.WriteLine("------------------------------------");
                    Console.WriteLine("1. Student Wise");
                    Console.WriteLine("2. Standard Wise");

                    do
                    {
                        int opt4 = Convert.ToInt32(Console.ReadLine());
                        if (opt4 == 0) { goto leave4; }
                        switch (opt4)
                        {
                            case 1:
                                Console.Clear();
                                Console.WriteLine("4. Report");
                                Console.WriteLine("------------------------------------");
                                Console.WriteLine("1. Student Wise");

                                s.repstu(students, marks, markse);

                                Console.WriteLine("0. Exit");

                                break;
                            case 2:
                                Console.Clear();
                                Console.WriteLine("4. Report");
                                Console.WriteLine("------------------------------------");
                                Console.WriteLine("2. Standard Wise");

                                s.repsub(students, marks, markse);

                                Console.WriteLine("0. Exit");

                                break;
                        }
                    } while (true);

                leave4:


                    break;


                case 5:

                    Console.WriteLine("Exiting....");
                    return;
            }

            } while (true) ;


        
} }

