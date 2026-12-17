// ── Store generated report globally ──────────────
let currentReport = "";
let currentTimestamp = "";

// ── Generate AI Report ────────────────────────────
async function generateReport() {
    const btn = document.getElementById('generateBtn');
    const loading = document.getElementById('reportLoading');
    const output = document.getElementById('reportOutput');
    const text = document.getElementById('reportText');
    const error = document.getElementById('reportError');
    const time = document.getElementById('reportTimestamp');

    btn.disabled = true;
    btn.textContent = '⏳ Generating...';
    loading.style.display = 'block';
    output.style.display = 'none';
    error.style.display = 'none';

    try {
        const token = document.querySelector(
            'input[name="__RequestVerificationToken"]')?.value ?? '';

        const response = await fetch('/Home/GenerateReport', {
            method: 'POST',
            headers: {
                'RequestVerificationToken': token
            }
        });

        const data = await response.json();

        // Store for Word export
        currentReport = data.report;
        currentTimestamp = new Date().toLocaleString();

        text.textContent = currentReport;
        time.textContent = 'Generated: ' + currentTimestamp;
        output.style.display = 'block';

    } catch (err) {
        error.textContent = 'Failed to generate report. Please try again.';
        error.style.display = 'block';
    } finally {
        loading.style.display = 'none';
        btn.disabled = false;
        btn.textContent = '✨ Generate AI Report';
    }
}

// ── Save report to Word file ──────────────────────
async function saveToWord() {
    if (!currentReport) {
        alert('Please generate a report first.');
        return;
    }

    const btn = document.getElementById('saveWordBtn');
    btn.textContent = '⏳ Saving...';
    btn.disabled = true;

    try {
        const {
            Document, Packer, Paragraph, TextRun,
            HeadingLevel, BorderStyle
        } = docx;

        // Split report into paragraphs
        const paragraphs = currentReport
            .split('\n')
            .filter(line => line.trim() !== '');

        // ── Build Word document ───────────────────
        const doc = new Document({
            sections: [{
                properties: {},
                children: [

                    // Title
                    new Paragraph({
                        heading: HeadingLevel.HEADING_1,
                        spacing: { before: 0, after: 200 },
                        border: {
                            bottom: {
                                style: BorderStyle.SINGLE,
                                size: 6,
                                color: "8a6d1e",
                                space: 4
                            }
                        },
                        children: [
                            new TextRun({
                                text: "Medical Record Audit — AI Generated Report",
                                font: "Arial",
                                size: 28,
                                bold: true,
                                color: "1a1a1a"
                            })
                        ]
                    }),

                    // Timestamp
                    new Paragraph({
                        spacing: { before: 100, after: 300 },
                        children: [
                            new TextRun({
                                text: `Generated: ${currentTimestamp}`,
                                font: "Arial",
                                size: 20,
                                color: "888888",
                                italics: true
                            })
                        ]
                    }),

                    // Report paragraphs
                    ...paragraphs.map(line =>
                        new Paragraph({
                            spacing: { before: 120, after: 120, line: 360 },
                            children: [
                                new TextRun({
                                    text: line,
                                    font: "Arial",
                                    size: 22,
                                    color: "333333"
                                })
                            ]
                        })
                    ),

                    // Footer
                    new Paragraph({
                        spacing: { before: 400, after: 0 },
                        border: {
                            top: {
                                style: BorderStyle.SINGLE,
                                size: 4,
                                color: "e5e0d8",
                                space: 4
                            }
                        },
                        children: [
                            new TextRun({
                                text: "Generated by Medical Record Audit System — AI Report",
                                font: "Arial",
                                size: 18,
                                color: "aaaaaa",
                                italics: true
                            })
                        ]
                    })

                ]
            }]
        });

        // ── Download the file ─────────────────────
        const today = new Date();
        const dateStr = today.toISOString().split('T')[0];
        const filename = `AI_Audit_Report_${dateStr}.docx`;

        const buffer = await Packer.toBlob(doc);
        const url = URL.createObjectURL(buffer);
        const a = document.createElement('a');
        a.href = url;
        a.download = filename;
        a.click();
        URL.revokeObjectURL(url);

    } catch (err) {
        console.error(err);
        alert('Failed to save Word file: ' + err.message);
    } finally {
        btn.textContent = '💾 Save as Word';
        btn.disabled = false;
    }
}