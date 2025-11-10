async function saveAnswers() {
    const params = new URLSearchParams(window.location.search);
    const year = params.get('year');
    const empId = params.get('empId');

    clearError();

    const form = document.getElementById('pollForm');
    if (!form.checkValidity()) {
        displayError('Please fill out all required fields correctly before submitting the survey.');
        return;
    }

    let answers = [];

    // Collect answers from the input fields
    const questionListLabel = document.getElementById('questionList');
    const inputs = questionListLabel.getElementsByTagName('input');
    for (let i = 0; i < inputs.length; i++) {
        const answer = {
            questionId: questionIdValue = parseInt(inputs[i].id.split('_')[1]),
            rating: inputs[i].value,
        };
        answers.push(answer);
    }

    // Collect the comment (if any)
    const commentInput = document.getElementById('comment');
    const comment = encodeURIComponent(commentInput.value ? commentInput.value : '');

    // Create the poll object to be sent to the backend
    const poll = {
        year: year,
        employeeId: empId,
        answers: answers,
        comment: comment
    }
    let pollBody = JSON.stringify(poll);

    // Post answers to the backend API
    await fetch('api/polls/save', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: pollBody,
        credentials: 'same-origin'
    })
    .then(response => {
        if (response.ok) {
            form.reset();
            const msg = `Thank you, {empName}, for completing the {year} employee satisfaction survey! Your feedback is valuable to us.`;
            const newUrl = window.location.protocol
                + '//' + window.location.host
                + `/completed.html?year=${year}&empId=${empId}&msg=${msg}`;
            window.location.replace(newUrl);
        } else {
            displayError('Failed to submit answers.');
        }
    })
    .catch(error => {
        displayError('Error submitting answers.');
    });
}
