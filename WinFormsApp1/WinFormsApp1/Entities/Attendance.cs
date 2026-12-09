using System.Collections.Generic;

namespace DrivingSchool.Entities
{
	public class Attendance
	{
		public int Id { get; private set; }
		public int StudentId { get; private set; }
		public int LessonId { get; private set; }
		public bool IsPresent { get; private set; }

		public Student Student { get; private set; } = null!;
		public Lesson Lesson { get; private set; } = null!;

		protected Attendance() { }

		public static Attendance Create(int studentId, int lessonId, bool isPresent)
		{
			return new Attendance { StudentId = studentId, LessonId = lessonId, IsPresent = isPresent };
		}
	}
}