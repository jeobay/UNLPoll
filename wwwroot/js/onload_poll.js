document.addEventListener('DOMContentLoaded', () => {
    const params = new URLSearchParams(window.location.search);
    const guid = params.get('guid');
    let empId = '';
    let year = '';

    // Check if poll has already been submitted
    async function getEmpYear() {
        const guidUrl = `api/polls/guid/?guid=${guid}`
        try {
            const res = await fetch(guidUrl, { credentials: 'same-origin' });
            pollLink = await res.json();
            empId = pollLink.employeeId;
            year = pollLink.year;
            checkSubmitted(year, empId);
        } catch (err) {
            console.warn('Failed to fetch employee from', url, err);
        }
    }
        
    getEmpYear();
});

async function checkSubmitted(year, empId) {
    const checkUrl = `api/polls/submitted?year=${year}&empId=${empId}`;
    try {
        const res = await fetch(checkUrl, { credentials: 'same-origin' });
        const submitted = await res.json();
        if (submitted) {
            // Get the name for the employee and redirect to completed page
            const msg = "{empName}, you have already completed the employee satisfaction survey for {year}";
            const newUrl = window.location.protocol
                + '//' + window.location.host
                + `/completed.html?year=${year}&empId=${empId}&msg=${msg}`;
            window.location.replace(newUrl);
        } else {
            // Go to the questions page
            const quesUrl = window.location.protocol
                + '//' + window.location.host
                + `/pollQuestions.html?year=${year}&empId=${empId}`;
            window.location.replace(quesUrl);
        }
    } catch (err) {
        console.warn('Failed to fetch poll from', url, err);
    }
}
