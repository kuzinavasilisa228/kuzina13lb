using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using ivanovlr13.ModelClasses;
using ivanovlr13.HelperClasses;
using System.Windows.Forms;


namespace ivanovlr13
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private ModelEF model;
        private List<Users> users;
        private List<Auto> autos;
        public MainWindow()
        {
            InitializeComponent();
            model = new ModelEF();
            users = new List<Users>();
            autos = new List<Auto>();
        }
        private void ComboLoadData()
        {
            comboBoxUsers.Items.Clear();
            users = model.Users.ToList();
            foreach (var item in users)
                comboBoxUsers.Items.Add($"{item.FullName} {item.PSeria} {item.PNumber}");
            comboBoxUsers.SelectedIndex = 0;
            autos = users[comboBoxUsers.SelectedIndex].Auto.ToList();
            comboBoxAutos.Items.Clear();
            foreach (var item in autos)
                comboBoxAutos.Items.Add($"{item.Model} {item.YearOfRelease.Value.Year} {item.VIN}");
            comboBoxAutos.SelectedIndex = 0;
        }
        private void Window_Loaded(object sender, RoutedEventArgs e )
        {
            ComboLoadData();
        }
        private void comboBoxUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            autos = users[comboBoxUsers.SelectedIndex].Auto.ToList();
            comboBoxAutos.Items.Clear();
            foreach(var item in autos)
                comboBoxAutos.Items.Add($"{item.Model} {item.YearOfRelease.Value.Year} {item.VIN}");
            comboBoxAutos.SelectedIndex = 0;
        }
        private void SaveDocument_Click(object sender, RoutedEventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();
            fbd.Description = "Выберите место сохранения";
            if (System.Windows.Forms.DialogResult.OK == fbd.ShowDialog())
            {
                Users activeUser = users[comboBoxUsers.SelectedIndex];
                Auto activeAuto = activeUser.Auto.ToList()[comboBoxAutos.SelectedIndex];
                CreateDocument(
                    $@"{fbd.SelectedPath}\Купля-Продажа-Автомобиля-{activeUser.FullName}.docx",
                    activeUser,
                    activeAuto);
                System.Windows.MessageBox.Show("Файл сохранен");
            }
        }
        private void CreateDocument(string directorypath, Users users, Auto auto)
        {
            var today = DateTime.Now.ToShortDateString();
            WordHelper word = new WordHelper("ContractSake.docx");
            var items = new Dictionary<string, string>
            {
               {"<Today>", today },
               {"<FullName>", users.FullName },
               {"<DateOfBirth>", users.DateOfBirth.Value.ToShortDateString() },
               {"<Address>", users.Adress },
               {"<Peria>", users.PSeria.ToString() },
               {"<PNumber>", users.PNumber.ToString() },
               {"<Pvidan>", users.PVidan },
               {"<ModelV>", auto.Model }, // Модель автомобиля
               {"<CategoryV>", auto.Category }, // Категория автомобиля
               {"<TypeV>", auto.TypeV }, // Тип автомобиля
               {"<VIN>", auto.VIN }, // VIN номер
               {"<RegistrationMark>", auto.RegistrationMark }, // Регистрационный знак
               {"<YearV>", auto.YearOfRelease.Value.Year.ToString() }, // Год выпуска
               {"<EngineV>", auto.EngineNumber }, // Номер двигателя
               {"<ChassisV>", auto.Chassis }, // Шасси
               {"<BodyworkV>", auto.Bodywork }, // Кузов
               {"<ColorV>", auto.Color }, // Цвет
               {"<SerialPV>", auto.SeriaPasport },
               {"<NumberPV>", auto.NumbePasport },
               {"<VidanPV>", auto.VidanPasport }
                };
               word.Process(items, directorypath);
            }

        }
    }

