public class Student
{

}

public class List : Student
{
    public void listsub(string [,,]students)
    {
        //hindi
        Console.WriteLine("------------------------------------");
        Console.WriteLine("Hindi Student");
        Console.WriteLine("------------------------------------");

        for (int i = 0; i < students.GetLength(1); i++) //3
        {
            for (int j = 0; j < students.GetLength(2); j++) //4
            {

                if (students[0,i,j] != null)
                {
                    Console.WriteLine(students[0, i, j]);
                }
                else
                {
                    break;
                }
            }

        }

        int x = students.GetLength(1)*students.GetLength(0);
        Console.WriteLine("------------------------------------");
        Console.WriteLine("Total Number of Sutdents :- "+x);
        Console.WriteLine("------------------------------------");


        //sanskrit

        Console.WriteLine("\n------------------------------------");
        Console.WriteLine("sanskrit Student");
        Console.WriteLine("------------------------------------");

        for (int i = 0; i < students.GetLength(1); i++)
        {
            for (int j = 0; j < students.GetLength(2) ; j++)
            {

                if (students[0, i, j] != null)
                {
                    Console.WriteLine(students[1, i, j]);
                }
                else
                {
                    break;
                }
            }

        }

        int y = students.GetLength(1) * students.GetLength(0);
        Console.WriteLine("------------------------------------");
        Console.WriteLine("Total Number of Sutdents :- " + y);


        //english

        Console.WriteLine("\n------------------------------------");
        Console.WriteLine("English Student");
        Console.WriteLine("------------------------------------");

         for (int k=0; k < 2; k++)
        {
            for (int i = 0; i < students.GetLength(1); i++)
            {
                for (int j = 0; j < students.GetLength(2); j++)
                {

                    if (students[0, i, j] != null)
                    {
                        Console.WriteLine(students[k, i, j]);
                    }
                    else
                    {
                        break;
                    }
                }

            }
        }
        
        int y1 = students.GetLength(2) * students.GetLength(1);
        Console.WriteLine("------------------------------------");
        Console.WriteLine("Total Number of Sutdents :- " + y1);

    }

    public void liststd(string[,,] students)
    {
        //7th
        Console.WriteLine("------------------------------------");
        Console.WriteLine("7th STD Student");
        Console.WriteLine("------------------------------------");

       
        for (int j = 0; j < students.GetLength(1)-2 ; j++) //2
        {
            for (int i = 0; i < students.GetLength(2); i++) //3
            {
                Console.WriteLine(students[j, i, 0]);
            }

        }
        Console.WriteLine("------------------------------------");


        //8th
        Console.WriteLine("------------------------------------");
        Console.WriteLine("8th STD Student");
        Console.WriteLine("------------------------------------");


        for (int j = 0; j < students.GetLength(1) - 2; j++) //2
        {
            for (int i = 0; i < students.GetLength(2) ; i++) //3
            {
                Console.WriteLine(students[j, i, 1]);
            }

        }
        Console.WriteLine("------------------------------------");

        //9th
        Console.WriteLine("------------------------------------");
        Console.WriteLine("9th STD Student");
        Console.WriteLine("------------------------------------");


        for (int j = 0; j < students.GetLength(1) - 2; j++) //2
        {
            for (int i = 0; i < students.GetLength(2) ; i++) //3
            {
                Console.WriteLine(students[j, i, 2]);
            }

        }
        Console.WriteLine("------------------------------------");


        //10th
        Console.WriteLine("------------------------------------");
        Console.WriteLine("10th STD Student");
        Console.WriteLine("------------------------------------");


        for (int j = 0; j < students.GetLength(1) - 2; j++) //2
        {
            for (int i = 0; i < students.GetLength(2) ; i++) //3
            {
                Console.WriteLine(students[j, i, 3]);
            }

        }
        Console.WriteLine("------------------------------------");
    }
}

public class AddStu : List
{
    public void addstu(int opt2, string name, string[,,] students)
    {
        if (opt2 == 7)
        {
            if (students[0, 3, 0] == null)
            {

                students[0, 3, 0] = name;
            }
            else
            {
                students[1, 3, 0] = name;

            }
            Console.WriteLine("" + students[0, 3, 0]);


        }
        else if (opt2 == 8)
        {
            if (students[0, 3, 1] == null)
            {

                students[0, 3, 1] = name;
            }
            else
            {
                students[1, 3, 1] = name;

            }
            Console.WriteLine("" + students[0, 3, 1]);

        }
        else if (opt2 == 9)
        {
            if (students[0, 3, 2] == null)
            {

                students[0, 3, 2] = name;
            }
            else
            {
                students[1, 3, 2] = name;

            }
            Console.WriteLine("" + students[0, 3, 2]);

        }
        else if (opt2 == 10)
        {
            if (students[0, 3, 3] == null)
            {

                students[0, 3, 3] = name;
            }
            else
            {
                students[1, 3, 3] = name;

            }
            Console.WriteLine("" + students[0, 3, 3]);

        }
    }



