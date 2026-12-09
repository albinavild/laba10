using System;
using System.Drawing;
using System.Windows.Forms;

namespace laba10;

public partial class Form1 : Form
{
    // Массив студентов и количество добавленных записей.
    private STUDENT[] students = new STUDENT[0];
    private int count = 0;

    // Элементы управления.
    private readonly TextBox txtCount = new TextBox();
    private readonly TextBox txtSurname = new TextBox();
    private readonly TextBox txtGroup = new TextBox();
    private readonly TextBox txtGrades = new TextBox();
    private readonly TextBox txtOutput = new TextBox();
    private readonly Label lblStatus = new Label();

    public Form1()
    {
        InitializeComponent();
        CreateInterface();
    }

    // Простой интерфейс создаётся программно, чтобы не усложнять Designer.
    private void CreateInterface()
    {
        Font = new Font("Segoe UI", 10F);
        BackColor = Color.WhiteSmoke;

        // Заголовок.
        Label lblTitle = new Label();
        lblTitle.Text = "Лабораторная работа №10. Структура STUDENT (вариант 1)";
        lblTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        lblTitle.Location = new Point(20, 15);
        lblTitle.Size = new Size(760, 26);

        // Создание массива.
        Label lblCount = new Label();
        lblCount.Text = "Количество студентов n:";
        lblCount.Location = new Point(20, 60);
        lblCount.Size = new Size(210, 25);
        lblCount.TextAlign = ContentAlignment.MiddleLeft;

        txtCount.Location = new Point(240, 58);
        txtCount.Size = new Size(70, 27);

        Button btnCreate = new Button();
        btnCreate.Text = "Создать массив";
        btnCreate.Location = new Point(320, 55);
        btnCreate.Size = new Size(150, 34);
        btnCreate.Click += BtnCreate_Click;

        Label lblCreateHint = new Label();
        lblCreateHint.Text = "Размер затем не меняется.";
        lblCreateHint.Location = new Point(480, 60);
        lblCreateHint.Size = new Size(300, 25);
        lblCreateHint.TextAlign = ContentAlignment.MiddleLeft;
        lblCreateHint.ForeColor = Color.DimGray;

        // Добавление студента.
        GroupBox grpAdd = new GroupBox();
        grpAdd.Text = "Добавление студента";
        grpAdd.Location = new Point(20, 105);
        grpAdd.Size = new Size(760, 225);

        Label lblSurname = new Label();
        lblSurname.Text = "Фамилия и инициалы:";
        lblSurname.Location = new Point(15, 30);
        lblSurname.Size = new Size(200, 25);
        lblSurname.TextAlign = ContentAlignment.MiddleLeft;

        txtSurname.Location = new Point(205, 27);
        txtSurname.Size = new Size(245, 27);

        Label lblGroup = new Label();
        lblGroup.Text = "Номер группы:";
        lblGroup.Location = new Point(460, 30);
        lblGroup.Size = new Size(140, 25);
        lblGroup.TextAlign = ContentAlignment.MiddleLeft;

        txtGroup.Location = new Point(605, 27);
        txtGroup.Size = new Size(100, 27);

        Label lblGrades = new Label();
        lblGrades.Text = "Пять оценок:";
        lblGrades.Location = new Point(15, 75);
        lblGrades.Size = new Size(180, 25);
        lblGrades.TextAlign = ContentAlignment.MiddleLeft;

        txtGrades.Location = new Point(205, 72);
        txtGrades.Size = new Size(245, 27);
        txtGrades.PlaceholderText = "5 4 5 3 4";

        Label lblGradesHint = new Label();
        lblGradesHint.Text = "оценки через пробел";
        lblGradesHint.Location = new Point(460, 75);
        lblGradesHint.Size = new Size(200, 25);
        lblGradesHint.TextAlign = ContentAlignment.MiddleLeft;
        lblGradesHint.ForeColor = Color.DimGray;

        Button btnAdd = new Button();
        btnAdd.Text = "Добавить студента";
        btnAdd.Location = new Point(205, 115);
        btnAdd.Size = new Size(180, 34);
        btnAdd.Click += BtnAdd_Click;

        Label lblAddHint = new Label();
        lblAddHint.Text = "Записи автоматически упорядочиваются по возрастанию номера группы.";
        lblAddHint.Location = new Point(15, 165);
        lblAddHint.Size = new Size(720, 25);
        lblAddHint.TextAlign = ContentAlignment.MiddleLeft;
        lblAddHint.ForeColor = Color.DimGray;

        grpAdd.Controls.Add(lblSurname);
        grpAdd.Controls.Add(txtSurname);
        grpAdd.Controls.Add(lblGroup);
        grpAdd.Controls.Add(txtGroup);
        grpAdd.Controls.Add(lblGrades);
        grpAdd.Controls.Add(txtGrades);
        grpAdd.Controls.Add(lblGradesHint);
        grpAdd.Controls.Add(btnAdd);
        grpAdd.Controls.Add(lblAddHint);

        // Вывод результата.
        GroupBox grpResult = new GroupBox();
        grpResult.Text = "Результат";
        grpResult.Location = new Point(20, 345);
        grpResult.Size = new Size(760, 280);

        Button btnShow = new Button();
        btnShow.Text = "Показать результат";
        btnShow.Location = new Point(15, 25);
        btnShow.Size = new Size(180, 34);
        btnShow.Click += BtnShow_Click;

        Label lblResultHint = new Label();
        lblResultHint.Text = "Выводятся студенты со средним баллом строго больше 4.0.";
        lblResultHint.Location = new Point(210, 30);
        lblResultHint.Size = new Size(530, 25);
        lblResultHint.TextAlign = ContentAlignment.MiddleLeft;
        lblResultHint.ForeColor = Color.DimGray;

        txtOutput.Location = new Point(15, 70);
        txtOutput.Size = new Size(730, 195);
        txtOutput.Multiline = true;
        txtOutput.ReadOnly = true;
        txtOutput.ScrollBars = ScrollBars.Both;
        txtOutput.WordWrap = false;
        txtOutput.BackColor = Color.White;
        txtOutput.Font = new Font("Consolas", 10F);

        grpResult.Controls.Add(btnShow);
        grpResult.Controls.Add(lblResultHint);
        grpResult.Controls.Add(txtOutput);

        // Строка состояния и сообщений об ошибках.
        lblStatus.Location = new Point(20, 635);
        lblStatus.Size = new Size(760, 30);
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStatus.ForeColor = Color.Black;
        lblStatus.Text = "Введите количество студентов и нажмите «Создать массив».";

        Controls.Add(lblTitle);
        Controls.Add(lblCount);
        Controls.Add(txtCount);
        Controls.Add(btnCreate);
        Controls.Add(lblCreateHint);
        Controls.Add(grpAdd);
        Controls.Add(grpResult);
        Controls.Add(lblStatus);
    }

