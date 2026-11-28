/* ===================================================================
   Cambodia 5% Annual Allowance / Indemnity Calculator Controller
   =================================================================== */

let fivePercentCurrency = 'KHR';
let fivePercentResult = null;

const monthKhmerNames = [
    "មករា", "កុម្ភៈ", "មីនា", "មេសា",
    "ឧសភា", "មិថុនា", "កក្កដា", "សីហា",
    "កញ្ញា", "តុលា", "វិច្ឆិកា", "ធ្នូ"
];

const monthEnglishNames = [
    "January", "February", "March", "April",
    "May", "June", "July", "August",
    "September", "October", "November", "December"
];

document.addEventListener('DOMContentLoaded', function () {
    initializeMonthsTable();
    calculateFivePercent();
});

function setFiveCurrency(curr) {
    fivePercentCurrency = curr;
    document.getElementById('fiveCurrencyInput').value = curr;

    const btnKHR = document.getElementById('btnFiveCurrKHR');
    const btnUSD = document.getElementById('btnFiveCurrUSD');
    const basicUnit = document.getElementById('fiveBasicUnit');
    const otUnit = document.getElementById('fiveOtUnit');

    if (curr === 'USD') {
        btnUSD.classList.add('active');
        btnKHR.classList.remove('active');
        if (basicUnit) basicUnit.innerText = '$ USD';
        if (otUnit) otUnit.innerText = '$ USD';
    } else {
        btnKHR.classList.add('active');
        btnUSD.classList.remove('active');
        if (basicUnit) basicUnit.innerText = 'រៀល';
        if (otUnit) otUnit.innerText = 'រៀល';
    }

    calculateFivePercent();
}

function initializeMonthsTable() {
    const tbody = document.getElementById('fivePercentTableBody');
    if (!tbody) return;

    const defaultBasic = parseFloat(document.getElementById('fiveMonthlyBasic').value) || 1638000;
    const defaultOt = parseFloat(document.getElementById('fiveMonthlyOvertime').value) || 1644800;

    let html = '';
    for (let i = 0; i < 12; i++) {
        const monthNum = i + 1;
        const totalGross = defaultBasic + defaultOt;
        const fivePercent = Math.round(totalGross * 0.05);

        html += `
            <tr data-month="${monthNum}">
                <td class="fw-bold text-dark py-2">
                    <span class="badge bg-success-subtle text-success border border-success-subtle rounded-pill me-1">${monthNum}</span>
                    ${monthKhmerNames[i]}
                </td>
                <td class="text-end">
                    <input type="number" class="form-control form-control-sm text-end font-monospace month-basic-input" 
                           data-month="${monthNum}" value="${defaultBasic}" min="0" step="any" oninput="onMonthInputChanged(${monthNum})" />
                </td>
                <td class="text-end">
                    <input type="number" class="form-control form-control-sm text-end font-monospace month-ot-input text-primary fw-bold" 
                           data-month="${monthNum}" value="${defaultOt}" min="0" step="any" oninput="onMonthInputChanged(${monthNum})" />
                </td>
                <td class="text-end font-monospace text-success fw-bold py-2" id="cellFivePercent_${monthNum}">
                    ${formatMoney(fivePercent)} ${fivePercentCurrency === 'USD' ? '$' : '៛'}
                </td>
            </tr>
        `;
    }

    tbody.innerHTML = html;
}

function applyValuesToAllMonths() {
    const defaultBasic = parseFloat(document.getElementById('fiveMonthlyBasic').value) || 0;
    const defaultOt = parseFloat(document.getElementById('fiveMonthlyOvertime').value) || 0;

    document.querySelectorAll('.month-basic-input').forEach(input => {
        input.value = defaultBasic;
    });

    document.querySelectorAll('.month-ot-input').forEach(input => {
        input.value = defaultOt;
    });

    calculateFivePercent();
}

