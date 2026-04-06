using lab7.Attributes;
using lab7.Ennumerators;
using lab7.Exceptions;
using lab7.Interfaces;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace lab7.Service
{
    public static class CoupleService
    {
        private static readonly Random rnd = new Random();  
        public static IHasName Couple(Human first, Human second, out bool firstLikes, out bool secondLikes)
        {
            if (first.Gender == second.Gender)
                throw new SameGenderException("Зустрілися дві людини однакової статі.");

            var firstAttr = ChooseAttribute(first, second, out firstLikes);
            var secondAttr = ChooseAttribute(second, first, out secondLikes);

            if (!firstLikes || !secondLikes || firstAttr == null || secondAttr == null)
                return null;

            string childName = GetChildName(second);

            Type childType = GetTypeByName(firstAttr.ChildType);

            object child = Activator.CreateInstance(childType, new object[] { childName })!;

            PropertyInfo? LastNameProperty = childType.GetProperty("LastName",
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            if (LastNameProperty != null && LastNameProperty.CanWrite)
            {
                Human male = first.Gender == Gender.Male ? first : second;

                string suffix;

                if (child is Human h && h.Gender == Gender.Male)
                    suffix = "ович";
                else
                    suffix = "івна";

                string lastName = male.Name + suffix;
                LastNameProperty.SetValue(child, lastName);
            }

            IHasName childRet = (IHasName)child;
            childRet.Name = GetChildName(child);

            return childRet;
        }

        private static CoupleAttribute ChooseAttribute(Human from, Human to, out bool likes)
        {
            likes = false;
            var attrsArray = (CoupleAttribute[])Attribute.GetCustomAttributes(
                from.GetType(), typeof(CoupleAttribute), inherit: false);

            var collection = new CoupleCollection(attrsArray);

            CoupleAttribute chosen = null;

            foreach (var attr in collection)
            {
                if (attr.Pair == to.GetType().Name)
                {
                    if (rnd.NextDouble() <= attr.Probability)
                    {
                        likes = true;
                        chosen = attr;
                    }
                }
            }

            return chosen;
        }

        private static string GetChildName(object obj)
        {
            Type type = obj.GetType();
            MethodInfo[] methods = type.GetMethods(
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly);

            foreach (var method in methods)
            {
                if (method.ReturnType == typeof(string) &&
                    method.GetParameters().Length == 0)
                {
                    return (string)method.Invoke(obj, null)!;
                }
            }

            return obj.ToString()!;
        }

        private static Type GetTypeByName(string name)
        {
            return Assembly.GetExecutingAssembly()
                           .GetTypes()
                           .First(t => t.Name == name);
        }
    }
}




