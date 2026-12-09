using DrivingSchool.Entities;
using DrivingSchool.Entities.Enums;
using DrivingSchool.Entities.Enums.Entities.Enums;
using DrivingSchool.Repositories.Interfaces;
using System;
using System.Linq;
using System.Windows.Forms;

namespace DrivingSchool.Forms
{
	public partial class CategoryEditForm : Form
	{
		private readonly ICategoryRepository _repository;
		private readonly int _id;

		public CategoryEditForm(ICategoryRepository repository, int id)
		{
			InitializeComponent();
			_repository = repository ?? throw new ArgumentNullException(nameof(repository));
			_id = id;
		}

		private void CategoryEditForm_Load(object sender, EventArgs e)
		{
			// Заполняем ComboBox типами категорий (без None)
			var categoryTypes = Enum.GetValues(typeof(CategoryType))
				.Cast<CategoryType>()
				.Where(t => t != CategoryType.None)
				.ToList();

			comboBoxCategoryType.DataSource = categoryTypes;

			if (_id > 0)
			{
				var category = _repository.ReadById(_id);
				if (category != null)
				{
					comboBoxCategoryType.SelectedItem = category.Type;
					Text = "Редактирование категории";
				}
			}
			else
			{
				Text = "Добавление категории";
				if (categoryTypes.Count > 0)
					comboBoxCategoryType.SelectedIndex = 0;
			}
		}

		private void buttonSave_Click(object sender, EventArgs e)
		{
			if (comboBoxCategoryType.SelectedItem == null)
			{
				MessageBox.Show("Выберите тип категории!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			var type = (CategoryType)comboBoxCategoryType.SelectedItem;

			if (_id == 0)
			{
				var entity = Category.Create(type);
				_repository.Create(entity);
			}
			else
			{
				var entity = _repository.ReadById(_id);
				if (entity != null)
				{
					entity.Update(type);
					_repository.Update(entity);
				}
			}

			DialogResult = DialogResult.OK;
			Close();
		}
	}
}