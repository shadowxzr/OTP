using System;
using System.Collections.Generic;

namespace DrivingSchool.Entities
{
	public class Lesson
	{
		public int Id { get; private set; }
		public DateTime Date { get; private set; }
		public int LessonTypeId { get; private set; }
		public int InstructorId { get; private set; }
		public int GroupId { get; private set; }

		public LessonType LessonType { get; private set; } = null!;
		public Instructor Instructor { get; private set; } = null!;
		public StudyGroup Group { get; private set; } = null!;
		public ICollection<Attendance> Attendances { get; private set; } = new List<Attendance>();

		protected Lesson() { }

		public static Lesson Create(DateTime date, int lessonTypeId, int instructorId, int groupId)
		{
			return new Lesson { Date = date, LessonTypeId = lessonTypeId, InstructorId = instructorId, GroupId = groupId };
		}
	}
}