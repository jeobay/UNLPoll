document.addEventListener('DOMContentLoaded', () => {
    const params = new URLSearchParams(window.location.search);
    const year = params.get('year');
    const empId = params.get('empId');

    async function loadPoll() {
        const nameLabel = document.getElementById('fullName');

        const empUrl = `api/polls?year=${year}&empId=${empId}`;
        try {
            const res = await fetch(empUrl, { credentials: 'same-origin' });
            const employee = await res.json();
            nameLabel.textContent = employee.employee.name;
            loadQuestions(employee.questions);
        } catch (err) {
            displayError('Failed to find poll');
        }
    }

    loadPoll();
});