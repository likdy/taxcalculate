using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using TaxCalculate.Models;
using TaxCalculate.Services;

namespace TaxCalculate
{
    public partial class MainForm : Form
    {
        private readonly ITaxCalculationService _taxService;
        private TaxCalculationResult? _lastResult;
        private string _currentLanguage = "km"; // "km" or "en"
        private string _currentCurrency = "KHR"; // "KHR" or "USD"

        // Fonts
        private static string _khmerFontName = "Khmer OS Battambang";
        private static string _khmerTitleFontName = "Khmer OS Battambang";

        // Top Header
        private Panel pnlHeader = null!;
        private Label lblHeaderLogo = null!;
        private Label lblHeaderTitle = null!;
        private Label lblHeaderSubtitle = null!;
        private FlowLayoutPanel pnlHeaderActions = null!;
        private Button btnCurrKhr = null!;
        private Button btnCurrUsd = null!;
        private Button btnLangKm = null!;
        private Button btnLangEn = null!;

        // Main Layout: 2 Columns x 2 Rows TableLayoutPanel (100% Responsive, Zero Overlap)
        private Panel pnlMainScroll = null!;
        private TableLayoutPanel tblDashboard = null!;

        // CARD 1: Input Details (Top-Left)
        private Panel pnlInputCard = null!;
        private Label lblInputTitle = null!;
        private TextBox txtBasicSalary = null!;
        private TextBox txtOvertime = null!;
        private TextBox txtExchangeRate = null!;
        private NumericUpDown numDependents = null!;
        private Label lblBasicSalaryTitle = null!;
        private Label lblOvertimeTitle = null!;
        private Label lblExchangeRateTitle = null!;
        private Label lblDependentsTitle = null!;
        private Label lblBasicUnit = null!;
        private Label lblOvertimeUnit = null!;
        private Button btnCalculate = null!;
        private Button btnReset = null!;

        // CARD 2: Result Card (Top-Right, Matching Screenshot Exactly)
        private Panel pnlResultCard = null!;
        private Panel pnlResultHeader = null!;
        private Label lblResultHeaderTitle = null!;
        private Label lblResBasicLabel = null!;
        private Label lblResBasicVal = null!;
        private Label lblResOvertimeLabel = null!;
        private Label lblResOvertimeVal = null!;
        private Label lblResTotalGrossLabel = null!;
        private Label lblResTotalGrossVal = null!;
        private Label lblResTaxRateLabel = null!;
        private Label lblResTaxRateVal = null!;
        private Label lblResTaxAmountLabel = null!;
        private Label lblResTaxAmountVal = null!;
        private Label lblResFirstPayLabel = null!;
        private Label lblResFirstPayVal = null!;
        private Panel pnlSecondPayKHR = null!;
        private Label lblSecondPayKHRLabel = null!;
        private Label lblSecondPayKHRVal = null!;
        private Panel pnlSecondPayUSD = null!;
        private Label lblSecondPayUSDLabel = null!;
        private Label lblSecondPayUSDVal = null!;

        // CARD 3: Tax Conditions Table (Bottom-Left)
        private Panel pnlTableCard = null!;
        private Label lblTableTitle = null!;
        private DataGridView dgvBrackets = null!;

        // CARD 4: Progressive Breakdown & Actions (Bottom-Right)
        private Panel pnlBreakdownCard = null!;
        private Label lblBreakdownTitle = null!;
        private DataGridView dgvProgressive = null!;
        private Label lblEffectiveRateNotice = null!;
        private FlowLayoutPanel pnlActionButtons = null!;
        private Button btnPrint = null!;
        private Button btnExportExcel = null!;
        private Button btnLoadSample = null!;

        public MainForm()
        {
            _taxService = new TaxCalculationService();
            DetectInstalledKhmerFonts();

            // Set Form default font
            this.Font = GetKhmerFont(10.5f, FontStyle.Regular);

            InitializeComponent();
            PopulateReferenceBrackets();
            LoadScreenshotTestCase();
        }

