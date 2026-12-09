using System;
using System.Windows.Forms;
using DrivingSchool.Entities;
using DrivingSchool.Repositories.Interfaces;

namespace DrivingSchool.Forms
{
	public partial class StudyGroupEditForm : Form
	{
		private readonly IStudyGroupRepository _repository;
		private readonly ICategoryRepository _categoryRepository;
		private readonly int _id;

		public StudyGroupEditForm(IStudyGroupRepository repository, ICategoryRepository categoryRepository, int id)
		{
			InitializeComponent();
			_repository = repository ?? throw new ArgumentNullException(nameof(repository));
			_categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository));
			_id = id;
		}

		private void StudyGroupEditForm_Load(object sender, EventArgs e)
		{
			comboBoxCategory.DataSource = _categoryRepository.ReadAll();
			comboBoxCategory.DisplayMember = "Name";
			comboBoxCategory.ValueMember = "Id";

			if (_id > 0)
			{
				var group = _repository.ReadById(_id);
				if (group != null)
				{
					textBoxName.Text = group.Name;
					comboBoxCategory.SelectedValue = group.CategoryId;
					Text = "Редактирование группы";
				}
			}
			else Text = "Добавление группы";
		}

		private void buttonSave_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(textBoxName.Text) || comboBoxCategory.SelectedValue == null)
			{
				MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			int categoryId = (int)comboBoxCategory.SelectedValue;

			if (_id == 0)
			{
				var entity = StudyGroup.Create(textBoxName.Text.Trim(), categoryId);
				_repository.Create(entity);
			}
			else
			{
				var entity = _repository.ReadById(_id);
				if (entity != null)
				{
					entity.Update(textBoxName.Text.Trim(), categoryId);
					_repository.Update(entity);
				}
			}

			DialogResult = DialogResult.OK;
			Close();
		}
	}
}