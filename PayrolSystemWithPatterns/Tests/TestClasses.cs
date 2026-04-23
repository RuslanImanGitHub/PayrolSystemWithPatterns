using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NUnit.Framework;
using PayrolSystemWithPatterns.Transactions;

namespace PayrolSystemWithPatterns.Tests
{
    public class TestClasses
    {
        [Test]
        public void TestAddSalariedEmployee()
        {
            int empId = 1;
            var t = new AddSalariedEmployee(empId, "Bobber", "Home", 1000.00);
            t.Execute();

            var e = PayrollDatabase.GetEmployee(empId);
            Assert.AreEqual("Bobber", e.Name);

            PaymentClassification pc = e.PaymentClassification;
            Assert.IsTrue(pc != null && pc is SalariedClassification);
            SalariedClassification sc = pc as SalariedClassification;
            Assert.AreEqual(1000.00, sc.salary, .001);
            PaymentSchedule ps = e.PaymentSchedule;
            Assert.IsTrue(ps is MonthlySchedule);

            PaymentMethod pm = e.PaymentMethod;
            Assert.IsTrue(pm is HoldMethod);
        }
        [Test]
        public void TestAddHourlyEmployee() 
        {
            int empId = 2;
            var t = new AddHourlyEmployee(empId, "Bobber", "Home", 1000.00);
            t.Execute();

            var e = PayrollDatabase.GetEmployee(empId);
            Assert.AreEqual("Bobber", e.Name);

            PaymentClassification pc = e.PaymentClassification;
            Assert.IsTrue(pc != null && pc is HourlyClassification);
            var sc = pc as HourlyClassification;
            Assert.AreEqual(1000.00, sc.hourlyRate, .001);
            PaymentSchedule ps = e.PaymentSchedule;
            Assert.IsTrue(ps is WeeklySchedule);

            PaymentMethod pm = e.PaymentMethod;
            Assert.IsTrue(pm is HoldMethod);
        }
        [Test]
        public void TestAddCommissionedEmployee()
        {
            int empId = 3;
            var t = new AddCommissionedEmployee(empId, "Bobber", "Home", 1000.00, 500.00);
            t.Execute();

            var e = PayrollDatabase.GetEmployee(empId);
            Assert.AreEqual("Bobber", e.Name);

            PaymentClassification pc = e.PaymentClassification;
            Assert.IsTrue(pc != null && pc is CommissionedClassification);
            var sc = pc as CommissionedClassification;
            Assert.AreEqual(1000.00, sc.salary, .001);
            Assert.AreEqual(500, sc.commissionRate, .001);
            PaymentSchedule ps = e.PaymentSchedule;
            Assert.IsTrue(ps is BiweeklySchedule);

            PaymentMethod pm = e.PaymentMethod;
            Assert.IsTrue(pm is HoldMethod);
        }

