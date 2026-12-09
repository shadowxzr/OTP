using System;
using System.Collections.Generic;

namespace DrivingSchool.Entities
{
	public class Payment
	{
		public int Id { get; private set; }
		public int StudentId { get; private set; }
		public decimal Amount { get; private set; }
		public DateTime PaymentDate { get; private set; }

		public Student Student { get; private set; } = null!;

		protected Payment() { }

		public static Payment Create(int studentId, decimal amount, DateTime paymentDate)
		{
			if (amount <= 0) throw new ArgumentException("Сумма должна быть больше нуля");
			return new Payment { StudentId = studentId, Amount = amount, PaymentDate = paymentDate };
		}
	}
}