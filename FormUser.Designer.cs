namespace PracticaSerializacion
{
    partial class FormUser
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormUser));
            labelNameUser = new Label();
            textBoxName = new TextBox();
            textBoxSurname = new TextBox();
            labelSurnameUser = new Label();
            labelBirthdayUser = new Label();
            dateTimePickerBirthday = new DateTimePicker();
            groupBoxSkills = new GroupBox();
            buttonRemoveSkill = new Button();
            buttonAdd = new Button();
            labelNameSkills = new Label();
            listBoxSkills = new ListBox();
            textBoxNameSkills = new TextBox();
            comboBoxSex = new ComboBox();
            labelSexoUser = new Label();
            checkBoxStudentUser = new CheckBox();
            buttonNewUser = new Button();
            buttonRemoveUser = new Button();
            buttonAddUser = new Button();
            buttonLoad = new Button();
            listBoxUsers = new ListBox();
            buttonSaveUser = new Button();
            groupBoxLeft = new GroupBox();
            groupBoxRight = new GroupBox();
            groupBoxSkills.SuspendLayout();
            groupBoxLeft.SuspendLayout();
            groupBoxRight.SuspendLayout();
            SuspendLayout();
            // 
            // labelNameUser
            // 
            labelNameUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelNameUser.AutoSize = true;
            labelNameUser.Location = new Point(10, 44);
            labelNameUser.Name = "labelNameUser";
            labelNameUser.Size = new Size(52, 20);
            labelNameUser.TabIndex = 0;
            labelNameUser.Text = "Name:";
            // 
            // textBoxName
            // 
            textBoxName.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBoxName.Location = new Point(80, 37);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(302, 27);
            textBoxName.TabIndex = 1;
            // 
            // textBoxSurname
            // 
            textBoxSurname.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBoxSurname.Location = new Point(83, 73);
            textBoxSurname.Name = "textBoxSurname";
            textBoxSurname.Size = new Size(299, 27);
            textBoxSurname.TabIndex = 3;
            // 
            // labelSurnameUser
            // 
            labelSurnameUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelSurnameUser.AutoSize = true;
            labelSurnameUser.Location = new Point(4, 80);
            labelSurnameUser.Name = "labelSurnameUser";
            labelSurnameUser.Size = new Size(70, 20);
            labelSurnameUser.TabIndex = 2;
            labelSurnameUser.Text = "Surname:";
            // 
            // labelBirthdayUser
            // 
            labelBirthdayUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelBirthdayUser.AutoSize = true;
            labelBirthdayUser.Location = new Point(10, 111);
            labelBirthdayUser.Name = "labelBirthdayUser";
            labelBirthdayUser.Size = new Size(67, 20);
            labelBirthdayUser.TabIndex = 4;
            labelBirthdayUser.Text = "Birthday:";
            // 
            // dateTimePickerBirthday
            // 
            dateTimePickerBirthday.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dateTimePickerBirthday.Location = new Point(83, 111);
            dateTimePickerBirthday.MinDate = new DateTime(1900, 1, 1, 0, 0, 0, 0);
            dateTimePickerBirthday.Name = "dateTimePickerBirthday";
            dateTimePickerBirthday.Size = new Size(280, 27);
            dateTimePickerBirthday.TabIndex = 5;
            // 
            // groupBoxSkills
            // 
            groupBoxSkills.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            groupBoxSkills.Controls.Add(buttonRemoveSkill);
            groupBoxSkills.Controls.Add(buttonAdd);
            groupBoxSkills.Controls.Add(labelNameSkills);
            groupBoxSkills.Controls.Add(listBoxSkills);
            groupBoxSkills.Controls.Add(textBoxNameSkills);
            groupBoxSkills.Location = new Point(6, 178);
            groupBoxSkills.Name = "groupBoxSkills";
            groupBoxSkills.Size = new Size(489, 449);
            groupBoxSkills.TabIndex = 6;
            groupBoxSkills.TabStop = false;
            groupBoxSkills.Text = "Skills";
            // 
            // buttonRemoveSkill
            // 
            buttonRemoveSkill.Location = new Point(382, 76);
            buttonRemoveSkill.Name = "buttonRemoveSkill";
            buttonRemoveSkill.Size = new Size(95, 30);
            buttonRemoveSkill.TabIndex = 12;
            buttonRemoveSkill.Text = "Delete";
            buttonRemoveSkill.UseVisualStyleBackColor = true;
            buttonRemoveSkill.Click += buttonRemoveSkill_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            buttonAdd.Location = new Point(382, 40);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(95, 30);
            buttonAdd.TabIndex = 9;
            buttonAdd.Text = "Add";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // labelNameSkills
            // 
            labelNameSkills.AutoSize = true;
            labelNameSkills.Location = new Point(16, 40);
            labelNameSkills.Name = "labelNameSkills";
            labelNameSkills.Size = new Size(52, 20);
            labelNameSkills.TabIndex = 7;
            labelNameSkills.Text = "Name:";
            // 
            // listBoxSkills
            // 
            listBoxSkills.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            listBoxSkills.FormattingEnabled = true;
            listBoxSkills.Location = new Point(77, 70);
            listBoxSkills.Name = "listBoxSkills";
            listBoxSkills.Size = new Size(299, 364);
            listBoxSkills.TabIndex = 11;
            // 
            // textBoxNameSkills
            // 
            textBoxNameSkills.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            textBoxNameSkills.Location = new Point(74, 37);
            textBoxNameSkills.Name = "textBoxNameSkills";
            textBoxNameSkills.Size = new Size(299, 27);
            textBoxNameSkills.TabIndex = 8;
            // 
            // comboBoxSex
            // 
            comboBoxSex.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            comboBoxSex.FormattingEnabled = true;
            comboBoxSex.Items.AddRange(new object[] { "Male", "Female" });
            comboBoxSex.Location = new Point(83, 144);
            comboBoxSex.Name = "comboBoxSex";
            comboBoxSex.Size = new Size(103, 28);
            comboBoxSex.TabIndex = 9;
            // 
            // labelSexoUser
            // 
            labelSexoUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelSexoUser.AutoSize = true;
            labelSexoUser.Location = new Point(39, 144);
            labelSexoUser.Name = "labelSexoUser";
            labelSexoUser.Size = new Size(35, 20);
            labelSexoUser.TabIndex = 10;
            labelSexoUser.Text = "Sex:";
            // 
            // checkBoxStudentUser
            // 
            checkBoxStudentUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBoxStudentUser.AutoSize = true;
            checkBoxStudentUser.Location = new Point(372, 148);
            checkBoxStudentUser.Name = "checkBoxStudentUser";
            checkBoxStudentUser.Size = new Size(123, 24);
            checkBoxStudentUser.TabIndex = 11;
            checkBoxStudentUser.Text = "Is an Student?";
            checkBoxStudentUser.UseVisualStyleBackColor = true;
            // 
            // buttonNewUser
            // 
            buttonNewUser.Location = new Point(385, 632);
            buttonNewUser.Name = "buttonNewUser";
            buttonNewUser.Size = new Size(110, 30);
            buttonNewUser.TabIndex = 15;
            buttonNewUser.Text = "New User";
            buttonNewUser.UseVisualStyleBackColor = true;
            buttonNewUser.Click += buttonNewUser_Click;
            // 
            // buttonRemoveUser
            // 
            buttonRemoveUser.Location = new Point(272, 632);
            buttonRemoveUser.Name = "buttonRemoveUser";
            buttonRemoveUser.Size = new Size(110, 30);
            buttonRemoveUser.TabIndex = 13;
            buttonRemoveUser.Text = "Delete User";
            buttonRemoveUser.UseVisualStyleBackColor = true;
            buttonRemoveUser.Click += buttonRemoveUser_Click;
            // 
            // buttonAddUser
            // 
            buttonAddUser.Location = new Point(156, 633);
            buttonAddUser.Name = "buttonAddUser";
            buttonAddUser.Size = new Size(110, 30);
            buttonAddUser.TabIndex = 12;
            buttonAddUser.Text = "Add User";
            buttonAddUser.UseVisualStyleBackColor = true;
            buttonAddUser.Click += buttonAddUser_Click;
            // 
            // buttonLoad
            // 
            buttonLoad.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonLoad.Location = new Point(327, 630);
            buttonLoad.Name = "buttonLoad";
            buttonLoad.Size = new Size(95, 30);
            buttonLoad.TabIndex = 8;
            buttonLoad.Text = "Load";
            buttonLoad.UseVisualStyleBackColor = true;
            buttonLoad.Click += buttonLoad_Click;
            // 
            // listBoxUsers
            // 
            listBoxUsers.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            listBoxUsers.FormattingEnabled = true;
            listBoxUsers.Location = new Point(6, 17);
            listBoxUsers.Name = "listBoxUsers";
            listBoxUsers.Size = new Size(515, 604);
            listBoxUsers.TabIndex = 0;
            listBoxUsers.SelectedIndexChanged += listBoxUsers_SelectedIndexChanged;
            // 
            // buttonSaveUser
            // 
            buttonSaveUser.Location = new Point(427, 630);
            buttonSaveUser.Name = "buttonSaveUser";
            buttonSaveUser.Size = new Size(95, 30);
            buttonSaveUser.TabIndex = 14;
            buttonSaveUser.Text = "Save";
            buttonSaveUser.UseVisualStyleBackColor = true;
            buttonSaveUser.Click += buttonSaveUser_Click;
            // 
            // groupBoxLeft
            // 
            groupBoxLeft.Controls.Add(groupBoxSkills);
            groupBoxLeft.Controls.Add(buttonRemoveUser);
            groupBoxLeft.Controls.Add(buttonAddUser);
            groupBoxLeft.Controls.Add(buttonNewUser);
            groupBoxLeft.Controls.Add(checkBoxStudentUser);
            groupBoxLeft.Controls.Add(textBoxName);
            groupBoxLeft.Controls.Add(labelSexoUser);
            groupBoxLeft.Controls.Add(labelNameUser);
            groupBoxLeft.Controls.Add(labelBirthdayUser);
            groupBoxLeft.Controls.Add(labelSurnameUser);
            groupBoxLeft.Controls.Add(comboBoxSex);
            groupBoxLeft.Controls.Add(dateTimePickerBirthday);
            groupBoxLeft.Controls.Add(textBoxSurname);
            groupBoxLeft.Location = new Point(12, 12);
            groupBoxLeft.Name = "groupBoxLeft";
            groupBoxLeft.Size = new Size(506, 668);
            groupBoxLeft.TabIndex = 16;
            groupBoxLeft.TabStop = false;
            // 
            // groupBoxRight
            // 
            groupBoxRight.Controls.Add(listBoxUsers);
            groupBoxRight.Controls.Add(buttonSaveUser);
            groupBoxRight.Controls.Add(buttonLoad);
            groupBoxRight.Location = new Point(533, 12);
            groupBoxRight.Name = "groupBoxRight";
            groupBoxRight.Size = new Size(528, 665);
            groupBoxRight.TabIndex = 16;
            groupBoxRight.TabStop = false;
            // 
            // FormUser
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1066, 692);
            Controls.Add(groupBoxRight);
            Controls.Add(groupBoxLeft);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximumSize = new Size(1084, 739);
            MinimumSize = new Size(1084, 739);
            Name = "FormUser";
            Text = "User";
            groupBoxSkills.ResumeLayout(false);
            groupBoxSkills.PerformLayout();
            groupBoxLeft.ResumeLayout(false);
            groupBoxLeft.PerformLayout();
            groupBoxRight.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label labelNameUser;
        private TextBox textBoxName;
        private TextBox textBoxSurname;
        private Label labelSurnameUser;
        private Label labelBirthdayUser;
        private DateTimePicker dateTimePickerBirthday;
        private GroupBox groupBoxSkills;
        private TextBox textBoxNameSkills;
        private Label labelNameSkills;
        private ListBox listBoxSkills;
        private Button buttonAdd;
        private ComboBox comboBoxSex;
        private Label labelSexoUser;
        private CheckBox checkBoxStudentUser;
        private Button buttonAddUser;
        private Button buttonRemoveSkill;
        private Button buttonRemoveUser;
        private Button buttonNewUser;
        private Button buttonLoad;
        private ListBox listBoxUsers;
        private Button buttonSaveUser;
        private GroupBox groupBoxLeft;
        private GroupBox groupBoxRight;
    }
}