function onMonthInputChanged(monthNum) {
    const row = document.querySelector(`tr[data-month="${monthNum}"]`);
    if (!row) return;

    const basic = parseFloat(row.querySelector('.month-basic-input').value) || 0;
    const ot = parseFloat(row.querySelector('.month-ot-input').value) || 0;
    const total = basic + ot;
    const fivePercent = Math.round(total * 0.05);

    const cell = document.getElementById(`cellFivePercent_${monthNum}`);
    if (cell) {
        cell.innerText = `${formatMoney(fivePercent)} ${fivePercentCurrency === 'USD' ? '$' : '៛'}`;
    }

    updateTotalsFromTable();
}

function getMonthlyEntriesFromTable() {
    const entries = [];
    for (let i = 1; i <= 12; i++) {
        const row = document.querySelector(`tr[data-month="${i}"]`);
        if (row) {
            const basic = parseFloat(row.querySelector('.month-basic-input').value) || 0;
            const ot = parseFloat(row.querySelector('.month-ot-input').value) || 0;
            entries.push({
                monthIndex: i,
                monthNameKhmer: monthKhmerNames[i - 1],
                monthNameEnglish: monthEnglishNames[i - 1],
                basicSalary: basic,
                overtime: ot
            });
        }
    }
    return entries;
}

async function calculateFivePercent() {
    const employeeName = document.getElementById('fiveEmployeeName').value.trim();
    const year = parseInt(document.getElementById('fiveYearInput').value) || new Date().getFullYear();
    const exchangeRate = parseFloat(document.getElementById('fiveExchangeRate').value) || 4034;
    const defaultBasic = parseFloat(document.getElementById('fiveMonthlyBasic').value) || 0;
    const defaultOt = parseFloat(document.getElementById('fiveMonthlyOvertime').value) || 0;
    const entries = getMonthlyEntriesFromTable();

    const payload = {
        employeeName: employeeName,
        currency: fivePercentCurrency,
        exchangeRate: exchangeRate,
        year: year,
        defaultMonthlyBasicSalary: defaultBasic,
        defaultMonthlyOvertime: defaultOt,
        monthlyEntries: entries
    };

    try {
        let calculated = false;
        try {
            const response = await fetch('/Home/CalculateFivePercent', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(payload)
            });

            if (response.ok) {
                const res = await response.json();
                if (res.success && res.data) {
                    renderFivePercentResult(res.data);
                    calculated = true;
                }
            }
        } catch (fetchErr) {
            // static hosting fallback
        }

        if (!calculated) {
            calculateFivePercentLocally(payload);
        }
    } catch (err) {
        console.warn('Fallback to client calculation:', err);
        calculateFivePercentLocally(payload);
    }
}

function calculateFivePercentLocally(payload) {
    let totalBasic = 0;
    let totalOt = 0;

    payload.monthlyEntries.forEach(entry => {
        totalBasic += entry.basicSalary;
        totalOt += entry.overtime;
    });

    const totalGross = totalBasic + totalOt;
    const total5 = totalGross * 0.05;
    const isUSD = payload.currency === 'USD';
    const rate = payload.exchangeRate;

    const result = {
        employeeName: payload.employeeName,
        currency: payload.currency,
        year: payload.year,
        exchangeRate: rate,
        totalBasicSalaryKHR: isUSD ? totalBasic * rate : totalBasic,
        totalBasicSalaryUSD: isUSD ? totalBasic : totalBasic / rate,
        totalOvertimeKHR: isUSD ? totalOt * rate : totalOt,
        totalOvertimeUSD: isUSD ? totalOt : totalOt / rate,
        totalGrossEarningsKHR: isUSD ? totalGross * rate : totalGross,
        totalGrossEarningsUSD: isUSD ? totalGross : totalGross / rate,
        totalFivePercentKHR: isUSD ? Math.round(total5 * rate) : Math.round(total5),
        totalFivePercentUSD: isUSD ? total5 : total5 / rate,
        averageMonthlyFivePercentKHR: isUSD ? Math.round((total5 * rate) / 12) : Math.round(total5 / 12),
        averageMonthlyFivePercentUSD: (isUSD ? total5 : total5 / rate) / 12,
        monthlyEntries: payload.monthlyEntries
    };

    renderFivePercentResult(result);
}

