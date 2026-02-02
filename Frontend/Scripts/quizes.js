$(document).ready(function () {
    let currentQuestionIndex = 0;

    //display a question based on the index
    function showQuestion(index) {
        console.log("Showing question index:", index); // Log to ensure the function is triggered
        $('.quiz-question').removeClass('active');
        $('.quiz-question').eq(index).addClass('active');
    }

    //shuffle the question arry array
    function shuffleArray(array) {
        for (let i = array.length - 1; i > 0; i--) {
            const j = Math.floor(Math.random() * (i + 1));
            [array[i], array[j]] = [array[j], array[i]];
        }
        return array;
    }

    //delete existing quiz questions
    function deleteQuizQuestions(userId, callback) {
        const apiUrl = `https://localhost:7028/api/Quizs/DeleteQuestions/${userId}`;

        $.ajax({
            url: apiUrl,
            type: 'DELETE',
            async: true, // Make the request asynchronous
            success: function (result) {
                console.log('Quiz questions deleted successfully.');
                if (callback) callback(); // Call the next function (POST) after delete is done
            },
            error: function (error) {
                console.error('Error deleting quiz questions:', error);
            }
        });
    }

    //create a new quiz question automatically
    function createQuizQuestion() {
        // Get the user's ID from local storage
        var userDetails = localStorage.getItem("loggedUser");
        var parsedUserJson = JSON.parse(userDetails);
        var userId = parsedUserJson.id;

        const apiUrl = `https://localhost:7028/api/Quizs/CreateQuestion/${userId}`; 

        // API call to create a new question
        ajaxCall('POST', apiUrl, "", function () {
            console.log('Question created successfully.');
            loadQuiz(); 
        }, function (error) {
            console.error('Error creating quiz question:', error);
            alert('Failed to create quiz question. Please try again later.');
        });
    }

    // load the quiz questions
    function loadQuiz() {
        // Get the user's ID from local storage
        var userDetails = localStorage.getItem("loggedUser");
        var parsedUserJson = JSON.parse(userDetails);
        var userId = parsedUserJson.id;
        const numberOfQuestions = 5; // Number of questions to load
        const apiUrl = `https://localhost:7028/api/Quizs/GetQuestions/${userId}?numberOfQuestions=${numberOfQuestions}`;

        
        ajaxCall('GET', apiUrl, "", displayQuizQuestions, function (error) {
            console.error('Error loading quiz:', error);
            alert('Failed to load quiz questions. Please try again later.');
        });
    }

    //display quiz questions
    function displayQuizQuestions(questions) {
        console.log("Displaying quiz questions");
        const quizContainer = $('#quizContainer');
        quizContainer.empty();

        questions.forEach((question, index) => {
            // Create an array of answers
            const answers = [
                { text: question.correctAnswer, correct: true },
                { text: question.wrongAnswer1, correct: false },
                { text: question.wrongAnswer2, correct: false },
                { text: question.wrongAnswer3, correct: false }
            ];

            // Shuffle the answers array
            const shuffledAnswers = shuffleArray(answers);

            // Generate the HTML for the question and answers
            let answerOptions = '';
            shuffledAnswers.forEach(answer => {
                answerOptions += `<li><input type="radio" name="question${index}" value="${answer.text}" data-correct="${answer.correct}"> ${answer.text}</li>`;
            });

            const questionElement = `
                <div class="quiz-question">
                    <h5>${index + 1}. ${question.questionText}</h5>
                    <ul class="list-unstyled">
                        ${answerOptions}
                    </ul>
                </div>
            `;
            quizContainer.append(questionElement);
        });

        // Show the first question
        showQuestion(currentQuestionIndex);
    }

    //start a new quiz
    $('#startNewQuiz').click(function () {
        console.log("Start New Quiz button clicked"); // Log to verify button click
        var userDetails = localStorage.getItem("loggedUser");
        if (userDetails) {
            var parsedUserJson = JSON.parse(userDetails);
            var userId = parsedUserJson.id;

            // Delete existing questions and create a new quiz
            deleteQuizQuestions(userId, function () {
                createQuizQuestion();
                currentQuestionIndex = 0; // Reset the question index to 0
                $('#quizResults').text(''); // Clear previous quiz results
            });
        }
    });

    //submit the quiz and display the results
    $('#submitQuiz').click(function () {
        console.log("Submit button clicked"); // Log to verify button click

        const quizContainer = $('#quizContainer');
        let correctAnswers = 0;
        let totalQuestions = 0;

        quizContainer.find('.quiz-question').each(function (index, element) {
            const selectedAnswer = $(element).find('input[type="radio"]:checked');
            const isCorrect = selectedAnswer.data('correct'); // Check if the selected answer is correct

            console.log(`Question ${index + 1}: selected answer is`, selectedAnswer.val(), "correct:", isCorrect);

            if (isCorrect) {
                correctAnswers++;
            }
            totalQuestions++;
        });

        const resultsText = `You answered ${correctAnswers} out of ${totalQuestions} questions correctly.`;
        console.log("Results:", resultsText); 
        $('#quizResults').text(resultsText); 
    });

    // Get the user's ID from local storage
    var userDetails = localStorage.getItem("loggedUser");
    if (userDetails) {
        var parsedUserJson = JSON.parse(userDetails);
        var userId = parsedUserJson.id;

        // Perform delete, then create questions, and finally load them
        deleteQuizQuestions(userId, function () {
            createQuizQuestion();
        });
    }

    // Handle next question button click
    $('#nextQuestion').click(function () {
        
        if (currentQuestionIndex < $('.quiz-question').length - 1) {
            currentQuestionIndex++;
            showQuestion(currentQuestionIndex);
        } else {
            console.log("This is the last question."); 
        }
    });

    // Handle previous question button click
    $('#prevQuestion').click(function () {
        console.log("Previous button clicked"); 
        if (currentQuestionIndex > 0) {
            currentQuestionIndex--;
            showQuestion(currentQuestionIndex);
        } else {
            console.log("This is the first question."); 
        }
    });

    // Call deleteQuizQuestions on page unload or beforeunload to handle page exit or refresh
    $(window).on('beforeunload unload', function () {
        var userDetails = localStorage.getItem("loggedUser");
        if (userDetails) {
            var parsedUserJson = JSON.parse(userDetails);
            var userId = parsedUserJson.id;
            deleteQuizQuestions(userId);
        }
    });
});