        [Test]
        public void TestRemoveEmployee() 
        {
            int empId = 4;
            var t = new AddCommissionedEmployee(empId, "Bobber", "Home", 1000.00, 500.00);
            t.Execute();

            var e = PayrollDatabase.GetEmployee(empId);
            Assert.IsNotNull(e);
            var removeTransaction = new RemoveEmployee(empId);
            removeTransaction.Execute();

            e = PayrollDatabase.GetEmployee(empId);
            Assert.IsNull(e);
        }
        [Test]
        public void TestAddTimeCard() 
        {
            int empId = 5;
            var t = new AddHourlyEmployee(empId, "Bobber", "Home", 15.25);
            t.Execute();

            var tc = new AddTimeCard(empId, new DateTime(2005, 7, 31), 8.0);
            tc.Execute();

            var e = PayrollDatabase.GetEmployee(empId);
            Assert.IsNotNull(e);

            var pc = e.PaymentClassification;
            Assert.IsTrue(pc is HourlyClassification);
            var hc = pc as HourlyClassification;
            var timeCard = hc.GetTimeCard(new DateTime(2005, 7, 31));
            Assert.IsNotNull(timeCard);
            Assert.AreEqual(8.0, timeCard.hours);
        }
        [Test]
        public void TestAddSalesReciept()
        {
            int empId = 6;
            var t = new AddCommissionedEmployee(empId, "Bobber", "Home", 1000.00, 500.00);
            t.Execute();

            var tc = new AddSalesReceipt(empId, new DateTime(2005, 7, 31), 8.0);
            tc.Execute();

            var e = PayrollDatabase.GetEmployee(empId);
            Assert.IsNotNull(e);

            var pc = e.PaymentClassification;
            Assert.IsTrue(pc is CommissionedClassification);
            var hc = pc as CommissionedClassification;
            var timeCard = hc.GetSalesReciept(new DateTime(2005, 7, 31));
            Assert.IsNotNull(timeCard);
            Assert.AreEqual(8.0, timeCard.amount);
        }
        [Test]
        public void TestAddServiceCharge() 
        {
            int empId = 7;
            var t = new AddHourlyEmployee(empId, "Bobber", "Home", 15.25);
            t.Execute();

            var e = PayrollDatabase.GetEmployee(empId);
            Assert.IsNotNull(e);
            int memberId = 86;
            UnionAffiliation unionAffiliation = new UnionAffiliation(memberId, 0.0);
            e.Affiliation = unionAffiliation;

            PayrollDatabase.AddUnionMember(memberId, e);
            var sct = new AddServiceCharge(memberId, new DateTime(2005, 8, 8), 15.25);
            sct.Execute();
            var sc = unionAffiliation.GetServiceCharge(new DateTime(2005, 8, 8));
            Assert.IsNotNull(sc);
            Assert.AreEqual(15.25, sc.charge, .001);
            Assert.AreEqual(15.25, (e.Affiliation as UnionAffiliation).dues, .001);
        }
        [Test]
        public void TestChangeNameTransaction() 
        {
            int empId = 8;
            var t = new AddHourlyEmployee(empId, "Bobber", "Home", 15.25);
            t.Execute();

            var cnt = new ChangeEmployeeName(empId, "John");
            cnt.Execute();

            var employee = PayrollDatabase.GetEmployee(empId);
            Assert.IsNotNull(employee);
            Assert.AreEqual("John", employee.Name);
        }
        [Test]
        public void TestChangeHourlyClassification() 
        {
            var empId = 9;
            var t = new AddCommissionedEmployee(empId, "Bobber", "Home", 2600, 33.2);
            t.Execute();
            var cht = new ChangeHourlyClassification(empId, 27.58);
            cht.Execute();
            var e = PayrollDatabase.GetEmployee(empId);
            Assert.IsNotNull(e);
            var pc = e.PaymentClassification;
            Assert.IsNotNull(pc);
            Assert.IsTrue(pc is HourlyClassification);
            var hc = pc as HourlyClassification;
            Assert.AreEqual(27.58, hc.hourlyRate, .001);
            var ps = e.PaymentSchedule;
            Assert.IsTrue(ps is WeeklySchedule);
        }
        [Test]
        public void TestChangeUnionMember()
        {
            var empId = 10;
            var t = new AddHourlyEmployee(empId, "Bobber", "Home", 25.63);
            t.Execute();

            int memberId = 7743;
            var cmt = new ChangeUnionMember(empId, memberId, 99.42);
            cmt.Execute();

            var e = PayrollDatabase.GetEmployee(empId);
            Assert.IsNotNull(e);
            var affiliation = e.Affiliation;
            Assert.IsNotNull(affiliation);
            Assert.IsTrue(affiliation is UnionAffiliation);
            var uf = affiliation as UnionAffiliation;
            Assert.AreEqual(99.42, uf.dues, .001);
            var member = PayrollDatabase.GetUnionMember(memberId);
            Assert.IsNotNull(member);
            Assert.AreEqual(e, member);
        }
        [Test]
        public void TestPaySingleSalariedEmployee()
        {
            var empId = 11;
            var t = new AddSalariedEmployee(empId, "Bobber", "Home", 1000.00);
            t.Execute();
            var payDate = new DateTime(2001, 11, 30);
            var pt = new PayDay(payDate);
            pt.Execute();
            var payCheck = pt.GetPayCheck(empId);
            Assert.IsNotNull(payCheck);
            Assert.AreEqual(payDate, payCheck.PayDate);
            Assert.AreEqual(1000.00, payCheck.GrossPay, .001);
            Assert.IsTrue(PayrollDatabase.GetEmployee(empId).PaymentMethod is HoldMethod);
            Assert.AreEqual(0.0, payCheck.Deduction, .001);
            Assert.AreEqual(1000.00, payCheck.NetPay, .001);
        }
        [Test]
        public void TestPaySingleSalariedEmployeeWrongDate()
        {
            var empId = 12;
            var t = new AddSalariedEmployee(empId, "Bobber", "Home", 1000.00);
            t.Execute();
            var payDate = new DateTime(2001, 11, 30);
            var pt = new PayDay(payDate);
            pt.Execute();
            var payCheck = pt.GetPayCheck(empId);
            Assert.IsNull(payCheck);
        }
        [Test]
        public void TestPaySingleHourlyEmployeeNoTimeCards()
        {
            var empId = 13;
            var t = new AddHourlyEmployee(empId, "Bobber", "Home", 15.25);
            t.Execute();
            var payDate = new DateTime(2001, 11, 9);
            var pt = new PayDay(payDate);
            pt.Execute();
            ValidateHourlyPaycheck(pt, empId, payDate, 0.0);
        }
        private void ValidateHourlyPaycheck(PayDay pt, int empId, DateTime payDate, double pay)
        {
            var pc = pt.GetPayCheck(empId);
            Assert.IsNotNull(pc);
            Assert.AreEqual(payDate, pc.PayPriodEnddate);
            Assert.AreEqual(pay, pc.GrossPay, .001);
            Assert.IsTrue(PayrollDatabase.GetEmployee(empId).PaymentMethod is HoldMethod);
            Assert.AreEqual(0.0, pc.Deduction, .001);
            Assert.AreEqual(pay, pc.NetPay, .001);
        }
        [Test]
        public void TestPaySingleHourlyEmployeeOneTimeCard()
        {
            int empId = 14;
            var t = new AddHourlyEmployee(empId, "Bobber", "Home", 15.25);
            t.Execute();
            var payDate = new DateTime(2001, 11, 9);

            var tc = new AddTimeCard(empId, payDate, 2.0);
            tc.Execute();

            var pt = new PayDay(payDate);
            pt.Execute();

            ValidateHourlyPaycheck(pt, empId, payDate, 30.5);
        }
        [Test]
        public void TestPaySingleHourlyEmployeeOvertimeOneTimeCard()
        {
            int empId = 14;
            var t = new AddHourlyEmployee(empId, "Bobber", "Home", 15.25);
            t.Execute();
            var payDate = new DateTime(2001, 11, 9);

            var tc = new AddTimeCard(empId, payDate, 9.0);
            tc.Execute();

            var pt = new PayDay(payDate);
            pt.Execute();

            ValidateHourlyPaycheck(pt, empId, payDate, (8 + 1.5) * 15.25);
        }
        [Test]
        public void TestPaySingleHourlyEmployeeOnWrongDate()
        {
            int empId = 15;
            var t = new AddHourlyEmployee(empId, "Bobber", "Home", 15.25);
            t.Execute();
            var payDate = new DateTime(2001, 11, 8);

            var tc = new AddTimeCard(empId, payDate, 9.0);
            tc.Execute();
            var pt = new PayDay(payDate);
            pt.Execute();

            var paycheck = pt.GetPayCheck(empId);
            Assert.IsNull(paycheck);
        }
        [Test]
        public void TestPaySingleHourlyEmployeeTwoTimeCards()
        {
            int empId = 16;
            var t = new AddHourlyEmployee(empId, "Bobber", "Home", 15.25);
            t.Execute();
            var payDate = new DateTime(2001, 11, 9);

            var tc1 = new AddTimeCard(empId, payDate, 2.0);
            tc1.Execute();
            var tc2 = new AddTimeCard(empId, payDate.AddDays(-1), 5.0);
            tc2.Execute();
            var pt = new PayDay(payDate);
            pt.Execute();
            ValidateHourlyPaycheck(pt, empId, payDate, 7 * 15.25);
        }
        [Test]
        public void TestPaySingleHourlyEmployeeWithTimeCardsSpanningTwoPayPeriods()
        {
            int empId = 17;
            var t = new AddHourlyEmployee(empId, "Bobber", "Home", 15.25);
            t.Execute();
            var payDate1 = new DateTime(2001, 11, 9);
            var payDate2 = new DateTime(2001, 11, 2);

            var tc1 = new AddTimeCard(empId, payDate1, 2.0);
            tc1.Execute();
            var tc2 = new AddTimeCard(empId, payDate2.AddDays(-1), 5.0);
            tc2.Execute();
            var pt = new PayDay(payDate1);
            pt.Execute();
            ValidateHourlyPaycheck(pt, empId, payDate1, 2 * 15.25);
        }
        [Test]
        public void TestHourlyUnionMemberServiceCharge()
        {
            var empId = 18;
            var t = new AddHourlyEmployee(empId, "Bobber", "Home", 15.25);
            t.Execute();
            var memberId = 7734;
            var cmt = new ChangeUnionMember(empId, memberId, 9.42);
            cmt.Execute();

            var payDate = new DateTime(2001,11,9);
            var sct = new AddServiceCharge(memberId, payDate, 19.42);
            sct.Execute();

            var tct = new AddTimeCard(empId, payDate, 8.0);
            tct.Execute();

            var pt = new PayDay(payDate);
            pt.Execute();
            var paycheck = pt.GetPayCheck(empId);
            Assert.IsNotNull(paycheck);
            Assert.AreEqual(payDate, paycheck.PayPriodEnddate);
            Assert.AreEqual(8 * 15.25, paycheck.GrossPay, .001);
            Assert.IsTrue(PayrollDatabase.GetEmployee(empId).PaymentMethod is HoldMethod);
            Assert.AreEqual(9.42 + 19.42, paycheck.Deduction, .001);
            Assert.AreEqual((8 * 15.24) - (9.42 + 19.42), paycheck.NetPay, .001);
        }
        [Test]
        public void TestServiceChargesSpanningMultiplePayPeriods()
        {
            int empId = 19;
            var t = new AddHourlyEmployee(empId, "Bobber", "Home", 15.25);
            t.Execute();

            int memberId = 7734;
            var cmt = new ChangeUnionMember(empId, memberId, 9.25);
            cmt.Execute();

            var payDate = new DateTime(2001, 11, 9);
            var earlyDate = new DateTime(2001, 11, 2); //Prev Friday
            var lateDate = new DateTime(2001, 11, 16); //Next Friday

            var sct = new AddServiceCharge(memberId, payDate, 19.42);
            sct.Execute();
            var sctEarly = new AddServiceCharge(memberId, earlyDate, 100.00);
            sctEarly.Execute();
            var sctLate = new AddServiceCharge(memberId, lateDate, 200.00);
            sctLate.Execute();

            var tct = new AddTimeCard(empId, payDate, 8.0);
            tct.Execute();

            var pt = new PayDay(payDate);
            var pc = pt.GetPayCheck(empId);

            Assert.IsNotNull(pc);
            Assert.AreEqual(payDate, pc.PayPriodEnddate);
            Assert.AreEqual(8*15.25, pc.GrossPay, .001);
            Assert.IsTrue(PayrollDatabase.GetEmployee(empId).PaymentMethod is HoldMethod);
            Assert.AreEqual(9.25 + 19.42, pc.Deduction, .001);
            Assert.AreEqual((8*15.25) - (9.25 + 19.42), pc.NetPay, .001);
        }
    }
}
