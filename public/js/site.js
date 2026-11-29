/* ===================================================================
   Cambodia Monthly Tax on Salary Calculator - JavaScript Controller
   Features:
   - Bilingual (Khmer & English) i18n
   - Progressive Cambodia Tax on Salary calculation
   - Live Currency Switch (USD / KHR)
   - Dynamic Table Bracket Highlighting
   - Export to Excel (SheetJS) & Formatted Print / PDF
   - History Management (Search, View, Delete)
   =================================================================== */

// Global State
let currentLanguage = 'km';
let currentCurrency = 'KHR';
let latestCalculationResult = null;
let historyDebounceTimer = null;

// Bilingual Dictionary
const translations = {
    km: {
        appTitle: "គណនាពន្ធលើប្រាក់បៀវត្ស",
        appSubTitle: "ព្រះរាជាណាចក្រកម្ពុជា • អគ្គនាយកដ្ឋានពន្ធដារ",
        enterSalaryDetails: "បញ្ចូលព័ត៌មានលម្អិតអំពីប្រាក់បៀវត្ស",
        basicSalaryLabel: "ប្រាក់បៀវត្សមូលដ្ឋាន *",
        benefitsLabel: "ប្រាក់ម៉ោងបន្ថែម / ប្រាក់បន្ថែម (ជម្រើស)",
        exchangeRateLabel: "អត្រាប្តូរប្រាក់ (រៀល/ដុល្លារ) *",
        dependentsLabel: "បន្ទុកគ្រួសារ (កូន ឬ សហព័ទ្ធគ្មានចំណូល - ១៥០,០០០៛/នាក់)",
        customDeductionLabel: "ប្រាក់កាត់បន្ថយបន្ថែម (ជម្រើស)",
        employeeNameLabel: "ឈ្មោះបុគ្គលិក / ស្ថាប័ន (ជម្រើស)",
        calculateBtn: "គណនា",
        resetBtn: "លុប",
        saveHistoryBtn: "រក្សាទុក",
        printBtn: "បោះពុម្ព",
        exportPdfBtn: "ទាញយក PDF",
        exportExcelBtn: "ទាញយក Excel",
        taxConditionsTitle: "លក្ខខណ្ឌពន្ធលើប្រាក់បៀវត្ស",
        tableHeaderRange: "ប្រាក់បៀវត្សជាប់ពន្ធប្រចាំខែ (រៀល)",
        tableHeaderRate: "អត្រាពន្ធ (%)",
        resultsTitle: "លទ្ធផលនៃការគណនាពន្ធ",
        grossSalary: "ប្រាក់បៀវត្សសរុប",
        taxableSalary: "ប្រាក់បៀវត្សជាប់ពន្ធ",
        taxAmount: "ពន្ធលើប្រាក់បៀវត្ស",
        netSalary: "ប្រាក់បៀវត្សសុទ្ធទទួលបាន",
        effectiveRate: "អត្រាពន្ធជាក់ស្តែង",
        bracketBreakdownTitle: "ការគណនាបំបែកតាមកម្រិតពន្ធនីមួយៗ (Progressive Breakdown)",
        tierCol: "កម្រិតពន្ធ",
        taxableInTierCol: "ចំណូលជាប់ពន្ធក្នុងកម្រិតនេះ",
        taxInTierCol: "ពន្ធក្នុងកម្រិតនេះ",
        statusCol: "ស្ថានភាព",
        tierActiveBadge: "ចូលក្នុងកម្រិតនេះ",
        tierHighestBadge: "កម្រិតខ្ពស់បំផុត",
        tierNotReached: "មិនទាន់ដល់",
        rielUnit: "រៀល",
        usdUnit: "USD",
        aboveText: "លើសពី",
        historySavedSuccess: "បានរក្សាទុកក្នុងប្រវត្តិដោយជោគជ័យ!",
        deleteConfirm: "តើអ្នកពិតជាចង់លុបកំណត់ត្រានេះមែនទេ?",
        currencyToggleKHR: "រៀល (KHR)",
        currencyToggleUSD: "ដុល្លារ (USD)",
        errorInvalidSalary: "សូមបញ្ចូលប្រាក់បៀវត្សឱ្យបានត្រឹមត្រូវ (មិនអាចអវិជ្ជមាន)។",
        errorCalculating: "មានបញ្ហាក្នុងការគណនាពន្ធ សូមព្យាយាមម្តងទៀត។"
    },
    en: {
        appTitle: "Tax on Salary Calculator",
        appSubTitle: "Kingdom of Cambodia • General Department of Taxation",
        enterSalaryDetails: "Enter Monthly Salary Details",
        basicSalaryLabel: "Basic Monthly Salary *",
        benefitsLabel: "Overtime / Additional Benefits (Optional)",
        exchangeRateLabel: "Exchange Rate (KHR/USD) *",
        dependentsLabel: "Dependents (Minor children or non-working spouse - 150,000 KHR each)",
        customDeductionLabel: "Additional Deduction (Optional)",
        employeeNameLabel: "Employee Name / Organization (Optional)",
        calculateBtn: "Calculate Tax",
        resetBtn: "Reset Form",
        saveHistoryBtn: "Save History",
        printBtn: "Print Slip",
        exportPdfBtn: "Export PDF",
        exportExcelBtn: "Export Excel",
        taxConditionsTitle: "Cambodia Tax on Salary Brackets",
        tableHeaderRange: "Monthly Taxable Salary (KHR)",
        tableHeaderRate: "Tax Rate (%)",
        resultsTitle: "Tax Calculation Results",
        grossSalary: "Total Gross Salary",
        taxableSalary: "Total Taxable Salary",
        taxAmount: "Monthly Tax Amount",
        netSalary: "Net Salary After Tax",
        effectiveRate: "Effective Tax Rate",
        bracketBreakdownTitle: "Progressive Bracket Calculation Breakdown",
        tierCol: "Bracket Tier",
        taxableInTierCol: "Taxable Amount in Tier",
        taxInTierCol: "Tax in Tier",
        statusCol: "Status",
        tierActiveBadge: "Applicable",
        tierHighestBadge: "Top Bracket",
        tierNotReached: "Not Reached",
        rielUnit: "KHR",
        usdUnit: "USD",
        aboveText: "Above",
        historySavedSuccess: "Successfully saved to calculation history!",
        deleteConfirm: "Are you sure you want to delete this record?",
        currencyToggleKHR: "Riel (KHR)",
        currencyToggleUSD: "Dollar (USD)",
        errorInvalidSalary: "Please enter a valid salary amount (must be non-negative).",
        errorCalculating: "An error occurred during calculation. Please try again."
    }
};

