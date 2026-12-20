$(document).on("submit", "#approveProfileForm", function (e) {
    e.preventDefault();
    var button = $("#approveProfileBtn");
    var userId = $("#approveUserId").val();
    setButtonLoading(button, true, "Processing...");

    $.ajax({
        url: "/User/ApproveProfile",
        type: "POST",
        data: {
            userId: userId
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
            showError("Unable to approve profile. Please try again.");
        }
    });
});