function renderFivePercentResult(res) {
    fivePercentResult = res;

    // Update Year
    document.getElementById('resYearDisplay').innerText = res.year;

    // Update Totals
    const isUSD = res.currency === 'USD';
    const unitLabel = isUSD ? 'ដុល្លារ' : 'រៀល';

    const basicAmount = isUSD ? res.totalBasicSalaryUSD : res.totalBasicSalaryKHR;
    const otAmount = isUSD ? res.totalOvertimeUSD : res.totalOvertimeKHR;
    const grossAmount = isUSD ? res.totalGrossEarningsUSD : res.totalGrossEarningsKHR;

    document.getElementById('resTotalBasicDisplay').innerText = `${formatMoney(basicAmount)} ${unitLabel}`;
    document.getElementById('resTotalOvertimeDisplay').innerText = `${formatMoney(otAmount)} ${unitLabel}`;
    document.getElementById('resTotalGrossDisplay').innerText = `${formatMoney(grossAmount)} ${unitLabel}`;

    // Highlighted 5%
    document.getElementById('resFivePercentKHR').innerText = `${formatMoney(res.totalFivePercentKHR)} រៀល`;
    document.getElementById('resFivePercentUSD').innerText = `$${formatMoneyUSD(res.totalFivePercentUSD)} ដុល្លារ`;

    // Average per month
    document.getElementById('resAverageMonthly').innerText =
        `${formatMoney(res.averageMonthlyFivePercentKHR)} រៀល/ខែ ($${formatMoneyUSD(res.averageMonthlyFivePercentUSD)})`;

    // Table Footer
    document.getElementById('tblFootTotalBasic').innerText = `${formatMoney(basicAmount)} ${isUSD ? '$' : '៛'}`;
    document.getElementById('tblFootTotalOT').innerText = `${formatMoney(otAmount)} ${isUSD ? '$' : '៛'}`;
    document.getElementById('tblFootTotal5Percent').innerText = `${formatMoney(isUSD ? res.totalFivePercentUSD : res.totalFivePercentKHR)} ${isUSD ? '$' : '៛'}`;

    // Update each table cell
    if (res.monthlyEntries && res.monthlyEntries.length > 0) {
        res.monthlyEntries.forEach(m => {
            const cell = document.getElementById(`cellFivePercent_${m.monthIndex}`);
            if (cell) {
                const rowGross = m.basicSalary + m.overtime;
                const row5 = Math.round(rowGross * 0.05);
                cell.innerText = `${formatMoney(row5)} ${isUSD ? '$' : '៛'}`;
            }
        });
    }
}

function updateTotalsFromTable() {
    calculateFivePercent();
}

function resetFivePercentForm() {
    document.getElementById('fiveMonthlyBasic').value = 1638000;
    document.getElementById('fiveMonthlyOvertime').value = 1644800;
    document.getElementById('fiveExchangeRate').value = 4034;
    document.getElementById('fiveEmployeeName').value = '';
    document.getElementById('fiveYearInput').value = new Date().getFullYear();

    initializeMonthsTable();
    calculateFivePercent();
}

function formatMoney(amount) {
    if (isNaN(amount) || amount === null || amount === undefined) return "0";
    return Math.round(amount).toLocaleString('en-US');
}

function formatMoneyUSD(amount) {
    if (isNaN(amount) || amount === null || amount === undefined) return "0.00";
    return Number(amount).toLocaleString('en-US', { minimumFractionDigits: 2, maximumFractionDigits: 2 });
}

