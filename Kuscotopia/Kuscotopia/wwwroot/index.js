async function submitWork() {
    const workCount = parseInt(document.getElementById('workCount').value);
    const messageDiv = document.getElementById('message');
    const submitBtn = document.getElementById('submitBtn');

    // Clear previous message
    messageDiv.className = 'message';
    messageDiv.textContent = '';

    // Validate input
    if (isNaN(workCount) || workCount < 1 || workCount > 10) {
        showMessage('Please enter a number between 1 and 10', 'error');
        return;
    }

    // Disable button during request
    submitBtn.disabled = true;
    submitBtn.textContent = 'Queueing...';

    try {
        //Posts the work count
        const response = await fetch('/api/Overseer', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify(workCount)
        });

        const data = await response.json();

        if (response.ok) {
            showMessage(data.message || 'Work queued successfully!', 'success');
        } else {
            showMessage(data.error || 'An error occurred', 'error');
        }
    } catch (error) {
        showMessage('Failed to connect to server: ' + error.message, 'error');
    } finally {
        submitBtn.disabled = false;
        submitBtn.textContent = 'Queue Work';
    }
}

function showMessage(text, type) {
    const messageDiv = document.getElementById('message');
    messageDiv.textContent = text;
    messageDiv.className = `message ${type} show`;
    messageDiv.style.display = 'block';
}

// Allow Enter key to submit
document.getElementById('workCount').addEventListener('keypress', function (event) {
    if (event.key === 'Enter') {
        submitWork();
    }
});