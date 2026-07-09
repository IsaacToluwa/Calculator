$(document).ready(function () {
    // Button click handler
    $('button').click(function () {
        var value = $(this).data('value');
        if (value) {
            handleButtonClick(value);
        }
    });

    // Keyboard support
    $(document).keydown(function (e) {
        var key = e.key;
        var validKeys = ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
            '.', '+', '-', '*', '/', '(', ')', '=', 'Enter',
            'Backspace', 'Escape', '%'];

        if (validKeys.includes(key)) {
            e.preventDefault();
            if (key === 'Enter') {
                handleButtonClick('=');
            } else if (key === 'Backspace') {
                handleButtonClick('Backspace');
            } else if (key === 'Escape') {
                handleButtonClick('C');
            } else {
                handleButtonClick(key);
            }
        }
    });
});

function handleButtonClick(value) {
    var expression = $('#expressionDisplay').val();
    var result = $('#resultDisplay').val();

    $.ajax({
        url: '/Calculator/Calculate',
        type: 'POST',
        data: {
            button: value,
            expression: expression,
            result: result
        },
        success: function (response) {
            if (response) {
                $('#expressionDisplay').val(response.Expression || '');
                $('#resultDisplay').val(response.Result || '');

                // Update memory display
                if (response.HasMemory) {
                    $('#memoryLabel').text('M: ' + response.MemoryValue);
                } else {
                    $('#memoryLabel').text('M: Empty');
                }

                // Update history
                if (response.History && response.History.length > 0) {
                    var historyHtml = '';
                    response.History.forEach(function (item) {
                        historyHtml += '<div>' + item + '</div>';
                    });
                    $('#historyList').html(historyHtml);
                }
            }
        },
        error: function () {
            $('#resultDisplay').val('Error');
        }
    });
}

// Clear history
$('#clearHistory').click(function () {
    $.ajax({
        url: '/Calculator/ClearHistory',
        type: 'POST',
        success: function () {
            $('#historyList').empty();
        }
    });
});