using System;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;
using NovaCenter.BUS;
using NovaCenter.DTO;

namespace NovaCenter.Tests
{
    internal sealed partial class Verification
    {
        private void CheckDangStudentCases(int existingStudent)
        {
            int count = studentService.Students().Rows.Count;
            Click("btnNewStudent");
            Click("btnSaveStudent");
            var errors = (ErrorProvider)typeof(NovaCenter.GUI.MainForm)
                .GetField("errors",BindingFlags.Instance|BindingFlags.NonPublic).GetValue(form);
            Check(errors.GetError(Find<TextBox>("txtStudentCode")).Length > 0
                && errors.GetError(Find<TextBox>("txtStudentName")).Length > 0
                && errors.GetError(Find<TextBox>("txtPhone")).Length > 0
                && studentService.Students().Rows.Count == count,
                "Dang: blank student fields show ErrorProvider and do not insert a row.");

            Set("txtStudentCode","HV001");
            Set("txtStudentName","Học viên trùng mã");
            Set("txtPhone","0901234567");
            Click("btnSaveStudent");
            Check(Find<Label>("lblMessage").Text.Contains("đã tồn tại")
                && studentService.Students().Rows.Count == count,
                "Dang: duplicate student code is rejected through the Save button.");

            Set("txtStudentCode","HV-DANG");
            Set("txtPhone","abc");
            Click("btnSaveStudent");
            Check(Find<Label>("lblMessage").Text.Contains("Điện thoại")
                && studentService.Students().Rows.Count == count,
                "Dang: invalid phone is rejected through the Save button.");
            Set("txtPhone","0901234567");
            Set("txtEmail","email-sai");
            Click("btnSaveStudent");
            Check(Find<Label>("lblMessage").Text.Contains("email")
                && studentService.Students().Rows.Count == count,
                "Dang: invalid email is rejected through the Save button.");

            var invalidBirth = new Student
            {
                Code="HV-DANG",Name="Học viên kiểm tra",BirthDate=DateTime.Today,
                Gender="Nam",Phone="0901234567",Email="",Address="",Active=true
            };
            Reject<ArgumentException>(() => studentService.SaveStudent(invalidBirth),
                "Dang: BUS rejects today's birth date.");
            invalidBirth.BirthDate = new DateTime(1899,12,31);
            Reject<ArgumentException>(() => studentService.SaveStudent(invalidBirth),
                "Dang: BUS rejects birth dates before 1900.");
            Check(Find<DateTimePicker>("dtBirth").MaxDate.Date == DateTime.Today.AddDays(-1),
                "Dang: date picker prevents selecting today or a future birth date.");

            Select("gridStudents","Id",existingStudent);
            Click("btnNewStudent");
            Set("txtStudentCode"," hv-dang ");
            Set("txtStudentName","  Nguyễn Minh Anh  ");
            Set("txtPhone","0901234567");
            Set("txtEmail","");
            Find<DateTimePicker>("dtBirth").Value = new DateTime(2004,5,15);
            Click("btnSaveStudent");
            DataRow saved = studentService.Students("HV-DANG").Rows.Cast<DataRow>().Single();
            int id = (int)saved["Id"];
            Check(studentService.Students().Rows.Count == count+1 && id != existingStudent
                && studentService.Students("HV005").Rows.Count == 1,
                "Dang: New resets the selected ID and inserts rather than overwriting the old student.");
            Check((string)saved["MaHV"] == "HV-DANG" && (string)saved["HoTen"] == "Nguyễn Minh Anh"
                && (string)saved["Email"] == "",
                "Dang: student code and name are normalized; empty optional email is accepted.");

            Set("txtSearch","HV-DANG");
            Click("btnSearch");
            Check(Find<DataGridView>("gridStudents").Rows.Count == 1,
                "Dang: search by student code returns the expected student.");
            Set("txtSearch","0901234567");
            Click("btnSearch");
            Check(Find<DataGridView>("gridStudents").Rows.Count == 1,
                "Dang: search by phone returns the expected student.");
            Set("txtSearch","KHONG-TON-TAI");
            Click("btnSearch");
            Check(Find<DataGridView>("gridStudents").Rows.Count == 0,
                "Dang: unmatched search returns an empty grid without error.");
            Set("txtSearch","");
            Click("btnSearch");
            studentService.DeleteStudent(id);
            Check(studentService.Students().Rows.Count == count,
                "Dang: temporary personal-test data can be deleted without affecting other students.");
            Click("btnReload");
        }

        private void CheckDangPasswordCases()
        {
            Tab("tabPassword");
            Set("txtOldPassword","mat-khau-sai");
            Set("txtNewPassword","NewAdmin@123");
            Set("txtConfirmPassword","NewAdmin@123");
            Click("btnChangePassword");
            Check(Find<Label>("lblMessage").Text.Contains("hiện tại không đúng"),
                "Dang: wrong current password is rejected.");
            Set("txtOldPassword","Admin@123");
            Set("txtNewPassword","123");
            Set("txtConfirmPassword","123");
            Click("btnChangePassword");
            Check(Find<Label>("lblMessage").Text.Contains("8 đến 100"),
                "Dang: a short new password is rejected.");
        }
    }
}