function printFivePercentSlip() {
    if (!fivePercentResult) return;

    document.getElementById('slipFiveYear').innerText = fivePercentResult.year;
    document.getElementById('slipFiveEmployee').innerText = fivePercentResult.employeeName || 'ទូទៅ / General';
    document.getElementById('slipFiveRate').innerText = `${formatMoney(fivePercentResult.exchangeRate)} KHR / USD`;

    document.getElementById('slipFiveTotalBasic').innerText = `${formatMoney(fivePercentResult.totalBasicSalaryKHR)} រៀល ($${formatMoneyUSD(fivePercentResult.totalBasicSalaryUSD)})`;
    document.getElementById('slipFiveTotalOT').innerText = `${formatMoney(fivePercentResult.totalOvertimeKHR)} រៀល ($${formatMoneyUSD(fivePercentResult.totalOvertimeUSD)})`;
    document.getElementById('slipFiveTotalGross').innerText = `${formatMoney(fivePercentResult.totalGrossEarningsKHR)} រៀល ($${formatMoneyUSD(fivePercentResult.totalGrossEarningsUSD)})`;

    document.getElementById('slipFiveAmountKHR').innerText = `${formatMoney(fivePercentResult.totalFivePercentKHR)} រៀល`;
    document.getElementById('slipFiveAmountUSD').innerText = `$${formatMoneyUSD(fivePercentResult.totalFivePercentUSD)} USD`;

    const printArea = document.getElementById('printableFivePercentArea');
    const originalContent = document.body.innerHTML;

    printArea.style.display = 'block';
    window.print();
    printArea.style.display = 'none';
}

function exportFivePercentToExcel() {
    if (!fivePercentResult || typeof XLSX === 'undefined') {
        alert("កំពុងទាញយកបណ្ណាល័យ Excel សូមរង់ចាំបន្តិច...");
        return;
    }

    const data = [
        ["ព្រះរាជាណាចក្រកម្ពុជា - តារាងគណនាប្រាក់ ៥% ប្រចាំឆ្នាំ (បូកបញ្ចូលប្រាក់បន្ថែមម៉ោង)"],
        ["ឆ្នាំគណនា:", fivePercentResult.year],
        ["ឈ្មោះបុគ្គលិក:", fivePercentResult.employeeName || "ទូទៅ / General"],
        ["អត្រាប្តូរប្រាក់ (KHR/USD):", fivePercentResult.exchangeRate],
        [""],
        ["ល.រ (ខែ)", "ឈ្មោះខែ", "ប្រាក់បៀវត្សមូលដ្ឋាន", "ប្រាក់បន្ថែមម៉ោង (OT)", "ប្រាក់ចំណូលសរុប", "ប្រាក់ ៥% ទទួលបាន"]
    ];

    if (fivePercentResult.monthlyEntries) {
        fivePercentResult.monthlyEntries.forEach(m => {
            const total = m.basicSalary + m.overtime;
            const five = Math.round(total * 0.05);
            data.push([
                m.monthIndex,
                m.monthNameKhmer,
                m.basicSalary,
                m.overtime,
                total,
                five
            ]);
        });
    }

    data.push([""]);
    data.push([
        "សរុប ១២ ខែ",
        "",
        fivePercentResult.currency === 'USD' ? fivePercentResult.totalBasicSalaryUSD : fivePercentResult.totalBasicSalaryKHR,
        fivePercentResult.currency === 'USD' ? fivePercentResult.totalOvertimeUSD : fivePercentResult.totalOvertimeKHR,
        fivePercentResult.currency === 'USD' ? fivePercentResult.totalGrossEarningsUSD : fivePercentResult.totalGrossEarningsKHR,
        fivePercentResult.currency === 'USD' ? fivePercentResult.totalFivePercentUSD : fivePercentResult.totalFivePercentKHR
    ]);
    data.push(["ប្រាក់ ៥% សរុបជាប្រាក់រៀល (KHR):", "", "", "", "", fivePercentResult.totalFivePercentKHR]);
    data.push(["ប្រាក់ ៥% សរុបជាប្រាក់ដុល្លារ (USD):", "", "", "", "", fivePercentResult.totalFivePercentUSD]);

    const ws = XLSX.utils.aoa_to_sheet(data);
    const wb = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, "5_Percent_Calculation");

    const fileName = `5_Percent_Allowance_${fivePercentResult.year}.xlsx`;
    XLSX.writeFile(wb, fileName);
}
