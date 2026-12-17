/* ── Pie chart — uses countComplete/Partially/Incomplete
      injected by Razor as global JS vars in the view ── */
document.addEventListener('DOMContentLoaded', function () {
    const ctx = document.getElementById('mdStatusChart').getContext('2d');

    new Chart(ctx, {
        type: 'pie',
        data: {
            labels: ['Complete', 'Partially Complete', 'Incomplete'],
            datasets: [{
                data: [visitComplete, visitPartially, visitIncomplete],
                backgroundColor: [
                    'rgba(0,   200,  0,   0.5)',
                    'rgba(255, 165,  0,   0.5)',
                    'rgba(255, 0,    0,   0.5)',
                ],
                borderColor: [
                    'rgba(0,   200,  0,   1)',
                    'rgba(255, 165,  0,   1)',
                    'rgba(255, 0,    0,   1)',
                ],
                borderWidth: 1
            }]
        },
        options: {
            responsive: false,
            plugins: {
                legend: {
                    position: 'bottom',
                    labels: { font: { size: 11 }, boxWidth: 12 }
                },
                tooltip: {
                    callbacks: {
                        label: function (context) {
                            const total = context.dataset.data
                                .reduce((a, b) => a + b, 0);
                            const value = context.parsed;
                            const pct = total > 0
                                ? ((value / total) * 100).toFixed(1)
                                : 0;
                            return ` ${context.label}: ${value} (${pct}%)`;
                        }
                    }
                }
            }
        }
    });
});