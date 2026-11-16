# Cambodia Monthly Tax on Salary Calculator (Windows Forms Edition)
### កម្មវិធីគណនាពន្ធលើប្រាក់បៀវត្សកម្ពុជា (Windows Forms C# .NET 9.0)

A professional **Windows Forms Desktop Application** built with **C# and .NET 9.0**, designed following official **General Department of Taxation (GDT)** and **Ministry of Economy and Finance (MEF)** regulations of the Kingdom of Cambodia.

---

## 1. Application Features

- **Font & Typography**:
  - Default Khmer Font: **Khmer OS Battambang** (with fallback to *Battambang*, *Khmer OS Siemreap*, or *Noto Sans Khmer*).
  - Title Font: **Khmer OS Muol Light** / **Khmer OS Battambang (Bold)**.
  - Generous vertical line heights (38px row heights) preventing subscript (`ជើងអក្សរ`) and vowel (`ស្រៈ`) clipping.
- **Responsive Multi-Screen & Full-Screen Display**:
  - Automatically launches in **Maximized Full Screen** (`FormWindowState.Maximized`).
  - True 2-Column x 2-Row `TableLayoutPanel` grid structure ensuring **Zero Control Overlap** on any display resolution.
  - High-DPI Per-Monitor V2 scaling (`SetHighDpiMode`).
  - Auto-scrolling viewport with automatic fill columns for both tables.
- **Pixel-Perfect Reference Design**:
  - Forest Green & White theme matching the official mobile/desktop tax calculator screenshot.
  - Header Banner: `គណនាពន្ធលើប្រាក់បៀវត្ស` (Cambodia Monthly Tax on Salary).
  - Bilingual interface toggle: **Khmer (ភាសាខ្មែរ)** & **English (EN)**.
  - Currency toggle: **Cambodian Riel (៛ KHR)** & **US Dollar ($ USD)** with customizable exchange rate (default: `4,034 KHR/USD`).
- **Main Salary Input Panel**:
  - Basic Monthly Salary (`ប្រាក់បៀវត្សមូលដ្ឋាន *`)
  - Overtime / Additional Benefits (`ប្រាក់ម៉ោងបន្ថែម (ជម្រើស)`)
  - Exchange Rate (`អត្រាប្តូរប្រាក់(រៀល/ដុល្លារ) *`)
  - Dependents Count (`ចំនួនបន្ទុកកូន ឬ សហព័ទ្ធ` - 150,000 KHR each)
  - Action Buttons:
    - **គណនា (Calculate)** in forest green
    - **លុប (Reset)** in crimson red
- **Result Panel (`លទ្ធផលគណនាពន្ធបៀវត្ស`)**:
  - Forest Green Header Banner
  - Basic Salary (`ប្រាក់បៀវត្សមូលដ្ឋាន`) $\rightarrow$ `1,638,000 រៀល`
  - Overtime / Benefits (`ប្រាក់ម៉ោងបន្ថែម`) $\rightarrow$ `1,644,800 រៀល`
  - Total Monthly Salary Received (`ប្រាក់បៀវត្សប្រចាំខែទទួលបាន`) $\rightarrow$ `3,282,800 រៀល` (Bold Green)
  - Tax Rate Reached (`អត្រាពន្ធ`) $\rightarrow$ `10%`
  - Tax Amount (`ប្រាក់ពន្ធ`) $\rightarrow$ `153,280 រៀល` (Bold Red)
  - 1st Installment Received (`ប្រាក់បៀវត្សលើកទី១ ទទួលបាន(½)`) $\rightarrow$ `819,000 រៀល`
  - 2nd Installment Received (`ប្រាក់បៀវត្សលើកទី២ ទទួលបាន`) $\rightarrow$ `2,310,520 រៀល` (Soft Green Rounded Box)
  - 2nd Installment USD (`ប្រាក់បៀវត្សលើកទី២ ទទួលបាន`) $\rightarrow$ `573 ដុល្លារ` (Soft Green Rounded Box)
- **Tax Conditions Table (`លក្ខខណ្ឌពន្ធលើប្រាក់បៀវត្ស`)**:
  - Shows all 5 official brackets with real-time active row highlighting.
- **Reporting & Actions**:
  - **Print Tax Slip** (`🖨️ បោះពុម្ពបង្កាន់ដៃពន្ធ`): Standard printable payslip dialog with employer & employee signature lines.
  - **Export to Excel** (`📊 ទាញយកជា Excel (.csv)`): Exports detailed calculation results and progressive bracket slices.
  - **Load Sample Case** (`📋 ផ្ទុកទិន្នន័យគំរូដូចរូបថត`): One-click prefill of the reference screenshot values.

---

## 2. Cambodia Progressive Tax Brackets

| Tier | Monthly Taxable Salary (KHR) | Tax Rate (%) | Maximum Tax in Bracket (KHR) |
|:---:|:---|:---:|:---:|
| 1 | 0 – 1,500,000 | 0% | 0 ៛ |
| 2 | 1,500,001 – 2,000,000 | 5% | 25,000 ៛ *(on 500,000 ៛)* |
| 3 | 2,000,001 – 8,500,000 | 10% | 650,000 ៛ *(on 6,500,000 ៛)* |
| 4 | 8,500,001 – 12,500,000 | 15% | 600,000 ៛ *(on 4,000,000 ៛)* |
| 5 | Above 12,500,000 | 20% | 20% on portion exceeding 12,500,000 ៛ |

---

## 3. Project Structure

```
d:\NssfProjects\TaxCalculate\
├── TaxCalculate.sln                    # Visual Studio 2022 Solution File
├── TaxCalculate.csproj                 # C# Windows Forms Project (net9.0-windows)
├── Program.cs                          # Application Entry Point & Startup Verification
├── MainForm.cs                         # Complete Windows Forms UI & Interaction Logic
├── Models/
│   ├── TaxBracketConfig.cs             # Configurable tax bracket model
│   ├── TaxBracketBreakdown.cs          # Slice breakdown model per progressive tier
│   ├── TaxCalculationRequest.cs        # Input data model with validation
│   └── TaxCalculationResult.cs         # Output data model with financial metrics
├── Services/
│   ├── ITaxCalculationService.cs       # Tax calculation interface
│   └── TaxCalculationService.cs        # Progressive calculation engine using decimal math
├── Tests/
│   └── TaxCalculationServiceTests.cs   # 12 automated verification unit tests
└── README.md                           # Documentation and manual
```

---

## 4. How to Open and Run in Visual Studio 2022

1. Open **Visual Studio 2022**.
2. Click **Open a project or solution**.
3. Select `TaxCalculate.sln` (or `TaxCalculate.csproj`) from `d:\NssfProjects\TaxCalculate`.
4. Press **F5** (or **Ctrl + F5**) or click the green **Play** button.
5. The desktop application will launch immediately!
