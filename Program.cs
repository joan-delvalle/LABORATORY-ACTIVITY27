using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LABORATORY_ACTIVITY27
{
    internal class Program
    {
        class Attendance
        {
            public string Name { get; private set; }
            public List<bool> Records { get; private set; } 

            public Attendance(string name, string recordString)
            {
                Name = name.Trim();
                Records = ParseRecord(recordString);
                if (Records.Count != 30)
                {
                    throw new ArgumentException("Attendance record must have exactly 30 entries.");
                }
            }

            private List<bool> ParseRecord(string input)
            {
                var list = new List<bool>();
                foreach (char c in input.Trim())
                {
                    if (c == '1' || c == 'Y' || c == 'y')
                        list.Add(true);
                    else if (c == '0' || c == 'N' || c == 'n')
                        list.Add(false);
                    else
                        throw new ArgumentException("Invalid character in attendance record. Use 1/0 or Y/N.");
                }
                return list;
            }

            public int Streak()
            {
                int maxStreak = 0, currentStreak = 0;
                foreach (bool present in Records)
                {
                    if (present)
                    {
                        currentStreak++;
                        if (currentStreak > maxStreak)
                            maxStreak = currentStreak;
                    }
                    else
                    {
                        currentStreak = 0;
                    }
                }
                return maxStreak;
            }

            public double AbsenceRate()
            {
                int absences = Records.Count(r => !r);
                return (double)absences / Records.Count;
            }
        }

            static void Main(string[] args)
            {
                Console.WriteLine(" Classroom Attendance Analyzer ");

                Console.Write("Enter absence rate threshold (e.g., 0.25 for 25%): ");
                double absenceThreshold = double.Parse(Console.ReadLine());

                Console.Write("Enter minimum streak required: ");
                int minStreak = int.Parse(Console.ReadLine());

                Console.Write("Enter number of students: ");
                int studentCount = int.Parse(Console.ReadLine());

                List<Attendance> students = new List<Attendance>();

                for (int i = 1; i <= studentCount; i++)
                {
                    Console.WriteLine($"\nStudent #{i}:");
                    Console.Write("Name: ");
                    string name = Console.ReadLine();

                    Console.WriteLine("Enter 30-day attendance (1/0 or Y/N, no spaces):");
                    string recordString = Console.ReadLine();

                    try
                    {
                        Attendance att = new Attendance(name, recordString);
                        students.Add(att);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                        i--; 
                    }
                }

                Console.WriteLine("\n Attendance Report ");
                foreach (var s in students)
                {
                    double absenceRate = s.AbsenceRate();
                    int streak = s.Streak();

                    bool isDefaulter = absenceRate > absenceThreshold || streak < minStreak;

                    Console.WriteLine($"{s.Name} → Absence Rate: {absenceRate:P1}, Longest Streak: {streak} " +
                                      (isDefaulter ? "→ FLAGGED" : ""));
                }

            }
        
    }
}
