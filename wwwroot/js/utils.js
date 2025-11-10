function createQuestion(question) {
    let questionDiv = document.createElement('div');
    questionDiv.id = 'divquestion_' + question.id;
    questionDiv.textContent = question.text;

    return questionDiv;
}

function createAnswer(question) {
    let answer = document.createElement('input');
    answer.type = 'number';
    answer.id = 'answer_' + question.id;
    answer.setAttribute('min', 1);
    answer.setAttribute('max', 5);
    answer.setAttribute('required', true);

    return answer;
}

function createAnswerResults(answer) {
    let rating = document.createElement('label');
    rating.id = 'answer_' + answer.questionId;
    rating.textContent = answer.rating;

    return rating;
}

function loadQuestions(questions) {
    const questionListLabel = document.getElementById('questionList');
    let div = '';
    for (let i = 0; i < questions.length; i++) {
        questionListLabel.appendChild(createQuestion(questions[i]));
        questionListLabel.appendChild(createAnswer(questions[i]));
    }
    div = document.createElement('div');
    questionListLabel.appendChild(div);
}

function loadAnsweredQuestions(questions, answers) {
    const questionListLabel = document.getElementById('questionList');
    const resultsDiv = document.getElementById('results');
    let sum = 0;
    questionListLabel.textContent = '';
    for (let i = 0; i < questions.length; i++) {
        questionListLabel.appendChild(createQuestion(questions[i]));
        questionListLabel.appendChild(createAnswerResults(answers[i]));
        questionListLabel.appendChild(document.createElement('hr'));
        sum += answers[i].rating;
    }
    div = document.createElement('div');
    questionListLabel.appendChild(div);
    resultsDiv.className = "";
    return sum / answers.length;
}

function showElement(el) {
    el.className = '';
}

function hideElement(el) {
    el.className = 'hidden-element';
}


function displayError(message) {
    const errTextArea = document.getElementById('errorMessage');
    errTextArea.textContent = message;
    showElement(errTextArea);
}

function clearError() {
    const errTextArea = document.getElementById('errorMessage');
    errTextArea.textContent = '';
    hideElement(errTextArea);
}