// Formatting helpers
function formatNumberKHR(amount) {
    if (isNaN(amount) || amount === null || amount === undefined) return "0";
    return Math.round(amount).toLocaleString('en-US');
}

function formatNumberUSD(amount) {
    if (isNaN(amount) || amount === null || amount === undefined) return "0.00";
    return Number(amount).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}

// Language Switcher
function switchLanguage(lang) {
    currentLanguage = lang;
    document.documentElement.lang = lang;
    document.documentElement.setAttribute('data-lang', lang);

    document.getElementById('btnLangKm').classList.toggle('active', lang === 'km');
    document.getElementById('btnLangEn').classList.toggle('active', lang === 'en');

    // Update all elements with data-km and data-en
    document.querySelectorAll('[data-km][data-en]').forEach(el => {
        el.innerText = lang === 'km' ? el.getAttribute('data-km') : el.getAttribute('data-en');
    });

    // Update placeholders
    const employeeInput = document.getElementById('inputEmployeeName');
    if (employeeInput) {
        employeeInput.placeholder = lang === 'km' ? 'ឧ. សុខ ចាន់ថុល' : 'e.g., Sok Chanthol';
    }

    // Refresh dynamic breakdown table text if result exists
    if (latestCalculationResult) {
        renderCalculationResult(latestCalculationResult);
    }
}

// Currency Switcher (USD / KHR)
function setCurrency(curr) {
    currentCurrency = curr;
    document.getElementById('currencyHiddenInput').value = curr;

    const btnKHR = document.getElementById('btnCurrencyKHR');
    const btnUSD = document.getElementById('btnCurrencyUSD');
    const unitBadge = document.getElementById('salaryUnitBadge');
    const benefitsUnitBadge = document.getElementById('benefitsUnitBadge');

    if (curr === 'USD') {
        btnUSD.classList.add('active');
        btnKHR.classList.remove('active');
        if (unitBadge) unitBadge.innerText = '$ USD';
        if (benefitsUnitBadge) benefitsUnitBadge.innerText = '$ USD';
    } else {
        btnKHR.classList.add('active');
        btnUSD.classList.remove('active');
        if (unitBadge) unitBadge.innerText = currentLanguage === 'km' ? 'រៀល' : 'KHR';
        if (benefitsUnitBadge) benefitsUnitBadge.innerText = currentLanguage === 'km' ? 'រៀល' : 'KHR';
    }

    // If there is already an amount, trigger recalculation
    const salaryVal = parseFloat(document.getElementById('inputBasicSalary').value);
    if (!isNaN(salaryVal) && salaryVal > 0) {
        calculateTax();
    }
}

// Core Tax Calculation via Ajax with Seamless Client-side Fallback
async function calculateTax() {
    const basicSalary = parseFloat(document.getElementById('inputBasicSalary').value) || 0;
    const additionalBenefits = parseFloat(document.getElementById('inputAdditionalBenefits').value) || 0;
    const exchangeRate = parseFloat(document.getElementById('inputExchangeRate').value) || 4034;
    const dependentsCount = parseInt(document.getElementById('inputDependents').value) || 0;
    const customDeduction = parseFloat(document.getElementById('inputCustomDeduction').value) || 0;
    const employeeName = document.getElementById('inputEmployeeName').value.trim();

    if (basicSalary < 0 || additionalBenefits < 0 || exchangeRate <= 0) {
        showToast(translations[currentLanguage].errorInvalidSalary, 'danger');
        return;
    }

    const payload = {
        employeeName: employeeName,
        currency: currentCurrency,
        basicSalary: basicSalary,
        additionalBenefits: additionalBenefits,
        exchangeRate: exchangeRate,
        dependentsCount: dependentsCount,
        customDeduction: customDeduction
    };

    const calcBtn = document.getElementById('btnCalculate');
    let originalBtnHtml = '';
    if (calcBtn) {
        originalBtnHtml = calcBtn.innerHTML;
        calcBtn.disabled = true;
        calcBtn.innerHTML = `<i class="fa-solid fa-spinner fa-spin me-1"></i> ${translations[currentLanguage].calculateBtn}...`;
    }

    try {
        let resultData = null;
        try {
            const response = await fetch('/Home/Calculate', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json'
                },
                body: JSON.stringify(payload)
            });

            if (response.ok) {
                const res = await response.json();
                if (res.success && res.data) {
                    resultData = res.data;
                }
            }
        } catch (fetchErr) {
            // Static hosting fallback (e.g. Cloudflare Pages)
            console.info("Using client-side calculation engine for static deployment:", fetchErr);
        }

        // If backend didn't respond or running on static hosting, calculate locally
        if (!resultData) {
            resultData = calculateTaxLocally(payload);
        }

        latestCalculationResult = resultData;
        renderCalculationResult(resultData);

        // Smooth scroll down to results on mobile devices
        if (window.innerWidth < 768) {
            const resultsCard = document.getElementById('resultsCardSection');
            if (resultsCard) {
                resultsCard.scrollIntoView({ behavior: 'smooth' });
            }
        }
    } catch (err) {
        console.error("Tax calculation error:", err);
        showToast(translations[currentLanguage].errorCalculating, 'danger');
    } finally {
        if (calcBtn) {
            calcBtn.disabled = false;
            calcBtn.innerHTML = originalBtnHtml;
        }
    }
}

