// Name: Zeyad Mohamed Abdallah Mostafa
// ID: 225110356

using System;

namespace Cse111Task1
{
    public class StudentList
    {
        public Student? First { get; private set; }
        public Student? Last { get; private set; }
        public int Count { get; private set; }

        public StudentList()
        {
            First = null;
            Last = null;
            Count = 0;
        }

        public void AddFront(int id)
        {
            Student newStudent = new Student(id);

            if (First == null)
            {
                First = newStudent;
                Last = newStudent;
            }
            else
            {
                newStudent.Next = First;
                First = newStudent;
            }

            Count++;
        }

        public void AddEnd(int id)
        {
            Student newStudent = new Student(id);

            if (First == null)
            {
                First = newStudent;
                Last = newStudent;
            }
            else
            {
                Last!.Next = newStudent;
                Last = newStudent;
            }

            Count++;
        }

        public bool Remove(int id)
        {
            // Case 1: Empty list
            if (First == null)
            {
                return false;
            }

            // Case 2: Removing the first student
            if (First.Id == id)
            {
                First = First.Next;
                Count--;

                if (First == null)
                {
                    Last = null;
                }

                return true;
            }

            // Case 3: Searching in the rest of the list
            Student current = First;
            while (current.Next != null)
            {
                if (current.Next.Id == id)
                {
                    // If the one to remove is the last student, update Last
                    if (current.Next == Last)
                    {
                        Last = current;
                    }

                    current.Next = current.Next.Next;
                    Count--;
                    return true;
                }
                current = current.Next;
            }

            return false;
        }

        public void Reverse()
        {
            if (First == null || First.Next == null)
            {
                return;
            }

            Student? prev = null;
            Student? current = First;
            Student? nextNode = null;

            Last = First;

            while (current != null)
            {
                nextNode = current.Next;
                current.Next = prev;
                prev = current;
                current = nextNode;
            }

            First = prev;
        }

        public void Print()
        {
            Student? current = First;
            while (current != null)
            {
                Console.Write(current.Id);
                if (current.Next != null)
                {
                    Console.Write(" ");
                }
                current = current.Next;
            }
            Console.WriteLine();
        }
    }
}