        private static void DetectInstalledKhmerFonts()
        {
            var installed = FontFamily.Families.Select(f => f.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

            if (installed.Contains("Khmer OS Battambang"))
            {
                _khmerFontName = "Khmer OS Battambang";
            }
            else if (installed.Contains("Battambang"))
            {
                _khmerFontName = "Battambang";
            }
            else if (installed.Contains("Khmer OS Siemreap"))
            {
                _khmerFontName = "Khmer OS Siemreap";
            }
            else if (installed.Contains("Noto Sans Khmer"))
            {
                _khmerFontName = "Noto Sans Khmer";
            }
            else
            {
                _khmerFontName = "Segoe UI";
            }

            if (installed.Contains("Khmer OS Muol Light"))
            {
                _khmerTitleFontName = "Khmer OS Muol Light";
            }
            else if (installed.Contains("Khmer OS Battambang"))
            {
                _khmerTitleFontName = "Khmer OS Battambang";
            }
            else
            {
                _khmerTitleFontName = _khmerFontName;
            }
        }

        public static Font GetKhmerFont(float size, FontStyle style = FontStyle.Regular)
        {
            try
            {
                return new Font(_khmerFontName, size, style, GraphicsUnit.Point);
            }
            catch
            {
                return new Font("Segoe UI", size, style, GraphicsUnit.Point);
            }
        }

        public static Font GetKhmerTitleFont(float size, FontStyle style = FontStyle.Bold)
        {
            try
            {
                return new Font(_khmerTitleFontName, size, style, GraphicsUnit.Point);
            }
            catch
            {
                return GetKhmerFont(size, style);
            }
        }

        private void InitializeComponent()
        {
            this.Text = "Cambodia Monthly Tax on Salary Calculator - គណនាពន្ធលើប្រាក់បៀវត្ស";
            this.Size = new Size(1300, 920);
            this.MinimumSize = new Size(1020, 720);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized; // Full-screen display as requested
            this.BackColor = Color.FromArgb(243, 247, 244);
            this.DoubleBuffered = true;

            // ========================================================
            // 1. TOP HEADER (Green Gradient with Cambodian National Style)
            // ========================================================
            pnlHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 88,
                BackColor = Color.FromArgb(27, 94, 32),
                Padding = new Padding(24, 10, 24, 10)
            };
            pnlHeader.Paint += PnlHeader_Paint;

            lblHeaderLogo = new Label
            {
                Text = "💰",
                Font = new Font("Segoe UI Emoji", 22f),
                ForeColor = Color.Gold,
                Location = new Point(20, 16),
                Size = new Size(48, 52),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            lblHeaderTitle = new Label
            {
                Text = "គណនាពន្ធលើប្រាក់បៀវត្ស",
                ForeColor = Color.White,
                Font = GetKhmerTitleFont(17f, FontStyle.Bold),
                Location = new Point(74, 12),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            lblHeaderSubtitle = new Label
            {
                Text = "ព្រះរាជាណាចក្រកម្ពុជា • អគ្គនាយកដ្ឋានពន្ធដារ (General Department of Taxation)",
                ForeColor = Color.FromArgb(200, 235, 205),
                Font = GetKhmerFont(9.5f, FontStyle.Regular),
                Location = new Point(76, 50),
                AutoSize = true,
                BackColor = Color.Transparent
            };

            // Actions FlowPanel on top right (Currency & Language switchers)
            pnlHeaderActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                AutoSize = true,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                BackColor = Color.Transparent,
                Padding = new Padding(0, 18, 0, 0)
            };

            btnCurrKhr = CreateHeaderButton("៛ KHR", Color.White, Color.FromArgb(27, 94, 32), new Size(84, 38));
            btnCurrKhr.Click += (s, e) => SetCurrency("KHR");

            btnCurrUsd = CreateHeaderButton("$ USD", Color.FromArgb(46, 125, 50), Color.White, new Size(84, 38));
            btnCurrUsd.Click += (s, e) => SetCurrency("USD");

            var spacer = new Label { Width = 14, Height = 10, Text = "" };

            btnLangKm = CreateHeaderButton("🇰🇭 ខ្មែរ", Color.White, Color.FromArgb(27, 94, 32), new Size(92, 38));
            btnLangKm.Click += (s, e) => SwitchLanguage("km");

            btnLangEn = CreateHeaderButton("🇬🇧 EN", Color.FromArgb(46, 125, 50), Color.White, new Size(80, 38));
            btnLangEn.Click += (s, e) => SwitchLanguage("en");

            pnlHeaderActions.Controls.AddRange(new Control[] { btnCurrKhr, btnCurrUsd, spacer, btnLangKm, btnLangEn });
            pnlHeader.Controls.AddRange(new Control[] { lblHeaderLogo, lblHeaderTitle, lblHeaderSubtitle, pnlHeaderActions });
            this.Controls.Add(pnlHeader);

            // ========================================================
            // 2. MAIN SCROLLABLE VIEWPORT & 2x2 TABLE LAYOUT (Full Screen)
            // ========================================================
            pnlMainScroll = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(20, 16, 20, 20),
                BackColor = Color.FromArgb(243, 247, 244)
            };
            this.Controls.Add(pnlMainScroll);

            tblDashboard = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = Color.Transparent,
                Padding = new Padding(0)
            };
            tblDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblDashboard.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            tblDashboard.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tblDashboard.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            pnlMainScroll.Controls.Add(tblDashboard);

            // ========================================================
            // ROW 0, COL 0: CARD 1 - SALARY INPUTS & ACTION BUTTONS
            // ========================================================
            pnlInputCard = CreateRoundedCard();
            pnlInputCard.Dock = DockStyle.Top;
            pnlInputCard.Height = 390;
            pnlInputCard.Margin = new Padding(0, 0, 12, 16);

            lblInputTitle = new Label
            {
                Text = "បញ្ចូលព័ត៌មានលម្អិតអំពីប្រាក់បៀវត្ស",
                Font = GetKhmerTitleFont(12.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 50, 22),
                Location = new Point(24, 16),
                AutoSize = true
            };
            pnlInputCard.Controls.Add(lblInputTitle);

