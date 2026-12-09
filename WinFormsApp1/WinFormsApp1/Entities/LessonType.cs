using System;
using System.Collections.Generic;

namespace DrivingSchool.Entities
{
	public class LessonType
	{
		public int Id { get; private set; }
		public string Name { get; private set; } = null!;
		public bool IsTheory { get; private set; }

		public ICollection<Lesson> Lessons { get; private set; } = new List<Lesson>();

		protected LessonType() { }

		public static LessonType Create(string name, bool isTheory)
		{
			if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));
			return new LessonType { Name = name, IsTheory = isTheory };
		}

		public void Update(string name, bool isTheory)
		{
			if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));
			Name = name;
			IsTheory = isTheory;
		}
	}
}