// Pure Client-side Progressive Cambodia Tax Engine (Runs offline & on static hosting like Cloudflare Pages)
function calculateTaxLocally(payload) {
    const basicSalaryInput = Math.max(0, payload.basicSalary || 0);
    const additionalBenefitsInput = Math.max(0, payload.additionalBenefits || 0);
    const exchangeRate = payload.exchangeRate > 0 ? payload.exchangeRate : 4034;
    const dependentsCount = Math.max(0, Math.min(20, payload.dependentsCount || 0));
    const customDeductionInput = Math.max(0, payload.customDeduction || 0);
    const currency = payload.currency === 'USD' ? 'USD' : 'KHR';
    const defaultDependentReliefKHR = 150000;

    let basicSalaryKHR, basicSalaryUSD;
    let additionalBenefitsKHR, additionalBenefitsUSD;
    let customDeductionKHR, customDeductionUSD;

    if (currency === 'USD') {
        basicSalaryUSD = basicSalaryInput;
        basicSalaryKHR = Math.round(basicSalaryUSD * exchangeRate);

        additionalBenefitsUSD = additionalBenefitsInput;
        additionalBenefitsKHR = Math.round(additionalBenefitsUSD * exchangeRate);

        customDeductionUSD = customDeductionInput;
        customDeductionKHR = Math.round(customDeductionUSD * exchangeRate);
    } else {
        basicSalaryKHR = Math.round(basicSalaryInput);
        basicSalaryUSD = exchangeRate > 0 ? parseFloat((basicSalaryKHR / exchangeRate).toFixed(2)) : 0;

        additionalBenefitsKHR = Math.round(additionalBenefitsInput);
        additionalBenefitsUSD = exchangeRate > 0 ? parseFloat((additionalBenefitsKHR / exchangeRate).toFixed(2)) : 0;

        customDeductionKHR = Math.round(customDeductionInput);
        customDeductionUSD = exchangeRate > 0 ? parseFloat((customDeductionKHR / exchangeRate).toFixed(2)) : 0;
    }

    const grossSalaryKHR = basicSalaryKHR + additionalBenefitsKHR;
    const grossSalaryUSD = exchangeRate > 0 ? parseFloat((grossSalaryKHR / exchangeRate).toFixed(2)) : 0;

    const dependentReliefKHR = dependentsCount * defaultDependentReliefKHR;
    const dependentReliefUSD = exchangeRate > 0 ? parseFloat((dependentReliefKHR / exchangeRate).toFixed(2)) : 0;

    const totalDeductionsKHR = dependentReliefKHR + customDeductionKHR;
    const totalDeductionsUSD = exchangeRate > 0 ? parseFloat((totalDeductionsKHR / exchangeRate).toFixed(2)) : 0;

    const taxableSalaryKHR = Math.max(0, grossSalaryKHR - totalDeductionsKHR);
    const taxableSalaryUSD = exchangeRate > 0 ? parseFloat((taxableSalaryKHR / exchangeRate).toFixed(2)) : 0;

    const brackets = [
        { tierNumber: 1, minSalary: 0, maxSalary: 1500000, ratePercent: 0, rangeKhmer: "0 – 1,500,000", rangeEnglish: "0 – 1,500,000" },
        { tierNumber: 2, minSalary: 1500000, maxSalary: 2000000, ratePercent: 5, rangeKhmer: "1,500,001 – 2,000,000", rangeEnglish: "1,500,001 – 2,000,000" },
        { tierNumber: 3, minSalary: 2000000, maxSalary: 8500000, ratePercent: 10, rangeKhmer: "2,000,001 – 8,500,000", rangeEnglish: "2,000,001 – 8,500,000" },
        { tierNumber: 4, minSalary: 8500000, maxSalary: 12500000, ratePercent: 15, rangeKhmer: "8,500,001 – 12,500,000", rangeEnglish: "8,500,001 – 12,500,000" },
        { tierNumber: 5, minSalary: 12500000, maxSalary: null, ratePercent: 20, rangeKhmer: "លើសពី 12,500,000", rangeEnglish: "Above 12,500,000" }
    ];

    let totalTaxKHR = 0;
    let highestTierNumber = 1;
    const breakdowns = [];

    brackets.forEach(bracket => {
        const lowerBound = bracket.minSalary;
        const upperBound = bracket.maxSalary;
        const rateFraction = bracket.ratePercent / 100;

        let taxableInBracketKHR = 0;
        if (taxableSalaryKHR > lowerBound) {
            if (upperBound !== null && upperBound !== undefined) {
                taxableInBracketKHR = Math.min(taxableSalaryKHR, upperBound) - lowerBound;
            } else {
                taxableInBracketKHR = taxableSalaryKHR - lowerBound;
            }
        }
        taxableInBracketKHR = Math.max(0, taxableInBracketKHR);
        const taxInBracketKHR = Math.round(taxableInBracketKHR * rateFraction);
        totalTaxKHR += taxInBracketKHR;

        const isApplicable = taxableSalaryKHR > lowerBound || (lowerBound === 0 && taxableSalaryKHR === 0);
        if (isApplicable) {
            highestTierNumber = bracket.tierNumber;
        }

        const taxableInBracketUSD = exchangeRate > 0 ? parseFloat((taxableInBracketKHR / exchangeRate).toFixed(2)) : 0;
        const taxInBracketUSD = exchangeRate > 0 ? parseFloat((taxInBracketKHR / exchangeRate).toFixed(2)) : 0;

        breakdowns.push({
            tierNumber: bracket.tierNumber,
            rangeDisplayKhmer: bracket.rangeKhmer,
            rangeDisplayEnglish: bracket.rangeEnglish,
            ratePercent: bracket.ratePercent,
            minSalary: bracket.minSalary,
            maxSalary: bracket.maxSalary,
            taxableAmountInBracketKHR: taxableInBracketKHR,
            taxableAmountInBracketUSD: taxableInBracketUSD,
            taxAmountInBracketKHR: taxInBracketKHR,
            taxAmountInBracketUSD: taxInBracketUSD,
            isApplicable: isApplicable,
            isCurrentHighestTier: false
        });
    });

    const highestTierBreakdown = breakdowns.find(b => b.tierNumber === highestTierNumber) || breakdowns[0];
    if (highestTierBreakdown) {
        highestTierBreakdown.isCurrentHighestTier = true;
    }

    const totalTaxUSD = exchangeRate > 0 ? parseFloat((totalTaxKHR / exchangeRate).toFixed(2)) : 0;
    const netSalaryKHR = Math.max(0, grossSalaryKHR - totalTaxKHR);
    const netSalaryUSD = exchangeRate > 0 ? parseFloat((netSalaryKHR / exchangeRate).toFixed(2)) : 0;
    const effectiveTaxRate = grossSalaryKHR > 0 ? parseFloat(((totalTaxKHR / grossSalaryKHR) * 100).toFixed(2)) : 0;

    const firstPaymentKHR = Math.round(basicSalaryKHR / 2);
    const firstPaymentUSD = exchangeRate > 0 ? parseFloat((firstPaymentKHR / exchangeRate).toFixed(2)) : 0;
    const secondPaymentKHR = Math.max(0, netSalaryKHR - firstPaymentKHR);
    const secondPaymentUSD = exchangeRate > 0 ? parseFloat((secondPaymentKHR / exchangeRate).toFixed(2)) : 0;
    const secondPaymentUSDWhole = exchangeRate > 0 ? Math.round(secondPaymentKHR / exchangeRate) : 0;
    const topTaxRatePercent = highestTierBreakdown ? highestTierBreakdown.ratePercent : 0;

    const dateStr = new Date().toISOString().slice(0, 10).replace(/-/g, '');
    const referenceNumber = `TAX-${dateStr}-${Math.floor(1000 + Math.random() * 9000)}`;

    return {
        referenceNumber: referenceNumber,
        calculationDate: new Date().toISOString(),
        employeeName: payload.employeeName || 'General Employee',
        inputCurrency: currency,
        exchangeRate: exchangeRate,
        inputBasicSalary: basicSalaryInput,
        inputAdditionalBenefits: additionalBenefitsInput,
        dependentsCount: dependentsCount,
        dependentReliefPerPersonKHR: defaultDependentReliefKHR,
        inputCustomDeduction: customDeductionInput,

        basicSalaryKHR: basicSalaryKHR,
        basicSalaryUSD: basicSalaryUSD,
        additionalBenefitsKHR: additionalBenefitsKHR,
        additionalBenefitsUSD: additionalBenefitsUSD,
        grossSalaryKHR: grossSalaryKHR,
        grossSalaryUSD: grossSalaryUSD,

        dependentReliefKHR: dependentReliefKHR,
        dependentReliefUSD: dependentReliefUSD,
        customDeductionKHR: customDeductionKHR,
        customDeductionUSD: customDeductionUSD,
        totalDeductionsKHR: totalDeductionsKHR,
        totalDeductionsUSD: totalDeductionsUSD,

        taxableSalaryKHR: taxableSalaryKHR,
        taxableSalaryUSD: taxableSalaryUSD,

        monthlyTaxKHR: totalTaxKHR,
        monthlyTaxUSD: totalTaxUSD,
        netSalaryKHR: netSalaryKHR,
        netSalaryUSD: netSalaryUSD,
        effectiveTaxRate: effectiveTaxRate,
        topTaxRatePercent: topTaxRatePercent,

        firstPaymentKHR: firstPaymentKHR,
        firstPaymentUSD: firstPaymentUSD,
        secondPaymentKHR: secondPaymentKHR,
        secondPaymentUSD: secondPaymentUSD,
        secondPaymentUSDWhole: secondPaymentUSDWhole,

        bracketBreakdowns: breakdowns,
        notes: payload.notes || '',
        highestTierNameKhmer: highestTierBreakdown ? highestTierBreakdown.rangeDisplayKhmer : '',
        highestTierNameEnglish: highestTierBreakdown ? highestTierBreakdown.rangeDisplayEnglish : ''
    };
}

