using System;
using System.Collections.Generic;

namespace DrivingSchool.Entities
{
	public class Instructor
	{
		public int Id { get; private set; }
		public string FirstName { get; private set; } = null!;
		public string LastName { get; private set; } = null!;
		public string Phone { get; private set; } = null!;
		public int ExperiensYears { get; private set; }

		public ICollection<Lesson> Lessons { get; private set; } = new List<Lesson>();

		protected Instructor() { }

		public static Instructor Create(string firstName, string lastName, string phone, int experiensYears)
		{
			if (string.IsNullOrWhiteSpace(firstName)) throw new ArgumentNullException(nameof(firstName));
			if (string.IsNullOrWhiteSpace(lastName)) throw new ArgumentNullException(nameof(lastName));
			return new Instructor { FirstName = firstName, LastName = lastName, Phone = phone, ExperiensYears = experiensYears };
		}

		public void Update(string firstName, string lastName, string phone, int experiensYears)
		{
			if (string.IsNullOrWhiteSpace(firstName)) throw new ArgumentNullException(nameof(firstName));
			if (string.IsNullOrWhiteSpace(lastName)) throw new ArgumentNullException(nameof(lastName));
			FirstName = firstName;
			LastName = lastName;
			Phone = phone;
			ExperiensYears = experiensYears;
		}
	}
}