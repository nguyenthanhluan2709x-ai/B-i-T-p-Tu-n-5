using System.Linq;
using Microsoft.EntityFrameworkCore;
namespace QuanLySinhVienCRUD
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.Load += async (sender, e) => await TaiDanhSach();
        }
        private async Task TaiDanhSach()
        {
            using var context = new AppDbContext();
            var danhSach = await context.Students.ToListAsync();

            dgvSinhVien.DataSource = danhSach;
            lblTrangThai.Text = $"Đã tải {danhSach.Count} sinh viên.";
        }

        private async void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên!");
                return;
            }

            if (!double.TryParse(txtDiem.Text, out double diem))
            {
                MessageBox.Show("Điểm không hợp lệ!");
                return;
            }

            using (var context = new AppDbContext())
            {
                context.Students.Add(new Student
                {
                    FullName = txtHoTen.Text.Trim(),
                    Diem = diem
                });

                await context.SaveChangesAsync();
            }

            txtHoTen.Clear();
            txtDiem.Clear();
            await TaiDanhSach();
        }

        private async void btnSua_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not Student svChon)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtHoTen.Text) ||
                !double.TryParse(txtDiem.Text, out double diem))
            {
                MessageBox.Show("Vui lòng nhập họ tên và điểm hợp lệ!");
                return;
            }

            using var context = new AppDbContext();
            var sv = await context.Students.FindAsync(svChon.Id);

            if (sv != null)
            {
                sv.FullName = txtHoTen.Text.Trim();
                sv.Diem = diem;
                await context.SaveChangesAsync();
            }

            lblTrangThai.Text = "Đã cập nhật sinh viên.";
            await TaiDanhSach();
        }

        private async void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvSinhVien.CurrentRow?.DataBoundItem is not Student svChon)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần xóa!");
                return;
            }

            var ketQua = MessageBox.Show(
                $"Bạn có chắc muốn xóa {svChon.FullName} không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (ketQua != DialogResult.Yes) return;

            using var context = new AppDbContext();
            var sv = await context.Students.FindAsync(svChon.Id);

            if (sv != null)
            {
                context.Students.Remove(sv);
                await context.SaveChangesAsync();
            }

            lblTrangThai.Text = "Đã xóa sinh viên.";
            await TaiDanhSach();
        }

        private async void btnTaiLai_Click(object sender, EventArgs e)
        {
            txtHoTen.Clear();
            txtDiem.Clear();
            await TaiDanhSach();
        }

        private  async void btnLocSinhVien_Click(object sender, EventArgs e)
        {
            using var context = new AppDbContext();

            var danhSach = await context.Students
                .Where(sv => sv.Diem >= 5)
                .OrderByDescending(sv => sv.Diem)
                .ToListAsync();

            dgvSinhVien.DataSource = null;
            dgvSinhVien.DataSource = danhSach;
            lblTrangThai.Text = $"Có {danhSach.Count} sinh viên đạt.";
        }
    }
}
