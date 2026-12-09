using System.Collections.Generic;
using DrivingSchool.Entities;

namespace DrivingSchool.Repositories.Interfaces
{
	public interface IStudentRepository
	{
		void Create(Student entity);
		IEnumerable<Student> ReadAll();
		Student ReadById(int id);
	}
}