    // Создание массива заданного размера.
    private void BtnCreate_Click(object? sender, EventArgs e)
    {
        if (count > 0)
        {
            SetStatus("Нельзя изменить размер массива: студенты уже добавлены.", true);
            return;
        }

        if (!int.TryParse(txtCount.Text.Trim(), out int n) || n <= 0)
        {
            SetStatus("Введите целое положительное число студентов n.", true);
            return;
        }

        students = new STUDENT[n];
        count = 0;
        txtOutput.Clear();
        SetStatus("Массив на " + n + " студентов создан. Теперь добавьте записи.", false);
    }

    // Добавление студента с сохранением порядка по номеру группы.
    private void BtnAdd_Click(object? sender, EventArgs e)
    {
        if (students.Length == 0)
        {
            SetStatus("Сначала создайте массив кнопкой «Создать массив».", true);
            return;
        }

        if (count >= students.Length)
        {
            SetStatus("Массив заполнен. Изменить его размер после добавления студентов нельзя.", true);
            return;
        }

        string surname = txtSurname.Text.Trim();
        if (surname.Length == 0)
        {
            SetStatus("Введите фамилию и инициалы.", true);
            txtSurname.Focus();
            return;
        }

        if (!int.TryParse(txtGroup.Text.Trim(), out int groupNumber))
        {
            SetStatus("Номер группы должен быть целым числом.", true);
            txtGroup.Focus();
            return;
        }

        char[] separators = new char[] { ' ' };
        string[] parts = txtGrades.Text.Split(separators, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 5)
        {
            SetStatus("Введите ровно пять оценок через пробел, например: 5 4 5 3 4.", true);
            txtGrades.Focus();
            return;
        }

        int[] grades = new int[5];
        for (int i = 0; i < 5; i++)
        {
            if (!int.TryParse(parts[i], out grades[i]))
            {
                SetStatus("Оценки должны быть целыми числами, введёнными через пробел.", true);
                txtGrades.Focus();
                return;
            }
        }

        // Новая запись структуры.
        STUDENT student;
        student.SurnameInitials = surname;
        student.GroupNumber = groupNumber;
        student.Grades = grades;

        // Вставка со сдвигом вправо, чтобы группы шли по возрастанию.
        int position = count;
        while (position > 0 && students[position - 1].GroupNumber > student.GroupNumber)
        {
            students[position] = students[position - 1];
            position--;
        }
        students[position] = student;
        count++;

        txtSurname.Clear();
        txtGroup.Clear();
        txtGrades.Clear();
        txtSurname.Focus();

        string message = "Студент добавлен. Всего записей: " + count + " из " + students.Length + ".";
        if (count == students.Length)
        {
            message += " Массив заполнен.";
        }
        SetStatus(message, false);
    }

    // Вывод студентов со средним баллом больше 4.0.
    private void BtnShow_Click(object? sender, EventArgs e)
    {
        txtOutput.Clear();

        if (students.Length == 0)
        {
            SetStatus("Сначала создайте массив и добавьте студентов.", true);
            return;
        }

        int found = 0;
        for (int i = 0; i < count; i++)
        {
            int sum = 0;
            for (int j = 0; j < 5; j++)
            {
                sum += students[i].Grades[j];
            }

            double average = sum / 5.0;

            if (average > 4.0)
            {
                txtOutput.AppendText(students[i].SurnameInitials +
                    " — группа " + students[i].GroupNumber + Environment.NewLine);
                found++;
            }
        }

        if (found == 0)
        {
            txtOutput.Text = "Студентов со средним баллом больше 4.0 нет";
            SetStatus("Подходящих студентов нет.", false);
        }
        else
        {
            SetStatus("Найдено студентов: " + found + ".", false);
        }
    }

    // Вывод сообщения в строку состояния.
    private void SetStatus(string message, bool isError)
    {
        lblStatus.Text = message;
        lblStatus.ForeColor = isError ? Color.Firebrick : Color.DarkGreen;
    }
}
