using DrivingSchool.Entities;
using DrivingSchool.Entities.Enums.Entities.Enums;

public class Category
{
	public int Id { get; private set; }
	public CategoryType Type { get; private set; }

	public ICollection<StudyGroup> StudyGroups { get; private set; } = new List<StudyGroup>();

	protected Category() { }

	public static Category Create(CategoryType type)
	{
		return new Category { Type = type };
	}

	public void Update(CategoryType type)
	{
		Type = type;
	}
}