using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1113410014
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. 檢查資料是否完整
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("請輸入姓名");
                return;
            }

            if (!rbMale.Checked && !rbFemale.Checked)
            {
                MessageBox.Show("請選擇性別");
                return;
            }

            if (cmbNation.SelectedIndex == -1)
            {
                MessageBox.Show("請選擇國籍");
                return;
            }

            // 2. 開始串接字串
            string result = "";
            result += "姓名：" + txtName.Text + "\r\n";
            result += "性別：" + (rbMale.Checked ? "男" : "女") + "\r\n";
            result += "出生日期：" + dtpBirthday.Value.ToShortDateString() + "\r\n";
            result += "入職日期：" + dtpHireDate.Value.ToShortDateString() + "\r\n";
            result += "國籍：" + cmbNation.Text + "\r\n";
            result += "地址：" + txtAddr.Text + "\r\n";
            result += "電話：" + txtTel.Text + "\r\n";
            result += "郵件：" + txtEmail.Text + "\r\n";

            // 讀取興趣
            string hobby = "興趣：";
            foreach (var item in clbHobby.CheckedItems)
            {
                hobby += item.ToString() + " ";
            }
            result += hobby + "\r\n";

            result += "備註：" + txtNote.Text + "\r\n";

            // 3. 顯示在最後的大框框
            txtResult.Text = result;
        }

        private void txtNote_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtTel_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
        private void label8_Click(object sender, EventArgs e)
        {
            // 這裡留空即可
        }

        private void cmbNation_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 這裡留空即可
        }

        // 這是「新增興趣」按鈕的事件，請確保它獨立在外面
        private void btnAddHobby_Click(object sender, EventArgs e)
        {
            // 1. 檢查小框框裡面有沒有打字
            if (!string.IsNullOrWhiteSpace(txtNewHobby.Text))
            {
                // 2. 將文字新增到 CheckedListBox 中
                clbHobby.Items.Add(txtNewHobby.Text);

                // 3. 清空輸入框
                txtNewHobby.Clear();
            }
            else
            {
                MessageBox.Show("請輸入要新增的興趣名稱！");
            }
        }

        // 這是原本「確認送出」按鈕的事件
        private void button1_Click_1(object sender, EventArgs e)
        {
            // 這裡放你原本處理姓名、地址、電話等資訊的程式碼
            // 以及抓取 CheckedListBox 勾選項目的迴圈
        }

        private void clbHobby_SelectedIndexChanged(object sender, EventArgs e)
        {
            // 這裡留空即可
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    } // class Form1 的結尾
} // namespace 的結尾