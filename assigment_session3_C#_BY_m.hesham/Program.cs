using System.ComponentModel.Design;

namespace assigment_session3_C__BY_m.hesham
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q_1
            // Console.WriteLine("please enter number to print");
            //int.TryParse(Console.ReadLine(), out int num);
            // Console.WriteLine($"your output number = {num}");


            #endregion

            #region Q-2
            //string mynum = "124alk";
            //Console.WriteLine(Convert.ToInt32(mynum));
            /*unhandled exception. system.formatexception: the input string '124alk' was not in a correct format.
    at system.number.throwformatexception[tchar](readonlyspan`1 value)
    at system.convert.toint32(string value)
    at assigment_session3_c__by_m.hesham.program.main(string[] args)
             in d:\visualstudio_codes\assigment_session3_c#_by_m.hesham
             \assigment_session3_c#_by_m.hesham\program.cs:line 17
             ضرب ايرور عشان (convert)مش بيهندل عشان مطلوب ارقم بس  دنيا */




            #endregion

            #region Q-3
            //float x = 2.36f;
            //double y = 20.587;
            //decimal o = 5.6545655456m;
            //Console.WriteLine(x + y);
            ////Console.WriteLine(o + y);
            ////Console.WriteLine(o+x);
            ///*مقدرش استخدم (decimal)
            // مع الدابلfloat*/



            #endregion

            #region Q-4

            //String name = "Mohamed HEsham";
            //Console.WriteLine(name.Substring(5));
            ////or
            //Console.WriteLine(name.Substring(8,6));


            #endregion

            #region Q-5

            //int x = 8;
            // double y=5;
            //Console.WriteLine(x);
            //Console.WriteLine(y);
            //Console.WriteLine("=============================================");

            //y = x;
            //Console.WriteLine(x);
            //Console.WriteLine(y);
            //Console.WriteLine("=============================================");
            //x = 25;
            //Console.WriteLine(x);
            //Console.WriteLine(y);
            ///*قيمة x خد منها نسخة في y مع تغيير الكس لا تتاثرy*/


            #endregion
            #region Q-6
            //Class1 obj01 = new Class1();
            //Class1 obj02 = new Class1();
            //obj01.x = 8;
            //obj01.y = 9;
            //Console.WriteLine($"x ={obj01.x }and y={obj01.y}");
            //Console.WriteLine($"x ={obj02.x}and y={obj02.y}");
            //Console.WriteLine("=============================================");
            //obj02 = obj01;
            //Console.WriteLine($"x ={obj01.x}and y={obj01.y}");
            //Console.WriteLine($"x ={obj02.x}and y={obj02.y}");
            //Console.WriteLine("=============================================");
            //obj01.x = 25;
            //obj01.y = 77;
            //Console.WriteLine($"x ={obj01.x}and y={obj01.y}");
            //Console.WriteLine($"x ={obj02.x}and y={obj02.y}");
            //Console.WriteLine("=============================================");
            ///*بياخد عنوان لما اغير في اي حاجع هتمسع عن الكل*/
            #endregion
            #region Q-7
            //Console.WriteLine("please enter first name");
            //String? st1=Console.ReadLine();
            //Console.WriteLine("please enter Lname name");
            //String? st2=Console.ReadLine();
            //Console.WriteLine($"your name is {st1}{st2}");




            #endregion
            #region Q-8
            //Console.WriteLine("enter principal amount");
            //float.TryParse(Console.ReadLine(), out float principal_amount);
            //Console.WriteLine("enter rate of interest");
            //float.TryParse(Console.ReadLine(), out float rateof_interestnt);
            //Console.WriteLine("enter Time");
            //float.TryParse(Console.ReadLine(), out float Time);
            //double interest = (principal_amount*rateof_interestnt*Time)/100;
            //Console.WriteLine($"your interest ={interest}");






            #endregion
            #region Q-9
            //Console.WriteLine("program that calculates BMI");
            //Console.WriteLine(" enter weight in kilograms ");
            //float.TryParse(Console.ReadLine(), out float weight);
            //Console.WriteLine("height in meters");
            //float.TryParse(Console.ReadLine(), out float height);
            //double Bmi = (weight) / (height * height);
            //Console.WriteLine($"your BMI={Bmi}");

            #endregion
            #region Q-10
            //Console.WriteLine("check temperature");
            //Console.WriteLine("enter temperature (Numbers)");
            //float.TryParse(Console.ReadLine(), out float temp);
            //String sms = temp > 30 ? "just hot "  : "";
            //String sms1 = temp == 30 && temp>10  ? "just good " : "";
            //String sms2 = temp < 10 ? "just cold " : "";

            //Console.WriteLine($"temp is {sms}{sms1}{sms2}");

            #endregion
            #region Q-11

            //Console.WriteLine("enter day ");
            //int.TryParse(Console.ReadLine(), out int day);
            //Console.WriteLine("enter mounth ");
            //int.TryParse(Console.ReadLine(), out int mounth);
            //Console.WriteLine("enter year ");
            //int.TryParse(Console.ReadLine(), out int year);
            //Console.WriteLine($"Today’s date :{day},{mounth},{year}");
            //Console.WriteLine($"Today’s date :{day}/{mounth}/{year}");
            //Console.WriteLine($"Today’s date :{day}-{mounth}-{year}");


            #endregion

            #region Q-12
            //DateTime date = new DateTime(2024, 6, 14); 
            //Console.WriteLine($"The event is on {date:MM/dd/yyyy}");

            ///*output 
            // * The event is on 06/14/2024
            // * MCQ(      C    )
            // * 
            // */

            #endregion

            #region Q-13

            //int d;
            //d = Convert.ToInt32(!(30 < 20));
            ///* مش هيظهر حاجه
            // * MCQ(G)
            // */



            #endregion

            #region Q-14
            //Console.WriteLine(13 / 2 + " " + 13 % 2);
            ///*output => 6 1
            // MCQ(d)
            // */

            #endregion

            #region Q-15
            //int num = 1, z = 5;

            //if (!(num <= 0))
            //    Console.WriteLine(++num + z++ + " " + ++z);
            //else
            //    Console.WriteLine(--num + z-- + " " + --z);
            ///* out put => 7 7
            // * MCQ (d)
            // *
            // */
            #endregion




        }
    }
}
