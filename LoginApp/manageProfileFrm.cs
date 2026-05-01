using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LoginApp
{
    public partial class manageProfileFrm : Form
    {
        profiliFrm Frm;
        int Action, Id;
        string Type, Description;
        public manageProfileFrm( profiliFrm frm, int action, string type, string description, int id)
        {
            InitializeComponent();
            Frm = frm; 
            Action = action;
            Id = id;
            Type = type;
            Description = description;
        }
        private void onLoad()
        {
            switch ( Action )
            {
                case 1:
                    manageProfileBtn.Text = "Create Profile";
                    ManageProfileLbl.Text = "Create Profile";
                    manageProfileBtn.BackColor = Color.FromArgb(0, 192, 192);
                    break;
                case 2:
                    manageProfileBtn.Text = "Update Profile";
                    ManageProfileLbl.Text = "Update Profile";
                    manageProfileBtn.BackColor = Color.FromArgb(0, 192, 192);
                    txbType.Text = Type;
                    txbDesc.Text = Description;
                    break;
                case 3:
                    manageProfileBtn.Text = "Delete Profile";
                    ManageProfileLbl.Text = "Delete Profile";
                    manageProfileBtn.BackColor = Color.FromArgb(192, 0, 0);
                    txbType.Text = Type;
                    txbDesc.Text = Description;
                    txbType.Enabled = false;
                    txbDesc.Enabled = false;
                    break;
            }
        }
        private void onAction()
        {
            switch( Action )
            {
                case 1:
                    CreateProfile();
                    break;
                case 2:
                    UpdateProfile();
                    break;
                case 3:
                    DeleteProfile();
                    break;

            }
        }
        private void CreateProfile()
        {
            try
            {
                Models.Profile profile = new Models.Profile
                {
                    Type = txbType.Text,
                    Description = txbDesc.Text,
                    ID = DBoperations.GetProfileId()
                };
                string info;
                DBoperations.CreateProfile( profile, out info );
                if(!string.IsNullOrEmpty( info ) )
                {
                    MessageBox.Show(info, "Error while creating profile", MessageBoxButtons.OK, MessageBoxIcon.Warning );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(ex.Message +"\n"+ ex.StackTrace), "Error Creating Profile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                txbDesc.Clear();
                txbType.Clear();
                Frm.ReadData();
                this.Close();   
            }
        }
        private void DeleteProfile()
        {
            try
            {
                string info;
                DBoperations.DeleteProfile(Id, out info);
                if (!string.IsNullOrEmpty(info))
                {
                    MessageBox.Show(info, "Error while deleting profile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(ex.Message + "\n" + ex.StackTrace), "Error Deleting Profile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {               
                Frm.ReadData();
                this.Close();
            }
        }
        private void UpdateProfile()
        {
            try
            {
                Models.Profile profile = new Models.Profile
                {
                    Type = txbType.Text,
                    Description = txbDesc.Text,
                    ID = Id
                };
                string info;
                DBoperations.EditProfile(profile, out info);
                if (!string.IsNullOrEmpty(info))
                {
                    MessageBox.Show(info, "Error while updating profile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(string.Format(ex.Message + "\n" + ex.StackTrace), "Error Updating Profile", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                txbDesc.Clear();
                txbType.Clear();
                Frm.ReadData();
                this.Close();
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label2_Click(object sender, EventArgs e)
        {            
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
           onAction();

                   
        }

        private void manageProfileFrm_Load(object sender, EventArgs e)
        {
            onLoad();
        }
    }
}
