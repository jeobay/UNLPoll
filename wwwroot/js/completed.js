document.addEventListener('DOMContentLoaded', () => {

    async function loadMessage() {
        const params = new URLSearchParams(window.location.search);
        const year = params.get('year');
        const empId = params.get('empId');
        const msg = params.get('msg');
        let msgText = msg;

        const empUrl = `api/polls/employee?empId=${empId}`;
        try {
            const empRes = await fetch(empUrl, { credentials: 'same-origin' });
            const employee = await empRes.json();
            msgText = msg.replace("{empName}", employee.name).replace("{year}", year);
        } catch (err) {
            displayError('Failed to find employee');
        }

        const message = document.getElementById('message');
        message.textContent = msgText;
    }
    loadMessage();
});
