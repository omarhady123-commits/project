document.addEventListener('DOMContentLoaded', function () {
    const chatbotButton = document.getElementById('chatbot-button');
    const chatbotWindow = document.getElementById('chatbot-window');
    const closeChat = document.getElementById('close-chat');
    const chatInput = document.getElementById('chatbot-input');
    const sendButton = document.getElementById('chatbot-send');
    const messageContainer = document.getElementById('chatbot-messages');
    const suggestionContainer = document.getElementById('chatbot-suggestions');

    // Toggle Chat Window
    chatbotButton.addEventListener('click', () => {
        const isHidden = chatbotWindow.style.display === 'none' || chatbotWindow.style.display === '';
        chatbotWindow.style.display = isHidden ? 'flex' : 'none';
        if (isHidden) {
            chatInput.focus();
            if (messageContainer.children.length === 0) {
                addBotMessage("Hi! I'm your Bookly Assistant. How can I help you today?");
                loadInitialSuggestions();
            }
        }
    });

    closeChat.addEventListener('click', () => {
        chatbotWindow.style.display = 'none';
    });

    // Send Message
    async function sendMessage() {
        const text = chatInput.value.trim();
        if (!text) return;

        addUserMessage(text);
        chatInput.value = '';
        showTypingIndicator();

        try {
            const response = await fetch('/Chatbot/SendMessage', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ message: text })
            });

            const data = await response.json();
            removeTypingIndicator();
            addBotMessage(data.text);
            renderSuggestions(data.suggestions);
        } catch (error) {
            console.error('Error:', error);
            removeTypingIndicator();
            addBotMessage("Sorry, I'm having trouble connecting right now. Please try again later.");
        }
    }

    sendButton.addEventListener('click', sendMessage);
    chatInput.addEventListener('keypress', (e) => {
        if (e.key === 'Enter') sendMessage();
    });

    function addUserMessage(text) {
        const msgDiv = document.createElement('div');
        msgDiv.className = 'chat-message user';
        msgDiv.textContent = text;
        messageContainer.appendChild(msgDiv);
        scrollToBottom();
    }

    function addBotMessage(text) {
        const msgDiv = document.createElement('div');
        msgDiv.className = 'chat-message bot';
        msgDiv.innerHTML = text.replace(/\n/g, '<br>');
        messageContainer.appendChild(msgDiv);
        scrollToBottom();
    }

    function showTypingIndicator() {
        const indicator = document.createElement('div');
        indicator.className = 'typing-indicator';
        indicator.id = 'typing-indicator';
        indicator.innerHTML = '<span></span><span></span><span></span>';
        messageContainer.appendChild(indicator);
        scrollToBottom();
    }

    function removeTypingIndicator() {
        const indicator = document.getElementById('typing-indicator');
        if (indicator) indicator.remove();
    }

    function scrollToBottom() {
        messageContainer.scrollTop = messageContainer.scrollHeight;
    }

    function renderSuggestions(suggestions) {
        suggestionContainer.innerHTML = '';
        if (suggestions && suggestions.length > 0) {
            suggestions.forEach(s => {
                const btn = document.createElement('button');
                btn.className = 'suggestion-btn';
                btn.textContent = s;
                btn.onclick = () => {
                    chatInput.value = s;
                    sendMessage();
                };
                suggestionContainer.appendChild(btn);
            });
        }
    }

    async function loadInitialSuggestions() {
        try {
            const response = await fetch('/Chatbot/GetInitialSuggestions');
            const data = await response.json();
            renderSuggestions(data);
        } catch (error) {
            console.error('Error loading suggestions:', error);
        }
    }
});
