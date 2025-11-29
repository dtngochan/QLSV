using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace DataFirst
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        QLSinhVienEntities db = new QLSinhVienEntities();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            dgSinhVien.ItemsSource = db.SinhViens.ToList();
        }

        private void Button_Them(object sender, RoutedEventArgs e)
        {
            SinhVien sv = new SinhVien
            {
                MaSinhVien = txtMSSV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim()
            };
            db.SinhViens.Add(sv);
            db.SaveChanges();
            MessageBox.Show("Đã thêm sinh viên");
            LoadData();

        }

        private void Button_Sua(object sender, RoutedEventArgs e)
        {
            SinhVien svchon = dgSinhVien.SelectedItem as SinhVien;
            if(svchon == null)
            {
                MessageBox.Show("Vui lòng chọn một sinh viên để sửa");
            }
            else
            {

            }
        }

        private void Button_TìmKiem(object sender, RoutedEventArgs e)
        {

        }

        private void Button_Xoa(object sender, RoutedEventArgs e)
        {
            SinhVien svchon = dgSinhVien.SelectedItem as SinhVien;
            if (svchon == null)
                MessageBox.Show("Vui lòng chọn một sinh viên để xóa.");
            else
            {
                SinhVien sv = db.SinhViens.Find(svchon.Id);
                db.SinhViens.Remove(sv);
                db.SaveChanges();
                MessageBox.Show("Đã xóa sinh viên");
                LoadData();
            }
        }
    }
}
