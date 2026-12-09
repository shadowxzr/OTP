using System;
using System.Collections.Generic;

namespace DrivingSchool.Entities
{
	public class StudyGroup
	{
		public int Id { get; private set; }
		public string Name { get; private set; } = null!;
		public int CategoryId { get; private set; }

		public Category Category { get; private set; } = null!;
		public ICollection<Student> Students { get; private set; } = new List<Student>();
		public ICollection<Lesson> Lessons { get; private set; } = new List<Lesson>();

		protected StudyGroup() { }

		public static StudyGroup Create(string name, int categoryId)
		{
			if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));
			return new StudyGroup { Name = name, CategoryId = categoryId };
		}

		public void Update(string name, int categoryId)
		{
			if (string.IsNullOrWhiteSpace(name)) throw new ArgumentNullException(nameof(name));
			Name = name;
			CategoryId = categoryId;
		}
	}
}