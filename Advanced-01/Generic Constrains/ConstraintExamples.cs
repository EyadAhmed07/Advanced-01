using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace Advanced_01.Generic_Constrains
{
    //ALL Constraints Examples
   
    #region Question07
    internal class ValueType<T> where T : struct
    {
        public T value { get; set; }
    }
    #endregion

    #region Question08
    internal class RefType<T> where T : class
    {
        public T value { get; set; }



        #region Question09
        public T FindMax<T>(T x, T y) where T : INumber<T>
        {
            return x.CompareTo(y) > 0 ? x : y;
        } 
        #endregion

    #endregion
    }

    #region Question 10
    public class Store<T> where T:new() 
    {
       public T Storage()
       {
            return new T();
       }
    }
    #endregion


    #region Question11
    public  class Vehicle
    {
        public string Model { get; set; } = default!;

    }

    public class Car : Vehicle
    {
        public Car(string model)
        {
            Model=model;
        }
    }

    public class Garage<T> where T : Vehicle
    {
        private List<T> vehicles = new();
        public void Add(T vechile) => vehicles.Add(vechile);
    }
    #endregion


    #region Question12
    interface IVehicle
    {
        void Start();
    }

    class Repositry<T> where T : Vehicle, IVehicle, new()
    {
        public T Create()
        {
            return new T();
        }
    }
    #endregion

}