// Render Results on UI
function renderCalculationResult(data) {
    const resultsSection = document.getElementById('resultsCardSection');
    const screenshotCard = document.getElementById('screenshotResultCard');
    
    if (resultsSection) {
        resultsSection.classList.remove('d-none');
        resultsSection.classList.add('animate-fade-in');
    }
    if (screenshotCard) {
        screenshotCard.classList.remove('d-none');
        screenshotCard.classList.add('animate-fade-in');
    }

    const rielUnit = currentLanguage === 'km' ? 'រៀល' : 'KHR';
    const usdUnit = currentLanguage === 'km' ? 'ដុល្លារ' : 'USD';

    // Populate Screenshot-Style Result Card
    const scBasic = document.getElementById('scResBasicSalary');
    if (scBasic) scBasic.innerText = `${formatNumberKHR(data.basicSalaryKHR)} ${rielUnit}`;

    const scOvertime = document.getElementById('scResOvertime');
    if (scOvertime) scOvertime.innerText = `${formatNumberKHR(data.additionalBenefitsKHR)} ${rielUnit}`;

    const scTotalGross = document.getElementById('scResTotalGross');
    if (scTotalGross) scTotalGross.innerText = `${formatNumberKHR(data.grossSalaryKHR)} ${rielUnit}`;

    const scTaxRate = document.getElementById('scResTaxRate');
    if (scTaxRate) scTaxRate.innerText = `${data.topTaxRatePercent}%`;

    const scTaxAmount = document.getElementById('scResTaxAmount');
    if (scTaxAmount) scTaxAmount.innerText = `${formatNumberKHR(data.monthlyTaxKHR)} ${rielUnit}`;

    const scFirstPay = document.getElementById('scResFirstPayment');
    if (scFirstPay) scFirstPay.innerText = `${formatNumberKHR(data.firstPaymentKHR)} ${rielUnit}`;

    const scSecondPayKHR = document.getElementById('scResSecondPaymentKHR');
    if (scSecondPayKHR) scSecondPayKHR.innerText = `${formatNumberKHR(data.secondPaymentKHR)} ${rielUnit}`;

    const scSecondPayUSD = document.getElementById('scResSecondPaymentUSD');
    if (scSecondPayUSD) scSecondPayUSD.innerText = `${formatNumberKHR(data.secondPaymentUSDWhole)} ${usdUnit}`;

    const scSummary = document.getElementById('scEffectiveRateSummary');
    if (scSummary) scSummary.innerText = `${currentLanguage === 'km' ? 'អត្រាជាក់ស្តែង:' : 'Effective Rate:'} ${data.effectiveTaxRate.toFixed(2)}%`;

    // KPI Values
    document.getElementById('resGrossKHR').innerText = formatNumberKHR(data.grossSalaryKHR) + ' ៛';
    document.getElementById('resGrossUSD').innerText = '$' + formatNumberUSD(data.grossSalaryUSD);

    document.getElementById('resTaxableKHR').innerText = formatNumberKHR(data.taxableSalaryKHR) + ' ៛';
    document.getElementById('resTaxableUSD').innerText = '$' + formatNumberUSD(data.taxableSalaryUSD);

    document.getElementById('resTaxKHR').innerText = formatNumberKHR(data.monthlyTaxKHR) + ' ៛';
    document.getElementById('resTaxUSD').innerText = '$' + formatNumberUSD(data.monthlyTaxUSD);

    document.getElementById('resNetKHR').innerText = formatNumberKHR(data.netSalaryKHR) + ' ៛';
    document.getElementById('resNetUSD').innerText = '$' + formatNumberUSD(data.netSalaryUSD);

    document.getElementById('resEffectiveRate').innerText = data.effectiveTaxRate.toFixed(2) + '%';
    document.getElementById('resRateProgressBar').style.width = Math.min(100, data.effectiveTaxRate * 4) + '%';

    // Highlight Reference Table Rows
    const tableRows = document.querySelectorAll('#referenceBracketTable tbody tr');
    tableRows.forEach(tr => {
        const tier = parseInt(tr.getAttribute('data-tier'));
        tr.classList.remove('row-applicable', 'row-highest-tier');
        const badgeSpan = tr.querySelector('.tier-badge-placeholder');
        if (badgeSpan) badgeSpan.innerHTML = '';

        const tierData = data.bracketBreakdowns.find(b => b.tierNumber === tier);
        if (tierData && tierData.isApplicable) {
            tr.classList.add('row-applicable');
            if (tierData.isCurrentHighestTier) {
                tr.classList.add('row-highest-tier');
                if (badgeSpan) {
                    badgeSpan.innerHTML = `<span class="badge bg-success ms-1"><i class="fa-solid fa-check"></i> ${currentLanguage === 'km' ? 'កម្រិតខ្ពស់បំផុត' : 'Top Tier'}</span>`;
                }
            } else {
                if (badgeSpan) {
                    badgeSpan.innerHTML = `<span class="badge bg-light text-success border ms-1"><i class="fa-solid fa-check-circle"></i></span>`;
                }
            }
        }
    });

    // Populate Progressive Bracket Breakdown Table
    const breakdownTbody = document.getElementById('progressiveBreakdownTbody');
    if (breakdownTbody && data.bracketBreakdowns) {
        breakdownTbody.innerHTML = '';

        data.bracketBreakdowns.forEach(item => {
            const tr = document.createElement('tr');
            if (item.isCurrentHighestTier) {
                tr.classList.add('table-success', 'fw-bold');
            } else if (item.isApplicable) {
                tr.classList.add('table-light');
            }

            const rangeText = currentLanguage === 'km' ? item.rangeDisplayKhmer : item.rangeDisplayEnglish;
            let statusBadge = `<span class="badge bg-secondary-subtle text-muted">${translations[currentLanguage].tierNotReached}</span>`;

            if (item.isCurrentHighestTier) {
                statusBadge = `<span class="badge bg-success"><i class="fa-solid fa-star me-1"></i>${translations[currentLanguage].tierHighestBadge}</span>`;
            } else if (item.isApplicable) {
                statusBadge = `<span class="badge bg-success-subtle text-success border border-success-subtle"><i class="fa-solid fa-check me-1"></i>${translations[currentLanguage].tierActiveBadge}</span>`;
            }

            tr.innerHTML = `
                <td>
                    <span class="badge bg-dark rounded-pill me-1">T${item.tierNumber}</span>
                    <span>${rangeText}</span>
                </td>
                <td class="text-center"><span class="badge bg-primary-subtle text-primary fw-bold">${item.ratePercent}%</span></td>
                <td class="text-end font-monospace">${formatNumberKHR(item.taxableAmountInBracketKHR)} ៛ <small class="text-muted d-block">($${formatNumberUSD(item.taxableAmountInBracketUSD)})</small></td>
                <td class="text-end font-monospace text-danger fw-bold">${formatNumberKHR(item.taxAmountInBracketKHR)} ៛ <small class="text-muted d-block">($${formatNumberUSD(item.taxAmountInBracketUSD)})</small></td>
                <td class="text-center">${statusBadge}</td>
            `;

            breakdownTbody.appendChild(tr);
        });
    }
}

