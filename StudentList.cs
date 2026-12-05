// name: Mariam Mohamed Farouk Madi - id: 225113639

using System;

namespace Cse111Task1
{
   public class StudentList
   {
       public Student? First;
       public Student? Last;
       public int Count;

       public void AddFront(int id)
       {
           Student node = new Student(id);

           if (First == null)
           {
               First = node;
               Last = node;
           }
           else
           {
               node.Next = First;
               First = node;
           }
           Count++;
       }

       public void AddEnd(int id)
       {
           Student node = new Student(id);

           if (First == null)
           {
               First = node;
               Last = node;
           }
           else
           {
               Last!.Next = node;
               Last = node;
           }
           Count++;
       }

       public bool Remove(int id)
       {
           if (First == null)
               return false;

           if (First.Id == id)
           {
               First = First.Next;
               if (First == null)
                   Last = null;
               Count--;
               return true;
           }

           Student? prev = First;
           Student? curr = First.Next;

           while (curr != null)
           {
               if (curr.Id == id)
               {
                   prev!.Next = curr.Next;
                   if (curr == Last)
                       Last = prev;
                   Count--;
                   return true;
               }
               prev = curr;
               curr = curr.Next;
           }

           return false;
       }

       public void Reverse()
       {
           if (First == null || First.Next == null)
               return;

           Student? prev = null;
           Student? curr = First;
           Last = First;

           while (curr != null)
           {
               Student? next = curr.Next;
               curr.Next = prev;
               prev = curr;
               curr = next;
           }

           First = prev;
       }

       public void Print()
       {
           Student? curr = First;
           while (curr != null)
           {
               Console.Write(curr.Id);
               if (curr.Next != null)
                   Console.Write(" ");
               curr = curr.Next;
           }
           Console.WriteLine();
       }
   }
}
