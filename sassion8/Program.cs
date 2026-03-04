using System.ComponentModel;
using System.Reflection.Metadata;

namespace sassion8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            #region a
            //A University has Departments. If the university is closed, the departments no longer exist.
            //Composition
            #endregion
            #region b
            //A Driver uses a Car.The driver does not own the car.
            //Association
            #endregion
            #region c
            //A Dog is an Animal.
            //Inheritance
            #endregion
            #region d
            //A Team has Players. If the team is deleted, the players still exist
            //aggregation
            #endregion
            #region e
            //A method receives a Logger as a parameter and calls it inside the method only.
            //Dependency
            #endregion
            #region f  
            //A parent class has a protected field.Can a child class in a different assembly access it? What about through an object instance from outside?
            //yes, a child class in a different assembly can access a protected field of its parent class. However, an object instance from outside cannot access the protected field directly, as it is only accessible within the class and its derived classes.
            //no, a child class in a different assembly cannot access a protected field of its parent class. The protected access modifier allows access only within the same assembly or from derived classes within the same assembly. An object instance from outside cannot access the protected field directly, as it is only accessible within the class and its derived classes.

            #endregion
            #region g
            //What is the difference between protected internal and private protected?
            //protected internal: Accessible within the same assembly and from derived classes in any assembly.
            //private protected: Accessible within the same assembly and from derived classes in the same assembly.
            #endregion
            #region h
            //What does the sealed keyword do when applied to a class? What about when applied to a method?
            // class prevents other classes from inheriting from it
            // . method prevents derived classes from overriding it.
            #endregion
            #region i
            //d) Can you create an object from a sealed class using new? Why or why not?
            //Yes, you can create an object from a sealed class using new. The sealed keyword only prevents other classes from inheriting from the sealed class, but it does not prevent instantiation of the class itself. Therefore, you can still create objects of a sealed class using the new keyword.
            #endregion
            #region part2
            CINMa cinmas=new CINMa("mollmasr");
            cinmas.opencinman();
                TIcket t1 = new standardtacket("b14", "ba5ak", 111);
            TIcket t2 = new TicketVip(true, "ana", 200);
            TIcket t3 = new IMAXTicket(false, "ahmed", 350);
            cinmas.addTicket(t1);
            cinmas.addTicket(t2);
            cinmas.addTicket(t3);
            cinmas.parintallTicket();
            cinmas.closecinman();
                }

            #endregion

        }
}

