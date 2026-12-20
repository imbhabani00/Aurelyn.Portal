$(document).on("submit", "#rejectProfileForm", function (e) {
    e.preventDefault();
    var button = $("#rejectProfileBtn");
    var userId = $("#rejectUserId").val();
    var reason = $("#rejectionReason").val().trim();
    if (!reason) {
        showError("Please enter the rejection reason.");
        return;
    }
    setButtonLoading(button, true, "Processing...");
    $.ajax({
        url: "/User/RejectProfile",
        type: "POST",
        data: {
            userId: userId,
            reason: reason
        },
        success: function (response) {

            setButtonLoading(button, false);

            if (response.status === true) {

                showSuccess(response.message);
                closePopup();
                UsersList();

            } else {
                showError(response.message);
            }
        },
        error: function () {

            setButtonLoading(button, false);
            showError("Unable to reject profile. Please try again.");
        }
    });
});