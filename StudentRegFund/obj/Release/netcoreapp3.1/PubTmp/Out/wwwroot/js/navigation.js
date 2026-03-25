$(document).ready(function () {
    // Handle click event on notification bell icon
    $(document).on('click', '#notifications-dropdown-toggle', function () {
        // Toggle the visibility of the notifications body
        $('#notifications-body').toggle();

        if ($('#notifications-dropdown-toggle').hasClass('active')) {
            // If the notifications body is hidden, remove the active class
            $('#notifications-dropdown-toggle').removeClass('active');
        } else {
            // If the notifications body is visible, add the active class

            $('#notifications-dropdown-toggle').addClass('active');

            // Check if the notifications body is empty
            if ($('#notifications-body').is(':empty')) {
                // If the dropdown is empty, load the notifications content
                $.ajax({
                    url: '@Url.Action("Notification", "Alert")',
                    type: 'GET',
                    dataType: 'text',
                    success: function (data) {
                        // Update notifications body with the loaded HTML
                        $('#notifications-body').html(data);

                        // Add fade effect
                        $('#notifications-dropdown').hide().fadeIn();
                    },
                    error: function (xhr, status, error) {
                        console.error(error);
                    }
                });
            }
        }
    });
});