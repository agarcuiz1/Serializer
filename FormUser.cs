using Microsoft.VisualBasic.ApplicationServices;
using System.Text.Json;
using System.Windows.Forms;

namespace PracticaSerializacion
{
    public partial class FormUser : Form
    {

        public List<User> users = new List<User>();

        public FormUser()
        {
            InitializeComponent();
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Archivo JSON (*.json)|*.json";
            saveDialog.Title = "Guardar como";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                User currentUser = new User
                {
                    Name = textBoxName.Text,
                    Surname = textBoxSurname.Text,
                    Birthday = dateTimePickerBirthday.Text,
                    Sex = comboBoxSex.Text,
                    IsStudent = checkBoxStudentUser.Checked,
                    Skills = listBoxSkills.Items.OfType<string>().ToList()
                };

                string currentUserSerialized = JsonSerializer.Serialize<User>(currentUser, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(saveDialog.FileName, currentUserSerialized);
            }
        }


        private void buttonAdd_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(textBoxNameSkills.Text)) //mientras textBoxNameSkills no sea nulo o esté vacio
            {
                listBoxSkills.Items.Add(textBoxNameSkills.Text); //se meterá a listBoxSkills el texto de textBoxNameSkills

                textBoxNameSkills.Clear(); //fulminamos lo que contenga textBoxNameSkills

                textBoxNameSkills.Focus(); //hacemos focus en textBoxNameSkills
            }
        }

        private void buttonAddUser_Click(object sender, EventArgs e)
        {

            if (listBoxUsers.SelectedIndex == -1)
            {
                User currentUser = new User
                {
                    Name = textBoxName.Text,
                    Surname = textBoxSurname.Text,
                    Birthday = dateTimePickerBirthday.Text,
                    Sex = comboBoxSex.Text,
                    IsStudent = checkBoxStudentUser.Checked,
                    Skills = listBoxSkills.Items.OfType<string>().ToList()
                };

                users.Add(currentUser);
                listBoxUsers.Items.Add(currentUser.Name);
                ClearUserForm();
            }

            else
            {
                User currentUser = users[listBoxUsers.SelectedIndex];

                currentUser.Name = textBoxName.Text;
                currentUser.Surname = textBoxSurname.Text;
                currentUser.Birthday = dateTimePickerBirthday.Text;
                currentUser.Sex = comboBoxSex.Text;
                currentUser.IsStudent = checkBoxStudentUser.Checked;
                currentUser.Skills = listBoxSkills.Items.OfType<string>().ToList();
            }
           
        }

        private void buttonSaveUser_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Archivo JSON (*.json)|*.json";
            saveDialog.Title = "Guardar como";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                string currentUserSerialized = JsonSerializer.Serialize(users, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(saveDialog.FileName, currentUserSerialized);
            }
        }

        private void buttonRemoveSkill_Click(object sender, EventArgs e)
        {
            // Verificar que haya un elemento pinchado
            if (listBoxSkills.SelectedIndex != -1)
            {
                // Eliminar el elemento pinchado
                listBoxSkills.Items.RemoveAt(listBoxSkills.SelectedIndex);
            }

        }

        private void buttonLoad_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Archivos JSON (*.json)|*.json|Todos los archivos (*.*)|*.*";

            DialogResult result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                string fileContent = File.ReadAllText(openFileDialog.FileName);
                users = JsonSerializer.Deserialize<List<User>>(fileContent);
                listBoxUsers.Items.Clear();
                foreach (User user in users)
                {
                    listBoxUsers.Items.Add(user.Name);
                }
            }
        }

        private void listBoxUsers_SelectedIndexChanged(object sender, EventArgs e)
        {
            //si no hay nada seleccionado
            if (listBoxUsers.SelectedIndex == -1)
            {
                buttonAddUser.Text = "Save User";
                
            }
            //Si hay alguno seleccionado
            else
            {
                //obtenemos el índice correspondiente al item
                User currentUser = users[listBoxUsers.SelectedIndex];

                //Cargamos los datos del user en el formulario
                textBoxName.Text = currentUser.Name;
                textBoxSurname.Text = currentUser.Surname;
                dateTimePickerBirthday.Text = currentUser.Birthday;
                comboBoxSex.Text = currentUser.Sex;
                checkBoxStudentUser.Checked = currentUser.IsStudent;
                listBoxSkills.Items.Clear();
                listBoxSkills.Items.AddRange(currentUser.Skills.ToArray());

                buttonAddUser.Text = "Update User";
            }

            
        }

        private void buttonNewUser_Click(object sender, EventArgs e)
        {
            ClearUserForm();
        }

        private void buttonRemoveUser_Click(object sender, EventArgs e)
        {
            if (listBoxUsers.SelectedItem != null) 
            {
                
                users.RemoveAt(listBoxUsers.SelectedIndex);
                listBoxUsers.Items.Remove(listBoxUsers.SelectedItem);

                ClearUserForm();
            }

        }

        void ClearUserForm()
        {
            textBoxName.Text = string.Empty;
            textBoxSurname.Text = string.Empty;
            dateTimePickerBirthday.Text = string.Empty;
            comboBoxSex.Text = string.Empty;
            checkBoxStudentUser.Checked = false;
            listBoxSkills.Items.Clear();

            listBoxUsers.SelectedIndex = -1;
            buttonSaveUser.Enabled = true;
        }
    }
}
