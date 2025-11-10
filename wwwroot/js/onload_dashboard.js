document.addEventListener('DOMContentLoaded', () => {
    // Populate the year drop down.
    async function populateYearSelection() {
        const yearSelect = document.getElementById('selectYear');
        const yearsUrl = 'api/polls/years';
        try {
            const yrRes = await fetch(yearsUrl, { credentials: 'same-origin' });
            const years = await yrRes.json();
            years.forEach((yr) => {
                const option = document.createElement('option');
                option.value = yr;
                option.textContent = yr;
                yearSelect.appendChild(option);
            });
        }
        catch (err) {
            displayError('Failed to find years');
        }

        const empSelect = document.getElementById('selectEmployee');
        const empsUrl = 'api/polls/employees';
        try {
            const empRes = await fetch(empsUrl, { credentials: 'same-origin' });
            const emps = await empRes.json();
            emps.forEach((emp) => {
                const option = document.createElement('option');
                option.value = emp.id;
                option.textContent = emp.name;
                empSelect.appendChild(option);
                });
        } catch (err) {
            displayError('Failed to find employees');
        }
    }

    populateYearSelection();
});

// Get or create a guid for the user.
async function getPollUrl() {
    const msgElement = document.getElementById('msg');
    const year = document.getElementById('selectYear').value;
    const empId = document.getElementById('selectEmployee').value;

    hideInfo();
    const url = `api/polls/link?year=${year}&empId=${empId}`;
    try {
        const res = await fetch(url, { credentials: 'same-origin' });
        const data = await res.json();
        const pollLink = 'https://' + window.location.host + '/poll.html?guid=' + data.guid;
        msgElement.textContent = pollLink;
        showElement(msgElement);
    } catch (err) {
        displayError('Failed to find poll');
    }
}

// Populate full name from an employee API before user interaction.
async function loadEmployeeResult() {
    const nameLabel = document.getElementById('fullName');
    const msgElement = document.getElementById('msg');
    const year = document.getElementById('selectYear').value;
    const emp = document.getElementById('selectEmployee');
    const empId = emp.value;
    const empName = emp.options[emp.selectedIndex].textContent;
    const avgLabel = document.getElementById('averageRating');
    const commentLabel = document.getElementById('comment');
    const resultsDiv = document.getElementById('results');

    hideInfo();
    const empUrl = `api/polls/answers?year=${year}&empId=${empId}`
    try {
        const res = await fetch(empUrl, { credentials: 'same-origin' });
        if (res.status == 404) {
            msgElement.textContent = `No poll results found for ${empName} in ${year}`;
            showElement(msgElement);
        } else {
            const poll = await res.json();
            nameLabel.textContent = poll.employee.name;
            avg = loadAnsweredQuestions(poll.questions, poll.answers);
            avgLabel.textContent = 'Average Rating: ' + parseFloat(avg).toFixed(2);
            commentLabel.textContent = decodeURIComponent(poll.comment);
        }
    } catch (err) {
        displayError('Failed to find poll answers');
    }
}

function hideInfo() {
    const msgElement = document.getElementById('msg');
    const resultsDiv = document.getElementById('results');

    hideElement(msgElement);
    hideElement(resultsDiv);
}
