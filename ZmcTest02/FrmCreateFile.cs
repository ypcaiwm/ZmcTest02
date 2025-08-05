using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ZmcTest02.Models;
using ZmcTest02.Tools;

namespace ZmcTest02
{
    public partial class FrmCreateFile : Form
    {
        public FrmCreateFile()
        {
            InitializeComponent();
            GlobalObjects.frmCreateFile = this;
        }

        private void btnCreateFile_Click(object sender, EventArgs e)
        {
            //判断txt和表格名称是否重名
            string newFileName = txtFileName.Text.Trim();

            foreach (DataGridViewRow row in GlobalObjects.frmFiles.dgvFileList.Rows)
            {
                if (row.IsNewRow) continue;

                string existingFileName = row.Cells[0].Value?.ToString();
                if (string.Equals(existingFileName, newFileName, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("文件名重复！");
                    return;
                }
            }

            if (GlobalObjects.frmCreateFile.rdoMark0.Checked)
            {
                GlobalObjects.fileParam.MarkType = MarkPointType.None;
            }
            else if (GlobalObjects.frmCreateFile.rdoMark1.Checked)
            {
                GlobalObjects.fileParam.MarkType = MarkPointType.SingleOne;
            }
            else
            {
                GlobalObjects.fileParam.MarkType = MarkPointType.DoubleMulti;
            };


            DialogResult = DialogResult.OK;
        }
    }
}