            // Basic Salary Input Box
            var pnlBasicBox = CreateInputFieldBox("💵", new Point(24, 56), new Size(540, 60));
            lblBasicSalaryTitle = new Label { Text = "ប្រាក់បៀវត្សមូលដ្ឋាន *", Location = new Point(50, 6), AutoSize = true, Font = GetKhmerFont(9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(35, 80, 40) };
            txtBasicSalary = new TextBox { Text = "1638000", Location = new Point(50, 27), Width = 400, BorderStyle = BorderStyle.None, BackColor = Color.FromArgb(220, 240, 220), Font = GetKhmerFont(13f, FontStyle.Bold), ForeColor = Color.FromArgb(16, 50, 20) };
            txtBasicSalary.KeyPress += NumericOnly_KeyPress;
            lblBasicUnit = new Label { Text = "រៀល", Location = new Point(470, 18), AutoSize = true, Font = GetKhmerFont(12f, FontStyle.Bold), ForeColor = Color.FromArgb(30, 80, 35) };
            pnlBasicBox.Controls.AddRange(new Control[] { lblBasicSalaryTitle, txtBasicSalary, lblBasicUnit });
            pnlInputCard.Controls.Add(pnlBasicBox);

            // Overtime Input Box
            var pnlOvertimeBox = CreateInputFieldBox("⏱️", new Point(24, 126), new Size(540, 60));
            lblOvertimeTitle = new Label { Text = "ប្រាក់ម៉ោងបន្ថែម (ជម្រើស)", Location = new Point(50, 6), AutoSize = true, Font = GetKhmerFont(9.5f, FontStyle.Bold), ForeColor = Color.FromArgb(35, 80, 40) };
            txtOvertime = new TextBox { Text = "1644800", Location = new Point(50, 27), Width = 400, BorderStyle = BorderStyle.None, BackColor = Color.FromArgb(220, 240, 220), Font = GetKhmerFont(13f, FontStyle.Bold), ForeColor = Color.FromArgb(16, 50, 20) };
            txtOvertime.KeyPress += NumericOnly_KeyPress;
            lblOvertimeUnit = new Label { Text = "រៀល", Location = new Point(470, 18), AutoSize = true, Font = GetKhmerFont(12f, FontStyle.Bold), ForeColor = Color.FromArgb(30, 80, 35) };
            pnlOvertimeBox.Controls.AddRange(new Control[] { lblOvertimeTitle, txtOvertime, lblOvertimeUnit });
            pnlInputCard.Controls.Add(pnlOvertimeBox);

            // Exchange Rate Box
            var pnlExchangeBox = CreateInputFieldBox("🔄", new Point(24, 196), new Size(320, 56));
            lblExchangeRateTitle = new Label { Text = "អត្រាប្តូរប្រាក់(រៀល/ដុល្លារ) *", Location = new Point(48, 5), AutoSize = true, Font = GetKhmerFont(9.2f, FontStyle.Bold), ForeColor = Color.FromArgb(35, 80, 40) };
            txtExchangeRate = new TextBox { Text = "4034", Location = new Point(48, 26), Width = 200, BorderStyle = BorderStyle.None, BackColor = Color.FromArgb(220, 240, 220), Font = GetKhmerFont(12.5f, FontStyle.Bold), ForeColor = Color.FromArgb(16, 50, 20) };
            txtExchangeRate.KeyPress += NumericOnly_KeyPress;
            var lblExchangeUnit = new Label { Text = "រៀល", Location = new Point(265, 18), AutoSize = true, Font = GetKhmerFont(11.5f, FontStyle.Bold), ForeColor = Color.FromArgb(30, 80, 35) };
            pnlExchangeBox.Controls.AddRange(new Control[] { lblExchangeRateTitle, txtExchangeRate, lblExchangeUnit });
            pnlInputCard.Controls.Add(pnlExchangeBox);

            // Dependents Box
            var pnlDependentsBox = CreateInputFieldBox("👥", new Point(360, 196), new Size(204, 56));
            lblDependentsTitle = new Label { Text = "បន្ទុកកូន/សហព័ទ្ធ", Location = new Point(46, 5), AutoSize = true, Font = GetKhmerFont(9.2f, FontStyle.Bold), ForeColor = Color.FromArgb(35, 80, 40) };
            numDependents = new NumericUpDown { Value = 0, Minimum = 0, Maximum = 20, Location = new Point(48, 26), Width = 145, BackColor = Color.FromArgb(220, 240, 220), BorderStyle = BorderStyle.None, Font = GetKhmerFont(11.5f, FontStyle.Bold) };
            pnlDependentsBox.Controls.AddRange(new Control[] { lblDependentsTitle, numDependents });
            pnlInputCard.Controls.Add(pnlDependentsBox);

            // Buttons: Calculate (Green) & Reset (Red) - Side by Side
            btnCalculate = CreateActionButton("🖩  គណនា", Color.FromArgb(27, 94, 32), Color.White, new Point(24, 270), new Size(260, 52));
            btnCalculate.Font = GetKhmerFont(12.5f, FontStyle.Bold);
            btnCalculate.Click += (s, e) => CalculateTax();

            btnReset = CreateActionButton("🔄  លុប", Color.FromArgb(198, 40, 40), Color.White, new Point(300, 270), new Size(260, 52));
            btnReset.Font = GetKhmerFont(12.5f, FontStyle.Bold);
            btnReset.Click += (s, e) => ResetForm();

            pnlInputCard.Controls.AddRange(new Control[] { btnCalculate, btnReset });
            tblDashboard.Controls.Add(pnlInputCard, 0, 0);

            // ========================================================
            // ROW 0, COL 1: CARD 2 - RESULT CARD (EXACT SCREENSHOT REPLICA)
            // ========================================================
            pnlResultCard = CreateRoundedCard();
            pnlResultCard.Dock = DockStyle.Top;
            pnlResultCard.Height = 440;
            pnlResultCard.Margin = new Padding(12, 0, 0, 16);

            // Forest Green Top Banner
            pnlResultHeader = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = Color.FromArgb(30, 126, 52)
            };
            lblResultHeaderTitle = new Label
            {
                Text = "លទ្ធផលគណនាពន្ធបៀវត្ស",
                ForeColor = Color.White,
                Font = GetKhmerTitleFont(13.5f, FontStyle.Bold),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };
            pnlResultHeader.Controls.Add(lblResultHeaderTitle);
            pnlResultCard.Controls.Add(pnlResultHeader);

            int y = 65;
            // Row 1: Basic Salary
            lblResBasicLabel = new Label { Text = "ប្រាក់បៀវត្សមូលដ្ឋាន", Location = new Point(26, y), AutoSize = true, Font = GetKhmerFont(11.5f), ForeColor = Color.FromArgb(45, 45, 45) };
            lblResBasicVal = new Label { Text = "1,638,000 រៀល", Location = new Point(340, y), Width = 230, TextAlign = ContentAlignment.MiddleRight, Font = GetKhmerFont(12f, FontStyle.Bold), ForeColor = Color.FromArgb(20, 20, 20) };
            pnlResultCard.Controls.AddRange(new Control[] { lblResBasicLabel, lblResBasicVal });

            y += 34;
            // Row 2: Overtime
            lblResOvertimeLabel = new Label { Text = "ប្រាក់ម៉ោងបន្ថែម", Location = new Point(26, y), AutoSize = true, Font = GetKhmerFont(11.5f), ForeColor = Color.FromArgb(45, 45, 45) };
            lblResOvertimeVal = new Label { Text = "1,644,800 រៀល", Location = new Point(340, y), Width = 230, TextAlign = ContentAlignment.MiddleRight, Font = GetKhmerFont(12f, FontStyle.Bold), ForeColor = Color.FromArgb(20, 20, 20) };
            pnlResultCard.Controls.AddRange(new Control[] { lblResOvertimeLabel, lblResOvertimeVal });

            y += 36;
            // Divider 1
            var div1 = new Label { AutoSize = false, Height = 1, Width = 540, Location = new Point(26, y), BackColor = Color.FromArgb(220, 228, 220) };
            pnlResultCard.Controls.Add(div1);

            y += 12;
            // Row 3: Total Monthly Gross (Green Bold)
            lblResTotalGrossLabel = new Label { Text = "ប្រាក់បៀវត្សប្រចាំខែទទួលបាន", Location = new Point(26, y), AutoSize = true, Font = GetKhmerFont(12.5f, FontStyle.Bold), ForeColor = Color.FromArgb(27, 94, 32) };
            lblResTotalGrossVal = new Label { Text = "3,282,800 រៀល", Location = new Point(310, y - 2), Width = 260, TextAlign = ContentAlignment.MiddleRight, Font = GetKhmerFont(14f, FontStyle.Bold), ForeColor = Color.FromArgb(27, 94, 32) };
            pnlResultCard.Controls.AddRange(new Control[] { lblResTotalGrossLabel, lblResTotalGrossVal });

            y += 36;
            // Row 4: Tax Rate
            lblResTaxRateLabel = new Label { Text = "អត្រាពន្ធ", Location = new Point(26, y), AutoSize = true, Font = GetKhmerFont(11.5f), ForeColor = Color.FromArgb(45, 45, 45) };
            lblResTaxRateVal = new Label { Text = "10%", Location = new Point(340, y), Width = 230, TextAlign = ContentAlignment.MiddleRight, Font = GetKhmerFont(12.5f, FontStyle.Bold), ForeColor = Color.FromArgb(20, 20, 20) };
            pnlResultCard.Controls.AddRange(new Control[] { lblResTaxRateLabel, lblResTaxRateVal });

