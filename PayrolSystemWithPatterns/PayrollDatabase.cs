using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PayrolSystemWithPatterns
{
    public class PayrollDatabase
    {
        private static Hashtable employees = new Hashtable();
        private static Hashtable unionMembers = new Hashtable();
        private static Hashtable paychecks = new Hashtable();

        public static void AddEmployee(int id, Employee employee)
        {
            employees[id] = employee;
        }
        public static void RemoveEmployee(int id)
        {
            employees.Remove(id);
        }
        public static Employee GetEmployee(int id)
        {
            return employees[id] as Employee;
        }
        public static ICollection<Employee> GetAllEmployees()
        {
            List<Employee> empList = new List<Employee>();
            foreach (var employee in employees)
            {
                empList.Add(employee as Employee);
            }
            return empList;
        }
        public static void AddUnionMember(int memberId, Employee employee)
        {
            unionMembers[memberId] = employee;
        }
        public static void RemoveUnionMember(int memberId)
        {
            unionMembers.Remove(memberId);
        }
        public static Employee GetUnionMember(int memberId)
        {
            return unionMembers[memberId] as Employee;
        }
        public static PayCheck GetPayCheck(int id, DateTime date)
        {
            return paychecks[(id, date)] as PayCheck;
        }
        public static void AddPayCheck(int id, DateTime date, PayCheck payCheck)
        {
            paychecks[(id, date)] = payCheck;
        }
    }
}
