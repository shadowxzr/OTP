using DrivingSchool.Entities.Enums;
using DrivingSchool.Entities.Enums.Entities.Enums;
using System;
using System.Collections.Generic;

namespace DrivingSchool.Entities
{
	public class Exam
	{
		public int Id { get; private set; }
		public int StudentId { get; private set; }
		public DateTime Date { get; private set; }
		public ExamType ExamType { get; private set; }
		public int Grade { get; private set; }

		public Student Student { get; private set; } = null!;

		protected Exam() { }

		public static Exam Create(int studentId, DateTime date, ExamType examType, int grade)
		{
			return new Exam { StudentId = studentId, Date = date, ExamType = examType, Grade = grade };
		}
	}
}