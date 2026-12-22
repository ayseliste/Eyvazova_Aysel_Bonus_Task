using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Newtonsoft.Json;

namespace TelebeSiyahisi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private readonly List<string> _emails = new List<string>();

        private Student Validate(StudentDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Email))
            {
                throw new ArgumentException("E-poçt boşdur");
            }

            int age;
            if (!int.TryParse(dto.Age, out age))
            {
                throw new InvalidAgeException("Yaş ədəd deyil: " + dto.Age);
            }

            if (age < 16 || age > 60)
            {
                throw new InvalidAgeException("Yaş 16–60 aralığında olmalıdır: " + age);
            }

            string email = dto.Email.Trim();
            if (_emails.Contains(email))
            {
                throw new DuplicateEmailException(email);
            }

            _emails.Add(email);

            return new Student
            {
                Name = dto.Name,
                Age = age,
                Email = email
            };
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Yüklənir...";
            lstErrors.Items.Clear();
            _emails.Clear();
            dgvStudents.DataSource = null;

            var students = new List<Student>();

            try
            {
                string filePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "students.json");

                string json;
                using (var reader = new StreamReader(filePath))
                {
                    json = reader.ReadToEnd();
                }

                var items = JsonConvert.DeserializeObject<List<StudentDto>>(json);
                if (items == null)
                {
                    throw new JsonSerializationException("Tələbə siyahısı oxunmadı.");
                }

                for (int i = 0; i < items.Count; i++)
                {
                    try
                    {
                        students.Add(Validate(items[i]));
                    }
                    catch (Exception ex) when (
                        ex is InvalidAgeException ||
                        ex is DuplicateEmailException ||
                        ex is ArgumentException)
                    {
                        lstErrors.Items.Add("Element " + (i + 1) + ": " + ex.Message);
                    }
                }

                dgvStudents.DataSource = students;
                lblStatus.Text = "Hazırdır: " + students.Count + " düzgün, "
                    + lstErrors.Items.Count + " xətalı element";
            }
            catch (FileNotFoundException)
            {
                lblStatus.Text = "Xəta";
                MessageBox.Show("students.json faylı tapılmadı.", "Xəta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (JsonException ex)
            {
                lblStatus.Text = "Xəta";
                MessageBox.Show("JSON faylı düzgün deyil: " + ex.Message, "Xəta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                lblStatus.Text += " (əməliyyat bitdi)";
            }
        }
    }
}