    public void persub(string[,,] students, int[,,] marks, int[,,] markse)
    {

        //hindi
        Console.WriteLine("------------------------------------");
        Console.WriteLine("Hindi Student");
        Console.WriteLine("------------------------------------");

        for (int i = 0; i < students.GetLength(1); i++)
        {

            for (int j = 0; j < students.GetLength(2); j++)
            {
                if (students[0, i, j] != null)
                {

                    Console.WriteLine(" Student :- " + students[0, i, j]);

                    Console.WriteLine(" marks   :- " + marks[0, i, j]);

                }
                else
                {
                    break;
                }
            }

        }


        //sanskrit
        Console.WriteLine("------------------------------------");
        Console.WriteLine("Sanskrit Student");
        Console.WriteLine("------------------------------------");

        for (int i = 0; i < students.GetLength(1); i++)
        {

            for (int j = 0; j < students.GetLength(2); j++)
            {
                if (students[0, i, j] != null)
                {

                    Console.WriteLine(" Student :- " + students[1, i, j]);

                    Console.WriteLine(" marks   :- " + marks[1, i, j]);

                }
                else
                {
                    break;
                }
            }

        }
        Console.WriteLine("------------------------------------");

        //english
        Console.WriteLine("------------------------------------");
        Console.WriteLine("English Student");
        Console.WriteLine("------------------------------------");

        for (int k = 0; k < students.GetLength(0); k++) { 
            for (int i = 0; i < students.GetLength(1); i++)
            {

                for (int j = 0; j < students.GetLength(2); j++)
                {
                    if (students[0, i, j] != null)
                    {

                        Console.WriteLine(" Student :- " + students[k, i, j]);

                        Console.WriteLine(" marks   :- " + markse[k, i, j]);

                    }
                    else
                    {
                        break;
                    }
                }

            } 
    }
        Console.WriteLine("------------------------------------");

    }

    public void perstu(string[,,] students, int[,,] marks, int[,,] markse)
      {

        //hindi engl
        for (int i = 0; i < students.GetLength(1); i++)
        {

            for (int j = 0; j < students.GetLength(2); j++)
            {
                if (students[0, i, j] != null)
                {
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine("Student :- " + students[0, i, j]);
                     Console.WriteLine(" Hindi   :- " + marks[0, i, j]);
                    Console.WriteLine(" English :- " + markse[0, i, j]);

                }
                else
                {
                    break;
                }
            }

        }
        Console.WriteLine("-----------------------------------");

        //sans eng
        for (int i = 0; i < students.GetLength(1); i++)
        {

            for (int j = 0; j < students.GetLength(2); j++)
            {
                if (students[0, i, j] != null)
                {
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine("Student :- " + students[1, i, j]);
                    Console.WriteLine(" Sanskrit :- " + marks[1, i, j]);
                    Console.WriteLine(" English  :- " + markse[1, i, j]);

                }
                else
                {
                    break;
                }
            }

        }
        Console.WriteLine("-----------------------------------");
    }

