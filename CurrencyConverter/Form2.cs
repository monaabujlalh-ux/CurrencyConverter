using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Web.Script.Serialization;
using System.Globalization;

namespace CurrencyConverter
{

    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        private bool TryParseAmount(string rawText, out decimal amount)
        {
            string text = (rawText ?? string.Empty).Trim();

            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out amount))
                return true;

            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
                return true;

            string swapped = text.Contains(",") ? text.Replace(",", ".") : text.Replace(".", ",");
            return decimal.TryParse(swapped, NumberStyles.Number, CultureInfo.InvariantCulture, out amount);
        }
        bool isSidebarExpanded = true;
        private void Form2_Load(object sender, EventArgs e)
        {
            pnlRates.Visible = false;
            pnlConvert.Visible = false;
            pnlFavorites.Visible = false;
            pnlHistory.Visible = false;

            pnlMain.Visible = true;
            pnlMain.BringToFront();

            LoadAvailableDates();
        }
        private void ShowPanel(Panel targetPanel)
        {
            Panel[] panels = { pnlMain, pnlRates, pnlConvert, pnlFavorites, pnlHistory };
            foreach (var p in panels)
            {
                if (p == null) continue;
                p.Visible = (p == targetPanel);
            }

            if (targetPanel != null)
            {
                targetPanel.Parent = this;
                targetPanel.Dock = DockStyle.None;
                targetPanel.Top = 0;
                targetPanel.Height = this.ClientSize.Height;

                if (pnlSidebar != null && pnlSidebar.Visible)
                {
                    if (pnlSidebar.Left > this.ClientSize.Width / 2)
                    {
                        targetPanel.Left = 0;
                        targetPanel.Width = Math.Max(100, pnlSidebar.Left);
                    }
                    else
                    {
                        targetPanel.Left = pnlSidebar.Right;
                        targetPanel.Width = Math.Max(100, this.ClientSize.Width - pnlSidebar.Right);
                    }
                }

                targetPanel.BringToFront();
                if (pnlSidebar != null)
                    pnlSidebar.BringToFront();
            }
        }

        private void btnShowChart_Click(object sender, EventArgs e)
        {
            if (cmbHistoryCurrency == null || cmbHistoryCurrency.SelectedItem == null)
            {
                MessageBox.Show("يرجى اختيار العملة أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DateTime fromDate = dtpFromDate.Value.Date;
            DateTime toDate = dtpToDate.Value.Date;

            if (fromDate > toDate)
            {
                MessageBox.Show("تاريخ البداية (من تاريخ) يجب أن يكون قبل أو يساوي تاريخ النهاية (إلى تاريخ).",
                    "خطأ في الفترة الزمنية", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedCurrency = cmbHistoryCurrency.SelectedItem.ToString();
            currentHistoryPoints = GetHistoryPointsForRange(selectedCurrency, fromDate, toDate);

            if (currentHistoryPoints.Count == 0)
            {
                ResetHistoryStats();
                pnlChart.Invalidate();
                MessageBox.Show("لا توجد بيانات متوفرة للعملة المختارة ضمن الفترة المحددة.",
                    "لا توجد بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int daysCount = currentHistoryPoints.Count;
            double minRate = currentHistoryPoints[0].Rate;
            double maxRate = currentHistoryPoints[0].Rate;
            double sumRates = 0;

            foreach (var pt in currentHistoryPoints)
            {
                if (pt.Rate < minRate) minRate = pt.Rate;
                if (pt.Rate > maxRate) maxRate = pt.Rate;
                sumRates += pt.Rate;
            }

            double avgRate = sumRates / daysCount;

            lblDaysCount.Text = $"عدد الأيام: {daysCount}";
            lblMinRate.Text = $"أدنى: {minRate:0.####}";
            lblMaxRate.Text = $"أعلى: {maxRate:0.####}";
            lblAvgRate.Text = $"المتوسط: {avgRate:0.####}";

            pnlChart.Invalidate();
        }
        private void LoadLatestRatesForConversion()
        {
            if (!Directory.Exists(dataFolder)) return;

            string[] files = Directory.GetFiles(dataFolder, "*.json");
            if (files.Length == 0)
            {
                lblLatestDate.Text = "أحدث تاريخ للأسعار: لا توجد ملفات";
                return;
            }
            Array.Sort(files);
            Array.Reverse(files);
            string latestFile = files[0];

            try
            {
                string jsonText = File.ReadAllText(latestFile);
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                latestRatesData = serializer.Deserialize<DailyRatesData>(jsonText);

                if (latestRatesData != null && latestRatesData.rates != null)
                {
                    DateTime dt;
                    string formattedDate = latestRatesData.date;
                    if (DateTime.TryParse(latestRatesData.date, out dt))
                        formattedDate = dt.ToString("dd-MM-yyyy");

                    lblLatestDate.Text = "أحدث تاريخ للأسعار: " + formattedDate;

                    string prevFrom = cmbFrom.SelectedItem?.ToString();
                    string prevTo = cmbTo.SelectedItem?.ToString();

                    cmbFrom.Items.Clear();
                    cmbTo.Items.Clear();

                    foreach (var key in latestRatesData.rates.Keys)
                    {
                        cmbFrom.Items.Add(key);
                        cmbTo.Items.Add(key);
                    }

                    if (!string.IsNullOrEmpty(prevFrom) && cmbFrom.Items.Contains(prevFrom))
                        cmbFrom.SelectedItem = prevFrom;
                    else if (cmbFrom.Items.Contains("USD"))
                        cmbFrom.SelectedItem = "USD";
                    else if (cmbFrom.Items.Count > 0)
                        cmbFrom.SelectedIndex = 0;

                    if (!string.IsNullOrEmpty(prevTo) && cmbTo.Items.Contains(prevTo))
                        cmbTo.SelectedItem = prevTo;
                    else if (cmbTo.Items.Contains("ILS"))
                        cmbTo.SelectedItem = "ILS";
                    else if (cmbTo.Items.Count > 1)
                        cmbTo.SelectedIndex = 1;

                    btnConvert.Visible = true;
                    btnConvert.BringToFront();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في تحميل أحدث الأسعار: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void RefreshFavoritesGrid()
        {
            dgvFavorites.Rows.Clear();
            foreach (var pair in favoritePairs)
            {
                dgvFavorites.Rows.Add(pair.Item1, pair.Item2);
            }
        }
        private void UseSelectedFavoritePair()
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى تحديد زوج عملات من الجدول أولاً.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fromCurr = dgvFavorites.SelectedRows[0].Cells[0].Value.ToString();
            string toCurr = dgvFavorites.SelectedRows[0].Cells[1].Value.ToString();

            pnlRates.Visible = false;
            pnlFavorites.Visible = false;
            pnlConvert.Visible = true;
            pnlConvert.BringToFront();
            LoadLatestRatesForConversion();

            cmbFrom.SelectedItem = fromCurr;
            cmbTo.SelectedItem = toCurr;
            ShowPanel(pnlConvert);
        }

        private void PerformConversion(bool showErrorMessages)
        {
            if (latestRatesData == null || latestRatesData.rates == null)
            {
                if (showErrorMessages)
                    MessageBox.Show("لا توجد بيانات أسعار متاحة للتحويل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null)
            {
                if (showErrorMessages)
                    MessageBox.Show("يرجى اختيار عملة المصدر وعملة الهدف.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal amount;
            if (!TryParseAmount(txtAmount.Text, out amount) || amount < 0)
            {
                txtResult.Text = "";
                if (showErrorMessages)
                    MessageBox.Show("يرجى إدخال مبلغ رقمي صحيح غير سالب.", "خطأ في الإدخال", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string fromCode = cmbFrom.SelectedItem.ToString();
            string toCode = cmbTo.SelectedItem.ToString();

            decimal rateFrom = latestRatesData.rates[fromCode];
            decimal rateTo = latestRatesData.rates[toCode];

            decimal unitRate = rateTo / rateFrom;
            decimal result = (decimal)amount * unitRate;

            txtResult.Text = result.ToString("0.0000") + " " + toCode;
            lblUnitRate.Text = $"1 {fromCode} = {unitRate.ToString("0.000000")} {toCode}";
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Form1 loginForm = new Form1();
            loginForm.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnMenu_Click(object sender, EventArgs e)
        {
            if (isSidebarExpanded)
            {
                pnlSidebar.Width = 65;
                isSidebarExpanded = false;
            }
            else
            {
                pnlSidebar.Width = 180;
                isSidebarExpanded = true;
            }
        }

        private void btnHome_Click(object sender, EventArgs e)
        {
            ShowPanel(pnlMain);
        }

        private void Form2_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
                Application.Exit();
        }
        private string dataFolder = Path.Combine(Application.StartupPath, "Data");
        private DailyRatesData currentDayData;
        private DailyRatesData latestRatesData = null;
        private List<Tuple<string, string>> favoritePairs = new List<Tuple<string, string>>();
        private void lblCurrencyCount_Click(object sender, EventArgs e)
        {

        }

        private void btnRates_Click(object sender, EventArgs e)
        {
            pnlConvert.Visible = false;
            pnlRates.Visible = true;
            pnlHistory.Visible = false;

            if (cmbDates.Items.Count > 0 && cmbDates.SelectedIndex == -1)
           {
                cmbDates.SelectedIndex = 0;
           }
            ShowPanel(pnlRates);
        }
        private void LoadAvailableDates()
        {
            cmbDates.Items.Clear();
            if (!Directory.Exists(dataFolder))
            {
                Directory.CreateDirectory(dataFolder);
            }

            string[] files = Directory.GetFiles(dataFolder, "*.json");
            Array.Sort(files);
            Array.Reverse(files);

            foreach (string file in files)
            {
                cmbDates.Items.Add(Path.GetFileNameWithoutExtension(file));
            }

            if (cmbDates.Items.Count > 0)
            {
                cmbDates.SelectedIndex = 0;
                string filePath = Path.Combine(dataFolder, cmbDates.SelectedItem.ToString() + ".json");
                if (File.Exists(filePath))
                    DisplayRatesFromFile(filePath);
            }
            else
            {
                dgvRates.Rows.Clear();
                lblCurrencyCount.Text = "عدد العملات: 0";
            }
        }

        private void DisplayRatesFromFile(string filePath)
        {
            try
            {
                string jsonText = File.ReadAllText(filePath);
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                currentDayData = serializer.Deserialize<DailyRatesData>(jsonText);

                dgvRates.Rows.Clear();
                dgvRates.Columns.Clear();

                dgvRates.Columns.Add("colCode", "رمز العملة");
                dgvRates.Columns.Add("colName", "اسم العملة");
                dgvRates.Columns.Add("colRate", "سعر الصرف (مقابل USD)");

                if (currentDayData != null && currentDayData.rates != null)
                {

                    var sortedRates = new SortedList<string, decimal>(currentDayData.rates, StringComparer.OrdinalIgnoreCase);
                    foreach (var item in sortedRates)
                    {
                        dgvRates.Rows.Add(item.Key, GetCurrencyArabicName(item.Key), item.Value.ToString("0.0000"));
                    }
                    lblCurrencyCount.Text = "عدد العملات: " + currentDayData.rates.Count;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء قراءة الملف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetCurrencyArabicName(string code)
        {
            switch (code.ToUpper())
            {
                case "USD": return "الدولار الأمريكي";
                case "EUR": return "اليورو الأوروبي";
                case "GBP": return "الجنيه الإسترليني";
                case "ILS": return "الشيكل";
                case "JOD": return "الدينار الأردني";
                case "SAR": return "الريال السعودي";
                case "AED": return "الدرهم الإماراتي";
                case "EGP": return "الجنيه المصري";
                case "TRY": return "الليرة التركية";
                case "KWD": return "الدينار الكويتي";
                case "QAR": return "الريال القطري";
                default: return code;
            }
        }

        private void btnImportJson_Click(object sender, EventArgs e)
        {

            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "JSON Files (*.json)|*.json";
            ofd.Title = "اختر ملف أسعار عملات بصيغة JSON";
            ofd.Multiselect = true;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    foreach (string selectedFile in ofd.FileNames)
                    {
                        string destFile = Path.Combine(dataFolder, Path.GetFileName(selectedFile));
                        File.Copy(selectedFile, destFile, true);
                    }
                    LoadAvailableDates();
                    if (ofd.FileNames.Length > 0)
                    {
                        cmbDates.SelectedItem = Path.GetFileNameWithoutExtension(ofd.FileNames[0]);
                    }

                    MessageBox.Show("تم استيراد الملفات بنجاح!", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("فشل استيراد الملف: " + ex.Message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void cmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDates.SelectedItem == null) return;

            string selectedDate = cmbDates.SelectedItem.ToString();
            string filePath = Path.Combine(dataFolder, selectedDate + ".json");

            if (File.Exists(filePath))
            {
                DisplayRatesFromFile(filePath);
            }
        }

        private void pnlRates_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblFrom_Click(object sender, EventArgs e)
        {

        }

        private void btnConvert_Click(object sender, EventArgs e)
        {
            ShowPanel(pnlConvert);
            LoadLatestRatesForConversion();
        }

        private void btnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem != null && cmbTo.SelectedItem != null)
            {
                object temp = cmbFrom.SelectedItem;
                cmbFrom.SelectedItem = cmbTo.SelectedItem;
                cmbTo.SelectedItem = temp;
                PerformConversion(false);
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            PerformConversion(true);
        }

        private void lblAmount_Click(object sender, EventArgs e)
        {
            PerformConversion(false);
        }

        private void btnAddFav_Click(object sender, EventArgs e)
        {
            if (cmbFrom.SelectedItem == null || cmbTo.SelectedItem == null) return;

            string fromCode = cmbFrom.SelectedItem.ToString();
            string toCode = cmbTo.SelectedItem.ToString();
            if (fromCode == toCode)
            {
                MessageBox.Show("لا يمكن إضافة نفس العملة كزوج للمفضلة.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var pair = Tuple.Create(fromCode, toCode);
            if (favoritePairs.Contains(pair))
            {
                MessageBox.Show("هذا الزوج موجود بالفعل في قائمة المفضلة.", "معلومة", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                favoritePairs.Add(pair);
                MessageBox.Show($"تمت إضافة ({fromCode} -> {toCode}) إلى المفضلة بنجاح.", "تمت الإضافة", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void txtAmount_TextChanged(object sender, EventArgs e)
        {
            txtResult.Text = "";
        }


        private void cmbFrom_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtResult.Text = "";
        }

        private void cmbTo_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtResult.Text = "";
        }

        private void lblFavHint_Click(object sender, EventArgs e)
        {

        }

        private void dgvFavorites_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; 
            UseSelectedFavoritePair();
        }

        private void btnUsePair_Click(object sender, EventArgs e)
        {
            UseSelectedFavoritePair();
        }

        private void btnDeleteFav_Click(object sender, EventArgs e)
        {
            if (dgvFavorites.SelectedRows.Count == 0)
            {
                MessageBox.Show("يرجى تحديد زوج لحذفه.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int index = dgvFavorites.SelectedRows[0].Index;
            if (index >= 0 && index < favoritePairs.Count)
            {
                favoritePairs.RemoveAt(index);
                RefreshFavoritesGrid();
            }
        }

        private void btnFavorites_Click(object sender, EventArgs e)
        {  pnlMain.Visible = false;
            ShowPanel(pnlFavorites);
            RefreshFavoritesGrid();
        }
        private void btnHistory_Click(object sender, EventArgs e)
        {
            ShowPanel(pnlHistory);
            LoadHistoryCurrencies();
            SyncDateRangeWithFiles();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private class HistoryPoint
        {
            public DateTime Date { get; set; }
            public double Rate { get; set; }
        }

        private List<HistoryPoint> currentHistoryPoints = new List<HistoryPoint>();

        private string GetHistoryDataFolder()
        {
                return dataFolder;
        }

        private DateTime? ParseHistoryFileDate(string filePath, DailyRatesData data)
        {
            DateTime dt;
            if (data != null && !string.IsNullOrWhiteSpace(data.date))
            {
                string raw = data.date.Trim();
                string[] formats = { "yyyy-MM-dd", "dd-MM-yyyy", "MM/dd/yyyy", "yyyy/MM/dd", "dd/MM/yyyy" };

                if (DateTime.TryParseExact(raw, formats,
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out dt))
                {
                    return dt.Date;
                }

                if (DateTime.TryParse(raw, System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out dt))
                {
                    return dt.Date;
                }
            }

            string fileName = System.IO.Path.GetFileNameWithoutExtension(filePath);
            string[] fileFormats = { "yyyy-MM-dd", "dd-MM-yyyy", "yyyyMMdd" };
            if (DateTime.TryParseExact(fileName, fileFormats,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out dt))
            {
                return dt.Date;
            }

            return null;
        }
        private void ResetHistoryStats()
        {
            lblDaysCount.Text = "عدد الأيام: 0";
            lblMinRate.Text = "أدنى: 0";
            lblMaxRate.Text = "أعلى: 0";
            lblAvgRate.Text = "المتوسط: 0";
        }

        private void pnlChart_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(pnlChart.BackColor);

            if (currentHistoryPoints == null || currentHistoryPoints.Count == 0)
            {
                using (var emptyFont = new Font("Segoe UI", 10f))
                {
                    g.DrawString("اختر العملة والفترة الزمنية ثم اضغط \"عرض الرسم\"",
                        emptyFont, Brushes.Gray, new PointF(20, 20));
                }
                return;
            }

            int leftMargin = 55;
            int rightMargin = 20;
            int topMargin = 20;
            int bottomMargin = 35;

            int plotWidth = pnlChart.Width - leftMargin - rightMargin;
            int plotHeight = pnlChart.Height - topMargin - bottomMargin;
            if (plotWidth <= 10 || plotHeight <= 10) return;

            double minVal = currentHistoryPoints[0].Rate;
            double maxVal = currentHistoryPoints[0].Rate;

            foreach (var pt in currentHistoryPoints)
            {
                if (pt.Rate < minVal) minVal = pt.Rate;
                if (pt.Rate > maxVal) maxVal = pt.Rate;
            }

            if (Math.Abs(maxVal - minVal) < 0.0000001)
            {
                minVal -= 0.01;
                maxVal += 0.01;
            }
            else
            {
                double pad = (maxVal - minVal) * 0.15;
                minVal -= pad;
                maxVal += pad;
            }

            using (var axisPen = new Pen(Color.Black, 1.5f))
            using (var gridPen = new Pen(Color.LightGray, 1f))
            using (var linePen = new Pen(Color.RoyalBlue, 2.5f))
            using (var pointBrush = new SolidBrush(Color.DarkBlue))
            using (var font = new Font("Segoe UI", 8f))
            {
                int xAxisY = topMargin + plotHeight;
                int yAxisX = leftMargin;

                int yTicks = 4;
                for (int i = 0; i <= yTicks; i++)
                {
                    double ratio = (double)i / yTicks;
                    double val = minVal + ratio * (maxVal - minVal);
                    float y = (float)(xAxisY - ratio * plotHeight);

                    g.DrawLine(gridPen, yAxisX, y, yAxisX + plotWidth, y);
                    g.DrawString(val.ToString("0.####"), font, Brushes.Black, 4, y - 7);
                }

                g.DrawLine(axisPen, yAxisX, topMargin, yAxisX, xAxisY);
                g.DrawLine(axisPen, yAxisX, xAxisY, yAxisX + plotWidth, xAxisY);

                int count = currentHistoryPoints.Count;
                var screenPoints = new PointF[count];

                for (int i = 0; i < count; i++)
                {
                    float x = (count == 1)
                        ? yAxisX + plotWidth / 2f
                        : yAxisX + (float)((double)i / (count - 1)) * plotWidth;

                    double normY = (currentHistoryPoints[i].Rate - minVal) / (maxVal - minVal);
                    float y = (float)(xAxisY - normY * plotHeight);

                    screenPoints[i] = new PointF(x, y);
                    g.DrawString(currentHistoryPoints[i].Date.ToString("dd-MM"), font, Brushes.Black, x - 14, xAxisY + 6);
                }

                if (count >= 2)
                {
                    g.DrawLines(linePen, screenPoints);
                }

                foreach (var pt in screenPoints)
                {
                    g.FillEllipse(pointBrush, pt.X - 3.5f, pt.Y - 3.5f, 7f, 7f);
                }
            }
        }

        private void pnlHistory_Paint(object sender, PaintEventArgs e)
{
        }
        private void LoadHistoryCurrencies()
        {

            if (cmbHistoryCurrency == null || cmbHistoryCurrency.IsDisposed)
            {
              cmbHistoryCurrency = new System.Windows.Forms.ComboBox();
                cmbHistoryCurrency.Name = "cmbHistoryCurrency";
                cmbHistoryCurrency.Location = new System.Drawing.Point(100, 35);
                cmbHistoryCurrency.Size = new System.Drawing.Size(120, 28);
                pnlHistory.Controls.Add(cmbHistoryCurrency);
            }
            cmbHistoryCurrency.BringToFront();

            cmbHistoryCurrency.Enabled = true;
            cmbHistoryCurrency.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHistoryCurrency.AutoCompleteMode = AutoCompleteMode.None;
            cmbHistoryCurrency.Items.Clear();

            var codes = new List<string>();
            string folderPath = GetHistoryDataFolder();

            if (System.IO.Directory.Exists(folderPath))
            {
                var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
                foreach (string file in System.IO.Directory.GetFiles(folderPath, "*.json"))
                {
                    try
                    {
                        var data = serializer.Deserialize<DailyRatesData>(System.IO.File.ReadAllText(file));
                        if (data != null && data.rates != null)
                        {
                            foreach (var kvp in data.rates)
                            {
                                if (!kvp.Key.Equals("USD", StringComparison.OrdinalIgnoreCase) &&
                                    !codes.Contains(kvp.Key))
                                {
                                    codes.Add(kvp.Key);
                                }
                            }
                        }
                    }
                    catch
                    {
                    }
                }
            }

            if (codes.Count == 0)
            {
                codes.AddRange(new[] { "ILS", "JOD", "EGP", "SAR", "AED", "KWD", "QAR", "BHD", "OMR", "TRY" });
            }

            foreach (string code in codes)
            {
                cmbHistoryCurrency.Items.Add(code);
            }

            if (cmbHistoryCurrency.Items.Count > 0)
            {
                cmbHistoryCurrency.SelectedIndex = 0;
                cmbHistoryCurrency.Refresh();
            }
        }
        private List<HistoryPoint> GetHistoryPointsForRange(string currencyCode, DateTime fromDate, DateTime toDate)
        {
            var result = new List<HistoryPoint>();

            string folderPath = GetHistoryDataFolder();
            if (string.IsNullOrWhiteSpace(currencyCode) || string.IsNullOrWhiteSpace(folderPath) || !System.IO.Directory.Exists(folderPath))
                return result;

            DateTime startDay = fromDate.Date;
            DateTime endDay = toDate.Date;
            var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();

            foreach (string file in System.IO.Directory.GetFiles(folderPath, "*.json"))
            {
                try
                {
                    string json = System.IO.File.ReadAllText(file);
                    var data = serializer.Deserialize<DailyRatesData>(json);
                    if (data == null || data.rates == null) continue;

                    DateTime parsedDate;
                    if (!DateTime.TryParse(data.date, out parsedDate))
                    {
                        string fileNameNoExt = System.IO.Path.GetFileNameWithoutExtension(file);
                        if (!DateTime.TryParse(fileNameNoExt, out parsedDate)) continue;
                    }

                    DateTime pointDay = parsedDate.Date;
                    if (pointDay < startDay || pointDay > endDay) continue;

                    foreach (var kvp in data.rates)
                    {
                        if (kvp.Key.Equals(currencyCode, StringComparison.OrdinalIgnoreCase))
                        {
                            result.Add(new HistoryPoint
                            {
                                Date = pointDay,
                                Rate = (double)kvp.Value
                            });
                            break;
                        }
                    }
                }
                catch
                {
                }
            }

            result.Sort((a, b) => a.Date.CompareTo(b.Date));
            return result;
        }
        private void SyncDateRangeWithFiles()
        {
            dtpFromDate.Format = DateTimePickerFormat.Custom;
            dtpFromDate.CustomFormat = "yyyy-MM-dd";
            dtpToDate.Format = DateTimePickerFormat.Custom;
            dtpToDate.CustomFormat = "yyyy-MM-dd";

            string folderPath = GetHistoryDataFolder();
            if (!System.IO.Directory.Exists(folderPath))
                return;

            var serializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            var dates = new List<DateTime>();

            foreach (string file in System.IO.Directory.GetFiles(folderPath, "*.json"))
            {
                try
                {
                    string json = System.IO.File.ReadAllText(file);
                    var data = serializer.Deserialize<DailyRatesData>(json);
                    DateTime? fileDate = ParseHistoryFileDate(file, data);

                    if (fileDate.HasValue)
                    {
                        dates.Add(fileDate.Value);
                    }
                }
                catch
                {
                }
            }

            if (dates.Count > 0)
            {
                dates.Sort();
                dtpFromDate.Value = dates[0];
                dtpToDate.Value = dates[dates.Count - 1];
            }
        }

        public class DailyRatesData
        {
            public string date { get; set; }
            public string @base { get; set; }
            public Dictionary<string, decimal> rates { get; set; }
        }

        private void cmbHistoryCurrency_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

