namespace oop2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1
            /* a) What is the difference between a class and a struct?
               Answer: A class is a reference type (stored on the heap, copying it copies the
               reference, supports inheritance, default value is null). A struct is a value type
               (copying it creates an independent copy, does not support inheritance).

               b) Why are classes more suitable than structs for large applications?
               Answer: Classes support inheritance and polymorphism, so code can be reused and
               extended. Large objects are passed by reference, so they are not copied again and
               again, and one object can be shared and updated from many places. */
            #endregion
        }
    }
}