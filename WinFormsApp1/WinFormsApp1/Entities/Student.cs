using System;
using System.Collections.Generic;

namespace DrivingSchool.Entities
{
	public class Student
	{
		public int Id { get; private set; }
		public string FirstName { get; private set; } = null!;
		public string LastName { get; private set; } = null!;
		public DateTime BirthDate { get; private set; }
		public string Phone { get; private set; } = null!;
		public int GroupId { get; private set; }

		public StudyGroup Group { get; private set; } = null!;
		public ICollection<Exam> Exams { get; private set; } = new List<Exam>();
		public ICollection<Payment> Payments { get; private set; } = new List<Payment>();
		public ICollection<Attendance> Attendances { get; private set; } = new List<Attendance>();

		protected Student() { }

		public static Student Create(string firstName, string lastName, DateTime birthDate, string phone, int groupId)
		{
			if (string.IsNullOrWhiteSpace(firstName)) throw new ArgumentNullException(nameof(firstName));
			if (string.IsNullOrWhiteSpace(lastName)) throw new ArgumentNullException(nameof(lastName));
			return new Student { FirstName = firstName, LastName = lastName, BirthDate = birthDate, Phone = phone, GroupId = groupId };
		}
	}
}