    public void repstu(string[,,] students, int[,,] marks, int[,,] markse)
    {
        //hindi engl
        for (int i = 0; i < students.GetLength(1); i++)
        {

            for (int j = 0; j < students.GetLength(2); j++)
            {
                if (students[0, i, j] != null)
                {
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine("Student :- " + students[0, i, j]);
                    Console.WriteLine(" Avg   :- " +( marks[0, i, j] + markse[0, i, j] )/2);
 
                }
                else
                {
                    break;
                }
            }

        }
        Console.WriteLine("-----------------------------------");

        //sans eng
        for (int i = 0; i < students.GetLength(1); i++)
        {

            for (int j = 0; j < students.GetLength(2); j++)
            {
                if (students[0, i, j] != null)
                {
                    Console.WriteLine("-----------------------------------");
                    Console.WriteLine("Student :- " + students[1, i, j]);
                    Console.WriteLine(" Avg   :- " + (marks[1, i, j] + markse[1, i, j]) / 2);


                }
                else
                {
                    break;
                }
            }

        }
        Console.WriteLine("-----------------------------------");


    }
    public void repsub(string[,,] students, int[,,] marks, int[,,] markse)
    {

         
        Console.WriteLine("------------------------------------");
        Console.WriteLine("7th STD Student");
        Console.WriteLine("------------------------------------");


        for (int j = 0; j < students.GetLength(1) - 2; j++) //2
        {
            for (int i = 0; i < students.GetLength(2); i++) //3
            {
                if (students[j, i, 0] != null) { 
                Console.WriteLine("Student :- " + students[j, i, 0]);
            }
                if (students[j, i, 0] != null)
                {
                    Console.WriteLine(" Avg   :- " + (marks[j, i, 0] + markse[j,i, 0]) / 2);
                }
                else
                {
                    break;
                }
            }

        }
        Console.WriteLine("------------------------------------");



        Console.WriteLine("------------------------------------");
        Console.WriteLine("8th STD Student");
        Console.WriteLine("------------------------------------");


        for (int j = 0; j < students.GetLength(1) - 2; j++) //2
        {
            for (int i = 0; i < students.GetLength(2); i++) //3
            {
                if (students[j, i, 1] != null)
                {
                    Console.WriteLine("Student :- " + students[j, i, 1]);
                }
                if (students[j, i, 1] != null)
                {
                    Console.WriteLine(" Avg   :- " + (marks[j, i, 1] + markse[j, i, 1]) / 2);
                }
                else
                {
                    break;
                }
            }

        }
        Console.WriteLine("------------------------------------");

        Console.WriteLine("------------------------------------");
        Console.WriteLine("9th STD Student");
        Console.WriteLine("------------------------------------");


        for (int j = 0; j < students.GetLength(1) - 2; j++) //2
        {
            for (int i = 0; i < students.GetLength(2); i++) //3
            {
                if (students[j, i, 2] != null)
                {
                    Console.WriteLine("Student :- " + students[j, i, 2]);
                }
                if (students[j, i, 2] != null)
                {
                    Console.WriteLine(" Avg   :- " + (marks[j, i, 2] + markse[j, i, 2]) / 2);
                }
                else
                {
                    break;
                }
            }

        }
        Console.WriteLine("------------------------------------");

        Console.WriteLine("------------------------------------");
        Console.WriteLine("10th STD Student");
        Console.WriteLine("------------------------------------");


        for (int j = 0; j < students.GetLength(1) - 2; j++) //2
        {
            for (int i = 0; i < students.GetLength(2); i++) //3
            {
                if (students[j, i, 3] != null)
                {
                    Console.WriteLine("Student :- " + students[j, i, 3]);
                }
                if (students[j, i, 3] != null)
                {
                    Console.WriteLine(" Avg   :- " + (marks[j, i, 3] + markse[j, i, 3]) / 2);
                }
                else
                {
                    break;
                }
            }

        }
        Console.WriteLine("------------------------------------");

        Console.WriteLine("------------------------------------");
        Console.WriteLine("Subject average");
        Console.WriteLine("------------------------------------");

        int avghindi = 0;
         
            for (int i = 0; i < students.GetLength(2); i++) //3
            {


           avghindi +=   marks[0, i, 0];
            avghindi += marks[0, i, 1];
            avghindi += marks[0, i, 2];
            avghindi += marks[0, i, 3];


        }
         avghindi /= 12;
        Console.WriteLine("Average of Hindi :- "+avghindi);

        int avgsan = 0;

        for (int i = 0; i < students.GetLength(2); i++) //3
        {


            avgsan += marks[1, i, 0];
            avgsan += marks[1, i, 1];
            avgsan += marks[1, i, 2];
            avgsan += marks[1, i, 3];

        }

        avgsan /= 12;
        Console.WriteLine("Average of Sanskrit :- " + avgsan);


        int avgeng = 0;

        for (int i = 0; i < students.GetLength(2); i++) //3
        {


            avgeng += markse[0, i, 0];
            avgeng += markse[0, i, 1];
            avgeng += markse[0, i, 2];
            avgeng += markse[0, i, 3];
            avgeng += markse[1, i, 0];
            avgeng += markse[1, i, 1];
            avgeng += markse[1, i, 2];
            avgeng += markse[1, i, 3];


        }

        avgeng /= 24;
        Console.WriteLine("Average of English :- " + avgeng);


        Console.WriteLine("------------------------------------");

    }

    }