// Reset Form
function resetForm() {
    document.getElementById('inputBasicSalary').value = '';
    document.getElementById('inputAdditionalBenefits').value = '';
    document.getElementById('inputExchangeRate').value = '4034';
    document.getElementById('inputDependents').value = '0';
    document.getElementById('inputCustomDeduction').value = '0';
    document.getElementById('inputEmployeeName').value = '';

    latestCalculationResult = null;

    const resultsSection = document.getElementById('resultsCardSection');
    if (resultsSection) {
        resultsSection.classList.add('d-none');
    }

    const scBasic = document.getElementById('scResBasicSalary');
    if (scBasic) scBasic.innerText = '0 ៛';
    const scOvertime = document.getElementById('scResOvertime');
    if (scOvertime) scOvertime.innerText = '0 ៛';
    const scTotalGross = document.getElementById('scResTotalGross');
    if (scTotalGross) scTotalGross.innerText = '0 ៛';
    const scTaxRate = document.getElementById('scResTaxRate');
    if (scTaxRate) scTaxRate.innerText = '0%';
    const scTaxAmount = document.getElementById('scResTaxAmount');
    if (scTaxAmount) scTaxAmount.innerText = '0 ៛';
    const scFirstPay = document.getElementById('scResFirstPayment');
    if (scFirstPay) scFirstPay.innerText = '0 ៛';
    const scSecondPayKHR = document.getElementById('scResSecondPaymentKHR');
    if (scSecondPayKHR) scSecondPayKHR.innerText = '0 ៛';
    const scSecondPayUSD = document.getElementById('scResSecondPaymentUSD');
    if (scSecondPayUSD) scSecondPayUSD.innerText = '0 ដុល្លារ';

    // Reset Table Highlights
    const tableRows = document.querySelectorAll('#referenceBracketTable tbody tr');
    tableRows.forEach(tr => {
        tr.classList.remove('row-applicable', 'row-highest-tier');
        const badgeSpan = tr.querySelector('.tier-badge-placeholder');
        if (badgeSpan) badgeSpan.innerHTML = '';
    });

    document.getElementById('inputBasicSalary').focus();
}