            y += 34;
            // Row 5: Tax Amount (Red Bold)
            lblResTaxAmountLabel = new Label { Text = "ប្រាក់ពន្ធ", Location = new Point(26, y), AutoSize = true, Font = GetKhmerFont(11.5f), ForeColor = Color.FromArgb(45, 45, 45) };
            lblResTaxAmountVal = new Label { Text = "153,280 រៀល", Location = new Point(340, y - 2), Width = 230, TextAlign = ContentAlignment.MiddleRight, Font = GetKhmerFont(13.5f, FontStyle.Bold), ForeColor = Color.FromArgb(211, 47, 47) };
            pnlResultCard.Controls.AddRange(new Control[] { lblResTaxAmountLabel, lblResTaxAmountVal });

            y += 36;
            // Divider 2
            var div2 = new Label { AutoSize = false, Height = 1, Width = 540, Location = new Point(26, y), BackColor = Color.FromArgb(220, 228, 220) };
            pnlResultCard.Controls.Add(div2);

            y += 12;
            // Row 6: 1st Payment (Half Basic)
            lblResFirstPayLabel = new Label { Text = "ប្រាក់បៀវត្សលើកទី១ ទទួលបាន(½)", Location = new Point(26, y), AutoSize = true, Font = GetKhmerFont(11.5f), ForeColor = Color.FromArgb(45, 45, 45) };
            lblResFirstPayVal = new Label { Text = "819,000 រៀល", Location = new Point(340, y), Width = 230, TextAlign = ContentAlignment.MiddleRight, Font = GetKhmerFont(12.5f, FontStyle.Bold), ForeColor = Color.FromArgb(20, 20, 20) };
            pnlResultCard.Controls.AddRange(new Control[] { lblResFirstPayLabel, lblResFirstPayVal });

            y += 40;
            // Row 7: 2nd Payment KHR Pill Container (Mint Background)
            pnlSecondPayKHR = CreatePillBox(new Point(26, y), new Size(540, 50));
            lblSecondPayKHRLabel = new Label { Text = "ប្រាក់បៀវត្សលើកទី២ ទទួលបាន", Location = new Point(16, 12), AutoSize = true, Font = GetKhmerFont(11.5f, FontStyle.Bold), ForeColor = Color.FromArgb(20, 50, 22) };
            lblSecondPayKHRVal = new Label { Text = "2,310,520 រៀល", Location = new Point(300, 10), Width = 224, TextAlign = ContentAlignment.MiddleRight, Font = GetKhmerFont(13.5f, FontStyle.Bold), ForeColor = Color.FromArgb(20, 95, 36) };
            pnlSecondPayKHR.Controls.AddRange(new Control[] { lblSecondPayKHRLabel, lblSecondPayKHRVal });
            pnlResultCard.Controls.Add(pnlSecondPayKHR);

            y += 58;
            // Row 8: 2nd Payment USD Pill Container (Mint Background)
            pnlSecondPayUSD = CreatePillBox(new Point(26, y), new Size(540, 50));
            lblSecondPayUSDLabel = new Label { Text = "ប្រាក់បៀវត្សលើកទី២ ទទួលបាន", Location = new Point(16, 12), AutoSize = true, Font = GetKhmerFont(11.5f, FontStyle.Bold), ForeColor = Color.FromArgb(20, 50, 22) };
            lblSecondPayUSDVal = new Label { Text = "573 ដុល្លារ", Location = new Point(300, 10), Width = 224, TextAlign = ContentAlignment.MiddleRight, Font = GetKhmerFont(13.5f, FontStyle.Bold), ForeColor = Color.FromArgb(20, 95, 36) };
            pnlSecondPayUSD.Controls.AddRange(new Control[] { lblSecondPayUSDLabel, lblSecondPayUSDVal });
            pnlResultCard.Controls.Add(pnlSecondPayUSD);

            tblDashboard.Controls.Add(pnlResultCard, 1, 0);

            // ========================================================
            // ROW 1, COL 0: CARD 3 - TAX CONDITIONS BRACKETS TABLE
            // ========================================================
            pnlTableCard = CreateRoundedCard();
            pnlTableCard.Dock = DockStyle.Top;
            pnlTableCard.Height = 310;
            pnlTableCard.Margin = new Padding(0, 0, 12, 16);

            lblTableTitle = new Label
            {
                Text = "លក្ខខណ្ឌពន្ធលើប្រាក់បៀវត្ស",
                Font = GetKhmerTitleFont(12.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 50, 22),
                Location = new Point(24, 14),
                AutoSize = true
            };
            pnlTableCard.Controls.Add(lblTableTitle);

