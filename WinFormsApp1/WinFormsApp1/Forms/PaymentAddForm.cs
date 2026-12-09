using System;
using System.Windows.Forms;
using DrivingSchool.Entities;
using DrivingSchool.Repositories.Interfaces;

namespace DrivingSchool.Forms
{
	public partial class PaymentAddForm : Form
	{
		private readonly IPaymentRepository _repository;
		private readonly IStudentRepository _studentRepository;

		public PaymentAddForm(IPaymentRepository repository, IStudentRepository studentRepository)
		{
			InitializeComponent();
			_repository = repository ?? throw new ArgumentNullException(nameof(repository));
			_studentRepository = studentRepository ?? throw new ArgumentNullException(nameof(studentRepository));
		}

		private void PaymentAddForm_Load(object sender, EventArgs e)
		{
			// Загружаем студентов в ComboBox
			comboBoxStudent.DataSource = _studentRepository.ReadAll();
			comboBoxStudent.DisplayMember = "LastName";
			comboBoxStudent.ValueMember = "Id";
		}

		private void buttonSave_Click(object sender, EventArgs e)
		{
			if (comboBoxStudent.SelectedValue == null || numericUpDownAmount.Value <= 0)
			{
				MessageBox.Show("Выберите студента и укажите сумму больше нуля!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			int studentId = (int)comboBoxStudent.SelectedValue;
			decimal amount = numericUpDownAmount.Value;
			DateTime date = dateTimePickerDate.Value;

			var entity = Payment.Create(studentId, amount, date);
			_repository.Create(entity);

			DialogResult = DialogResult.OK;
			Close();
		}
	}
}