// Save Current Calculation to Database or LocalStorage History
async function saveCalculationHistory() {
    if (!latestCalculationResult) {
        showToast(currentLanguage === 'km' ? 'សូមគណនាពន្ធជាមុនសិន!' : 'Please calculate tax first!', 'warning');
        return;
    }

    const payload = {
        employeeName: latestCalculationResult.employeeName,
        currency: latestCalculationResult.inputCurrency,
        basicSalary: latestCalculationResult.inputBasicSalary,
        additionalBenefits: latestCalculationResult.inputAdditionalBenefits,
        exchangeRate: latestCalculationResult.exchangeRate,
        dependentsCount: latestCalculationResult.dependentsCount,
        customDeduction: latestCalculationResult.inputCustomDeduction,
        notes: latestCalculationResult.notes
    };

    let savedBackend = false;
    try {
        const response = await fetch('/Home/SaveHistory', {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify(payload)
        });

        if (response.ok) {
            const res = await response.json();
            if (res.success) {
                savedBackend = true;
                showToast(`${translations[currentLanguage].historySavedSuccess} (Ref: ${res.referenceNumber})`, 'success');
            }
        }
    } catch (e) {
        // Fallback to client-side localStorage
    }

    if (!savedBackend) {
        try {
            const historyList = JSON.parse(localStorage.getItem('cambodia_tax_history') || '[]');
            const historyItem = {
                id: Date.now(),
                referenceNumber: latestCalculationResult.referenceNumber,
                calculationDate: latestCalculationResult.calculationDate || new Date().toISOString(),
                employeeName: latestCalculationResult.employeeName,
                inputCurrency: latestCalculationResult.inputCurrency,
                inputBasicSalary: latestCalculationResult.inputBasicSalary,
                inputAdditionalBenefits: latestCalculationResult.inputAdditionalBenefits,
                exchangeRate: latestCalculationResult.exchangeRate,
                dependentsCount: latestCalculationResult.dependentsCount,
                grossSalaryKHR: latestCalculationResult.grossSalaryKHR,
                monthlyTaxKHR: latestCalculationResult.monthlyTaxKHR,
                monthlyTaxUSD: latestCalculationResult.monthlyTaxUSD
            };
            historyList.unshift(historyItem);
            // keep up to 100 entries
            if (historyList.length > 100) historyList.pop();
            localStorage.setItem('cambodia_tax_history', JSON.stringify(historyList));
            showToast(`${translations[currentLanguage].historySavedSuccess} (Ref: ${historyItem.referenceNumber})`, 'success');
        } catch (storageErr) {
            console.error("Local storage error:", storageErr);
            showToast('Error saving history locally.', 'danger');
        }
    }
}

// Load History Records into History Modal
async function loadCalculationHistory() {
    const search = (document.getElementById('historySearchInput')?.value || '').toLowerCase().trim();
    const fromDate = document.getElementById('historyFromDate')?.value || '';

    const tbody = document.getElementById('historyTableBody');
    if (!tbody) return;

    tbody.innerHTML = `<tr><td colspan="7" class="text-center py-4 text-muted"><i class="fa-solid fa-spinner fa-spin me-2"></i> កំពុងផ្ទុកទិន្នន័យ...</td></tr>`;

    let historyRecords = null;

    try {
        let url = `/Home/GetHistory?search=${encodeURIComponent(search)}`;
        if (fromDate) url += `&fromDate=${encodeURIComponent(fromDate)}`;

        const response = await fetch(url);
        if (response.ok) {
            const res = await response.json();
            if (res.success && Array.isArray(res.data)) {
                historyRecords = res.data;
            }
        }
    } catch (err) {
        // Fallback to client-side localStorage
    }

    if (historyRecords === null) {
        try {
            let localList = JSON.parse(localStorage.getItem('cambodia_tax_history') || '[]');
            if (search) {
                localList = localList.filter(item => 
                    (item.employeeName && item.employeeName.toLowerCase().includes(search)) ||
                    (item.referenceNumber && item.referenceNumber.toLowerCase().includes(search))
                );
            }
            if (fromDate) {
                localList = localList.filter(item => {
                    const d = item.calculationDate ? item.calculationDate.slice(0, 10) : '';
                    return d >= fromDate;
                });
            }
            historyRecords = localList;
        } catch (e) {
            historyRecords = [];
        }
    }

    if (historyRecords && historyRecords.length > 0) {
        tbody.innerHTML = '';
        historyRecords.forEach(item => {
            const dateStr = new Date(item.calculationDate).toLocaleString('km-KH', { dateStyle: 'short', timeStyle: 'short' });
            const tr = document.createElement('tr');
            tr.innerHTML = `
                <td class="small text-muted">${dateStr}</td>
                <td><span class="badge bg-secondary-subtle text-dark border font-monospace">${item.referenceNumber}</span></td>
                <td class="fw-bold">${item.employeeName || 'General Employee'}</td>
                <td class="font-monospace">${formatNumberKHR(item.grossSalaryKHR)} ៛</td>
                <td class="font-monospace text-danger fw-bold">${formatNumberKHR(item.monthlyTaxKHR)} ៛</td>
                <td class="font-monospace text-danger small">$${formatNumberUSD(item.monthlyTaxUSD)}</td>
                <td class="text-center">
                    <button type="button" class="btn btn-sm btn-outline-primary me-1" onclick="viewHistoryItem(${JSON.stringify(item).replace(/"/g, '&quot;')})" title="View Details">
                        <i class="fa-solid fa-eye"></i>
                    </button>
                    <button type="button" class="btn btn-sm btn-outline-danger" onclick="deleteHistoryItem(${item.id})" title="Delete">
                        <i class="fa-solid fa-trash"></i>
                    </button>
                </td>
            `;
            tbody.appendChild(tr);
        });
    } else {
        tbody.innerHTML = `<tr><td colspan="7" class="text-center py-4 text-muted"><i class="fa-solid fa-inbox fs-4 d-block mb-2"></i> មិនមានទិន្នន័យប្រវត្តិគណនាទេ (No history found)</td></tr>`;
    }
}

function filterHistoryDebounced() {
    clearTimeout(historyDebounceTimer);
    historyDebounceTimer = setTimeout(loadCalculationHistory, 300);
}

function resetHistoryFilters() {
    const searchInput = document.getElementById('historySearchInput');
    const dateInput = document.getElementById('historyFromDate');
    if (searchInput) searchInput.value = '';
    if (dateInput) dateInput.value = '';
    loadCalculationHistory();
}

async function deleteHistoryItem(id) {
    if (!confirm(translations[currentLanguage].deleteConfirm)) return;

    let deletedBackend = false;
    try {
        const response = await fetch(`/Home/DeleteHistory?id=${id}`, { method: 'POST' });
        if (response.ok) {
            const res = await response.json();
            if (res.success) {
                deletedBackend = true;
            }
        }
    } catch (err) {
        // local storage fallback
    }

    try {
        let localList = JSON.parse(localStorage.getItem('cambodia_tax_history') || '[]');
        localList = localList.filter(item => item.id != id);
        localStorage.setItem('cambodia_tax_history', JSON.stringify(localList));
    } catch (e) {}

    showToast('កំណត់ត្រាត្រូវបានលុប (Deleted)', 'success');
    loadCalculationHistory();
}