            dgvBrackets = new DataGridView
            {
                Location = new Point(24, 48),
                Size = new Size(540, 240),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvBrackets.EnableHeadersVisualStyles = false;
            dgvBrackets.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(27, 94, 32);
            dgvBrackets.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBrackets.ColumnHeadersDefaultCellStyle.Font = GetKhmerFont(10.5f, FontStyle.Bold);
            dgvBrackets.ColumnHeadersHeight = 40;
            dgvBrackets.DefaultCellStyle.Font = GetKhmerFont(10f);
            dgvBrackets.DefaultCellStyle.SelectionBackColor = Color.FromArgb(201, 236, 203);
            dgvBrackets.DefaultCellStyle.SelectionForeColor = Color.FromArgb(14, 78, 19);
            dgvBrackets.RowTemplate.Height = 36;

            dgvBrackets.Columns.Add("Range", "ប្រាក់បៀវត្សជាប់ពន្ធប្រចាំខែ (រៀល)");
            dgvBrackets.Columns.Add("Rate", "អត្រាពន្ធ (%)");
            dgvBrackets.Columns[0].FillWeight = 70;
            dgvBrackets.Columns[1].FillWeight = 30;
            dgvBrackets.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            pnlTableCard.Controls.Add(dgvBrackets);
            tblDashboard.Controls.Add(pnlTableCard, 0, 1);

            // ========================================================
            // ROW 1, COL 1: CARD 4 - PROGRESSIVE BREAKDOWN & ACTIONS
            // ========================================================
            pnlBreakdownCard = CreateRoundedCard();
            pnlBreakdownCard.Dock = DockStyle.Top;
            pnlBreakdownCard.Height = 440;
            pnlBreakdownCard.Margin = new Padding(12, 0, 0, 16);

            lblBreakdownTitle = new Label
            {
                Text = "ការគណនាបំបែកតាមកម្រិតពន្ធនីមួយៗ (Progressive Breakdown)",
                Font = GetKhmerTitleFont(12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(20, 50, 22),
                Location = new Point(24, 14),
                AutoSize = true
            };
            pnlBreakdownCard.Controls.Add(lblBreakdownTitle);

            dgvProgressive = new DataGridView
            {
                Location = new Point(24, 48),
                Size = new Size(540, 240),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            dgvProgressive.EnableHeadersVisualStyles = false;
            dgvProgressive.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(46, 125, 50);
            dgvProgressive.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvProgressive.ColumnHeadersDefaultCellStyle.Font = GetKhmerFont(10f, FontStyle.Bold);
            dgvProgressive.ColumnHeadersHeight = 38;
            dgvProgressive.DefaultCellStyle.Font = GetKhmerFont(9.8f);
            dgvProgressive.RowTemplate.Height = 34;

            dgvProgressive.Columns.Add("Tier", "កម្រិត (Tier)");
            dgvProgressive.Columns.Add("Rate", "អត្រា");
            dgvProgressive.Columns.Add("Taxable", "ចំណូលជាប់ពន្ធ");
            dgvProgressive.Columns.Add("Tax", "ពន្ធត្រូវបង់");
            dgvProgressive.Columns.Add("Status", "ស្ថានភាព");

            dgvProgressive.Columns[0].FillWeight = 32;
            dgvProgressive.Columns[1].FillWeight = 14;
            dgvProgressive.Columns[2].FillWeight = 24;
            dgvProgressive.Columns[3].FillWeight = 20;
            dgvProgressive.Columns[4].FillWeight = 15;

            dgvProgressive.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvProgressive.Columns[2].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvProgressive.Columns[3].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvProgressive.Columns[4].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            pnlBreakdownCard.Controls.Add(dgvProgressive);

            lblEffectiveRateNotice = new Label
            {
                Text = "អត្រាពន្ធជាក់ស្តែង (Effective Rate): 4.67% លើប្រាក់បៀវត្សសរុប",
                Location = new Point(24, 298),
                AutoSize = true,
                Font = GetKhmerFont(10.5f, FontStyle.Bold),
                ForeColor = Color.FromArgb(14, 78, 19)
            };
            pnlBreakdownCard.Controls.Add(lblEffectiveRateNotice);

            // Action Buttons Bar (Print, Excel, Sample)
            pnlActionButtons = new FlowLayoutPanel
            {
                Location = new Point(24, 332),
                Size = new Size(540, 90),
                FlowDirection = FlowDirection.LeftToRight,
                BackColor = Color.Transparent
            };

            btnPrint = CreateActionButton("🖨️ បោះពុម្ព (Print)", Color.FromArgb(27, 94, 32), Color.White, Point.Empty, new Size(170, 46));
            btnPrint.Font = GetKhmerFont(10.5f, FontStyle.Bold);
            btnPrint.Click += (s, e) => PrintTaxSlip();

            btnExportExcel = CreateActionButton("📊 Excel (.csv)", Color.FromArgb(21, 101, 192), Color.White, Point.Empty, new Size(170, 46));
            btnExportExcel.Font = GetKhmerFont(10.5f, FontStyle.Bold);
            btnExportExcel.Click += (s, e) => ExportToExcel();

            btnLoadSample = CreateActionButton("📋 ផ្ទុកទិន្នន័យគំរូ", Color.FromArgb(230, 110, 0), Color.White, Point.Empty, new Size(185, 46));
            btnLoadSample.Font = GetKhmerFont(10.5f, FontStyle.Bold);
            btnLoadSample.Click += (s, e) => LoadScreenshotTestCase();

            pnlActionButtons.Controls.AddRange(new Control[] { btnPrint, btnExportExcel, btnLoadSample });
            pnlBreakdownCard.Controls.Add(pnlActionButtons);

            tblDashboard.Controls.Add(pnlBreakdownCard, 1, 1);
        }

        private void PnlHeader_Paint(object? sender, PaintEventArgs e)
        {
            using var brush = new LinearGradientBrush(pnlHeader.ClientRectangle, Color.FromArgb(20, 80, 26), Color.FromArgb(46, 125, 50), 30f);
            e.Graphics.FillRectangle(brush, pnlHeader.ClientRectangle);
        }

        private Panel CreateRoundedCard()
        {
            var pnl = new Panel
            {
                BackColor = Color.White
            };
            pnl.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = CreateRoundedRectanglePath(new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1), 16);
                using var pen = new Pen(Color.FromArgb(205, 230, 208), 1.5f);
                e.Graphics.DrawPath(pen, path);
            };
            return pnl;
        }

        private Panel CreateInputFieldBox(string icon, Point location, Size size)
        {
            var pnl = new Panel
            {
                Location = location,
                Size = size,
                BackColor = Color.FromArgb(220, 240, 220)
            };

            var lblIcon = new Label
            {
                Text = icon,
                Font = new Font("Segoe UI Emoji", 14f),
                Location = new Point(8, 14),
                Size = new Size(36, 36),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            pnl.Controls.Add(lblIcon);

            pnl.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = CreateRoundedRectanglePath(new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1), 12);
                using var pen = new Pen(Color.FromArgb(180, 220, 180), 1.5f);
                e.Graphics.DrawPath(pen, path);
            };
            return pnl;
        }

