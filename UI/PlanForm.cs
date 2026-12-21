using SecurityApp.Models;

namespace SecurityApp.UI;

/// <summary>Окно с картинкой плана квартиры.</summary>
public partial class PlanForm : Form
{
    // Папка plans рядом с программой
    private static readonly string PlansFolder = Path.Combine(AppContext.BaseDirectory, "plans");

    private readonly Apartment _apartment;

    public PlanForm(Apartment apartment)
    {
        InitializeComponent();
        _apartment = apartment;
        Text = "План квартиры: " + apartment.Address;
        descriptionLabel.Text = apartment.PlanDescription;
        ShowImage();
    }

    private void ShowImage()
    {
        planPicture.Image = ReadImage(Path.Combine(PlansFolder, _apartment.PlanImage));
        hintLabel.Visible = planPicture.Image == null;
    }

    private void chooseButton_Click(object sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog { Filter = "Картинки|*.png;*.jpg;*.jpeg;*.bmp" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;

        if (ReadImage(dialog.FileName) == null)
        {
            UiHelper.ShowError("Не удалось открыть картинку");
            return;
        }

        try
        {
            // Копируем в папку plans под номером квартиры: 1.png, 2.jpg
            string fileName = _apartment.Id + Path.GetExtension(dialog.FileName);
            string target = Path.Combine(PlansFolder, fileName);
            Directory.CreateDirectory(PlansFolder);
            if (dialog.FileName != target) File.Copy(dialog.FileName, target, overwrite: true);
            _apartment.PlanImage = fileName;
            ShowImage();
        }
        catch (Exception ex)
        {
            UiHelper.ShowError(ex.Message);
        }
    }

    /// <summary>Возвращает null, если файла нет или это не картинка.</summary>
    private static Image? ReadImage(string path)
    {
        try
        {
            // Читаем файл целиком, чтобы он не остался занятым и картинку можно было заменить
            return Image.FromStream(new MemoryStream(File.ReadAllBytes(path)));
        }
        catch (Exception)
        {
            return null;
        }
    }
}