// Populate and launch history item view
function viewHistoryItem(item) {
    // Hide history modal and switch back to calculator with item inputs
    const historyModalEl = document.getElementById('historyModal');
    const historyModal = bootstrap.Modal.getInstance(historyModalEl);
    if (historyModal) historyModal.hide();

    setCurrency(item.inputCurrency || 'KHR');
    document.getElementById('inputBasicSalary').value = item.inputBasicSalary;
    document.getElementById('inputAdditionalBenefits').value = item.inputAdditionalBenefits || 0;
    document.getElementById('inputExchangeRate').value = item.exchangeRate || 4034;
    document.getElementById('inputDependents').value = item.dependentsCount || 0;
    document.getElementById('inputEmployeeName').value = item.employeeName || '';

    calculateTax();
}

// Print Official Tax Slip (Modal + Window.print)
function openPrintSlip() {
    if (!latestCalculationResult) {
        showToast(currentLanguage === 'km' ? 'សូមគណនាពន្ធជាមុនសិន!' : 'Please calculate tax first!', 'warning');
        return;
    }

    const data = latestCalculationResult;
    const slipArea = document.getElementById('printableTaxSlipArea');
    if (!slipArea) return;

    const formattedDate = new Date(data.calculationDate).toLocaleDateString('km-KH', { year: 'numeric', month: 'long', day: 'numeric' });

    slipArea.innerHTML = `
        <div class="official-tax-slip">
            <!-- Header -->
            <div class="text-center border-bottom pb-3 mb-3">
                <div class="fs-6 fw-bold text-success-dark">ព្រះរាជាណាចក្រកម្ពុជា</div>
                <div class="small fw-semibold text-muted">ជាតិ សាសនា ព្រះមហាក្សត្រ</div>
                <div class="fs-5 fw-bold text-success mt-2">បង្កាន់ដៃគណនាពន្ធលើប្រាក់បៀវត្សប្រចាំខែ</div>
                <div class="small text-muted">MONTHLY TAX ON SALARY CALCULATION SLIP</div>
                <div class="badge bg-secondary-subtle text-dark border mt-2">លេខយោង / Ref: ${data.referenceNumber}</div>
            </div>

            <!-- Employee & Rate info -->
            <div class="row g-2 mb-3 small">
                <div class="col-6">
                    <div><strong>ឈ្មោះបុគ្គលិក:</strong> ${data.employeeName}</div>
                    <div><strong>កាលបរិច្ឆេទ:</strong> ${formattedDate}</div>
                </div>
                <div class="col-6 text-end">
                    <div><strong>អត្រាប្តូរប្រាក់:</strong> 1 USD = ${formatNumberKHR(data.exchangeRate)} ៛</div>
                    <div><strong>បន្ទុកកាត់បន្ថយ:</strong> ${data.dependentsCount} នាក់ (${formatNumberKHR(data.dependentReliefKHR)} ៛)</div>
                </div>
            </div>

            <!-- Financial Summary Table -->
            <table class="table table-bordered table-sm mb-3">
                <thead class="table-light">
                    <tr>
                        <th>បរិយាយ / Description</th>
                        <th class="text-end" style="width: 30%;">ប្រាក់រៀល (KHR)</th>
                        <th class="text-end" style="width: 25%;">ប្រាក់ដុល្លារ (USD)</th>
                    </tr>
                </thead>
                <tbody>
                    <tr>
                        <td>ប្រាក់បៀវត្សមូលដ្ឋាន (Basic Salary)</td>
                        <td class="text-end font-monospace">${formatNumberKHR(data.basicSalaryKHR)} ៛</td>
                        <td class="text-end font-monospace">$${formatNumberUSD(data.basicSalaryUSD)}</td>
                    </tr>
                    <tr>
                        <td>ប្រាក់ម៉ោងបន្ថែម / ប្រាក់បន្ថែម (Benefits / Overtime)</td>
                        <td class="text-end font-monospace">${formatNumberKHR(data.additionalBenefitsKHR)} ៛</td>
                        <td class="text-end font-monospace">$${formatNumberUSD(data.additionalBenefitsUSD)}</td>
                    </tr>
                    <tr class="fw-bold table-light">
                        <td>ប្រាក់បៀវត្សសរុប (Gross Salary)</td>
                        <td class="text-end font-monospace">${formatNumberKHR(data.grossSalaryKHR)} ៛</td>
                        <td class="text-end font-monospace">$${formatNumberUSD(data.grossSalaryUSD)}</td>
                    </tr>
                    <tr>
                        <td>ការកាត់បន្ថយបន្ទុក (Deductions & Allowances)</td>
                        <td class="text-end font-monospace text-muted">-${formatNumberKHR(data.totalDeductionsKHR)} ៛</td>
                        <td class="text-end font-monospace text-muted">-$${formatNumberUSD(data.totalDeductionsUSD)}</td>
                    </tr>
                    <tr class="fw-bold">
                        <td>ប្រាក់បៀវត្សជាប់ពន្ធ (Taxable Salary)</td>
                        <td class="text-end font-monospace text-primary">${formatNumberKHR(data.taxableSalaryKHR)} ៛</td>
                        <td class="text-end font-monospace text-primary">$${formatNumberUSD(data.taxableSalaryUSD)}</td>
                    </tr>
                    <tr class="fw-bold table-danger text-danger">
                        <td>ពន្ធលើប្រាក់បៀវត្សត្រូវបង់ (Monthly Tax Payable)</td>
                        <td class="text-end font-monospace fs-6">${formatNumberKHR(data.monthlyTaxKHR)} ៛</td>
                        <td class="text-end font-monospace fs-6">$${formatNumberUSD(data.monthlyTaxUSD)}</td>
                    </tr>
                    <tr class="fw-bold table-success text-success">
                        <td>ប្រាក់បៀវត្សសុទ្ធទទួលបាន (Net Salary After Tax)</td>
                        <td class="text-end font-monospace fs-6">${formatNumberKHR(data.netSalaryKHR)} ៛</td>
                        <td class="text-end font-monospace fs-6">$${formatNumberUSD(data.netSalaryUSD)}</td>
                    </tr>
                </tbody>
            </table>

            <div class="d-flex justify-content-between small text-muted mt-4 pt-4 border-top">
                <div class="text-center" style="width: 200px;">
                    <div>ហត្ថលេខាអ្នកគណនា</div>
                    <div class="mt-4 pt-3 border-bottom"></div>
                </div>
                <div class="text-center" style="width: 200px;">
                    <div>ហត្ថលេខាបុគ្គលិក</div>
                    <div class="mt-4 pt-3 border-bottom"></div>
                </div>
            </div>
        </div>
    `;

    const printModal = new bootstrap.Modal(document.getElementById('printSlipModal'));
    printModal.show();
}

