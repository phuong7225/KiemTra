using Ktra.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

namespace Ktra
{
    public partial class Form1 : Form
    {
        private Model1 db = new Model1();
        private bool isEditing = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDanhSachSinhVien();
            LoadDanhSachLop();
            SetControlsState(false);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LoadDanhSachSinhVien(string keyword = null)
        {
            lvSinhvien.Items.Clear();
            IQueryable<Sinhvien> query = db.Sinhviens.Include(s => s.Lop);

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(s => s.HotenSV.ToLower().Contains(keyword.ToLower()));
            }

            var list = query.ToList();

            foreach (var sv in list)
            {
                var item = new ListViewItem(sv.MaSV);
                item.SubItems.Add(sv.HotenSV);
                item.SubItems.Add(sv.Ngaysinh.ToString("dd/MM/yyyy"));
                item.SubItems.Add(sv.Lop?.TenLop ?? "");
                item.Tag = sv;
                lvSinhvien.Items.Add(item);
            }

            for (int i = 0; i < lvSinhvien.Columns.Count; i++)
            {
                lvSinhvien.AutoResizeColumn(i, ColumnHeaderAutoResizeStyle.ColumnContent);
                if (lvSinhvien.Columns[i].Width < 80)
                    lvSinhvien.Columns[i].Width = 80;
            }
        }

        private void LoadDanhSachLop()
        {
            cboLop.DataSource = db.Lops.ToList();
            cboLop.DisplayMember = "TenLop";
            cboLop.ValueMember = "MaLop";
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvSinhvien.SelectedItems.Count > 0)
            {
                var selectedSV = lvSinhvien.SelectedItems[0].Tag as Sinhvien;
                if (selectedSV != null)
                {
                    txtMaSV.Text = selectedSV.MaSV;
                    txtHotenSV.Text = selectedSV.HotenSV;
                    dtNgaysinh.Value = selectedSV.Ngaysinh;
                    cboLop.SelectedValue = selectedSV.MaLop;

                    EnableEditButtons(true);
                }
            }
            else
            {
                EnableEditButtons(false);
            }
        }

        private void EnableEditButtons(bool enable)
        {
            btSua.Enabled = true;
            btXoa.Enabled = true;
            btThem.Enabled = true; 
            btLuu.Enabled = false;
            btKhong.Enabled = false;
            btThoat.Enabled = true;

            txtMaSV.ReadOnly = true;
            txtHotenSV.Enabled = false;
            dtNgaysinh.Enabled = false;
            cboLop.Enabled = false;
        }

        private void SetControlsState(bool editing)
        {
            btThem.Enabled = !editing;
            btXoa.Enabled = true;
            btSua.Enabled = true;
            btLuu.Enabled = editing;
            btKhong.Enabled = editing;
            btThoat.Enabled = true;

            txtMaSV.ReadOnly = !editing; 
            txtHotenSV.Enabled = editing;
            dtNgaysinh.Enabled = editing;
            cboLop.Enabled = editing;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            ClearFields();
            isEditing = true;
            SetControlsState(true);
            txtMaSV.Focus();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (lvSinhvien.SelectedItems.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn sinh viên cần sửa!", "Thông báo",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isEditing = true;
            SetControlsState(true);
            txtHotenSV.Focus();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (lvSinhvien.SelectedItems.Count == 0) return;

            var selectedSV = lvSinhvien.SelectedItems[0].Tag as Sinhvien;
            if (selectedSV != null)
            {
                if (MessageBox.Show($"Bạn có chắc muốn xóa sinh viên {selectedSV.HotenSV}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    db.Sinhviens.Remove(selectedSV);
                    db.SaveChanges();
                    LoadDanhSachSinhVien();
                    ClearFields();
                    SetControlsState(false);
                }
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                var sv = new Sinhvien
                {
                    MaSV = txtMaSV.Text.Trim(),
                    HotenSV = txtHotenSV.Text.Trim(),
                    Ngaysinh = dtNgaysinh.Value,
                    MaLop = cboLop.SelectedValue?.ToString()
                };

                // ✅ SỬA: Kiểm tra sự tồn tại của MaSV
                var existing = db.Sinhviens.Find(sv.MaSV);

                if (existing != null)
                {
                    // Đã tồn tại → Cập nhật
                    existing.HotenSV = sv.HotenSV;
                    existing.Ngaysinh = sv.Ngaysinh;
                    existing.MaLop = sv.MaLop;
                }
                else
                {
                    // Chưa tồn tại → Thêm mới
                    db.Sinhviens.Add(sv);
                }

                db.SaveChanges();
                MessageBox.Show("Lưu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDanhSachSinhVien();
                ClearFields();
                SetControlsState(false);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi lưu dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            ClearFields();
            SetControlsState(false);
            isEditing = false;
        }

        private void button1_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHotenSV.Text))
            {
                LoadDanhSachSinhVien();
                return;
            }

            var keyword = txtHotenSV.Text.ToLower();
            var filtered = db.Sinhviens
                            .Include(s => s.Lop)
                            .Where(s => s.HotenSV.ToLower().Contains(keyword))
                            .ToList();

            lvSinhvien.Items.Clear();
            foreach (var sv in filtered)
            {
                var item = new ListViewItem(sv.MaSV);
                item.SubItems.Add(sv.HotenSV);
                item.SubItems.Add(sv.Ngaysinh.ToString("dd/MM/yyyy"));
                item.SubItems.Add(sv.Lop?.TenLop ?? "");
                item.Tag = sv;
                lvSinhvien.Items.Add(item);
            }
        }

        private void ClearFields()
        {
            txtMaSV.Clear();
            txtHotenSV.Clear();
            dtNgaysinh.Value = DateTime.Now;
            if (cboLop.Items.Count > 0)
                cboLop.SelectedIndex = 0;
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtMaSV.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã sinh viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtMaSV.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtHotenSV.Text))
            {
                MessageBox.Show("Vui lòng nhập Họ tên sinh viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHotenSV.Focus();
                return false;
            }

            return true;
        }

        private void btTim_Click(object sender, EventArgs e)
        {
            string keyword = txtTimKiem.Text.Trim();
            LoadDanhSachSinhVien(keyword);
        }

        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