        private Panel CreatePillBox(Point location, Size size)
        {
            var pnl = new Panel
            {
                Location = location,
                Size = size,
                BackColor = Color.FromArgb(220, 240, 220)
            };
            pnl.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = CreateRoundedRectanglePath(new Rectangle(0, 0, pnl.Width - 1, pnl.Height - 1), 14);
                using var pen = new Pen(Color.FromArgb(170, 218, 172), 1.5f);
                e.Graphics.DrawPath(pen, path);
            };
            return pnl;
        }

        private Button CreateHeaderButton(string text, Color backColor, Color foreColor, Size size)
        {
            var btn = new Button
            {
                Text = text,
                Size = size,
                BackColor = backColor,
                ForeColor = foreColor,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = GetKhmerFont(10f, FontStyle.Bold),
                Margin = new Padding(4, 0, 4, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = CreateRoundedRectanglePath(new Rectangle(0, 0, btn.Width - 1, btn.Height - 1), 12);
                btn.Region = new Region(path);
            };
            return btn;
        }

        private Button CreateActionButton(string text, Color backColor, Color foreColor, Point location, Size size)
        {
            var btn = new Button
            {
                Text = text,
                Location = location,
                Size = size,
                BackColor = backColor,
                ForeColor = foreColor,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand,
                Font = GetKhmerFont(11f, FontStyle.Bold),
                Margin = new Padding(4, 0, 6, 0)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using var path = CreateRoundedRectanglePath(new Rectangle(0, 0, btn.Width - 1, btn.Height - 1), 12);
                btn.Region = new Region(path);
            };
            return btn;
        }

        private static GraphicsPath CreateRoundedRectanglePath(Rectangle rect, int radius)
        {
            var path = new GraphicsPath();
            int diameter = radius * 2;
            path.AddArc(rect.X, rect.Y, diameter, diameter, 180, 90);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270, 90);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void NumericOnly_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }

        private void PopulateReferenceBrackets()
        {
            dgvBrackets.Rows.Clear();
            dgvBrackets.Rows.Add("0 – 1,500,000", "0%");
            dgvBrackets.Rows.Add("1,500,001 – 2,000,000", "5%");
            dgvBrackets.Rows.Add("2,000,001 – 8,500,000", "10%");
            dgvBrackets.Rows.Add("8,500,001 – 12,500,000", "15%");
            dgvBrackets.Rows.Add("លើសពី 12,500,000", "20%");
        }

        public void LoadScreenshotTestCase()
        {
            _currentCurrency = "KHR";
            btnCurrKhr.BackColor = Color.White;
            btnCurrKhr.ForeColor = Color.FromArgb(27, 94, 32);
            btnCurrUsd.BackColor = Color.FromArgb(46, 125, 50);
            btnCurrUsd.ForeColor = Color.White;

            txtBasicSalary.Text = "1638000";
            txtOvertime.Text = "1644800";
            txtExchangeRate.Text = "4034";
            numDependents.Value = 0;

            CalculateTax();
        }

        private void SetCurrency(string curr)
        {
            _currentCurrency = curr;
            if (curr == "USD")
            {
                btnCurrUsd.BackColor = Color.White;
                btnCurrUsd.ForeColor = Color.FromArgb(27, 94, 32);
                btnCurrKhr.BackColor = Color.FromArgb(46, 125, 50);
                btnCurrKhr.ForeColor = Color.White;
                lblBasicUnit.Text = "$ USD";
                lblOvertimeUnit.Text = "$ USD";
            }
            else
            {
                btnCurrKhr.BackColor = Color.White;
                btnCurrKhr.ForeColor = Color.FromArgb(27, 94, 32);
                btnCurrUsd.BackColor = Color.FromArgb(46, 125, 50);
                btnCurrUsd.ForeColor = Color.White;
                lblBasicUnit.Text = _currentLanguage == "km" ? "រៀល" : "KHR";
                lblOvertimeUnit.Text = _currentLanguage == "km" ? "រៀល" : "KHR";
            }

            CalculateTax();
        }

        private void SwitchLanguage(string lang)
        {
            _currentLanguage = lang;
            if (lang == "en")
            {
                btnLangEn.BackColor = Color.White;
                btnLangEn.ForeColor = Color.FromArgb(27, 94, 32);
                btnLangKm.BackColor = Color.FromArgb(46, 125, 50);
                btnLangKm.ForeColor = Color.White;

                lblHeaderTitle.Text = "Tax on Salary Calculator";
                lblInputTitle.Text = "Enter Salary Details";
                lblBasicSalaryTitle.Text = "Basic Monthly Salary *";
                lblOvertimeTitle.Text = "Overtime / Benefits (Optional)";
                lblExchangeRateTitle.Text = "Exchange Rate (KHR/USD) *";
                lblDependentsTitle.Text = "Dependents Count";
                btnCalculate.Text = "  🖩  Calculate";
                btnReset.Text = "  🔄  Reset";
                lblResultHeaderTitle.Text = "Tax on Salary Calculation Result";
                lblResBasicLabel.Text = "Basic Monthly Salary";
                lblResOvertimeLabel.Text = "Overtime / Benefits";
                lblResTotalGrossLabel.Text = "Total Monthly Gross Received";
                lblResTaxRateLabel.Text = "Tax Rate";
                lblResTaxAmountLabel.Text = "Tax Amount";
                lblResFirstPayLabel.Text = "1st Payment Received (½)";
                lblSecondPayKHRLabel.Text = "2nd Payment Received";
                lblSecondPayUSDLabel.Text = "2nd Payment Received";
                lblTableTitle.Text = "Tax on Salary Conditions";
                lblBreakdownTitle.Text = "Progressive Bracket Breakdown";
                btnPrint.Text = "🖨️ Print";
                btnExportExcel.Text = "📊 Excel";
                btnLoadSample.Text = "📋 Load Sample";
            }
            else
            {
                btnLangKm.BackColor = Color.White;
                btnLangKm.ForeColor = Color.FromArgb(27, 94, 32);
                btnLangEn.BackColor = Color.FromArgb(46, 125, 50);
                btnLangEn.ForeColor = Color.White;

                lblHeaderTitle.Text = "គណនាពន្ធលើប្រាក់បៀវត្ស";
                lblInputTitle.Text = "បញ្ចូលព័ត៌មានលម្អិតអំពីប្រាក់បៀវត្ស";
                lblBasicSalaryTitle.Text = "ប្រាក់បៀវត្សមូលដ្ឋាន *";
                lblOvertimeTitle.Text = "ប្រាក់ម៉ោងបន្ថែម (ជម្រើស)";
                lblExchangeRateTitle.Text = "អត្រាប្តូរប្រាក់(រៀល/ដុល្លារ) *";
                lblDependentsTitle.Text = "បន្ទុកកូន/សហព័ទ្ធ";
                btnCalculate.Text = "  🖩  គណនា  ";
                btnReset.Text = "  🔄  លុប  ";
                lblResultHeaderTitle.Text = "លទ្ធផលគណនាពន្ធបៀវត្ស";
                lblResBasicLabel.Text = "ប្រាក់បៀវត្សមូលដ្ឋាន";
                lblResOvertimeLabel.Text = "ប្រាក់ម៉ោងបន្ថែម";
                lblResTotalGrossLabel.Text = "ប្រាក់បៀវត្សប្រចាំខែទទួលបាន";
                lblResTaxRateLabel.Text = "អត្រាពន្ធ";
                lblResTaxAmountLabel.Text = "ប្រាក់ពន្ធ";
                lblResFirstPayLabel.Text = "ប្រាក់បៀវត្សលើកទី១ ទទួលបាន(½)";
                lblSecondPayKHRLabel.Text = "ប្រាក់បៀវត្សលើកទី២ ទទួលបាន";
                lblSecondPayUSDLabel.Text = "ប្រាក់បៀវត្សលើកទី២ ទទួលបាន";
                lblTableTitle.Text = "លក្ខខណ្ឌពន្ធលើប្រាក់បៀវត្ស";
                lblBreakdownTitle.Text = "ការគណនាបំបែកតាមកម្រិតពន្ធនីមួយៗ (Progressive Breakdown)";
                btnPrint.Text = "🖨️ បោះពុម្ព";
                btnExportExcel.Text = "📊 Excel";
                btnLoadSample.Text = "📋 ផ្ទុកទិន្នន័យគំរូ";
            }

            if (_lastResult != null)
            {
                RenderResults(_lastResult);
            }
        }

        private void CalculateTax()
        {
            if (!decimal.TryParse(txtBasicSalary.Text.Trim(), out decimal basicSalary)) basicSalary = 0;
            if (!decimal.TryParse(txtOvertime.Text.Trim(), out decimal overtime)) overtime = 0;
            if (!decimal.TryParse(txtExchangeRate.Text.Trim(), out decimal exchangeRate) || exchangeRate <= 0) exchangeRate = 4034;
            int dependents = (int)numDependents.Value;

            var request = new TaxCalculationRequest
            {
                Currency = _currentCurrency,
                BasicSalary = basicSalary,
                AdditionalBenefits = overtime,
                ExchangeRate = exchangeRate,
                DependentsCount = dependents
            };

            _lastResult = _taxService.CalculateTax(request);
            RenderResults(_lastResult);
        }

        private void RenderResults(TaxCalculationResult data)
        {
            string rielUnit = _currentLanguage == "km" ? "រៀល" : "KHR";
            string usdUnit = _currentLanguage == "km" ? "ដុល្លារ" : "USD";

            lblResBasicVal.Text = $"{data.BasicSalaryKHR:N0} {rielUnit}";
            lblResOvertimeVal.Text = $"{data.AdditionalBenefitsKHR:N0} {rielUnit}";
            lblResTotalGrossVal.Text = $"{data.GrossSalaryKHR:N0} {rielUnit}";
            lblResTaxRateVal.Text = $"{data.TopTaxRatePercent:N0}%";
            lblResTaxAmountVal.Text = $"{data.MonthlyTaxKHR:N0} {rielUnit}";
            lblResFirstPayVal.Text = $"{data.FirstPaymentKHR:N0} {rielUnit}";
            lblSecondPayKHRVal.Text = $"{data.SecondPaymentKHR:N0} {rielUnit}";
            lblSecondPayUSDVal.Text = $"{data.SecondPaymentUSDWhole:N0} {usdUnit}";

            lblEffectiveRateNotice.Text = _currentLanguage == "km"
                ? $"អត្រាពន្ធជាក់ស្តែង (Effective Rate): {data.EffectiveTaxRate:F2}% លើប្រាក់បៀវត្សសរុប (${data.MonthlyTaxUSD:N2} USD)"
                : $"Effective Tax Rate: {data.EffectiveTaxRate:F2}% on total gross (${data.MonthlyTaxUSD:N2} USD)";

            // Highlight active bracket in reference table
            foreach (DataGridViewRow row in dgvBrackets.Rows)
            {
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.Black;
                row.DefaultCellStyle.Font = GetKhmerFont(10f);
            }

            int activeTierIndex = data.BracketBreakdowns.FindLastIndex(b => b.IsApplicable);
            if (activeTierIndex >= 0 && activeTierIndex < dgvBrackets.Rows.Count)
            {
                dgvBrackets.Rows[activeTierIndex].DefaultCellStyle.BackColor = Color.FromArgb(201, 236, 203);
                dgvBrackets.Rows[activeTierIndex].DefaultCellStyle.ForeColor = Color.FromArgb(14, 78, 19);
                dgvBrackets.Rows[activeTierIndex].DefaultCellStyle.Font = GetKhmerFont(10.5f, FontStyle.Bold);
            }

            // Populate progressive breakdown table
            dgvProgressive.Rows.Clear();
            foreach (var b in data.BracketBreakdowns)
            {
                string status = b.IsCurrentHighestTier ? "★ ខ្ពស់បំផុត" : (b.IsApplicable ? "✓ ចូល" : "-");
                dgvProgressive.Rows.Add(
                    $"T{b.TierNumber}: {b.RangeDisplayKhmer}",
                    $"{b.RatePercent:N0}%",
                    $"{b.TaxableAmountInBracketKHR:N0} ៛",
                    $"{b.TaxAmountInBracketKHR:N0} ៛",
                    status
                );

                int rowIndex = dgvProgressive.Rows.Count - 1;
                if (b.IsCurrentHighestTier)
                {
                    dgvProgressive.Rows[rowIndex].DefaultCellStyle.BackColor = Color.FromArgb(201, 236, 203);
                    dgvProgressive.Rows[rowIndex].DefaultCellStyle.Font = GetKhmerFont(10f, FontStyle.Bold);
                }
            }
        }

        private void ResetForm()
        {
            txtBasicSalary.Text = "";
            txtOvertime.Text = "";
            txtExchangeRate.Text = "4034";
            numDependents.Value = 0;

            lblResBasicVal.Text = "0 ៛";
            lblResOvertimeVal.Text = "0 ៛";
            lblResTotalGrossVal.Text = "0 ៛";
            lblResTaxRateVal.Text = "0%";
            lblResTaxAmountVal.Text = "0 ៛";
            lblResFirstPayVal.Text = "0 ៛";
            lblSecondPayKHRVal.Text = "0 ៛";
            lblSecondPayUSDVal.Text = "0 ដុល្លារ";

            dgvProgressive.Rows.Clear();
            foreach (DataGridViewRow row in dgvBrackets.Rows)
            {
                row.DefaultCellStyle.BackColor = Color.White;
                row.DefaultCellStyle.ForeColor = Color.Black;
            }

            txtBasicSalary.Focus();
        }

        private void PrintTaxSlip()
        {
            if (_lastResult == null)
            {
                MessageBox.Show("សូមគណនាពន្ធជាមុនសិន! (Please calculate tax first)", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var printDoc = new PrintDocument();
            printDoc.PrintPage += (sender, e) =>
            {
                var g = e.Graphics!;
                var titleFont = GetKhmerTitleFont(16f, FontStyle.Bold);
                var headerFont = GetKhmerFont(12f, FontStyle.Bold);
                var bodyFont = GetKhmerFont(10.5f);
                var boldFont = GetKhmerFont(10.5f, FontStyle.Bold);

                int y = 50;
                g.DrawString("ព្រះរាជាណាចក្រកម្ពុជា", headerFont, Brushes.DarkGreen, new PointF(290, y));
                y += 26;
                g.DrawString("ជាតិ សាសនា ព្រះមហាក្សត្រ", bodyFont, Brushes.Gray, new PointF(305, y));
                y += 36;
                g.DrawString("បង្កាន់ដៃគណនាពន្ធលើប្រាក់បៀវត្ស (TAX ON SALARY SLIP)", titleFont, Brushes.Black, new PointF(90, y));
                y += 42;

                g.DrawLine(Pens.DarkGreen, 80, y, 730, y);
                y += 20;

                g.DrawString($"កាលបរិច្ឆេទ: {_lastResult.CalculationDate:dd/MM/yyyy HH:mm}", bodyFont, Brushes.Black, 80, y);
                g.DrawString($"លេខកូដយោង: {_lastResult.ReferenceNumber}", bodyFont, Brushes.Black, 460, y);
                y += 32;

                g.DrawString($"អត្រាប្តូរប្រាក់: 1 USD = {_lastResult.ExchangeRate:N0} ៛", bodyFont, Brushes.Black, 80, y);
                g.DrawString($"បន្ទុកកាត់បន្ថយ: {_lastResult.DependentsCount} នាក់", bodyFont, Brushes.Black, 460, y);
                y += 38;

                g.DrawRectangle(Pens.Gray, 80, y, 650, 220);
                int tableY = y + 12;

                void DrawRow(string label, string khr, string usd, bool isBold = false, Brush? textBrush = null)
                {
                    var f = isBold ? boldFont : bodyFont;
                    var b = textBrush ?? Brushes.Black;
                    g.DrawString(label, f, b, 90, tableY);
                    g.DrawString(khr, f, b, 460, tableY);
                    g.DrawString(usd, f, b, 610, tableY);
                    tableY += 28;
                }

                DrawRow("ប្រាក់បៀវត្សមូលដ្ឋាន (Basic Salary)", $"{_lastResult.BasicSalaryKHR:N0} ៛", $"${_lastResult.BasicSalaryUSD:N2}");
                DrawRow("ប្រាក់ម៉ោងបន្ថែម (Overtime / Benefits)", $"{_lastResult.AdditionalBenefitsKHR:N0} ៛", $"${_lastResult.AdditionalBenefitsUSD:N2}");
                DrawRow("ប្រាក់បៀវត្សប្រចាំខែសរុប (Gross Salary)", $"{_lastResult.GrossSalaryKHR:N0} ៛", $"${_lastResult.GrossSalaryUSD:N2}", true, Brushes.DarkGreen);
                DrawRow("ប្រាក់បៀវត្សជាប់ពន្ធ (Taxable Salary)", $"{_lastResult.TaxableSalaryKHR:N0} ៛", $"${_lastResult.TaxableSalaryUSD:N2}");
                DrawRow("ពន្ធលើប្រាក់បៀវត្សត្រូវបង់ (Monthly Tax)", $"{_lastResult.MonthlyTaxKHR:N0} ៛", $"${_lastResult.MonthlyTaxUSD:N2}", true, Brushes.Red);
                DrawRow("ប្រាក់បៀវត្សលើកទី១ (1st Payment ½)", $"{_lastResult.FirstPaymentKHR:N0} ៛", $"${_lastResult.FirstPaymentUSD:N2}");
                DrawRow("ប្រាក់បៀវត្សលើកទី២ (2nd Payment Net)", $"{_lastResult.SecondPaymentKHR:N0} ៛", $"${_lastResult.SecondPaymentUSD:N2} ({_lastResult.SecondPaymentUSDWhole:N0} $)", true, Brushes.DarkGreen);

                y += 260;
                g.DrawString("ហត្ថលេខាអ្នកគណនា", bodyFont, Brushes.Black, 130, y);
                g.DrawString("ហត្ថលេខាបុគ្គលិក", bodyFont, Brushes.Black, 520, y);
            };

            var printPreview = new PrintPreviewDialog
            {
                Document = printDoc,
                Width = 840,
                Height = 680
            };
            printPreview.ShowDialog(this);
        }

        private void ExportToExcel()
        {
            if (_lastResult == null)
            {
                MessageBox.Show("សូមគណនាពន្ធជាមុនសិន!", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "CSV Spreadsheet (*.csv)|*.csv",
                FileName = $"Cambodia_Tax_{_lastResult.ReferenceNumber}.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using var sw = new StreamWriter(sfd.FileName, false, System.Text.Encoding.UTF8);
                sw.WriteLine("Item,Amount (KHR),Amount (USD)");
                sw.WriteLine($"Basic Salary,{_lastResult.BasicSalaryKHR},{_lastResult.BasicSalaryUSD}");
                sw.WriteLine($"Overtime / Benefits,{_lastResult.AdditionalBenefitsKHR},{_lastResult.AdditionalBenefitsUSD}");
                sw.WriteLine($"Total Gross Salary,{_lastResult.GrossSalaryKHR},{_lastResult.GrossSalaryUSD}");
                sw.WriteLine($"Taxable Base,{_lastResult.TaxableSalaryKHR},{_lastResult.TaxableSalaryUSD}");
                sw.WriteLine($"Tax Rate,{_lastResult.TopTaxRatePercent}%,");
                sw.WriteLine($"Monthly Tax Amount,{_lastResult.MonthlyTaxKHR},{_lastResult.MonthlyTaxUSD}");
                sw.WriteLine($"1st Payment (Half),{_lastResult.FirstPaymentKHR},{_lastResult.FirstPaymentUSD}");
                sw.WriteLine($"2nd Payment (Net),{_lastResult.SecondPaymentKHR},{_lastResult.SecondPaymentUSD}");
                sw.WriteLine($"Effective Tax Rate,{_lastResult.EffectiveTaxRate}%,");
                sw.WriteLine();
                sw.WriteLine("Tier,Range,Rate,Taxable in Tier (KHR),Tax in Tier (KHR)");
                foreach (var b in _lastResult.BracketBreakdowns)
                {
                    sw.WriteLine($"Tier {b.TierNumber},\"{b.RangeDisplayKhmer}\",{b.RatePercent}%,{b.TaxableAmountInBracketKHR},{b.TaxAmountInBracketKHR}");
                }

                MessageBox.Show("ឯកសារត្រូវបានរក្សាទុកដោយជោគជ័យ! (Exported successfully)", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