function executePrint() {
    window.print();
}

// Export Results to Excel (.xlsx) using SheetJS
function exportToExcel() {
    if (!latestCalculationResult) {
        showToast(currentLanguage === 'km' ? 'សូមគណនាពន្ធជាមុនសិន!' : 'Please calculate tax first!', 'warning');
        return;
    }

    if (typeof XLSX === 'undefined') {
        showToast('SheetJS library is loading...', 'info');
        return;
    }

    const data = latestCalculationResult;

    // Build worksheet data rows
    const wsData = [
        ["CAMBODIA MONTHLY TAX ON SALARY CALCULATION REPORT"],
        ["Reference No:", data.referenceNumber, "Date:", new Date(data.calculationDate).toLocaleString()],
        ["Employee Name:", data.employeeName, "Exchange Rate (KHR/USD):", data.exchangeRate],
        ["Dependents:", data.dependentsCount, "Currency:", data.inputCurrency],
        [],
        ["FINANCIAL SUMMARY", "", ""],
        ["Item", "Amount (KHR)", "Amount (USD)"],
        ["Basic Salary", data.basicSalaryKHR, data.basicSalaryUSD],
        ["Additional Benefits", data.additionalBenefitsKHR, data.additionalBenefitsUSD],
        ["Total Gross Salary", data.grossSalaryKHR, data.grossSalaryUSD],
        ["Total Deductions (Dependents & Relief)", data.totalDeductionsKHR, data.totalDeductionsUSD],
        ["Taxable Salary Base", data.taxableSalaryKHR, data.taxableSalaryUSD],
        ["Monthly Tax on Salary", data.monthlyTaxKHR, data.monthlyTaxUSD],
        ["Net Salary After Tax", data.netSalaryKHR, data.netSalaryUSD],
        ["Effective Tax Rate", data.effectiveTaxRate + "%", ""],
        [],
        ["PROGRESSIVE TAX BRACKET BREAKDOWN", "", "", "", ""],
        ["Tier #", "Bracket Range (KHR)", "Tax Rate (%)", "Taxable in Tier (KHR)", "Tax in Tier (KHR)"]
    ];

    data.bracketBreakdowns.forEach(b => {
        wsData.push([
            "Tier " + b.tierNumber,
            b.rangeDisplayKhmer,
            b.ratePercent + "%",
            b.taxableAmountInBracketKHR,
            b.taxAmountInBracketKHR
        ]);
    });

    const wb = XLSX.utils.book_new();
    const ws = XLSX.utils.aoa_to_sheet(wsData);

    // Column widths
    ws['!cols'] = [
        { wch: 35 },
        { wch: 25 },
        { wch: 20 },
        { wch: 25 },
        { wch: 20 }
    ];

    XLSX.utils.book_append_sheet(wb, ws, "Tax_Calculation");
    XLSX.writeFile(wb, `Cambodia_Tax_${data.referenceNumber}.xlsx`);

    showToast('ទាញយកឯកសារ Excel បានជោគជ័យ!', 'success');
}

// Bootstrap Toast Notification
function showToast(message, type = 'success') {
    const container = document.getElementById('toastContainer');
    if (!container) return;

    const toastId = 'toast-' + Date.now();
    const bgClass = type === 'success' ? 'bg-success' : (type === 'danger' ? 'bg-danger' : (type === 'warning' ? 'bg-warning text-dark' : 'bg-primary'));
    const iconClass = type === 'success' ? 'fa-circle-check' : (type === 'danger' ? 'fa-circle-exclamation' : 'fa-bell');

    const toastEl = document.createElement('div');
    toastEl.className = `toast align-items-center text-white ${bgClass} border-0 show shadow`;
    toastEl.id = toastId;
    toastEl.setAttribute('role', 'alert');
    toastEl.setAttribute('aria-live', 'assertive');
    toastEl.setAttribute('aria-atomic', 'true');

    toastEl.innerHTML = `
        <div class="d-flex">
            <div class="toast-body d-flex align-items-center gap-2">
                <i class="fa-solid ${iconClass}"></i>
                <span>${message}</span>
            </div>
            <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast" aria-label="Close"></button>
        </div>
    `;

    container.appendChild(toastEl);
    setTimeout(() => {
        toastEl.remove();
    }, 4000);
}

// Initialization on DOM Ready
document.addEventListener('DOMContentLoaded', () => {
    // Add toast container to document body if not present
    if (!document.getElementById('toastContainer')) {
        const toastBox = document.createElement('div');
        toastBox.id = 'toastContainer';
        toastBox.className = 'toast-container position-fixed bottom-0 end-0 p-3';
        toastBox.style.zIndex = '1100';
        document.body.appendChild(toastBox);
    }

    // Set default currency
    setCurrency('KHR');

    // Check if loaded from a Test Case in test-cases.html
    const testCaseRaw = localStorage.getItem("load_test_case");
    if (testCaseRaw) {
        localStorage.removeItem("load_test_case");
        try {
            const tc = JSON.parse(testCaseRaw);
            if (tc.currency) setCurrency(tc.currency);
            if (document.getElementById('inputBasicSalary')) document.getElementById('inputBasicSalary').value = tc.basicSalary !== undefined ? tc.basicSalary : 0;
            if (document.getElementById('inputAdditionalBenefits')) document.getElementById('inputAdditionalBenefits').value = tc.additionalBenefits !== undefined ? tc.additionalBenefits : 0;
            if (document.getElementById('inputExchangeRate')) document.getElementById('inputExchangeRate').value = tc.exchangeRate || 4034;
            if (document.getElementById('inputDependents')) document.getElementById('inputDependents').value = tc.dependentsCount || 0;
            if (document.getElementById('inputCustomDeduction')) document.getElementById('inputCustomDeduction').value = tc.customDeduction || 0;
        } catch (e) {}
    }

    // Auto calculate on 'Enter' key in numeric inputs
    ['inputBasicSalary', 'inputAdditionalBenefits', 'inputExchangeRate'].forEach(id => {
        const el = document.getElementById(id);
        if (el) {
            el.addEventListener('keydown', (e) => {
                if (e.key === 'Enter') {
                    e.preventDefault();
                    calculateTax();
                }
            });
        }
    });
});
